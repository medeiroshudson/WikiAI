using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using ModelContextProtocol.Client;
using WikiAI.Console.Factories;
using WikiAI.Console.Settings;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
    .Build();

var appSettings = configuration.Get<AppSettings>()
    ?? throw new InvalidOperationException("Failed to load application settings");

var provider = appSettings.Llm.DefaultProvider;
var providerName = provider.ToString();

if (!appSettings.Llm.Providers.TryGetValue(providerName, out var providerSettings))
    throw new InvalidOperationException($"Provider '{providerName}' is not configured in Llm.Providers");

var chatClient = ChatClientFactory.Create(provider, providerSettings);

var mediaWikiClient = await McpClient.CreateAsync(
    new StdioClientTransport(new StdioClientTransportOptions
    {
        Name = "MediaWiki",
        Command = "uvx",
        Arguments = ["mediawiki-mcp-server", "--base-url", appSettings.WikiBaseUrl]
    }));

var chatOptions = new ChatOptions
{
    Temperature = 0.3f,
    Tools = [.. await mediaWikiClient.ListToolsAsync()]
};

List<ChatMessage> chatMessages =
[
    new(ChatRole.System,
        $"""
            You are a personal assistant named {appSettings.AssistantName}.
            Your role is to help users find information from a Wiki knowledge base.

            For anything outside your knowledge, use the tools provided by the MediaWiki MCP server to search and retrieve information.

            Always respond in the same language as the user's message.
         """),
];

while (true)
{
    Console.Write("You: ");
    var question = Console.ReadLine() ?? string.Empty;
    chatMessages.Add(new ChatMessage(ChatRole.User, question));

    var response = await chatClient.GetResponseAsync(chatMessages, chatOptions);
    chatMessages.Add(new ChatMessage(ChatRole.Assistant, response.Text));

    Console.WriteLine($"{appSettings.AssistantName}: {response.Text}");
    Console.WriteLine("---");
}
