namespace WikiAI.Shared.Settings;

public class ProviderSettings
{
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
    public string Model { get; set; } = string.Empty;
}