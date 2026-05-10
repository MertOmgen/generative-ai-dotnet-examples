using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OllamaSharp;
using OpenAI;
using Qdrant.Client;
using System.ClientModel;

var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

var apiKey = config["AI:ApiKey"]!;
var baseUrl = config["AI:BaseUrl"]!;
var chatModel = config["AI:ChatModel"]!;
var ollamaUri = config["AI:OllamaUri"]!;
var visionModel = config["AI:VisionModel"]!;
var embeddingModel = config["AI:EmbeddingModel"]!;

IChatClient chatClient = new OpenAI.Chat.ChatClient(
    model: chatModel,
    credential: new ApiKeyCredential(apiKey),
    options: new OpenAIClientOptions { Endpoint = new Uri(baseUrl) }
).AsIChatClient();

IChatClient visionClient = new OllamaApiClient(new Uri(ollamaUri), visionModel);

IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator =
    new OllamaApiClient(new Uri(ollamaUri), embeddingModel);

var qdrant = new QdrantClient("localhost", 6334, https: false);

while (true)
{
    Console.WriteLine("\n=== Desenleri Birlestirerek Gercek Dunya Uygulamalari ===");
    Console.WriteLine("1. Gorsel Belge Arama (Goru + Embedding + RAG)");
    Console.WriteLine("2. Musteri Destek Botu (RAG + Fonksiyon Cagirisi + Streaming)");
    Console.WriteLine("3. Akilli Form Isleyici (Goru + Yapisilandirilmis Cikti)");
    Console.WriteLine("4. Cok Kaynakli Bilgi Asistani (RAG + Fonksiyon + Embedding)");
    Console.WriteLine("0. Cikis");
    Console.Write("\nSeciminiz: ");

    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await Desenleri_Birlestirmek.VisualDocumentSearch.VisualDocumentSearch.RunAsync(visionClient, chatClient, embeddingGenerator, qdrant);
                break;
            case "2":
                await Desenleri_Birlestirmek.SupportBot.SupportBot.RunAsync(chatClient);
                break;
            case "3":
                await Desenleri_Birlestirmek.FormProcessor.FormProcessor.RunAsync(visionClient);
                break;
            case "4":
                await Desenleri_Birlestirmek.KnowledgeAssistant.KnowledgeAssistant.RunAsync(chatClient, embeddingGenerator, qdrant);
                break;
            case "0":
                Console.WriteLine("Gorusmek uzere!");
                return;
            default:
                Console.WriteLine("Gecersiz secim.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hata: {ex.Message}");
    }
}
