using Microsoft.Extensions.AI;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.Text.Json;

namespace Desenleri_Birlestirmek.KnowledgeAssistant;

public class KnowledgeAssistant
{
    private const string CollectionName = "knowledge-assistant";
    private const int VectorSize = 768;

    private class KnowledgeEntry
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }

    private class ProductData
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Price { get; set; }
        public int Stock { get; set; }
    }

    public static async Task RunAsync(
        IChatClient chatClient,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        QdrantClient qdrant)
    {
        Console.WriteLine("=== Ornek 4: Cok Kaynakli Bilgi Asistani ===");
        Console.WriteLine("Desenler: RAG + Fonksiyon + Embedding");
        Console.WriteLine();

        var knowledgeBase = JsonSerializer.Deserialize<List<KnowledgeEntry>>(
            await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data", "sample-knowledge-base.json"))) ?? [];

        if (await qdrant.CollectionExistsAsync(CollectionName))
            await qdrant.DeleteCollectionAsync(CollectionName);

        await qdrant.CreateCollectionAsync(CollectionName, new VectorParams { Size = VectorSize, Distance = Distance.Cosine });

        var points = new List<PointStruct>();
        foreach (var entry in knowledgeBase)
        {
            var embedding = await embeddingGenerator.GenerateVectorAsync(entry.Content);
            var point = new PointStruct
            {
                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
                Vectors = embedding.ToArray(),
                Payload =
                {
                    ["title"] = entry.Title,
                    ["content"] = entry.Content
                }
            };
            points.Add(point);
        }

        await qdrant.UpsertAsync(CollectionName, points);
        Console.WriteLine($"{points.Count} belge vektor veritabanina indekslendi.");
        Console.WriteLine();

        var products = JsonSerializer.Deserialize<List<ProductData>>(
            await File.ReadAllTextAsync(Path.Combine(AppContext.BaseDirectory, "Data", "sample-products.json"))) ?? [];
        Console.WriteLine($"{products.Count} urun yuklendi.");
        Console.WriteLine();

        var questions = new List<string>
        {
            "Iade politikamiz nedir ve Enterprise Suite urununun stok durumu nedir?",
            "Microsoft'un guncel hisse fiyati nedir ve Istanbul'da hava durumu nasil?"
        };

        foreach (var question in questions)
        {
            Console.WriteLine($"Soru: {question}");
            Console.WriteLine();

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, """Sen cok kaynakli bir bilgi asistanisin. Kullanicinin sorularini cevaplarken vektor veritabanindan belge arayabilir, urun veritabanindan sorgulama yapabilir, hisse fiyati ve hava durumu bilgilerini alabilirsin. Turkce cevap ver. Bilgileri birlestirerek kapsamli cevaplar olustur."""),
                new(ChatRole.User, question)
            };

            var options = new ChatOptions
            {
                Tools =
                [
                    AIFunctionFactory.Create(async (string query) =>
                    {
                        var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);
                        var results = await qdrant.SearchAsync(
                            CollectionName,
                            queryEmbedding.ToArray(),
                            limit: 3,
                            payloadSelector: true);
                        return string.Join("\n\n", results.Select(r =>
                            $"### {r.Payload["title"].StringValue}\n{r.Payload["content"].StringValue}"));
                    }, name: "SearchDocs", description: "Vektor veritabaninda belge arar. Soru veya konu parametre olarak verilmelidir."),

                    AIFunctionFactory.Create((string category) =>
                    {
                        var filtered = string.IsNullOrWhiteSpace(category)
                            ? products
                            : products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
                        return string.Join("\n", filtered.Select(p =>
                            $"{p.Name} ({p.Category}) - {p.Price:C} | Stok: {p.Stock} | {p.Description}"));
                    }, name: "QueryDatabase", description: "Urun veritabanini sorgular. Kategori parametresi ile filtreleme yapilabilir (Yazilim, Donanim)."),

                    AIFunctionFactory.Create((string symbol) =>
                    {
                        var prices = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["MSFT"] = "$425.52 (+1.2%)",
                            ["AAPL"] = "$237.49 (-0.3%)",
                            ["GOOGL"] = "$191.38 (+0.8%)",
                            ["THYAO"] = "312.50 TL (+2.1%)"
                        };
                        return prices.TryGetValue(symbol, out var price) ? price : "Veri bulunamadi";
                    }, name: "GetStockPrice", description: "Belirtilen sembol icin guncel hisse fiyati dondurur. Ornek semboller: MSFT, AAPL, GOOGL, THYAO."),

                    AIFunctionFactory.Create((string location) =>
                    {
                        var weather = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        {
                            ["Istanbul"] = "12C, Parcali Bulutlu",
                            ["Ankara"] = "5C, Acik",
                            ["Izmir"] = "15C, Guneli",
                            ["London"] = "8C, Yagmurlu"
                        };
                        return weather.TryGetValue(location, out var w) ? w : "Veri bulunamadi";
                    }, name: "GetWeather", description: "Belirtilen konum icin hava durumu bilgisi dondurur. Ornek konumlar: Istanbul, Ankara, Izmir, London.")
                ]
            };

            await foreach (var update in chatClient.GetStreamingResponseAsync(messages, options))
            {
                Console.Write(update.Text);
            }

            Console.WriteLine();
            Console.WriteLine(new string('-', 80));
            Console.WriteLine();
        }
    }
}
