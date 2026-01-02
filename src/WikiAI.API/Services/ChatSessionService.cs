using System.Text.Json;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using WikiAI.Shared.Services;

namespace WikiAI.API.Services;

public class ChatSessionService : IChatSessionService
{
    private readonly IChatService _chatService;
    private readonly IDistributedCache _cache;
    private readonly DistributedCacheEntryOptions _cacheOptions;

    public ChatSessionService(
        IChatService chatService,
        IDistributedCache cache,
        IConfiguration configuration)
    {
        _chatService = chatService;
        _cache = cache;

        var timeoutMinutes = configuration.GetValue("Session:TimeoutMinutes", 30);
        _cacheOptions = new DistributedCacheEntryOptions
        {
            SlidingExpiration = TimeSpan.FromMinutes(timeoutMinutes)
        };
    }

    public async Task<(string sessionId, string response)> SendMessageAsync(
        string? sessionId,
        string message,
        CancellationToken cancellationToken = default)
    {
        sessionId ??= Guid.NewGuid().ToString();

        var history = await LoadHistoryAsync(sessionId, cancellationToken);

        if (history.Count > 0)
        {
            _chatService.SetHistory(history);
        }

        var response = await _chatService.SendMessageAsync(message, cancellationToken);

        await SaveHistoryAsync(sessionId, _chatService.GetHistory(), cancellationToken);

        return (sessionId, response);
    }

    public async Task ClearSessionAsync(string sessionId, CancellationToken cancellationToken = default)
    {
        await _cache.RemoveAsync(GetCacheKey(sessionId), cancellationToken);
    }

    private async Task<List<ChatMessage>> LoadHistoryAsync(string sessionId, CancellationToken cancellationToken)
    {
        var data = await _cache.GetStringAsync(GetCacheKey(sessionId), cancellationToken);

        if (string.IsNullOrEmpty(data))
            return [];

        var serializedMessages = JsonSerializer.Deserialize<List<SerializedChatMessage>>(data);

        return serializedMessages?
            .Select(m => new ChatMessage(new ChatRole(m.Role), m.Content))
            .ToList() ?? [];
    }

    private async Task SaveHistoryAsync(
        string sessionId,
        IReadOnlyList<ChatMessage> history,
        CancellationToken cancellationToken)
    {
        var serializedMessages = history
            .Select(m => new SerializedChatMessage(m.Role.Value, m.Text ?? string.Empty))
            .ToList();

        var data = JsonSerializer.Serialize(serializedMessages);
        await _cache.SetStringAsync(GetCacheKey(sessionId), data, _cacheOptions, cancellationToken);
    }

    private static string GetCacheKey(string sessionId) => $"chat:session:{sessionId}";

    private record SerializedChatMessage(string Role, string Content);
}
