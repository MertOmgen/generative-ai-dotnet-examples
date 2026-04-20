using Microsoft.Extensions.AI;
using OllamaSharp;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace Embedding_semantic_search
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            #region Client Configuration
            var ollamaUri = "http://localhost:11434";
            var ollamaModel = "nomic-embed-text-v2-moe"; // veya "mxbai-embed-large", "all-minilm" vb.

            IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
                   new OllamaApiClient(new Uri(ollamaUri), ollamaModel);
            #endregion


            #region First Example
            //var embedding = await embeddingGenerator.GenerateAsync("I love pizza");

            //Console.WriteLine($"Embedding boyutları: {embedding.Vector.Length}");
            #endregion

            #region Second Example
            //            string[] documents = ["The quick brown fox jumps over the lazy dog",
            //"A fast auburn fox leaps above a sleepy canine",
            //"The weather is nice today",
            //"I enjoy programming in C#"];

            //            var embeddings = await embeddingGenerator.GenerateAsync(documents);

            //            foreach (var (doc, emb) in documents.Zip(embeddings))
            //            {
            //                Console.WriteLine($"'{doc.Substring(0, 20)}...' --> {emb.Vector.Length} boyut");
            //            }
            #endregion

            #region CosineSimilarity Example
            //        var query = "athletic footwear for running";
            //        var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(query);

            //        string[] products = [
            //            "Running shoes for marathon training",
            //"Comfortable sneakers for jogging",
            //"Leather dress shoes for formal occasions",
            //"Hiking boots for mountain trails",
            //"Basketball shoes for indoor courts"
            //        ];

            //        var productEmbeddings = await embeddingGenerator.GenerateAsync(products);

            //        var results = products
            //            .Zip(productEmbeddings)
            //            .Select(p => new {
            //                Product = p.First,
            //                Similarity = CosineSimilarity(queryEmbedding, p.Second.Vector)
            //            })
            //            .OrderByDescending(r => r.Similarity)
            //            .ToList();

            //        Console.WriteLine($"Sorgu: {query}\n");
            //        foreach (var result in results)
            //        {
            //            Console.WriteLine($"{result.Similarity:F3} - {result.Product}");
            //        }
            #endregion

            #region VectorStore Example
            const string collectionName = "products";
            const uint vectorSize = 768; // nomic-embed-text-v2-moe boyutu

            var qdrant = new QdrantClient("localhost", 6334);

            // Koleksiyonu oluştur (zaten varsa sil ve yeniden oluştur)
            var collections = await qdrant.ListCollectionsAsync();
            if (collections.Any(c => c == collectionName))
                await qdrant.DeleteCollectionAsync(collectionName);

            await qdrant.CreateCollectionAsync(collectionName, 
                vectorsConfig: new VectorParams { Size = vectorSize, Distance = Distance.Cosine });

            var productData = new[]
            {
                new { Id = 1UL, Name = "Trail Runner Pro",  Description = "Lightweight running shoes for trail running" },
                new { Id = 2UL, Name = "Urban Jogger",      Description = "Comfortable sneakers for city jogging" },
                new { Id = 3UL, Name = "Executive Oxford",  Description = "Classic leather dress shoes for business" },
            };

            // Ürünleri Qdrant'a ekle
            var points = new List<PointStruct>();
            foreach (var p in productData)
            {
                var embedding = await embeddingGenerator.GenerateVectorAsync(p.Description);
                points.Add(new PointStruct
                {
                    Id = p.Id,
                    Vectors = embedding.ToArray(),
                    Payload =
                    {
                        ["name"]        = p.Name,
                        ["description"] = p.Description
                    }
                });
            }
            await qdrant.UpsertAsync(collectionName, points);

            // Arama
            var searchQuery = "shoes for my morning jog";
            var queryEmbedding = await embeddingGenerator.GenerateVectorAsync(searchQuery);

            var searchResults = await qdrant.SearchAsync(
                collectionName,
                queryEmbedding.ToArray(),
                limit: 3,
                payloadSelector: true);

            Console.WriteLine($"Sonuçlar: '{searchQuery}'\n");
            foreach (var result in searchResults)
            {
                Console.WriteLine($"Skor: {result.Score:F3}");
                Console.WriteLine($"  {result.Payload["name"]}");
                Console.WriteLine($"  {result.Payload["description"]}\n");
            }

            #endregion

        }

        // İki embedding arasındaki cosine similarity hesapla
        static float CosineSimilarity(ReadOnlyMemory<float> a, ReadOnlyMemory<float> b)
        {
            var spanA = a.Span;
            var spanB = b.Span;

            float dotProduct = 0, normA = 0, normB = 0;

            for (int i = 0; i < spanA.Length; i++)
            {
                dotProduct += spanA[i] * spanB[i];
                normA += spanA[i] * spanA[i];
                normB += spanB[i] * spanB[i];
            }

            return dotProduct / (MathF.Sqrt(normA) * MathF.Sqrt(normB));
        }
    }
}