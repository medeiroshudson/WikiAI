using WikiAI.Console.Enums;

namespace WikiAI.Console.Settings;

public class AppSettings
{
    public string AssistantName { get; set; } = "Assistant";
    public string WikiBaseUrl { get; set; } = string.Empty;
    public LlmSettings Llm { get; set; } = new();
}

public class LlmSettings
{
    public LlmProvider DefaultProvider { get; set; } = LlmProvider.Ollama;
    public Dictionary<string, ProviderSettings> Providers { get; set; } = new();
}

public class ProviderSettings
{
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
    public string Model { get; set; } = string.Empty;
}
