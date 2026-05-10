# Desenleri Birleştirerek Gerçek Dünya Uygulamaları - Implementation Plan

> **For agentic workers:** REQUIRED: Use superpowers:subagent-driven-development (if subagents available) or superpowers:executing-plans to implement this plan. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Makale-4'teki 4 AI desen birleştirme örneğini tek bir .NET 8 console projesi altında klasörlenmiş şekilde çalışır hale getirmek.

**Architecture:** Tek console projesi (`Desenleri-Birlestirmek`). Program.cs menü ile 4 örnek arası geçiş sağlar. Chat modeli GLM API (OpenAI uyumlu), vision modeli Ollama üzerinden minicpm-v:8b, embedding nomic-embed-text-v2-moe (Ollama), vektör DB Qdrant.

**Tech Stack:** .NET 8, Microsoft.Extensions.AI, Microsoft.Extensions.AI.OpenAI, OllamaSharp, OpenAI, Qdrant.Client, Microsoft.Extensions.VectorData.Abstractions

---

## File Structure

```
Desenleri-Birlestirmek/
├── Desenleri-Birlestirmek.csproj
├── Program.cs
├── appsettings.example.json
├── Data/
│   ├── sample-documents.json       (Görsel belge arama dataset)
│   ├── sample-knowledge-base.json  (Destek botu knowledge base)
│   └── sample-products.json        (Bilgi asistanı ürün data)
├── VisualDocumentSearch/
│   └── VisualDocumentSearch.cs
├── SupportBot/
│   └── SupportBot.cs
├── FormProcessor/
│   └── FormProcessor.cs
└── KnowledgeAssistant/
    └── KnowledgeAssistant.cs
```

---

## Chunk 1: Project Scaffolding & Configuration

### Task 1: Console Projesi Oluştur

**Files:**
- Create: `Desenleri-Birlestirmek/Desenleri-Birlestirmek.csproj`

- [ ] **Step 1: dotnet new console ile projeyi oluştur**

```bash
cd D:\_Merdo-Developing\_Merdo-Training\Generative-AI-dotnet\ornek-kodlar
dotnet new console -n Desenleri-Birlestirmek -o Desenleri-Birlestirmek --framework net8.0
```

- [ ] **Step 2: NuGet paketlerini ekle**

```bash
cd Desenleri-Birlestirmek
dotnet add package Microsoft.Extensions.AI
dotnet add package Microsoft.Extensions.AI.OpenAI
dotnet add package Microsoft.Extensions.Configuration
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.VectorData.Abstractions
dotnet add package OllamaSharp
dotnet add package OpenAI
dotnet add package Qdrant.Client
```

- [ ] **Step 3: .csproj dosyasına appsettings.json copy ayarını ekle**

