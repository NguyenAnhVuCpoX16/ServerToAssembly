using System.Text.Json;

namespace ServerToAssembly.Services;

public class WasmAssetManifestService(ILogger<WasmAssetManifestService> logger)
{
    private IReadOnlyList<string>? _cachedUrls;

    public async Task<IReadOnlyList<string>> GetAssetUrlsAsync(CancellationToken cancellationToken = default)
    {
        if (_cachedUrls is not null)
        {
            return _cachedUrls;
        }

        var manifestPath = Path.Combine(AppContext.BaseDirectory, "ServerToAssembly.Client.staticwebassets.endpoints.json");
        if (!File.Exists(manifestPath))
        {
            logger.LogWarning("WASM asset manifest not found at {Path}", manifestPath);
            return [];
        }

        await using var stream = File.OpenRead(manifestPath);
        using var document = await JsonDocument.ParseAsync(stream, cancellationToken: cancellationToken);

        var urls = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (document.RootElement.TryGetProperty("Endpoints", out var endpoints))
        {
            foreach (var endpoint in endpoints.EnumerateArray())
            {
                if (!endpoint.TryGetProperty("Route", out var routeElement))
                {
                    continue;
                }

                var route = routeElement.GetString();
                if (string.IsNullOrEmpty(route) || !route.StartsWith("_framework/", StringComparison.Ordinal))
                {
                    continue;
                }

                urls.Add("/" + route);
            }
        }

        _cachedUrls = urls.OrderBy(u => u, StringComparer.Ordinal).ToArray();
        return _cachedUrls;
    }
}
