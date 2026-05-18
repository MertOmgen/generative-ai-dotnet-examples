using Microsoft.Extensions.AI;

namespace AgentsWithMAF.Demos;

internal static class ChatCompletionDemo
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("\n--- Chat Completion ---");

        var response = await chatClient.GetResponseAsync("Tell me a short joke about software developers.");
        Console.WriteLine(response.Text);
    }
}
