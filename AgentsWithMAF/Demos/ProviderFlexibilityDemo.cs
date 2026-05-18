using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentsWithMAF.Demos;

internal static class ProviderFlexibilityDemo
{
    public static async Task RunAsync(IChatClient glmClient, IChatClient ollamaClient)
    {
        Console.WriteLine("\n--- GLM-5 ve Ollama ile Provider Esnekligi ---");

        await RunProviderAsync(
            providerName: "GLM-5 / OpenAI uyumlu endpoint",
            chatClient: glmClient);

        await RunProviderAsync(
            providerName: "Ollama",
            chatClient: ollamaClient);
    }

    private static async Task RunProviderAsync(string providerName, IChatClient chatClient)
    {
        Console.WriteLine($"\nProvider: {providerName}");

        try
        {
            AIAgent agent = chatClient.AsAIAgent(
                name: "ProviderAgent",
                instructions: "You are a concise assistant. Answer in one short paragraph.");

            var response = await agent.RunAsync("What can you help me with as an AI agent?");
            Console.WriteLine(response.Text);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"{providerName} calistirilamadi: {ex.Message}");
        }
    }
}
