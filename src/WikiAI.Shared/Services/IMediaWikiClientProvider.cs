using ModelContextProtocol.Client;

namespace WikiAI.Shared.Services;

public interface IMediaWikiClientProvider
{
    Task<McpClient> CreateClientAsync(string wikiBaseUrl, CancellationToken cancellationToken = default);
}
