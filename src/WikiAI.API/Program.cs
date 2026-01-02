using Microsoft.Extensions.AI;
using WikiAI.API.Services;
using WikiAI.Shared.Factories;
using WikiAI.Shared.Services;
using WikiAI.Shared.Settings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Redis cache
builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = builder.Configuration["Redis:Configuration"];
    options.InstanceName = builder.Configuration["Redis:InstanceName"];
});

// App settings
var appSettings = builder.Configuration.Get<AppSettings>()
    ?? throw new InvalidOperationException("Failed to load application settings");

builder.Services.AddSingleton(appSettings);

// LLM Chat Client
var provider = appSettings.Llm.DefaultProvider;
var providerName = provider.ToString();

if (!appSettings.Llm.Providers.TryGetValue(providerName, out var providerSettings))
    throw new InvalidOperationException($"Provider '{providerName}' is not configured in Llm.Providers");

var chatClient = ChatClientFactory.Create(provider, providerSettings);
builder.Services.AddSingleton(chatClient);

// MediaWiki MCP Client
var mediaWikiClientProvider = new MediaWikiClientProvider();
var mediaWikiClient = await mediaWikiClientProvider.CreateClientAsync(appSettings.WikiBaseUrl);
var tools = await mediaWikiClient.ListToolsAsync();

var chatOptions = new ChatOptions
{
    Temperature = 0.3f,
    Tools = [.. tools]
};
builder.Services.AddSingleton(chatOptions);

// Services
builder.Services.AddScoped<IChatService>(sp =>
{
    var client = sp.GetRequiredService<IChatClient>();
    var options = sp.GetRequiredService<ChatOptions>();
    var settings = sp.GetRequiredService<AppSettings>();
    return new ChatService(client, options, settings.GetSystemPrompt());
});

builder.Services.AddScoped<IChatSessionService, ChatSessionService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
