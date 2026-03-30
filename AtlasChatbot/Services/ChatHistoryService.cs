using AtlasChatbot.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace AtlasChatbot.Services
{
    public class ChatHistoryService
    {
        private readonly string _historyDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ChatHistory");

        public ChatHistoryService()
        {
            if (!Directory.Exists(_historyDirectory))
            {
                Directory.CreateDirectory(_historyDirectory);
            }
        }

        private string GetSessionFilePath(string characterId, string sessionId)
        {
            return Path.Combine(_historyDirectory, $"session_{characterId}_{sessionId}.json");
        }

        public async Task<List<ChatSession>> GetAllSessionsAsync()
        {
            var sessions = new List<ChatSession>();
            var files = Directory.GetFiles(_historyDirectory, "session_*.json");

            foreach (var file in files)
            {
                try
                {
                    var jsonString = await File.ReadAllTextAsync(file);
                    var session = JsonSerializer.Deserialize<ChatSession>(jsonString);
                    if (session != null)
                    {
                        sessions.Add(session);
                    }
                }
                catch
                {
                    // Ignore corrupted files
                }
            }

            return sessions.OrderByDescending(s => s.LastModified).ToList();
        }

        public async Task<List<ChatSession>> GetSessionsForCharacterAsync(string characterId)
        {
            var sessions = new List<ChatSession>();
            var files = Directory.GetFiles(_historyDirectory, $"session_{characterId}_*.json");

            foreach (var file in files)
            {
                try
                {
                    var jsonString = await File.ReadAllTextAsync(file);
                    var session = JsonSerializer.Deserialize<ChatSession>(jsonString);
                    if (session != null)
                    {
                        sessions.Add(session);
                    }
                }
                catch
                {
                    // Ignore corrupted files
                }
            }

            return sessions.OrderByDescending(s => s.LastModified).ToList();
        }

        public async Task<ChatSession> CreateNewSessionAsync(string characterId)
        {
            var session = new ChatSession
            {
                CharacterId = characterId,
                Title = "New Chat",
                LastModified = DateTime.Now
            };
            await SaveSessionAsync(session);
            return session;
        }

        public async Task SaveSessionAsync(ChatSession session)
        {
            if (string.IsNullOrEmpty(session.CharacterId) || string.IsNullOrEmpty(session.Id))
            {
                return;
            }

            session.LastModified = DateTime.Now;
            var filePath = GetSessionFilePath(session.CharacterId, session.Id);
            var options = new JsonSerializerOptions { WriteIndented = true };
            var jsonString = JsonSerializer.Serialize(session, options);
            await File.WriteAllTextAsync(filePath, jsonString);
        }

        public async Task DeleteSessionAsync(ChatSession session)
        {
            var filePath = GetSessionFilePath(session.CharacterId, session.Id);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            await Task.CompletedTask;
        }
        
        // For backward compatibility or direct loading if needed
        public async Task<ChatSession?> LoadSessionAsync(string characterId, string sessionId)
        {
            var filePath = GetSessionFilePath(characterId, sessionId);
            if (!File.Exists(filePath)) return null;

            try
            {
                var jsonString = await File.ReadAllTextAsync(filePath);
                return JsonSerializer.Deserialize<ChatSession>(jsonString);
            }
            catch
            {
                return null;
            }
        }
    }
}
