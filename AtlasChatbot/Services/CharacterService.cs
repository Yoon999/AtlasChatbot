using AtlasChatbot.Models;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;

namespace AtlasChatbot.Services;

public class CharacterService
{
    private const string CharactersFileName = "characters.json";
    private List<Character> _characters = new();

    public CharacterService()
    {
        LoadCharacters();
        if (_characters.Count == 0)
        {
            // Add default character
            _characters.Add(new Character
            {
                Name = "Atlas",
                Description = "Default Assistant",
                SystemPrompt = "You are a helpful AI assistant named Atlas."
            });
            SaveCharacters();
        }
    }

    public IEnumerable<Character> GetAllCharacters()
    {
        return _characters;
    }

    public void AddCharacter(Character character)
    {
        _characters.Add(character);
        SaveCharacters();
    }

    public void UpdateCharacter(Character character)
    {
        var index = _characters.FindIndex(c => c.Id == character.Id);
        if (index != -1)
        {
            _characters[index] = character;
            SaveCharacters();
        }
    }

    public void DeleteCharacter(string id)
    {
        var character = _characters.FirstOrDefault(c => c.Id == id);
        if (character != null)
        {
            _characters.Remove(character);
            SaveCharacters();
        }
    }

    private void LoadCharacters()
    {
        if (File.Exists(CharactersFileName))
        {
            try
            {
                var json = File.ReadAllText(CharactersFileName);
                _characters = JsonSerializer.Deserialize<List<Character>>(json) ?? new();
            }
            catch
            {
                _characters = new();
            }
        }
    }

    private void SaveCharacters()
    {
        var json = JsonSerializer.Serialize(_characters);
        File.WriteAllText(CharactersFileName, json);
    }
}
