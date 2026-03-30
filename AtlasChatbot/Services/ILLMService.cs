using AtlasChatbot.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AtlasChatbot.Services;

public interface ILLMService
{
    string Name { get; }
    Task<string> GetResponseAsync(IEnumerable<ChatMessage> messages);
    IAsyncEnumerable<string> StreamResponseAsync(IEnumerable<ChatMessage> messages);
}
