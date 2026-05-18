using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenTelemetry;
using OpenTelemetry.Trace;

namespace AgentsWithMAF.Demos;

internal static class TelemetryAgentDemo
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("\n--- OpenTelemetry ile Agent Izleme ---");

        const string sourceName = "AgentsWithMAF";

        using var tracerProvider = Sdk.CreateTracerProviderBuilder()
            .AddSource(sourceName)
            .AddConsoleExporter()
            .Build();

        AIAgent agent = chatClient.AsAIAgent(
                name: "TracedAgent",
                instructions: "You are a helpful assistant. Keep answers brief.")
            .AsBuilder()
            .UseOpenTelemetry(sourceName: sourceName)
            .Build();

        var response = await agent.RunAsync("Explain what an AI agent is in two sentences.");
        Console.WriteLine(response.Text);
    }
}
