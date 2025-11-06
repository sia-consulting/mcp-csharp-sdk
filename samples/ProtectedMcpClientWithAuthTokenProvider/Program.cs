using Azure.Core;
using Azure.Identity;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Authentication;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

var serverUrl = "http://localhost:7071/";

Console.WriteLine("Protected MCP Client");
Console.WriteLine($"Connecting to weather server at {serverUrl}...");
Console.WriteLine();

// We can customize a shared HttpClient with a custom handler if desired
var sharedHandler = new SocketsHttpHandler
{
    PooledConnectionLifetime = TimeSpan.FromMinutes(2),
    PooledConnectionIdleTimeout = TimeSpan.FromMinutes(1)
};
var httpClient = new HttpClient(sharedHandler);

var consoleLoggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddConsole();
});

var transport = new HttpClientTransport(new()
{
    Endpoint = new Uri(serverUrl),
    Name = "Secure Weather Client",
    OAuth = new()
    {
        TokenProvider = new CustomTokenProdiver(),
        RedirectUri = new Uri("http://none.null"),
    }
}, httpClient, consoleLoggerFactory);

var client = await McpClient.CreateAsync(transport, loggerFactory: consoleLoggerFactory);

var tools = await client.ListToolsAsync();
if (tools.Count == 0)
{
    Console.WriteLine("No tools available on the server.");
    return;
}

Console.WriteLine($"Found {tools.Count} tools on the server.");
Console.WriteLine();

if (tools.Any(t => t.Name == "get_alerts"))
{
    Console.WriteLine("Calling get_alerts tool...");

    var result = await client.CallToolAsync(
        "get_alerts",
        new Dictionary<string, object?> { { "state", "WA" } }
    );

    Console.WriteLine("Result: " + ((TextContentBlock)result.Content[0]).Text);
    Console.WriteLine();
}

public class CustomTokenProdiver : AuthorizationTokenProvider
{
    private readonly TokenCredential _tokenCredential = new DefaultAzureCredential();
    public override async Task<TokenContainer?> GetToken(string[] scopes, CancellationToken cancellationToken)
    {
        var t = await _tokenCredential.GetTokenAsync(new TokenRequestContext(scopes), cancellationToken).ConfigureAwait(false);
        return new()
        {
            AccessToken = t.Token,
            TokenType = t.TokenType,
            ExpiresIn = (int)(t.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds,
            ObtainedAt = DateTimeOffset.UtcNow,
            ExtExpiresIn = (int)(t.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds,
            Scope = string.Join(" ", [""])
        };
    }

    public override async Task<TokenContainer?> RefreshToken(TokenContainer token, string[] scopes, CancellationToken cancellationToken)
    {
        var t = await _tokenCredential.GetTokenAsync(new TokenRequestContext(scopes), cancellationToken).ConfigureAwait(false);
        return new()
        {
            AccessToken = t.Token,
            TokenType = t.TokenType,
            ExpiresIn = (int)(t.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds,
            ObtainedAt = DateTimeOffset.UtcNow,
            ExtExpiresIn = (int)(t.ExpiresOn - DateTimeOffset.UtcNow).TotalSeconds,
            Scope = string.Join(" ", [""])
        };
    }
}