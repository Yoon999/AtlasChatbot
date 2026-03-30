using System;

namespace AtlasChatbot.Models;

public class Character
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string SystemPrompt { get; set; } = string.Empty;
    public string FirstMessage { get; set; } = string.Empty;
    public string AvatarUrl { get; set; } = string.Empty; // For future use
}
