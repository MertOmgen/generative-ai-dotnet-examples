using Microsoft.Extensions.AI;

namespace VisionAI;

public class DocumentQA
{
    private readonly IChatClient _visionClient;
    private readonly List<ChatMessage> _conversationHistory;
    private byte[]? _imageBytes;
    private string _mimeType = "image/jpeg";

    public DocumentQA(IChatClient visionClient)
    {
        _visionClient = visionClient;
        _conversationHistory =
        [
            new(ChatRole.System,
                """
                Sen bir belge ve görsel analiz asistanısın. Kullanıcılara görselleri ve belgeleri
                anlamalarında yardımcı ol. Yanıtlarında belgenin veya görselin belirli bölümlerine
                atıfta bulun. Türkçe yanıt ver.
                """)
        ];
    }

    public async Task LoadImageAsync(byte[] imageBytes, string mimeType)
    {
        _imageBytes = imageBytes;
        _mimeType = mimeType;

        _conversationHistory.Add(new ChatMessage(ChatRole.User,
        [
            new TextContent("Bu görseli yükledim. Lütfen kısaca ne içerdiğini açıkla."),
            new DataContent(_imageBytes, _mimeType)
        ]));

        var response = await _visionClient.GetResponseAsync(_conversationHistory);
        _conversationHistory.Add(new ChatMessage(ChatRole.Assistant, response.Text));

        Console.WriteLine($"\nGörsel yüklendi: {response.Text}");
    }

    public async Task<string> AskAsync(string question)
    {
        _conversationHistory.Add(new ChatMessage(ChatRole.User,
        [
            new TextContent(question),
            new DataContent(_imageBytes!, _mimeType)
        ]));

        var response = await _visionClient.GetResponseAsync(_conversationHistory);
        _conversationHistory.Add(new ChatMessage(ChatRole.Assistant, response.Text));

        return response.Text;
    }
}
