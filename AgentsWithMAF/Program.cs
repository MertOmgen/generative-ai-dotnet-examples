using AgentsWithMAF;
using AgentsWithMAF.Demos;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

AgentDemoSettings settings;

try
{
    settings = AgentDemoSettings.FromConfiguration(configuration);
}
catch (Exception ex)
{
    Console.WriteLine($"Konfigurasyon hatasi: {ex.Message}");
    Console.WriteLine("Ornek dosya: AgentsWithMAF/appsettings.example.json");
    return;
}

var glmClient = AiClientFactory.CreateGlmChatClient(settings);
var ollamaClient = AiClientFactory.CreateOllamaChatClient(settings);

while (true)
{
    Console.WriteLine("\n=== Microsoft Agent Framework - Ilk Agent ===");
    Console.WriteLine("1. Chat Completion");
    Console.WriteLine("2. Ilk Agent");
    Console.WriteLine("3. AgentThread ile Hafiza");
    Console.WriteLine("4. GLM-5 ve Ollama ile Provider Esnekligi");
    Console.WriteLine("5. OpenTelemetry ile Agent Izleme");
    Console.WriteLine("0. Cikis");
    Console.Write("\nSeciminiz: ");

    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1":
                await ChatCompletionDemo.RunAsync(glmClient);
                break;
            case "2":
                await BasicAgentDemo.RunAsync(glmClient);
                break;
            case "3":
                await ThreadMemoryDemo.RunAsync(glmClient);
                break;
            case "4":
                await ProviderFlexibilityDemo.RunAsync(glmClient, ollamaClient);
                break;
            case "5":
                await TelemetryAgentDemo.RunAsync(glmClient);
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
        Console.WriteLine($"Demo hatasi: {ex.Message}");
    }
}