```xml
<ItemGroup>
  <None Update="appsettings.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

- [ ] **Step 4: appsettings.example.json oluştur**

```json
{
  "AI": {
    "ApiKey": "YOUR_API_KEY_HERE",
    "BaseUrl": "YOUR_BASE_URL_HERE",
    "ChatModel": "glm-5-turbo",
    "VisionModel": "minicpm-v:8b",
    "EmbeddingModel": "nomic-embed-text-v2-moe",
    "OllamaUri": "http://localhost:11434"
  }
}
```

- [ ] **Step 5: appsettings.json oluştur (example'dan kopyala)**

- [ ] **Step 6: Commit**

```bash
git add Desenleri-Birlestirmek/
git commit -m "feat: scaffold Desenleri-Birlestirmek console project"
```

---

### Task 2: Dataset Dosyalarını Oluştur

**Files:**
- Create: `Desenleri-Birlestirmek/Data/sample-documents.json`
- Create: `Desenleri-Birlestirmek/Data/sample-knowledge-base.json`
- Create: `Desenleri-Birlestirmek/Data/sample-products.json`

- [ ] **Step 1: sample-documents.json oluştur** (Görsel belge arama için örnek URL'ler ve metadata)

```json
[
  {
    "Id": "doc-1",
    "Title": "2024 Q3 Satış Raporu",
    "Description": "Avrupa bölgesi üç aylık satış raporu. Toplam gelir 2.4M EUR, bir önceki çeyreğe göre %15 artış.",
    "Category": "Finans",
    "ImageUrl": "https://example.com/docs/sales-q3-2024.png"
  },
  {
    "Id": "doc-2",
    "Title": "Ürün Kataloğu 2024",
    "Description": "Yazılım ürünleri kataloğu. Enterprise, Professional ve Starter paketleri. Fiyatlandırma tablosu dahil.",
    "Category": "Ürün",
    "ImageUrl": "https://example.com/docs/catalog-2024.png"
  },
  {
    "Id": "doc-3",
    "Title": "Çalışan El Kitabı",
    "Description": "İşyeri kuralları, izin politikaları, terfi kriterleri ve yan haklar hakkında kapsamlı rehber.",
    "Category": "İK",
    "ImageUrl": "https://example.com/docs/employee-handbook.png"
  },
  {
    "Id": "doc-4",
    "Title": "API Entegrasyon Rehberi",
    "Description": "REST API kullanım kılavuzu. Kimlik doğrulama, endpoint referansı, rate limiting ve hata kodları.",
    "Category": "Teknik",
    "ImageUrl": "https://example.com/docs/api-guide.png"
  }
]
```

- [ ] **Step 2: sample-knowledge-base.json oluştur** (Destek botu knowledge base)

```json
[
  {
    "Id": "kb-1",
    "Title": "İade Politikası",
    "Content": "Yazılım satın alımları fiş ibrazıyla satın alım tarihinden itibaren 30 gün içinde iade edilebilir. Dijital indirme anahtarı aktifleştirildikten sonra iade kabul edilmez. Donanım ürünleri 14 gün içinde fiziksel olarak iade edilmelidir."
  },
  {
    "Id": "kb-2",
    "Title": "Donanım Garantisi",
    "Content": "Tüm donanım ürünleri üretim hatalarına karşı 2 yıl garanti kapsamındadır. Genişletilmiş garanti paketleri ayrıca satın alınabilir. Garanti kapsamında olmayan hasarlar: düşürme, sıvı teması, yetkisiz müdahale."
  },
  {
    "Id": "kb-3",
    "Title": "Teslimat Bilgileri",
    "Content": "Standart teslimat 3-5 iş günü sürer. Hızlı teslimat seçeneği ile 1-2 iş gününde teslimat yapılabilir. 500 TL üzeri siparişlerde kargo ücretsizdir. Uluslararası teslimat 7-14 iş günü sürebilir."
  },
  {
    "Id": "kb-4",
    "Title": "Hesap Yönetimi",
    "Content": "Hesabınızı kurtarmak için giriş sayfasında 'Şifremi Unuttum'a tıklayın. 5 dakika içinde kayıtlı e-posta adresinize sıfırlama bağlantısı gönderilir. Hesap silme talebi için destek@firma.com adresine yazın."
  },
  {
    "Id": "kb-5",
    "Title": "Lisans Yenileme",
    "Content": "Yıllık lisanslar son kullanma tarihinden 30 gün önce otomatik yenileme bildirimi gönderilir. Erken yenileme indirimi son 30 gün içinde %15 indirim sağlar. Toplu lisans yenilemelerinde ek %10 indirim uygulanır."
  },
  {
    "Id": "kb-6",
    "Title": "Ödeme Yöntemleri",
    "Content": "Kredi kartı, banka kartı, havale/EFT ve kapıda ödeme seçenekleri mevcuttur. Kurumsal müşteriler için 30 günlük fatura ödeme imkanı vardır. Taksit seçenekleri: 3, 6, 9 ve 12 ay."
  }
]
```

- [ ] **Step 3: sample-products.json oluştur** (Bilgi asistanı ürün data)

```json
[
  {
    "Id": 1,
    "Name": "Enterprise Suite",
    "Category": "Yazılım",
    "Price": 4999.99,
    "Stock": 150,
    "Description": "Kurumsal düzeyde proje yönetimi, CRM ve analitik araçlar paketi"
  },
  {
    "Id": 2,
    "Name": "Pro Workstation X1",
    "Category": "Donanım",
    "Price": 24999.00,
    "Stock": 45,
    "Description": "32 çekirdek, 64GB RAM, 2TB NVMe SSD profesyonel iş istasyonu"
  },
  {
    "Id": 3,
    "Name": "Cloud Backup Pro",
    "Category": "Yazılım",
    "Price": 299.99,
    "Stock": 999,
    "Description": "5TB bulut yedekleme, otomatik senkronizasyon ve şifreleme"
  },
  {
    "Id": 4,
    "Name": "Network Switch 48P",
    "Category": "Donanım",
    "Price": 8999.00,
    "Stock": 22,
    "Description": "48 port gigabit managed switch, PoE+ desteği"
  },
  {
    "Id": 5,
    "Name": "Security Suite Plus",
    "Category": "Yazılım",
    "Price": 799.99,
    "Stock": 500,
    "Description": "Endpoint koruma, firewall yönetimi ve sızma testi araçları"
  }
]
```

- [ ] **Step 4: Commit**

```bash
git add Desenleri-Birlestirmek/Data/
git commit -m "feat: add sample datasets for all 4 examples"
```

---

## Chunk 2: Core Infrastructure - Program.cs & Client Configuration

### Task 3: Program.cs - Menü ve Client Yapılandırması

**Files:**
- Create: `Desenleri-Birlestirmek/Program.cs`

- [ ] **Step 1: Program.cs oluştur - configuration + client factory + menü**

Program.cs yapısı:
1. `ConfigurationBuilder` ile appsettings.json oku
2. GLM API için `IChatClient` oluştur (OpenAI uyumlu)
3. Ollama için `IChatClient` oluştur (minicpm-v:8b vision)
4. Ollama için `IEmbeddingGenerator` oluştur (nomic-embed-text-v2-moe)
5. Qdrant client oluştur
6. Menü ile 4 örnek arası seçim

```csharp
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;
using OpenAI;
using Qdrant.Client;
using System.ClientModel;
using Desenleri_Birlestirmek;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var apiKey = configuration["AI:ApiKey"]!;
var baseUrl = configuration["AI:BaseUrl"]!;
var chatModel = configuration["AI:ChatModel"]!;
var visionModel = configuration["AI:VisionModel"]!;
var embeddingModel = configuration["AI:EmbeddingModel"]!;
var ollamaUri = configuration["AI:OllamaUri"]!;

