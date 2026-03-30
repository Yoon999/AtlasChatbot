using AtlasChatbot.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace AtlasChatbot.Services;

public class UserPersonaService
{
    private const string PersonasFileName = "user_personas.json";
    private List<UserPersona> _personas = new();

    public event EventHandler? PersonasChanged;

    public UserPersonaService()
    {
        LoadPersonas();
        if (_personas.Count == 0)
        {
            // Add default persona
            _personas.Add(new UserPersona
            {
                Name = "User",
                Prompt = "The user is a curious individual."
            });
            SavePersonas();
        }
    }

    public IEnumerable<UserPersona> GetAllPersonas()
    {
        return _personas;
    }

    public void AddPersona(UserPersona persona)
    {
        _personas.Add(persona);
        SavePersonas();
        OnPersonasChanged();
    }

    public void UpdatePersona(UserPersona persona)
    {
        var index = _personas.FindIndex(p => p.Id == persona.Id);
        if (index != -1)
        {
            _personas[index] = persona;
            SavePersonas();
            OnPersonasChanged();
        }
    }

    public void DeletePersona(string id)
    {
        var persona = _personas.FirstOrDefault(p => p.Id == id);
        if (persona != null)
        {
            _personas.Remove(persona);
            SavePersonas();
            OnPersonasChanged();
        }
    }

    private void LoadPersonas()
    {
        if (File.Exists(PersonasFileName))
        {
            try
            {
                var json = File.ReadAllText(PersonasFileName);
                _personas = JsonSerializer.Deserialize<List<UserPersona>>(json) ?? new();
            }
            catch
            {
                _personas = new();
            }
        }
    }

    private void SavePersonas()
    {
        var json = JsonSerializer.Serialize(_personas);
        File.WriteAllText(PersonasFileName, json);
    }

    protected virtual void OnPersonasChanged()
    {
        PersonasChanged?.Invoke(this, EventArgs.Empty);
    }
}
