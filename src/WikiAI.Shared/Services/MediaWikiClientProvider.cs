using ModelContextProtocol.Client;

namespace WikiAI.Shared.Services;

public class MediaWikiClientProvider : IMediaWikiClientProvider
{
    public async Task<McpClient> CreateClientAsync(string wikiBaseUrl, CancellationToken cancellationToken = default)
    {
        return await McpClient.CreateAsync(
            new StdioClientTransport(new StdioClientTransportOptions
            {
                Name = "MediaWiki",
                Command = "uvx",
                Arguments = ["mediawiki-mcp-server", "--base-url", wikiBaseUrl]
            }),
            cancellationToken: cancellationToken);
    }
}
