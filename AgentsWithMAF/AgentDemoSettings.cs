using Microsoft.Extensions.Configuration;

namespace AgentsWithMAF;

internal sealed class AgentDemoSettings
{
    public required string ApiKey { get; init; }
    public required string BaseUrl { get; init; }
    public required string ChatModel { get; init; }
    public required string OllamaUri { get; init; }
    public required string OllamaModel { get; init; }

    public static AgentDemoSettings FromConfiguration(IConfiguration configuration)
    {
        var settings = new AgentDemoSettings
        {
            ApiKey = configuration["AI:ApiKey"] ?? string.Empty,
            BaseUrl = configuration["AI:BaseUrl"] ?? string.Empty,
            ChatModel = configuration["AI:ChatModel"] ?? configuration["AI:Model"] ?? string.Empty,
            OllamaUri = configuration["AI:OllamaUri"] ?? "http://localhost:11434",
            OllamaModel = configuration["AI:OllamaModel"] ?? "llama3.2"
        };

        settings.Validate();
        return settings;
    }

    private void Validate()
    {
        var missing = new List<string>();

        if (string.IsNullOrWhiteSpace(ApiKey) || ApiKey == "YOUR_API_KEY_HERE")
        {
            missing.Add("AI:ApiKey");
        }

        if (string.IsNullOrWhiteSpace(BaseUrl) || BaseUrl == "YOUR_BASE_URL_HERE")
        {
            missing.Add("AI:BaseUrl");
        }

        if (string.IsNullOrWhiteSpace(ChatModel))
        {
            missing.Add("AI:ChatModel");
        }

        if (string.IsNullOrWhiteSpace(OllamaUri))
        {
            missing.Add("AI:OllamaUri");
        }

        if (string.IsNullOrWhiteSpace(OllamaModel))
        {
            missing.Add("AI:OllamaModel");
        }

        if (missing.Count > 0)
        {
            throw new InvalidOperationException(
                $"Eksik veya placeholder konfigurasyon degerleri: {string.Join(", ", missing)}. " +
                "AgentsWithMAF/appsettings.json dosyasini lokal olarak olusturun; bu dosya repoya eklenmemelidir.");
        }
    }
}
