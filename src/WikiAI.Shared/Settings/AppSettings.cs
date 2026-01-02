namespace WikiAI.Shared.Settings;

public class AppSettings
{
    private const string SystemPrompt = """
        You are a personal assistant named {AssistantName}.
        Your role is to help users find information from a Wiki knowledge base.

        For anything outside your knowledge, use the tools provided by the MediaWiki MCP server to search and retrieve information.

        Always respond in the same language as the user's message.
        """;

    public string AssistantName { get; init; } = "Wiki Assistant";
    public string WikiBaseUrl { get; init; } = string.Empty;
    public LlmSettings Llm { get; init; } = new();

    public string GetSystemPrompt() => SystemPrompt.Replace("{AssistantName}", AssistantName);
}