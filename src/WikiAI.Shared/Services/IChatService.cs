using Microsoft.Extensions.AI;

namespace WikiAI.Shared.Services;

public interface IChatService
{
    Task<string> SendMessageAsync(string message, CancellationToken cancellationToken = default);
    void SetHistory(IEnumerable<ChatMessage> messages);
    void ClearHistory();
    IReadOnlyList<ChatMessage> GetHistory();
}
