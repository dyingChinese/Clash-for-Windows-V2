using Mihira.Domain.Models.Mihomo;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Mihira.Domain.Abstractions;

/// <summary>
/// Mihomo（Clash Meta）External Controller API 客户端抽象。
/// 说明：
/// 1) 所有业务数据必须来自 API（含 WebSocket），禁止从 stdout 解析。
/// 2) BaseAddress 通常为 http://127.0.0.1:9090 ，如启用 secret 需要额外 Header。
/// </summary>
public interface IMihomoApiClient
{
    Task<VersionInfo> GetVersionAsync(CancellationToken ct = default);

    /// <summary>
    /// 获取代理/策略组结构（/proxies）。
    /// </summary>
    Task<ProxiesSnapshot> GetProxiesAsync(CancellationToken ct = default);

    /// <summary>
    /// 切换策略组选择（PUT /proxies/{group} { name: "xxx" }）。
    /// </summary>
    Task SelectProxyAsync(string groupName, string proxyName, CancellationToken ct = default);

    /// <summary>
    /// 获取连接列表（/connections）。
    /// </summary>
    Task<ConnectionsSnapshot> GetConnectionsAsync(CancellationToken ct = default);

    /// <summary>
    /// 关闭单连接（DELETE /connections/{id}）。
    /// </summary>
    Task CloseConnectionAsync(string connectionId, CancellationToken ct = default);

    /// <summary>
    /// 关闭全部连接（DELETE /connections）。
    /// </summary>
    Task CloseAllConnectionsAsync(CancellationToken ct = default);

    /// <summary>
    /// WebSocket：实时流量（/traffic）。
    /// </summary>
    IAsyncEnumerable<TrafficSnapshot> WatchTrafficAsync(CancellationToken ct = default);

    /// <summary>
    /// WebSocket：实时日志（/logs）。
    /// </summary>
    IAsyncEnumerable<LogMessage> WatchLogsAsync(LogLevelFilter level, CancellationToken ct = default);

    /// <summary>
    /// 触发单节点测速（Clash API 通常为 GET /proxies/{name}/delay?timeout=xxx&url=xxx）。
    /// </summary>
    Task<DelayResult> GetProxyDelayAsync(string proxyName, int timeoutMs, string testUrl, CancellationToken ct = default);
}

