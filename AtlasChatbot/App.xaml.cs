using AtlasChatbot.Services;
using AtlasChatbot.ViewModels;
using System.Windows;

namespace AtlasChatbot;

public partial class App : Application
{
    public static SettingsService SettingsService { get; private set; } = null!;
    public static ILLMService LLMService { get; private set; } = null!;
    public static CharacterService CharacterService { get; private set; } = null!;
    public static ChatHistoryService ChatHistoryService { get; private set; } = null!;
    public static UserPersonaService UserPersonaService { get; private set; } = null!;

    public static ChatViewModel ChatViewModel { get; private set; } = null!;
    public static CharactersViewModel CharactersViewModel { get; private set; } = null!;
    public static SettingsViewModel SettingsViewModel { get; private set; } = null!;
    public static UserPersonasViewModel UserPersonasViewModel { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        
        SettingsService = new SettingsService();
        LLMService = new GeminiService(SettingsService);
        CharacterService = new CharacterService();
        ChatHistoryService = new ChatHistoryService();
        UserPersonaService = new UserPersonaService();
        
        ChatViewModel = new ChatViewModel(LLMService, SettingsService, CharacterService, ChatHistoryService, UserPersonaService);
        CharactersViewModel = new CharactersViewModel(CharacterService, ChatViewModel, UserPersonaService);
        SettingsViewModel = new SettingsViewModel(SettingsService);
        UserPersonasViewModel = new UserPersonasViewModel(UserPersonaService);

        var mainWindow = new MainWindow();
        mainWindow.Show();
    }
}
