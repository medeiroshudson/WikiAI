using Microsoft.Extensions.AI;
using Microsoft.Extensions.Configuration;
using WikiAI.Shared.Factories;
using WikiAI.Shared.Services;
using WikiAI.Shared.Settings;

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

var mediaWikiClientProvider = new MediaWikiClientProvider();
var mediaWikiClient = await mediaWikiClientProvider.CreateClientAsync(appSettings.WikiBaseUrl);

var chatOptions = new ChatOptions
{
    Temperature = 0.3f,
    Tools = [.. await mediaWikiClient.ListToolsAsync()]
};

var chatService = new ChatService(chatClient, chatOptions, appSettings.GetSystemPrompt());

while (true)
{
    Console.Write("You: ");
    var question = Console.ReadLine() ?? string.Empty;

    var response = await chatService.SendMessageAsync(question);

    Console.WriteLine($"{appSettings.AssistantName}: {response}");
    Console.WriteLine("---");
}
