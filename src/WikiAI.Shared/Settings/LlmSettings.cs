using WikiAI.Shared.Enums;

namespace WikiAI.Shared.Settings;

public class LlmSettings
{
    public LlmProvider DefaultProvider { get; set; } = LlmProvider.Ollama;
    public Dictionary<string, ProviderSettings> Providers { get; set; } = new();
}