IChatClient chatClient = new OpenAI.Chat.ChatClient(
    model: chatModel,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
).AsIChatClient();

IChatClient visionClient = new OllamaApiClient(new Uri(ollamaUri), visionModel);

IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
    new OllamaApiClient(new Uri(ollamaUri), embeddingModel);

var qdrant = new QdrantClient("localhost", 6334);

while (true)
{
    Console.WriteLine("\n=== Desenleri Birleştirerek Gerçek Dünya Uygulamaları ===");
    Console.WriteLine("1. Görsel Belge Arama (Görü + Embedding + RAG)");
    Console.WriteLine("2. Müşteri Destek Botu (RAG + Fonksiyon Çağrısı + Streaming)");
    Console.WriteLine("3. Akıllı Form İşleyici (Görü + Yapılandırılmış Çıktı)");
    Console.WriteLine("4. Çok Kaynaklı Bilgi Asistanı (RAG + Fonksiyon + Embedding)");
    Console.WriteLine("0. Çıkış");
    Console.Write("\nSeçiminiz: ");

    var choice = Console.ReadLine()?.Trim();

    try
    {
        switch (choice)
        {
            case "1":
                await VisualDocumentSearch.VisualDocumentSearch.RunAsync(
                    visionClient, chatClient, embeddingGenerator, qdrant);
                break;
            case "2":
                await SupportBot.SupportBot.RunAsync(chatClient);
                break;
            case "3":
                await FormProcessor.FormProcessor.RunAsync(visionClient);
                break;
            case "4":
                await KnowledgeAssistant.KnowledgeAssistant.RunAsync(
                    chatClient, embeddingGenerator, qdrant);
                break;
            case "0":
                Console.WriteLine("Görüşmek üzere!");
                return;
            default:
                Console.WriteLine("Geçersiz seçim.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hata: {ex.Message}");
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add Desenleri-Birlestirmek/Program.cs
git commit -m "feat: add Program.cs with menu and client configuration"
```

---

## Chunk 3: Örnek 1 - Görsel Belge Arama

### Task 4: VisualDocumentSearch.cs

**Files:**
- Create: `Desenleri-Birlestirmek/VisualDocumentSearch/VisualDocumentSearch.cs`

- [ ] **Step 1: VisualDocumentSearch.cs oluştur**

Sınıf yapısı:
- `RunAsync` static metod: Dataset'ten belgeleri okur, Qdrant'a indexler, arama ve soru-cevap demosu yapar
- `IndexDocumentsAsync`: Her belge için vision ile özet çıkarır, embedding üretir, Qdrant'a kaydeder
- `SearchAsync`: Sorgu embedding'i ile Qdrant'ta benzerlik araması
- `AnswerAsync`: Bulunan belgelerle RAG yapıp yanıt üretir

Vision client ile belge özeti çıkarma: System prompt ile "Bu belgeyi detaylı olarak özetle" talep et. User mesajında DataContent ile görseli gönder (görsel URL'den HttpClient ile indirilir).

Not: sample-documents.json'daki URL'ler örnek olduğundan, gerçekte bu URL'ler çalışmayabilir. Bu durumda dataset içindeki Description alanlarını doğrudan kullanarak indexing yapılacak şekilde fallback mekanizması eklenecek.

```csharp
namespace Desenleri_Birlestirmek.VisualDocumentSearch;

using Microsoft.Extensions.AI;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.Text.Json;

public class VisualDocumentSearch
{
    private const string CollectionName = "visual-docs";
    private const uint VectorSize = 768;

    public static async Task RunAsync(
        IChatClient visionClient,
        IChatClient chatClient,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        QdrantClient qdrant)
    {
        Console.WriteLine("\n=== Örnek 1: Görsel Belge Arama ===");
        Console.WriteLine("Desenler: Görü + Embedding + RAG\n");

        // Koleksiyon hazırla
        var collections = await qdrant.ListCollectionsAsync();
        if (collections.Any(c => c == CollectionName))
            await qdrant.DeleteCollectionAsync(CollectionName);

        await qdrant.CreateCollectionAsync(CollectionName,
            vectorsConfig: new VectorParams { Size = VectorSize, Distance = Distance.Cosine });

        // Dataset yükle
        var dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "sample-documents.json");
        var json = await File.ReadAllTextAsync(dataPath);
        var documents = JsonSerializer.Deserialize<List<DocumentData>>(json)!;

        Console.WriteLine($"{documents.Count} belge dizine ekleniyor...\n");

        // Her belgeyi indexle
        var points = new List<PointStruct>();
        foreach (var doc in documents)
        {
            string summary;

            // Görsel URL'den indirmeyi dene, başarısız olursa Description kullan
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
                var imageResponse = await http.GetAsync(doc.ImageUrl);
                imageResponse.EnsureSuccessStatusCode();
                var imageBytes = await imageResponse.Content.ReadAsByteArrayAsync();

                summary = await GetDocumentSummaryAsync(visionClient, imageBytes);
                Console.WriteLine($"  [Vision] {doc.Title}: {summary[..Math.Min(80, summary.Length)]}...");
            }
            catch
            {
                summary = doc.Description;
                Console.WriteLine($"  [Fallback] {doc.Title}: Description kullanılıyor");
            }

            var embedding = await embeddingGenerator.GenerateVectorAsync(summary);
            var pointId = new PointId { Uuid = Guid.NewGuid().ToString() };

            points.Add(new PointStruct
            {
                Id = pointId,
                Vectors = embedding.ToArray(),
                Payload =
                {
                    ["id"] = doc.Id,
                    ["title"] = doc.Title,
                    ["category"] = doc.Category,
                    ["summary"] = summary
                }
            });
        }

        await qdrant.UpsertAsync(CollectionName, points);
        Console.WriteLine($"\n{points.Count} belge başarıyla dizine eklendi.\n");

        // Arama demo
        var queries = new[] { "Avrupa'daki satış rakamları", "API nasıl kullanılır" };

        foreach (var query in queries)
        {
            Console.WriteLine($"Sorgu: \"{query}\"");
            var results = await SearchAsync(embeddingGenerator, qdrant, query);

            foreach (var result in results)
            {
                Console.WriteLine($"  [{result.Score:F3}] {result.Title}: {result.Summary[..Math.Min(60, result.Summary.Length)]}...");
            }

            // RAG ile yanıt üret
            var context = string.Join("\n\n", results.Select(r => $"### {r.Title}\n{r.Summary}"));
            var response = await chatClient.GetResponseAsync($"""
                Aşağıdaki bağlamı kullanarak kullanıcının sorusunu yanıtla.
                Eğer bağlamda cevap yoksa, "Bu konuda bilgim yok." de.
                Türkçe yanıt ver.

                Bağlam:
                {context}

                Soru: {query}
                """);

            Console.WriteLine($"Yanıt: {response.Text}\n");
            Console.WriteLine(new string('-', 60));
        }
    }

    private static async Task<string> GetDocumentSummaryAsync(
        IChatClient visionClient, byte[] imageBytes)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, """
                Create a detailed summary of this document for search indexing.
                Include: document type, main topics, key entities, dates, and numbers.
                Be concise but comprehensive.
                """),
            new(ChatRole.User, new AIContent[]
            {
                new TextContent("Summarize this document for search:"),
                new DataContent(imageBytes, "image/png")
            })
        };

        var response = await visionClient.GetResponseAsync(messages);
        return response.Text;
    }

    private static async Task<List<(string Title, string Summary, float Score)>> SearchAsync(
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        QdrantClient qdrant, string query, int topK = 3)
    {
        var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);
        var results = await qdrant.SearchAsync(
            CollectionName, queryEmbedding.ToArray(), limit: (ulong)topK, payloadSelector: true);

        return results.Select(r => (
            Title: r.Payload["title"].StringValue,
            Summary: r.Payload["summary"].StringValue,
            Score: r.Score
        )).ToList();
    }

    private class DocumentData
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Category { get; set; } = "";
        public string ImageUrl { get; set; } = "";
    }
}
```

- [ ] **Step 2: .csproj'a Data klasörünü embed resource olarak ekle**

Data klasöründeki JSON dosyalarının build output'a kopyalanması için:

```xml
<ItemGroup>
  <None Update="Data/**/*.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

