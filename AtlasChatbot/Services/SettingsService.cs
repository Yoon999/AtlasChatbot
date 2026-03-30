using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace AtlasChatbot.Services;

public class SettingsService
{
    private const string SettingsFileName = "settings.json";
    private Dictionary<string, string> _settings = new();

    public static string[] AvailableGeminiModels { get; } = new[]
    {
        "gemini-2.5-flash",
        "gemini-2.5-pro",
        "gemini-3-flash-preview",
        "gemini-3.1-flash-lite-preview",
        "gemini-3.1-pro-preview"
    };

    public string OpenAIApiKey
    {
        get => _settings.TryGetValue("OpenAIApiKey", out var key) ? key : string.Empty;
        set
        {
            _settings["OpenAIApiKey"] = value;
            SaveSettings();
        }
    }

    public string GeminiApiKey
    {
        get => _settings.TryGetValue("GeminiApiKey", out var key) ? key : string.Empty;
        set
        {
            _settings["GeminiApiKey"] = value;
            SaveSettings();
        }
    }

    public string GeminiModel
    {
        get => _settings.TryGetValue("GeminiModel", out var model) ? model : "gemini-2.5-flash";
        set
        {
            _settings["GeminiModel"] = value;
            SaveSettings();
        }
    }

    public SettingsService()
    {
        LoadSettings();
    }

    private void LoadSettings()
    {
        if (File.Exists(SettingsFileName))
        {
            var json = File.ReadAllText(SettingsFileName);
            _settings = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? new();
        }
    }

    private void SaveSettings()
    {
        var json = JsonSerializer.Serialize(_settings);
        File.WriteAllText(SettingsFileName, json);
    }
}
