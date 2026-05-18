using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

namespace AgentsWithMAF.Demos;

internal static class ThreadMemoryDemo
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("\n--- AgentThread ile Hafiza ---");

        AIAgent assistant = chatClient.AsAIAgent(
            name: "Assistant",
            instructions: "You are a helpful assistant that remembers our conversation.");

        var session = await assistant.CreateSessionAsync();

        var response1 = await assistant.RunAsync("My name is Bruno.", session);
        Console.WriteLine($"Agent: {response1.Text}");

        var response2 = await assistant.RunAsync("What's my name?", session);
        Console.WriteLine($"Agent: {response2.Text}");

        var response3 = await assistant.RunAsync("Can you spell it backwards?", session);
        Console.WriteLine($"Agent: {response3.Text}");
    }
}
