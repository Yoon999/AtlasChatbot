using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace AtlasChatbot.Models;

public partial class ChatSession : ObservableObject
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string CharacterId { get; set; } = string.Empty;
    public string? UserPersonaId { get; set; }
    
    [ObservableProperty]
    private string _title = "New Chat";

    [JsonIgnore]
    [ObservableProperty]
    private bool _isEditingTitle;

    public DateTime LastModified { get; set; } = DateTime.Now;
    public ObservableCollection<ChatMessage> Messages { get; set; } = new();
}
