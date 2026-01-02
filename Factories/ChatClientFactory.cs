using System.ClientModel;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;
using OpenAI.Chat;
using WikiAI.Console.Enums;
using WikiAI.Console.Settings;

namespace WikiAI.Console.Factories;

public static class ChatClientFactory
{
    public static IChatClient Create(LlmProvider provider, ProviderSettings settings)
    {
        return provider switch
        {
            LlmProvider.Ollama => CreateOllamaClient(settings),
            _ => CreateOpenAiClient(settings)
        };
    }

    private static IChatClient CreateOpenAiClient(ProviderSettings settings)
    {
        if (string.IsNullOrWhiteSpace(settings.BaseUrl))
            throw new ArgumentException("BaseUrl is required for this provider");

        if (string.IsNullOrWhiteSpace(settings.ApiKey))
            throw new ArgumentException("ApiKey is required for this provider");

        if (string.IsNullOrWhiteSpace(settings.Model))
            throw new ArgumentException("Model is required for this provider");

        var chatClient = new ChatClient(
            model: settings.Model,
            credential: new ApiKeyCredential(settings.ApiKey),
            options: new OpenAIClientOptions
            {
                Endpoint = new Uri(settings.BaseUrl),
            }).AsIChatClient();

        return new ChatClientBuilder(chatClient)
            .UseFunctionInvocation()
            .Build();
    }

    private static IChatClient CreateOllamaClient(ProviderSettings settings)
    {
        var baseUrl = settings.BaseUrl ?? "http://localhost:11434";

        if (string.IsNullOrWhiteSpace(settings.Model))
            throw new ArgumentException("Model is required for Ollama provider");

        var chatClient = new OllamaApiClient(
            new Uri(baseUrl),
            settings.Model);

        return ChatClientBuilderChatClientExtensions
            .AsBuilder(chatClient)
            .UseFunctionInvocation()
            .Build();
    }
}
