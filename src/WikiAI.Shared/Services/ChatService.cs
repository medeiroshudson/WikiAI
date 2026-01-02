using Microsoft.Extensions.AI;

namespace WikiAI.Shared.Services;

public class ChatService : IChatService
{
    private readonly IChatClient _chatClient;
    private readonly ChatOptions _chatOptions;
    private readonly string _systemPrompt;
    private readonly List<ChatMessage> _messages;

    public ChatService(IChatClient chatClient, ChatOptions chatOptions, string systemPrompt)
    {
        _chatClient = chatClient;
        _chatOptions = chatOptions;
        _systemPrompt = systemPrompt;
        _messages = [new ChatMessage(ChatRole.System, systemPrompt)];
    }

    public async Task<string> SendMessageAsync(string message, CancellationToken cancellationToken = default)
    {
        _messages.Add(new ChatMessage(ChatRole.User, message));
        var response = await _chatClient.GetResponseAsync(_messages, _chatOptions, cancellationToken);
        _messages.Add(new ChatMessage(ChatRole.Assistant, response.Text));
        return response.Text;
    }

    public void SetHistory(IEnumerable<ChatMessage> messages)
    {
        _messages.Clear();
        _messages.Add(new ChatMessage(ChatRole.System, _systemPrompt));
        _messages.AddRange(messages.Where(m => m.Role != ChatRole.System));
    }

    public void ClearHistory()
    {
        _messages.Clear();
        _messages.Add(new ChatMessage(ChatRole.System, _systemPrompt));
    }

    public IReadOnlyList<ChatMessage> GetHistory() => _messages.AsReadOnly();
}
