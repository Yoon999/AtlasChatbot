using AtlasChatbot.Models;
using AtlasChatbot.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace AtlasChatbot.ViewModels;

public partial class CharactersViewModel : ObservableObject
{
    private readonly CharacterService _characterService;
    private readonly ChatViewModel _chatViewModel;
    private readonly UserPersonaService _userPersonaService;

    public ObservableCollection<Character> Characters { get; } = new();

    [ObservableProperty]
    private Character? _selectedCharacter;

    public ObservableCollection<UserPersona> UserPersonas { get; } = new();

    [ObservableProperty]
    private UserPersona? _selectedUserPersona;

    public CharactersViewModel(CharacterService characterService, ChatViewModel chatViewModel, UserPersonaService userPersonaService)
    {
        _characterService = characterService;
        _chatViewModel = chatViewModel;
        _userPersonaService = userPersonaService;
        
        LoadCharacters();
        LoadUserPersonas();
        
        _userPersonaService.PersonasChanged += OnPersonasChanged;
    }

    private void OnPersonasChanged(object? sender, EventArgs e)
    {
        Application.Current.Dispatcher.Invoke(() =>
        {
            var currentSelectedId = SelectedUserPersona?.Id;
            LoadUserPersonas();
            
            if (currentSelectedId != null)
            {
                var restoredSelection = UserPersonas.FirstOrDefault(p => p.Id == currentSelectedId);
                if (restoredSelection != null)
                {
                    SelectedUserPersona = restoredSelection;
                }
            }
        });
    }

    private void LoadCharacters()
    {
        Characters.Clear();
        foreach (var character in _characterService.GetAllCharacters())
        {
            Characters.Add(character);
        }
    }

    private void LoadUserPersonas()
    {
        UserPersonas.Clear();
        foreach (var persona in _userPersonaService.GetAllPersonas())
        {
            UserPersonas.Add(persona);
        }
        
        if (UserPersonas.Count > 0 && SelectedUserPersona == null)
        {
            SelectedUserPersona = UserPersonas[0];
        }
    }

    [RelayCommand]
    private void AddCharacter()
    {
        var newCharacter = new Character
        {
            Name = "New Character",
            Description = "Description",
            SystemPrompt = "You are..."
        };
        _characterService.AddCharacter(newCharacter);
        Characters.Add(newCharacter);
        SelectedCharacter = newCharacter;
    }

    [RelayCommand]
    private void DeleteCharacter(Character? character)
    {
        if (character == null) return;

        var result = MessageBox.Show($"Are you sure you want to delete {character.Name}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result == MessageBoxResult.Yes)
        {
            _characterService.DeleteCharacter(character.Id);
            Characters.Remove(character);
            if (SelectedCharacter == character)
            {
                SelectedCharacter = null;
            }
        }
    }

    [RelayCommand]
    private void SaveCharacter()
    {
        if (SelectedCharacter != null)
        {
            _characterService.UpdateCharacter(SelectedCharacter);
            MessageBox.Show("Character saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    [RelayCommand]
    private async Task StartChat(Character? character)
    {
        if (character == null) return;
        
        await _chatViewModel.StartNewChatWithCharacter(character, SelectedUserPersona);
        
        // Navigate to ChatPage
        // This is a bit tricky from ViewModel. We'll need a navigation service or an event.
        // For now, we assume the user will click on the Chat tab.
        // A better approach would be to use a navigation service injected into the ViewModel.
        // Let's just prepare the ChatViewModel, and the user can navigate manually.
        MessageBox.Show($"New chat with {character.Name} is ready. Go to the Chat tab to start talking.", "Chat Ready", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}
