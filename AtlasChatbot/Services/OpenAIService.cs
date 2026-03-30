using System.IO;
using AtlasChatbot.Models;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AtlasChatbot.Services;

public class OpenAIService : ILLMService
{
    private readonly HttpClient _httpClient;
    private readonly SettingsService _settingsService;
    private const string ApiUrl = "https://api.openai.com/v1/chat/completions";

    public string Name => "OpenAI";

    public OpenAIService(SettingsService settingsService)
    {
        _settingsService = settingsService;
        _httpClient = new HttpClient();
    }

    private void EnsureApiKey()
    {
        var apiKey = _settingsService.OpenAIApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            // 실제 앱에서는 사용자에게 알림을 주거나 설정 페이지로 유도해야 함
            throw new InvalidOperationException("OpenAI API Key is missing.");
        }
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<string> GetResponseAsync(IEnumerable<ChatMessage> messages)
    {
        EnsureApiKey();

        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = messages,
            temperature = 0.7
        };

        var response = await _httpClient.PostAsJsonAsync(ApiUrl, requestBody);
        response.EnsureSuccessStatusCode();

        var responseData = await response.Content.ReadFromJsonAsync<OpenAIResponse>();
        return responseData?.Choices?.FirstOrDefault()?.Message?.Content ?? string.Empty;
    }

    public async IAsyncEnumerable<string> StreamResponseAsync(IEnumerable<ChatMessage> messages)
    {
        EnsureApiKey();

        var requestBody = new
        {
            model = "gpt-3.5-turbo",
            messages = messages,
            temperature = 0.7,
            stream = true
        };

        var jsonContent = JsonSerializer.Serialize(requestBody);
        var request = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
        {
            Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
        };

        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        while (!reader.EndOfStream)
        {
            var line = await reader.ReadLineAsync();
            if (string.IsNullOrWhiteSpace(line)) continue;
            
            line = line.Trim();
            if (line.StartsWith("data: "))
            {
                var data = line.Substring(6);
                if (data == "[DONE]") break;

                OpenAIStreamResponse? streamData = null;
                try
                {
                    streamData = JsonSerializer.Deserialize<OpenAIStreamResponse>(data);
                }
                catch { /* Ignore parsing errors */ }

                if (streamData?.Choices?.FirstOrDefault()?.Delta?.Content is string content)
                {
                    yield return content;
                }
            }
        }
    }

    // Internal DTOs for OpenAI API
    private class OpenAIResponse
    {
        [JsonPropertyName("choices")]
        public List<Choice>? Choices { get; set; }
    }

    private class Choice
    {
        [JsonPropertyName("message")]
        public ChatMessage? Message { get; set; }
    }

    private class OpenAIStreamResponse
    {
        [JsonPropertyName("choices")]
        public List<StreamChoice>? Choices { get; set; }
    }

    private class StreamChoice
    {
        [JsonPropertyName("delta")]
        public Delta? Delta { get; set; }
    }

    private class Delta
    {
        [JsonPropertyName("content")]
        public string? Content { get; set; }
    }
}
