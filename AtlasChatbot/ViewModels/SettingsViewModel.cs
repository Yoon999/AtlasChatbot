using AtlasChatbot.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace AtlasChatbot.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly SettingsService _settingsService;

    public string OpenAIApiKey
    {
        get => _settingsService.OpenAIApiKey;
        set
        {
            if (_settingsService.OpenAIApiKey != value)
            {
                _settingsService.OpenAIApiKey = value;
                OnPropertyChanged();
            }
        }
    }

    public string GeminiApiKey
    {
        get => _settingsService.GeminiApiKey;
        set
        {
            if (_settingsService.GeminiApiKey != value)
            {
                _settingsService.GeminiApiKey = value;
                OnPropertyChanged();
            }
        }
    }

    public ObservableCollection<string> GeminiModels { get; } = new(SettingsService.AvailableGeminiModels);

    public string SelectedGeminiModel
    {
        get => _settingsService.GeminiModel;
        set
        {
            if (_settingsService.GeminiModel != value)
            {
                _settingsService.GeminiModel = value;
                OnPropertyChanged();
            }
        }
    }

    public SettingsViewModel(SettingsService settingsService)
    {
        _settingsService = settingsService;
    }
}
