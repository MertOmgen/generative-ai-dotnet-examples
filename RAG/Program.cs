using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;
using OpenAI;
using Qdrant.Client;
using Qdrant.Client.Grpc;
using System.ClientModel;

namespace RAG
{
    internal class Program
    {
        private const string CollectionName = "docs";
        private const uint VectorSize = 768; // nomic-embed-text-v2-moe boyutu

        private readonly IChatClient _chatClient;
        private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
        private readonly QdrantClient _qdrant;

        public Program(IChatClient chatClient,
                       IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator,
                       QdrantClient qdrant)
        {
            _chatClient = chatClient;
            _embeddingGenerator = embeddingGenerator;
            _qdrant = qdrant;
        }

        static async Task Main(string[] args)
        {
            #region ChatClient Configuration
            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            var glmApiKey = configuration["AI:ApiKey"]!;
            var glmUri = configuration["AI:BaseUrl"]!;
            var glmModel = configuration["AI:Model"]!;

            IChatClient chatClient = new OpenAI.Chat.ChatClient(
                model: glmModel,
                credential: new ApiKeyCredential(glmApiKey),
                options: new OpenAIClientOptions
                {
                    Endpoint = new Uri(glmUri)
                }).AsIChatClient();
            #endregion

            #region EmbeddingClient Configuration
            var ollamaUri = "http://localhost:11434";
            var ollamaModel = "nomic-embed-text-v2-moe";

            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
                new OllamaApiClient(new Uri(ollamaUri), ollamaModel);
            #endregion

            #region VectorStore
            var qdrant = new QdrantClient("localhost", 6334);

            // Koleksiyonu oluştur (zaten varsa sil ve yeniden oluştur)
            var collections = await qdrant.ListCollectionsAsync();
            if (collections.Any(c => c == CollectionName))
                await qdrant.DeleteCollectionAsync(CollectionName);

            await qdrant.CreateCollectionAsync(CollectionName,
                vectorsConfig: new VectorParams { Size = VectorSize, Distance = Distance.Cosine });
            #endregion

            var app = new Program(chatClient, embeddingGenerator, qdrant);

            var documents = new[]
            {
                new { Id = "policy-1", Title = "İade Politikası",
                      Category = "Politikalar",
                      Content = "Yazılım satın alımları fiş ibrazıyla satın alım tarihinden itibaren 30 gün içinde iade edilebilir. Dijital indirme anahtarı aktifleştirildikten sonra iade kabul edilmez." },

                new { Id = "policy-2", Title = "Donanım Garantisi",
                      Category = "Politikalar",
                      Content = "Tüm donanım ürünleri üretim hatalarına karşı 2 yıl garanti kapsamındadır. Genişletilmiş garanti paketleri ayrıca satın alınabilir." },

                new { Id = "faq-1", Title = "Hesap Kurtarma",
                      Category = "SSS",
                      Content = "Hesabınızı kurtarmak için giriş sayfasında 'Şifremi Unuttum'a tıklayın. 5 dakika içinde kayıtlı e-posta adresinize sıfırlama bağlantısı gönderilir." },

                new { Id = "faq-2", Title = "Teslimat Süresi",
                      Category = "SSS",
                      Content = "Standart teslimat 3-5 iş günü sürer. Hızlı teslimat seçeneği ile 1-2 iş gününde teslimat yapılabilir." },
            };

            // Belgeleri vektörleştirip Qdrant'a ekle
            var points = new List<PointStruct>();
            foreach (var doc in documents)
            {
                var embedding = await embeddingGenerator.GenerateVectorAsync(doc.Content);
                var point = new PointStruct
                {
                    Id = new PointId { Uuid = new Guid(System.Security.Cryptography.MD5
                        .HashData(System.Text.Encoding.UTF8.GetBytes(doc.Id))).ToString() },
                    Vectors = embedding.ToArray(),
                };
                point.Payload["id"]       = doc.Id;
                point.Payload["title"]    = doc.Title;
                point.Payload["category"] = doc.Category;
                point.Payload["content"]  = doc.Content;
                points.Add(point);
            }
            await qdrant.UpsertAsync(CollectionName, points);

            Console.WriteLine($"{documents.Length} belge dizine eklendi");

            // Bilgi tabanına sorular sor
            var questions = new[]
            {
                "Yazılım satın alımımı iade edebilir miyim?",
                "Donanım garantisi ne kadar süre?",
                "Şifremi unuttum, ne yapmalıyım?"
            };

            foreach (var question in questions)
            {
                Console.WriteLine($"\nS: {question}");
                var answer = await app.AskAsync(question);
                Console.WriteLine($"C: {answer}");
                Console.WriteLine(new string('-', 50));
            }
        }

        async Task<List<Document>> RetrieveAsync(string query, int topK = 3)
        {
            var queryEmbedding = await _embeddingGenerator.GenerateVectorAsync(query);

            var results = await _qdrant.SearchAsync(
                collectionName: CollectionName,
                vector: queryEmbedding.ToArray(),
                limit: (ulong)topK);

            var docs = new List<Document>();
            foreach (var result in results)
            {
                docs.Add(new Document
                {
                    Id       = result.Id.Uuid,
                    Title    = result.Payload["title"].StringValue,
                    Category = result.Payload["category"].StringValue,
                    Content  = result.Payload["content"].StringValue,
                });
            }

            return docs;
        }

        string BuildPrompt(string question, List<Document> context)
        {
            var contextText = string.Join("\n\n", context.Select(d =>
                $"### {d.Title}\n{d.Content}"));

            return $"""
                Yardımcı bir asistansınız. Kullanıcının sorusunu SADECE aşağıda
                sağlanan bağlamdaki bilgileri kullanarak yanıtlayın. Yanıt bağlamda
                yoksa, "Bu konuda bilgim yok." deyin.

                ## Bağlam
                {contextText}

                ## Soru
                {question}
                """;
        }

        async Task<string> AskAsync(string question)
        {
            // 1. İlgili belgeleri getir
            var relevantDocs = await RetrieveAsync(question);

            Console.WriteLine($"{relevantDocs.Count} ilgili belge bulundu:");
            foreach (var doc in relevantDocs)
                Console.WriteLine($"  - {doc.Title}");

            // 2. Zenginleştirilmiş prompt oluştur
            var prompt = BuildPrompt(question, relevantDocs);

            // 3. Yanıt üret
            var response = await _chatClient.GetResponseAsync(prompt);

            return response.Text;
        }
    }
}