using System;

namespace AtlasChatbot.Models;

public class UserPersona
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Prompt { get; set; } = string.Empty;
    
    public string ToFormattedPrompt()
    {
        return $"# {Name} Information ({{user}})\n" +
               $"{Prompt}";
    }
}
