namespace WikiAI.API.Services;

public interface IChatSessionService
{
    Task<(string sessionId, string response)> SendMessageAsync(
        string? sessionId,
        string message,
        CancellationToken cancellationToken = default);

    Task ClearSessionAsync(string sessionId, CancellationToken cancellationToken = default);
}
