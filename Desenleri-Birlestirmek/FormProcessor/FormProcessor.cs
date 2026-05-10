using Microsoft.Extensions.AI;
using System.Text.Json;

namespace Desenleri_Birlestirmek.FormProcessor;

public record ExtractedFormData(
    string FormType,
    Dictionary<string, string> Fields,
    List<ValidationIssue> Issues,
    float Confidence
);

public record ValidationIssue(
    string Field,
    string Issue,
    string Suggestion
);

public static class FormProcessor
{
    public static async Task RunAsync(IChatClient visionClient)
    {
        Console.WriteLine("=== Ornek 3: Akilli Form Isleyici ===");
        Console.WriteLine("Desenler: Goru + Yapisilandirilmis Cikti");
        Console.WriteLine();

        var sampleForms = new[]
        {
            new { Name = "Istihdam Basvuru Formu", Url = "https://file.forms.app/sitefile/1767715673185.jpg" },
            new { Name = "Fatura", Url = "https://excelsinifi.com/wp-content/uploads/Ekran-goruntusu-2024-06-08-224540.png" }
        };

        foreach (var form in sampleForms)
        {
            Console.WriteLine($"Form: {form.Name}");
            Console.WriteLine($"URL: {form.Url}");
            Console.WriteLine();

            byte[] imageBytes;
            try
            {
                using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
                imageBytes = await httpClient.GetByteArrayAsync(form.Url);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Gorsel indirilemedi ({ex.Message}). Simule edilmis veri kullaniliyor.");
                PrintSimulatedResult(form.Name);
                Console.WriteLine();
                continue;
            }

            await ProcessFormAsync(visionClient, imageBytes);
            Console.WriteLine();
        }
    }

    private static async Task ProcessFormAsync(IChatClient visionClient, byte[] imageBytes)
    {
        var messages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, "You are a form processing assistant. You analyze form images and extract structured data from them. You identify the form type, extract all fields, detect validation issues, and provide a confidence score."),
            new ChatMessage(ChatRole.User, [
                new TextContent("Lutfen bu form gorselini analiz et ve asagidaki JSON formatinda yanit ver:\n" +
                    "{\n" +
                    "  \"formType\": \"Form turu\",\n" +
                    "  \"fields\": { \"alan adi\": \"deger\" },\n" +
                    "  \"issues\": [ { \"field\": \"alan\", \"issue\": \"sorun\", \"suggestion\": \"oneri\" } ],\n" +
                    "  \"confidence\": 0.0\n" +
                    "}\n" +
                    "Confidence degeri 0.0 ile 1.0 arasinda olmalidir. Tum degerleri Turkce olarak yazdirin."),
                new DataContent(imageBytes, "image/png")
            ])
        };

        var response = await visionClient.GetResponseAsync(messages);
        var result = ParseResponse(response.Text);

        PrintResult(result);
    }

    private static ExtractedFormData ParseResponse(string text)
    {
        try
        {
            var startIndex = text.IndexOf('{');
            var endIndex = text.LastIndexOf('}');
            if (startIndex < 0 || endIndex < 0 || endIndex <= startIndex)
                throw new JsonException("JSON bulunamadi.");

            var json = text.Substring(startIndex, endIndex - startIndex + 1);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<ExtractedFormData>(json, options)
                ?? new ExtractedFormData("Bilinmiyor", new Dictionary<string, string>(), new List<ValidationIssue>(), 0f);
        }
        catch (Exception)
        {
            return new ExtractedFormData(
                "Bilinmiyor",
                new Dictionary<string, string> { ["raw"] = text },
                new List<ValidationIssue>(),
                0f
            );
        }
    }

    private static void PrintSimulatedResult(string formName)
    {
        ExtractedFormData result;

        if (formName.Contains("Basvuru"))
        {
            result = new ExtractedFormData(
                "Istihdam Basvuru Formu",
                new Dictionary<string, string>
                {
                    ["Ad Soyad"] = "Ahmet Yilmaz",
                    ["E-posta"] = "ahmet@email.com",
                    ["Telefon"] = "+90 555 123 4567",
                    ["Pozisyon"] = "Yazilim Gelistirici",
                    ["Deneyim"] = "5 yil",
                    ["Egitim"] = "Bilgisayar Muhendisligi"
                },
                new List<ValidationIssue>
                {
                    new("Referanslar", "Referanslar alani bos birakilmis", "En az iki referans eklemeniz onerilir")
                },
                0.92f
            );
        }
        else
        {
            result = new ExtractedFormData(
                "Fatura",
                new Dictionary<string, string>
                {
                    ["Fatura No"] = "INV-2024-0042",
                    ["Tarih"] = "2024-12-01",
                    ["Musteri"] = "TechCorp A.S.",
                    ["Tutar"] = "15.750,00 TL",
                    ["KDV"] = "2.835,00 TL",
                    ["Toplam"] = "18.585,00 TL"
                },
                new List<ValidationIssue>(),
                0.95f
            );
        }

        PrintResult(result);
    }

    private static void PrintResult(ExtractedFormData result)
    {
        Console.WriteLine($"Form Turu: {result.FormType}");
        Console.WriteLine($"Guven Skoru: %{result.Confidence * 100:F1}");
        Console.WriteLine();

        Console.WriteLine("Cikarilan Alanlar:");
        foreach (var field in result.Fields)
        {
            Console.WriteLine($"  {field.Key}: {field.Value}");
        }

        if (result.Issues.Count > 0)
        {
            Console.WriteLine();
            Console.WriteLine("Dogrulama Sorunlari:");
            foreach (var issue in result.Issues)
            {
                Console.WriteLine($"  [{issue.Field}] {issue.Issue}");
                Console.WriteLine($"    Oneri: {issue.Suggestion}");
            }
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("Dogrulama Sorunu Bulunamadi.");
        }
    }
}
