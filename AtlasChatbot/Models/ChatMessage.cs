using CommunityToolkit.Mvvm.ComponentModel;
using System.Text.Json.Serialization;

namespace AtlasChatbot.Models;

public partial class ChatMessage : ObservableObject
{
    [JsonPropertyName("role")]
    public string Role { get; set; }

    [ObservableProperty]
    [property: JsonPropertyName("content")]
    private string _content;

    [JsonIgnore]
    [ObservableProperty]
    private bool _isEditing;

    [JsonIgnore]
    [ObservableProperty]
    private bool _isStreaming;

    public ChatMessage(string role, string content)
    {
        Role = role;
        Content = content;
    }

    public ChatMessage() { } // For serialization
}
