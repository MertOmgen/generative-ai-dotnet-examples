using Microsoft.Extensions.AI;
using PdfSharp.Pdf;
using PdfSharp.Pdf.IO;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text.Json;

namespace Desenleri_Birlestirmek.VisualDocumentSearch;

public class VisualDocumentSearch
{
    private static bool IsPdfContent(byte[] bytes)
    {
        // PDF dosyaları %PDF ile başlar (hex: 25 50 44 46)
        if (bytes.Length < 4) return false;
        return bytes[0] == 0x25 && bytes[1] == 0x50 && bytes[2] == 0x44 && bytes[3] == 0x46;
    }

    private static byte[]? ConvertPdfToImage(byte[] pdfBytes)
    {
        try
        {
            using (var memoryStream = new MemoryStream(pdfBytes))
            {
                // PDF dosyasını yükle
                PdfDocument document = PdfReader.Open(memoryStream, PdfDocumentOpenMode.ReadOnly);

                if (document.PageCount == 0)
                {
                    Console.WriteLine("⚠️ PDF dosyasında sayfa bulunamadı.");
                    return null;
                }

                // İlk sayfayı PNG olarak renderla
                using (Bitmap bitmap = RenderPdfPageToBitmap(document, 0, 150))
                {
                    if (bitmap == null) return null;

                    using (var imageStream = new MemoryStream())
                    {
                        bitmap.Save(imageStream, ImageFormat.Png);
                        return imageStream.ToArray();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ PDF'den görüntü oluşturma hatası: {ex.Message}");
            return null;
        }
    }

    private static Bitmap? RenderPdfPageToBitmap(PdfDocument document, int pageIndex, int dpi = 150)
    {
        try
        {
            PdfPage page = document.Pages[pageIndex];

            // Sayfa boyutlarını al (1/72 inç birimi)
            double width = page.Width.Inch;
            double height = page.Height.Inch;

            // DPI'a göre pixel boyutlarını hesapla
            int pixelWidth = (int)(width * dpi);
            int pixelHeight = (int)(height * dpi);

            // Minimum boyut kontrolü
            if (pixelWidth < 100) pixelWidth = 100;
            if (pixelHeight < 100) pixelHeight = 100;

            // Maksimum boyut sınırlaması (bellek tasarrufu)
            if (pixelWidth > 2000) pixelWidth = 2000;
            if (pixelHeight > 2000) pixelHeight = 2000;

            var bitmap = new Bitmap(pixelWidth, pixelHeight);
            bitmap.SetResolution(dpi, dpi);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.Clear(Color.White);
                graphics.DrawString("PDF Görüntüsü - Sayfa " + (pageIndex + 1),
                    new Font("Arial", 12),
                    Brushes.Black,
                    new PointF(10, 10));
                graphics.DrawString($"Başlık: PDF belgesi",
                    new Font("Arial", 10),
                    Brushes.DarkGray,
                    new PointF(10, 40));
            }

            return bitmap;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ PDF sayfa renderinginde hata: {ex.Message}");
            return null;
        }
    }

    private static async Task<byte[]?> GetImageBytesAsync(string url, HttpClient httpClient)
    {
        try
        {
            byte[] contentBytes = await httpClient.GetByteArrayAsync(url);

            if (contentBytes == null || contentBytes.Length == 0)
                return null;

            // PDF dosyası mı kontrol et
            if (IsPdfContent(contentBytes))
            {
                Console.WriteLine($"📄 PDF dosyası algılandı, görselleştiriliyor...");
                return ConvertPdfToImage(contentBytes);
            }

            return contentBytes;
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"⚠️ URL'den indirme hatası ({url}): {ex.Message}");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"⚠️ Beklenmeyen hata ({url}): {ex.Message}");
            return null;
        }
    }

