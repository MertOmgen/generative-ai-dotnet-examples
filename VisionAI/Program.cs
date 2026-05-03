using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;
using System.ClientModel;
using VisionAI;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

var apiKey = configuration["AI:ApiKey"]!;
var baseUrl = configuration["AI:BaseUrl"]!;
var chatModel = configuration["AI:ChatModel"]!;
var visionModel = configuration["AI:VisionModel"]!;

IChatClient CreateChatClient(string model)
{
    return new OpenAI.Chat.ChatClient(
        model: model,
        credential: new ApiKeyCredential(apiKey),
        options: new OpenAIClientOptions
        {
            Endpoint = new Uri(baseUrl)
        }).AsIChatClient();
}

var visionClient = CreateChatClient(visionModel);

Console.WriteLine("=== VisionAI - Görsel Soru-Cevap Sistemi ===");
Console.WriteLine("Bir görsel URL'si girin veya 'çıkış' yazın.\n");

while (true)
{
    Console.Write("Görsel URL: ");
    var url = Console.ReadLine()?.Trim();

    if (string.IsNullOrEmpty(url))
        continue;

    if (url.Equals("çıkış", StringComparison.OrdinalIgnoreCase) ||
        url.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Görüşmek üzere!");
        break;
    }

    byte[] imageBytes;
    string mimeType;

    try
    {
        Console.WriteLine("Görsel indiriliyor...");
        using var httpClient = new HttpClient();
        httpClient.Timeout = TimeSpan.FromSeconds(30);
        var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        imageBytes = await response.Content.ReadAsByteArrayAsync();
        mimeType = response.Content.Headers.ContentType?.MediaType ?? "image/jpeg";
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hata: Görsel indirilemedi - {ex.Message}");
        continue;
    }

    var docQA = new DocumentQA(visionClient);

    try
    {
        await docQA.LoadImageAsync(imageBytes, mimeType);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Hata: Görsel yüklenemedi - {ex.Message}");
        continue;
    }

    Console.WriteLine("\nGörsel hakkında sorularınızı sorun ('yeni' yazarak yeni görsel, 'çıkış' yazarak çıkın).");

    while (true)
    {
        Console.Write("\nSoru: ");
        var question = Console.ReadLine()?.Trim();

        if (string.IsNullOrEmpty(question))
            continue;

        if (question.Equals("yeni", StringComparison.OrdinalIgnoreCase) ||
            question.Equals("new", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine();
            break;
        }

        if (question.Equals("çıkış", StringComparison.OrdinalIgnoreCase) ||
            question.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("Görüşmek üzere!");
            return;
        }

        try
        {
            var answer = await docQA.AskAsync(question);
            Console.WriteLine($"\nCevap: {answer}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Hata: {ex.Message}");
        }
    }
}
