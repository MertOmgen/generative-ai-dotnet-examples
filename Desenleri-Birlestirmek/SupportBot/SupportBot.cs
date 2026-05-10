using Microsoft.Extensions.AI;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Desenleri_Birlestirmek.SupportBot;

public class KnowledgeEntry
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}

public static class SupportBot
{
    public static async Task RunAsync(IChatClient chatClient)
    {
        Console.WriteLine("=== Ornek 2: Musteri Destek Botu ===");
        Console.WriteLine("Desenler: RAG + Fonksiyon Cagirisi + Streaming");
        Console.WriteLine();

        var jsonPath = Path.Combine(AppContext.BaseDirectory, "Data", "sample-knowledge-base.json");
        var json = await File.ReadAllTextAsync(jsonPath);
        var knowledgeBase = JsonSerializer.Deserialize<List<KnowledgeEntry>>(json) ?? new List<KnowledgeEntry>();

        var customerId = "CUST-2024-001";

        var scenarios = new[]
        {
            "Siparis durumum nedir? Siparis numaram 10042.",
            "Iade suremi 15 gun uzatabilir misiniz? Siparis numaram 10038.",
            "Hangi odeme yontemlerini kabul ediyorsunuz?",
            "Garanti suresi ne kadar?"
        };

        foreach (var question in scenarios)
        {
            Console.WriteLine($"Musteri: {question}");

            var keywords = question.Split(' ', '?', '.', ',')
                .Where(k => k.Length > 2)
                .Select(k => k.ToLowerInvariant())
                .ToList();

            var relevantDocs = knowledgeBase
                .Where(entry =>
                    keywords.Any(kw =>
                        entry.Title.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                        entry.Content.Contains(kw, StringComparison.OrdinalIgnoreCase)))
                .Take(3)
                .ToList();

            var context = string.Join("\n\n", relevantDocs.Select(d => $"### {d.Title}\n{d.Content}"));

            var messages = new List<ChatMessage>
            {
                new(ChatRole.System, $"Sen yardimsever bir musteri destek ajanisin. Musteri ID: {customerId}. " +
                                     $"Asagidaki bilgi bankasini kullanarak musteri sorularini yanitla:\n\n{context}"),
                new(ChatRole.User, question)
            };

            var orderIdMatch = Regex.Match(question, @"(\d{4,})");
            var extractedOrderId = orderIdMatch.Success ? int.Parse(orderIdMatch.Groups[1].Value) : 0;

            var options = new ChatOptions
            {
                Tools =
                [
                    AIFunctionFactory.Create((int oid) =>
                    {
                        var statuses = new Dictionary<int, string>
                        {
                            { 10042, "Kargoya verildi" },
                            { 10038, "Teslim edildi" },
                            { 10055, "Hazirlaniyor" }
                        };
                        return statuses.TryGetValue(oid, out var status) ? status : "Bulunamadi";
                    }, name: "GetOrderStatus", description: "Belirtilen siparis numarasinin durumunu getirir."),

                    AIFunctionFactory.Create((int oid, int days) =>
                    {
                        var newDeadline = DateTime.Now.AddDays(days).ToString("dd MMMM yyyy");
                        return $"Siparis {oid} icin iade suresi {days} gun uzatildi. Yeni son tarih: {newDeadline}";
                    }, name: "ExtendReturnWindow", description: "Belirtilen siparis icin iade suresini uzatir.")
                ]
            };

            Console.Write("Bot: ");
            await foreach (var update in chatClient.GetStreamingResponseAsync(messages, options))
            {
                Console.Write(update.Text);
            }
            Console.WriteLine();
            Console.WriteLine(new string('-', 60));
        }
    }
}
