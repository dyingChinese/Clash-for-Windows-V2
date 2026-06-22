using System.Net.Http.Headers;
using Mihira.Domain.Models;
using Microsoft.Extensions.Logging;

namespace Mihira.Application.UseCases;

/// <summary>
/// 订阅更新用例：拉取订阅、解析流量信息、落盘、触发配置重载。
/// 这里给出可运行的骨架；具体“订阅转 clash yaml”的逻辑通常交给外部转换器或直接让订阅内容成为 mihomo 的 providers。
/// </summary>
public sealed class UpdateSubscriptionsUseCase
{
    private readonly HttpClient _http;
    private readonly ILogger<UpdateSubscriptionsUseCase> _logger;

    public UpdateSubscriptionsUseCase(HttpClient http, ILogger<UpdateSubscriptionsUseCase> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<(string content, SubscriptionTraffic? traffic)> FetchAsync(SubscriptionItem sub, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, sub.Url);
        if (!string.IsNullOrWhiteSpace(sub.Username) && sub.Password is not null)
        {
            var raw = System.Text.Encoding.UTF8.GetBytes($"{sub.Username}:{sub.Password}");
            req.Headers.Authorization = new AuthenticationHeaderValue("Basic", Convert.ToBase64String(raw));
        }

        using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
        resp.EnsureSuccessStatusCode();

        var traffic = ParseSubscriptionUserInfo(resp);
        var content = await resp.Content.ReadAsStringAsync(ct);
        return (content, traffic);
    }

    private SubscriptionTraffic? ParseSubscriptionUserInfo(HttpResponseMessage resp)
    {
        // 常见订阅会在 header 里带：subscription-userinfo: upload=..; download=..; total=..; expire=..
        if (!resp.Headers.TryGetValues("subscription-userinfo", out var values))
            return null;

        var raw = values.FirstOrDefault();
        if (string.IsNullOrWhiteSpace(raw))
            return null;

        try
        {
            var dict = raw.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(p => p.Split('=', 2, StringSplitOptions.TrimEntries))
                .Where(a => a.Length == 2)
                .ToDictionary(a => a[0], a => a[1], StringComparer.OrdinalIgnoreCase);

            return new SubscriptionTraffic
            {
                UploadBytes = dict.TryGetValue("upload", out var u) && long.TryParse(u, out var ul) ? ul : null,
                DownloadBytes = dict.TryGetValue("download", out var d) && long.TryParse(d, out var dl) ? dl : null,
                TotalBytes = dict.TryGetValue("total", out var t) && long.TryParse(t, out var tl) ? tl : null,
                ExpireAt = dict.TryGetValue("expire", out var e) && long.TryParse(e, out var el)
                    ? DateTimeOffset.FromUnixTimeSeconds(el)
                    : null
            };
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "解析订阅流量信息失败");
            return null;
        }
    }
}