- [ ] **Step 3: Commit**

```bash
git add Desenleri-Birlestirmek/VisualDocumentSearch/
git commit -m "feat: add VisualDocumentSearch example (Görü + Embedding + RAG)"
```

---

## Chunk 4: Örnek 2 - Müşteri Destek Botu

### Task 5: SupportBot.cs

**Files:**
- Create: `Desenleri-Birlestirmek/SupportBot/SupportBot.cs`

- [ ] **Step 1: SupportBot.cs oluştur**

Sınıf yapısı:
- `RunAsync` static metod: Knowledge base'i yükler, soru-cevap demo yapar
- In-memory knowledge base (JSON dosyasından yüklenir)
- Fonksiyon çağrısı: `GetOrderStatus`, `ExtendReturnWindow`
- Streaming yanıtlar

```csharp
namespace Desenleri_Birlestirmek.SupportBot;

using Microsoft.Extensions.AI;
using System.Text.Json;

public class SupportBot
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("\n=== Örnek 2: Müşteri Destek Botu ===");
        Console.WriteLine("Desenler: RAG + Fonksiyon Çağrısı + Streaming\n");

        var dataPath = Path.Combine(AppContext.BaseDirectory, "Data", "sample-knowledge-base.json");
        var json = await File.ReadAllTextAsync(dataPath);
        var knowledgeBase = JsonSerializer.Deserialize<List<KnowledgeEntry>>(json)!;

        var customerId = "CUST-2024-001";

        var scenarios = new[]
        {
            "Sipariş durumum nedir? Sipariş numaram 10042.",
            "İade süremi 15 gün uzatabilir misiniz? Sipariş numaram 10038.",
            "Hangi ödeme yöntemlerini kabul ediyorsunuz?",
            "Garanti süresi ne kadar?"
        };

        foreach (var question in scenarios)
        {
            Console.WriteLine($"Müşteri: {question}");
            Console.Write("Bot: ");

            // RAG: İlgili belgeleri bul
            var keywords = question.Split(' ', '?', '.', ',');
            var relevantDocs = knowledgeBase
                .Where(kb => keywords.Any(kw =>
                    kb.Content.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    kb.Title.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                .Take(3)
                .ToList();

            var context = string.Join("\n\n", relevantDocs.Select(d => $"### {d.Title}\n{d.Content}"));

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, $"""
                    Sen bir müşteri destek asistanısın. Türkçe yanıt ver.
                    Bilgi tabanını kullanarak soruları doğru yanıtlamalısın.
                    Gerekirse mevcut araçları kullanarak eylem gerçekleştir.

                    Müşteri ID: {customerId}

                    Bilgi Tabanı:
                    {context}
                    """),
                new(ChatRole.User, question)
            };

            int orderId = 0;
            var match = System.Text.RegularExpressions.Regex.Match(question, @"(\d{4,})");
            if (match.Success) orderId = int.Parse(match.Groups[1].Value);

            var options = new ChatOptions
            {
                Tools = [
                    AIFunctionFactory.Create(async (int oid) =>
                    {
                        var statuses = new Dictionary<int, string>
                        {
                            [10042] = "Kargoya verildi - Tahmini teslimat: 12 Ocak",
                            [10038] = "Teslim edildi - 25 Aralık",
                            [10055] = "Hazırlanıyor - Tahmini kargo: 2 gün"
                        };
                        return statuses.TryGetValue(oid, out var s)
                            ? $"Sipariş {oid}: {s}"
                            : $"Sipariş {oid}: Bulunamadı";
                    }, name: "GetOrderStatus", description: "Get the current status of a customer's order"),

                    AIFunctionFactory.Create(async (int oid, int days) =>
                    {
                        return $"Sipariş {oid} için iade süresi {days} gün uzatıldı. Yeni son tarih: {DateTime.Now.AddDays(days):dd MMMM yyyy}";
                    }, name: "ExtendReturnWindow", description: "Extend the return window for an order")
                ]
            };

            // Streaming yanıt
            await foreach (var update in chatClient.GetStreamingResponseAsync(messages, options))
            {
                if (!string.IsNullOrEmpty(update.Text))
                {
                    Console.Write(update.Text);
                }
            }

            Console.WriteLine("\n" + new string('-', 60) + "\n");
        }
    }

    private class KnowledgeEntry
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add Desenleri-Birlestirmek/SupportBot/
git commit -m "feat: add SupportBot example (RAG + Function Calling + Streaming)"
```

