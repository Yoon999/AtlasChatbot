using System.IO;
using AtlasChatbot.Models;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AtlasChatbot.Services;

public class GeminiService : ILLMService
{
    private readonly HttpClient _httpClient;
    private readonly SettingsService _settingsService;
    private const string BaseUrl = "https://generativelanguage.googleapis.com/v1beta/models/";

    public string Name => "Gemini";

    public GeminiService(SettingsService settingsService)
    {
        _settingsService = settingsService;
        _httpClient = new HttpClient();
    }

    private string GetApiKey()
    {
        var apiKey = _settingsService.GeminiApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException("Gemini API Key is missing.");
        }
        return apiKey;
    }

    private string GetModel()
    {
        return _settingsService.GeminiModel;
    }

    private object CreateRequestBody(IEnumerable<ChatMessage> messages)
    {
        var contents = new List<object>();
        
        foreach (var msg in messages)
        {
            string role = msg.Role == "assistant" ? "model" : "user";
            // System messages are treated as user messages for simplicity in this version
            if (msg.Role == "system") role = "user";

            contents.Add(new
            {
                role = role,
                parts = new[]
                {
                    new { text = msg.Content }
                }
            });
        }

        return new
        {
            contents = contents,
            generationConfig = new
            {
                temperature = 0.7,
                maxOutputTokens = 2048
            }
        };
    }

    public async Task<string> GetResponseAsync(IEnumerable<ChatMessage> messages)
    {
        var apiKey = GetApiKey();
        var model = GetModel();
        var url = $"{BaseUrl}{model}:generateContent?key={apiKey}";
        var requestBody = CreateRequestBody(messages);

        var response = await _httpClient.PostAsJsonAsync(url, requestBody);
        response.EnsureSuccessStatusCode();

        var responseData = await response.Content.ReadFromJsonAsync<GeminiResponse>();
        return responseData?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text ?? string.Empty;
    }

    public async IAsyncEnumerable<string> StreamResponseAsync(IEnumerable<ChatMessage> messages)
    {
        var apiKey = GetApiKey();
        var model = GetModel();
        var url = $"{BaseUrl}{model}:streamGenerateContent?key={apiKey}";
        var requestBody = CreateRequestBody(messages);

        var jsonContent = JsonSerializer.Serialize(requestBody);
        var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
        };

        using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        var buffer = new StringBuilder();
        char[] charBuffer = new char[1024];
        int bytesRead;

        while ((bytesRead = await reader.ReadAsync(charBuffer, 0, charBuffer.Length)) > 0)
        {
            buffer.Append(charBuffer, 0, bytesRead);
            string currentBuffer = buffer.ToString();
            
            int startIndex = 0;
            while (true)
            {
                int openBrace = currentBuffer.IndexOf('{', startIndex);
                if (openBrace == -1) break;

                int closeBrace = FindMatchingBrace(currentBuffer, openBrace);
                if (closeBrace == -1) break;

                var jsonChunk = currentBuffer.Substring(openBrace, closeBrace - openBrace + 1);
                
                var streamData = JsonSerializer.Deserialize<GeminiResponse>(jsonChunk);
                var text = streamData?.Candidates?.FirstOrDefault()?.Content?.Parts?.FirstOrDefault()?.Text;
                if (!string.IsNullOrEmpty(text))
                {
                    yield return text;
                }

                startIndex = closeBrace + 1;
            }

            if (startIndex > 0)
            {
                buffer.Remove(0, startIndex);
            }
        }
    }

    private int FindMatchingBrace(string text, int openPos)
    {
        int balance = 0;
        for (int i = openPos; i < text.Length; i++)
        {
            if (text[i] == '{') balance++;
            else if (text[i] == '}')
            {
                balance--;
                if (balance == 0) return i;
            }
        }
        return -1;
    }

    // Internal DTOs for Gemini API
    private class GeminiResponse
    {
        [JsonPropertyName("candidates")]
        public List<Candidate>? Candidates { get; set; }
    }

    private class Candidate
    {
        [JsonPropertyName("content")]
        public Content? Content { get; set; }
    }

    private class Content
    {
        [JsonPropertyName("parts")]
        public List<Part>? Parts { get; set; }
    }

    private class Part
    {
        [JsonPropertyName("text")]
        public string? Text { get; set; }
    }
}
