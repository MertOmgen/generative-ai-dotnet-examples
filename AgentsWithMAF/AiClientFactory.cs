using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;
using System.ClientModel;

namespace AgentsWithMAF;

internal static class AiClientFactory
{
    public static IChatClient CreateGlmChatClient(AgentDemoSettings settings)
    {
        return new OpenAI.Chat.ChatClient(
            model: settings.ChatModel,
            credential: new ApiKeyCredential(settings.ApiKey),
            options: new OpenAIClientOptions
            {
                Endpoint = new Uri(settings.BaseUrl)
            }).AsIChatClient();
    }

    public static IChatClient CreateOllamaChatClient(AgentDemoSettings settings)
    {
        return new OllamaApiClient(new Uri(settings.OllamaUri), settings.OllamaModel);
    }
}