---

## Chunk 5: Örnek 3 - Akıllı Form İşleyici

### Task 6: FormProcessor.cs

**Files:**
- Create: `Desenleri-Birlestirmek/FormProcessor/FormProcessor.cs`

- [ ] **Step 1: FormProcessor.cs oluştur**

Sınıf yapısı:
- `RunAsync` static metod: Örnek form URL'lerini işler, yapılandırılmış çıktı üretir
- `ExtractedFormData` record: Çıkarılan form verisi
- `ValidationIssue` record: Doğrulama sorunları
- Vision client ile form analizi + yapılandırılmış çıktı

Not: Form görseli için gerçek bir URL kullanılacak (örn: https://huggingface.co/datasets or benzeri public form görselleri). URL erişilemez durumda local bir test görseli kullanmak için fallback.

```csharp
namespace Desenleri_Birlestirmek.FormProcessor;

using Microsoft.Extensions.AI;
using System.Text.Json;

public class FormProcessor
{
    public record ExtractedFormData
    {
        public string FormType { get; set; } = "";
        public Dictionary<string, string> Fields { get; set; } = new();
        public List<ValidationIssue> Issues { get; set; } = new();
        public float Confidence { get; set; }
    }

    public record ValidationIssue
    {
        public string Field { get; set; } = "";
        public string Issue { get; set; } = "";
        public string Suggestion { get; set; } = "";
    }

    public static async Task RunAsync(IChatClient visionClient)
    {
        Console.WriteLine("\n=== Örnek 3: Akıllı Form İşleyici ===");
        Console.WriteLine("Desenler: Görü + Yapılandırılmış Çıktı\n");

        var sampleForms = new[]
        {
            new
            {
                Name = "İstihdam Başvuru Formu",
                Url = "https://huggingface.co/datasets/sample-forms/resolve/main/employment-application.png"
            },
            new
            {
                Name = "Fatura",
                Url = "https://huggingface.co/datasets/sample-forms/resolve/main/invoice-sample.png"
            }
        };

        foreach (var form in sampleForms)
        {
            Console.WriteLine($"Form: {form.Name}");
            Console.WriteLine($"URL: {form.Url}");

            byte[] imageBytes;
            try
            {
                using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
                var response = await http.GetAsync(form.Url);
                response.EnsureSuccessStatusCode();
                imageBytes = await response.Content.ReadAsByteArrayAsync();
                Console.WriteLine("Görsel indirildi.");
            }
            catch
            {
                Console.WriteLine("Görsel indirilemedi. Simüle edilmiş veri kullanılıyor.\n");
                PrintSimulatedResult(form.Name);
                continue;
            }

            var result = await ProcessFormAsync(visionClient, imageBytes);

            Console.WriteLine($"\nForm Türü: {result.FormType} (Güven: %{result.Confidence * 100:F0})");
            Console.WriteLine("\nÇıkarılan Alanlar:");
            foreach (var (field, value) in result.Fields)
            {
                Console.WriteLine($"  {field}: {value}");
            }

            if (result.Issues.Any())
            {
                Console.WriteLine("\nBulunan Sorunlar:");
                foreach (var issue in result.Issues)
                {
                    Console.WriteLine($"  [{issue.Field}] {issue.Issue}");
                    Console.WriteLine($"    Öneri: {issue.Suggestion}");
                }
            }

            Console.WriteLine("\n" + new string('-', 60) + "\n");
        }
    }

    private static async Task<ExtractedFormData> ProcessFormAsync(
        IChatClient visionClient, byte[] formImage)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, """
                You are a form processing assistant. Extract all fields from forms
                and identify any potential issues or missing information.
                """),
            new(ChatRole.User, new AIContent[]
            {
                new TextContent("""
                    Extract all fields from this form. For each field:
                    1. Identify the field name/label
                    2. Extract the value (or note if empty)
                    3. Flag any issues (illegible, incomplete, inconsistent)

                    Also determine the form type and your confidence level (0.0-1.0).

                    Respond in JSON format:
                    {
                      "formType": "...",
                      "fields": { "field1": "value1", ... },
                      "issues": [ { "field": "...", "issue": "...", "suggestion": "..." } ],
                      "confidence": 0.85
                    }
                    """),
                new DataContent(formImage, "image/png")
            })
        };

        var response = await visionClient.GetResponseAsync(messages);

        try
        {
            var jsonText = response.Text;
            var jsonStart = jsonText.IndexOf('{');
            var jsonEnd = jsonText.LastIndexOf('}');
            if (jsonStart >= 0 && jsonEnd > jsonStart)
            {
                jsonText = jsonText[jsonStart..(jsonEnd + 1)];
            }

            return JsonSerializer.Deserialize<ExtractedFormData>(jsonText,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();
        }
        catch
        {
            return new ExtractedFormData
            {
                FormType = "Bilinmiyor",
                Fields = new Dictionary<string, string> { ["raw"] = response.Text },
                Confidence = 0.1f
            };
        }
    }

    private static void PrintSimulatedResult(string formName)
    {
        var simulated = formName.Contains("Başvuru")
            ? new ExtractedFormData
            {
                FormType = "Employment Application",
                Fields = new Dictionary<string, string>
                {
                    ["Ad Soyad"] = "Ahmet Yılmaz",
                    ["E-posta"] = "ahmet@email.com",
                    ["Telefon"] = "+90 555 123 4567",
                    ["Pozisyon"] = "Yazılım Geliştirici",
                    ["Deneyim"] = "5 yıl",
                    ["Eğitim"] = "Bilgisayar Mühendisliği - BSc"
                },
                Issues = new List<ValidationIssue>
                {
                    new() { Field = "Referanslar", Issue = "Boş bırakılmış", Suggestion = "En az bir referans ekleyin" }
                },
                Confidence = 0.92f
            }
            : new ExtractedFormData
            {
                FormType = "Invoice",
                Fields = new Dictionary<string, string>
                {
                    ["Fatura No"] = "INV-2024-0042",
                    ["Tarih"] = "2024-12-01",
                    ["Müşteri"] = "TechCorp A.Ş.",
                    ["Tutar"] = "15.750,00 TL",
                    ["KDV"] = "2.835,00 TL",
                    ["Toplam"] = "18.585,00 TL"
                },
                Issues = new List<ValidationIssue>(),
                Confidence = 0.95f
            };

        Console.WriteLine($"Form Türü: {simulated.FormType} (Güven: %{simulated.Confidence * 100:F0})");
        Console.WriteLine("\nÇıkarılan Alanlar:");
        foreach (var (field, value) in simulated.Fields)
        {
            Console.WriteLine($"  {field}: {value}");
        }

        if (simulated.Issues.Any())
        {
            Console.WriteLine("\nBulunan Sorunlar:");
            foreach (var issue in simulated.Issues)
            {
                Console.WriteLine($"  [{issue.Field}] {issue.Issue}");
                Console.WriteLine($"    Öneri: {issue.Suggestion}");
            }
        }
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add Desenleri-Birlestirmek/FormProcessor/
git commit -m "feat: add FormProcessor example (Görü + Yapılandırılmış Çıktı)"
```

---

## Chunk 6: Örnek 4 - Çok Kaynaklı Bilgi Asistanı

### Task 7: KnowledgeAssistant.cs

**Files:**
- Create: `Desenleri-Birlestirmek/KnowledgeAssistant/KnowledgeAssistant.cs`

- [ ] **Step 1: KnowledgeAssistant.cs oluştur**

Sınıf yapısı:
- `RunAsync` static metod: Dataset'leri yükler, fonksiyon tanımlar, soru-cevap demo
- Mock servisler: `SearchDocs` (embedding + Qdrant), `QueryDatabase` (in-memory ürün listesi), `GetStockPrice` (simüle), `GetWeather` (simüle)
- AI'ın hangi araçları kullanacağına karar vermesi

```csharp
namespace Desenleri_Birlestirmek.KnowledgeAssistant;

using Microsoft.Extensions.AI;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.Text.Json;

public class KnowledgeAssistant
{
    private const string CollectionName = "knowledge-assistant";
    private const uint VectorSize = 768;

    public static async Task RunAsync(
        IChatClient chatClient,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
        QdrantClient qdrant)
    {
        Console.WriteLine("\n=== Örnek 4: Çok Kaynaklı Bilgi Asistanı ===");
        Console.WriteLine("Desenler: RAG + Fonksiyon Çağrısı + Embedding\n");

        // Knowledge base'i Qdrant'a indexle
        var kbPath = Path.Combine(AppContext.BaseDirectory, "Data", "sample-knowledge-base.json");
        var kbJson = await File.ReadAllTextAsync(kbPath);
        var knowledgeBase = JsonSerializer.Deserialize<List<KnowledgeEntry>>(kbJson)!;

        var collections = await qdrant.ListCollectionsAsync();
        if (collections.Any(c => c == CollectionName))
            await qdrant.DeleteCollectionAsync(CollectionName);

        await qdrant.CreateCollectionAsync(CollectionName,
            vectorsConfig: new VectorParams { Size = VectorSize, Distance = Distance.Cosine });

        var points = new List<PointStruct>();
        foreach (var kb in knowledgeBase)
        {
            var embedding = await embeddingGenerator.GenerateVectorAsync(kb.Content);
            points.Add(new PointStruct
            {
                Id = new PointId { Uuid = Guid.NewGuid().ToString() },
                Vectors = embedding.ToArray(),
                Payload =
                {
                    ["title"] = kb.Title,
                    ["content"] = kb.Content
                }
            });
        }
        await qdrant.UpsertAsync(CollectionName, points);
        Console.WriteLine($"{knowledgeBase.Count} bilgi tabanı belgesi dizine eklendi.");

        // Ürün veritabanı (in-memory)
        var productsPath = Path.Combine(AppContext.BaseDirectory, "Data", "sample-products.json");
        var productsJson = await File.ReadAllTextAsync(productsPath);
        var products = JsonSerializer.Deserialize<List<ProductData>>(productsJson)!;
        Console.WriteLine($"{products.Count} ürün yüklendi.\n");

        // Demo sorular
        var questions = new[]
        {
            "İade politikamız nedir ve Enterprise Suite ürününün stok durumu nedir?",
            "Microsoft'un güncel hisse fiyatı nedir ve İstanbul'da hava durumu nasıl?"
        };

        foreach (var question in questions)
        {
            Console.WriteLine($"Soru: {question}");
            Console.Write("Yanıt: ");

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, """
                    Sen çok kaynaklı bir bilgi asistanısın. Türkçe yanıt ver.
                    Soruları yanıtlamak için elindeki araçları kullan.
                    Birden fazla kaynaktan gelen bilgileri birleştir.
                    """),
                new(ChatRole.User, question)
            };

            var options = new ChatOptions
            {
                Tools = [
                    AIFunctionFactory.Create(async string query =>
                    {
                        var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);
                        var results = await qdrant.SearchAsync(
                            CollectionName, queryEmbedding.ToArray(), limit: 3, payloadSelector: true);
                        return string.Join("\n\n", results.Select(r =>
                            $"### {r.Payload["title"].StringValue}\n{r.Payload["content"].StringValue}"));
                    }, name: "SearchDocs", description: "Search internal documentation for policies and procedures"),

                    AIFunctionFactory.Create((string category) =>
                    {
                        var filtered = string.IsNullOrEmpty(category)
                            ? products
                            : products.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));

                        return string.Join("\n", filtered.Select(p =>
                            $"{p.Name} ({p.Category}) - {p.Price:C} | Stok: {p.Stock} | {p.Description}"));
                    }, name: "QueryDatabase", description: "Query the product database. Optionally filter by category (Yazılım/Donanım)"),

                    AIFunctionFactory.Create((string symbol) =>
                    {
                        var simulated = new Dictionary<string, string>
                        {
                            ["MSFT"] = "$425.52 (+1.2%)",
                            ["AAPL"] = "$237.49 (-0.3%)",
                            ["GOOGL"] = "$191.38 (+0.8%)",
                            ["THYAO"] = "₺312.50 (+2.1%)"
                        };
                        return simulated.TryGetValue(symbol.ToUpper(), out var price)
                            ? $"{symbol}: {price}"
                            : $"{symbol}: Veri bulunamadı";
                    }, name: "GetStockPrice", description: "Get current stock price for a given symbol"),

                    AIFunctionFactory.Create((string location) =>
                    {
                        var weather = new Dictionary<string, string>
                        {
                            ["İstanbul"] = "12°C, Parçalı Bulutlu",
                            ["Ankara"] = "5°C, Açık",
                            ["İzmir"] = "15°C, Güneşli",
                            ["London"] = "8°C, Yağmurlu"
                        };
                        return weather.TryGetValue(location, out var w)
                            ? $"{location}: {w}"
                            : $"{location}: Veri bulunamadı";
                    }, name: "GetWeather", description: "Get current weather information for a location")
                ]
            };

            await foreach (var update in chatClient.GetStreamingResponseAsync(messages, options))
            {
                if (!string.IsNullOrEmpty(update.Text))
                {
                    Console.Write(update.Text);
                }
            }

            Console.WriteLine("\n" + new string('-', 60) + "\n");
        }
    }

    private class KnowledgeEntry
    {
        public string Id { get; set; } = "";
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
    }

    private class ProductData
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Category { get; set; } = "";
        public double Price { get; set; }
        public int Stock { get; set; }
        public string Description { get; set; } = "";
    }
}
```

- [ ] **Step 2: Commit**

```bash
git add Desenleri-Birlestirmek/KnowledgeAssistant/
git commit -m "feat: add KnowledgeAssistant example (RAG + Function + Embedding)"
```

---

## Chunk 7: Final Integration & Verification

### Task 8: Solution Entegrasyonu ve Build Doğrulama

- [ ] **Step 1: .gitignore'a bin/, obj/, .vs/ ekle** (eğer yoksa)

- [ ] **Step 2: dotnet build ile projeyi derle**

```bash
cd Desenleri-Birlestirmek
dotnet build
```

Expected: Build succeeded, 0 errors

- [ ] **Step 3: Tüm dosyaların mevcut olduğunu doğrula**

```bash
# Directory listing verification
ls Desenleri-Birlestirmek/
ls Desenleri-Birlestirmek/VisualDocumentSearch/
ls Desenleri-Birlestirmek/SupportBot/
ls Desenleri-Birlestirmek/FormProcessor/
ls Desenleri-Birlestirmek/KnowledgeAssistant/
ls Desenleri-Birlestirmek/Data/
```

- [ ] **Step 4: Final commit**

```bash
git add Desenleri-Birlestirmek/
git commit -m "feat: complete Desenleri-Birlestirmek - makale-4 pattern combination examples"
```
