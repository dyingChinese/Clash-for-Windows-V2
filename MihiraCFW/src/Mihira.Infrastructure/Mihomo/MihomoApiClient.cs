using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using Mihira.Domain.Abstractions;
using Mihira.Domain.Models.Mihomo;
using Microsoft.Extensions.Logging;

namespace Mihira.Infrastructure.Mihomo;

public sealed class MihomoApiClient : IMihomoApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _http;
    private readonly ILogger<MihomoApiClient> _logger;
    private readonly string? _secret;

    public MihomoApiClient(HttpClient http, ILogger<MihomoApiClient> logger, Mihira.Domain.Models.AppSettings settings)
    {
        _http = http;
        _logger = logger;
        _secret = settings.ControllerSecret;
    }

    public async Task<VersionInfo> GetVersionAsync(CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "/version");
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<VersionInfo>(JsonOptions, ct)) ?? new VersionInfo();
    }

    public async Task<ProxiesSnapshot> GetProxiesAsync(CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "/proxies");
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<ProxiesSnapshot>(JsonOptions, ct)) ?? new ProxiesSnapshot();
    }

    public async Task SelectProxyAsync(string groupName, string proxyName, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Put, $"/proxies/{Uri.EscapeDataString(groupName)}")
        {
            Content = JsonContent.Create(new { name = proxyName })
        };
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task<ConnectionsSnapshot> GetConnectionsAsync(CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, "/connections");
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<ConnectionsSnapshot>(JsonOptions, ct)) ?? new ConnectionsSnapshot();
    }

    public async Task CloseConnectionAsync(string connectionId, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Delete, $"/connections/{Uri.EscapeDataString(connectionId)}");
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task CloseAllConnectionsAsync(CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Delete, "/connections");
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
    }

    public async Task<DelayResult> GetProxyDelayAsync(string proxyName, int timeoutMs, string testUrl, CancellationToken ct = default)
    {
        var url = $"/proxies/{Uri.EscapeDataString(proxyName)}/delay?timeout={timeoutMs}&url={Uri.EscapeDataString(testUrl)}";
        using var req = new HttpRequestMessage(HttpMethod.Get, url);
        AddAuth(req);
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
        return (await resp.Content.ReadFromJsonAsync<DelayResult>(JsonOptions, ct)) ?? new DelayResult { Delay = -1 };
    }

    public async IAsyncEnumerable<TrafficSnapshot> WatchTrafficAsync([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        await foreach (var item in WatchWebSocketAsync<TrafficSnapshot>("/traffic", ct))
            yield return item;
    }

    public async IAsyncEnumerable<LogMessage> WatchLogsAsync(LogLevelFilter level, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        // Clash logs ws: /logs?level=info
        var lv = level.ToString().ToLowerInvariant();
        await foreach (var item in WatchWebSocketAsync<LogMessage>($"/logs?level={lv}", ct))
            yield return item;
    }

    private async IAsyncEnumerable<T> WatchWebSocketAsync<T>(string pathAndQuery, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        // 将 http(s) baseAddress 转换为 ws(s)
        var baseUri = _http.BaseAddress ?? throw new InvalidOperationException("HttpClient.BaseAddress 未设置");
        var wsScheme = baseUri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase) ? "wss" : "ws";
        var wsUri = new UriBuilder(baseUri) { Scheme = wsScheme, Path = pathAndQuery.Split('?', 2)[0] };
        if (pathAndQuery.Contains('?'))
        {
            wsUri.Query = pathAndQuery.Split('?', 2)[1];
        }

        using var ws = new ClientWebSocket();
        if (!string.IsNullOrWhiteSpace(_secret))
        {
            ws.Options.SetRequestHeader("Authorization", $"Bearer {_secret}");
        }

        _logger.LogInformation("WebSocket connect: {Uri}", wsUri.Uri);
        await ws.ConnectAsync(wsUri.Uri, ct);

        var buf = new byte[16 * 1024];
        var seg = new ArraySegment<byte>(buf);

        while (!ct.IsCancellationRequested && ws.State == WebSocketState.Open)
        {
            using var ms = new MemoryStream();
            WebSocketReceiveResult? result;
            do
            {
                result = await ws.ReceiveAsync(seg, ct);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;
                ms.Write(seg.Array!, seg.Offset, result.Count);
            } while (!result.EndOfMessage);

            if (result?.MessageType == WebSocketMessageType.Close)
                break;

            var json = Encoding.UTF8.GetString(ms.ToArray());
            if (string.IsNullOrWhiteSpace(json))
                continue;

            T? obj;
            try
            {
                obj = JsonSerializer.Deserialize<T>(json, JsonOptions);
            }
            catch (Exception ex)
            {
                _logger.LogDebug(ex, "WS payload deserialize failed: {Json}", json);
                continue;
            }

            if (obj is not null)
                yield return obj;
        }

        try
        {
            if (ws.State == WebSocketState.Open)
                await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "closing", CancellationToken.None);
        }
        catch { }
    }

    private void AddAuth(HttpRequestMessage req)
    {
        if (!string.IsNullOrWhiteSpace(_secret))
            req.Headers.TryAddWithoutValidation("Authorization", $"Bearer {_secret}");
    }
}
