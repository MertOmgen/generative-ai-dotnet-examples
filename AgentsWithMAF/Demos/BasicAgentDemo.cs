using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentsWithMAF.Demos;

internal static class BasicAgentDemo
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("\n--- Ilk Agent ---");

        AIAgent writer = chatClient.AsAIAgent(
            name: "Writer",
            instructions: "Write stories that are engaging and creative.");

        var response = await writer.RunAsync(
            "Write a very short story about a haunted house with a character named Lucia.");

        Console.WriteLine(response.Text);
    }
}