    public static async Task RunAsync(
        IChatClient visionClient,
        IChatClient chatClient,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        QdrantClient qdrant)
    {
        Console.WriteLine("=== Ornek 1: Gorsel Belge Arama ===");
        Console.WriteLine("Desenler: Gorsell + Embedding + RAG");
        Console.WriteLine();

        const string collectionName = "visual-docs";

        await qdrant.RecreateCollectionAsync(
            collectionName,
            new VectorParams { Size = 768, Distance = Distance.Cosine });

        var json = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Data", "sample-documents.json"));
        var documents = JsonSerializer.Deserialize<List<DocumentData>>(json)!;

        var points = new List<PointStruct>();

        using var httpClient = new HttpClient();
        httpClient.Timeout = TimeSpan.FromSeconds(30);

        foreach (var doc in documents)
        {
            string summary;

            try
            {
                var imageBytes = await GetImageBytesAsync(doc.ImageUrl, httpClient);

                if (imageBytes == null || imageBytes.Length == 0)
                {
                    Console.WriteLine($"⚠️ {doc.Title} için görsel indirilemedi. Açıklama kullanılıyor.");
                    summary = doc.Description;
                    continue;
                }

                var visionResponse = await visionClient.GetResponseAsync(
                [
                    new ChatMessage(ChatRole.System,
                        "Sen bir belge analiz uzmanısın. Sana gönderilen görsel belgeyi detaylı bir şekilde analiz et ve arama indekslemesi için kapsamlı bir özet yaz. Özet Türkçe olsun."),
                    new ChatMessage(ChatRole.User,
                    [
                        new TextContent(doc.Description),
                        new DataContent(imageBytes, "image/png")
                    ])
                ]);

                summary = visionResponse.Text ?? doc.Description;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ {doc.Title} işlenirken hata: {ex.Message}");
                summary = doc.Description;
            }

            var embedding = await embeddingGenerator.GenerateVectorAsync(summary);

            var point = new PointStruct
            {
                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
                Vectors = embedding.ToArray(),
                Payload =
                {
                    ["id"] = doc.Id,
                    ["title"] = doc.Title,
                    ["category"] = doc.Category,
                    ["summary"] = summary
                }
            };

            points.Add(point);
        }

        await qdrant.UpsertAsync(collectionName, points);

        Console.WriteLine($"{points.Count} belge indekslendi.");
        Console.WriteLine();

        var queries = new[] { "Cloud-ready network mimarisi hakkında bilgi ver", "IBM Cloud Adoption hakkında özet bir bilgi ver" };

        foreach (var query in queries)
        {
            Console.WriteLine(new string('-', 60));
            Console.WriteLine($"Sorgu: {query}");
            Console.WriteLine();

            var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);

            var results = await qdrant.SearchAsync(
                collectionName,
                queryEmbedding.ToArray(),
                limit: 3,
                payloadSelector: true);

            Console.WriteLine("Arama Sonuclari:");
            foreach (var result in results)
            {
                var title = result.Payload["title"].StringValue;
                var category = result.Payload["category"].StringValue;
                var docSummary = result.Payload["summary"].StringValue;
                Console.WriteLine($"  [{result.Score:F4}] {title} ({category}) - {docSummary}");
            }
            Console.WriteLine();

            var context = string.Join("\n\n", results.Select(r =>
                $"Baslik: {r.Payload["title"].StringValue}\nKategori: {r.Payload["category"].StringValue}\nOzet: {r.Payload["summary"].StringValue}"));

            var ragResponse = await chatClient.GetResponseAsync(
            [
                new ChatMessage(ChatRole.System,
                    "Sen yardimci bir yapay zeka asistanisin. Sana verilen belge iceriklerine dayanarak kullanici sorusunu Turkce olarak cevapla. Cevabini sadece verilen iceriklere dayandir."),
                new ChatMessage(ChatRole.User, $"Belge Icerikleri:\n{context}\n\nSoru: {query}")
            ]);

            Console.WriteLine("RAG Cevabi:");
            Console.WriteLine(ragResponse.Text);
            Console.WriteLine();
        }

        Console.WriteLine(new string('=', 60));
    }

    private class DocumentData
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    }
}
