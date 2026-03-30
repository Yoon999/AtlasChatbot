using AtlasChatbot.Models;
using AtlasChatbot.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;

namespace AtlasChatbot.ViewModels;

public partial class UserPersonasViewModel : ObservableObject
{
    private readonly UserPersonaService _userPersonaService;

    public ObservableCollection<UserPersona> Personas { get; } = new();

    [ObservableProperty]
    private UserPersona? _selectedPersona;

    public UserPersonasViewModel(UserPersonaService userPersonaService)
    {
        _userPersonaService = userPersonaService;
        LoadPersonas();
    }

    private void LoadPersonas()
    {
        Personas.Clear();
        foreach (var persona in _userPersonaService.GetAllPersonas())
        {
            Personas.Add(persona);
        }
    }

    [RelayCommand]
    private void AddPersona()
    {
        var newPersona = new UserPersona
        {
            Name = "New Persona",
            Prompt = "Description of the user..."
        };
        _userPersonaService.AddPersona(newPersona);
        Personas.Add(newPersona);
        SelectedPersona = newPersona;
    }

    [RelayCommand]
    private void DeletePersona(UserPersona? persona)
    {
        if (persona == null) return;

        var result = MessageBox.Show($"Are you sure you want to delete {persona.Name}?", "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (result == MessageBoxResult.Yes)
        {
            _userPersonaService.DeletePersona(persona.Id);
            Personas.Remove(persona);
            if (SelectedPersona == persona)
            {
                SelectedPersona = null;
            }
        }
    }

    [RelayCommand]
    private void SavePersona()
    {
        if (SelectedPersona != null)
        {
            _userPersonaService.UpdatePersona(SelectedPersona);
            MessageBox.Show("Persona saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
