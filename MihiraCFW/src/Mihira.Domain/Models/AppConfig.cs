using System;
using System.Collections.Generic;

namespace Mihira.Domain.Models;

/// <summary>
/// 软件本地持久化配置（JSON）。
/// 对齐 CFW：订阅列表、窗口布局、偏好设置等都落地到一个或多个 json 文件。
/// </summary>
public sealed class AppConfig
{
    public AppSettings Settings { get; set; } = new();

    public List<SubscriptionItem> Subscriptions { get; set; } = new();

    public WindowLayout Layout { get; set; } = new();
}

public sealed class AppSettings
{
    public string Language { get; set; } = "zh-CN";

    public bool DarkTheme { get; set; } = true;

    /// <summary>
    /// External Controller（REST/WS）端口。
    /// </summary>
    public int ControllerPort { get; set; } = 9090;

    public string? ControllerSecret { get; set; }

    public int MixedPort { get; set; } = 7890;
    public int SocksPort { get; set; } = 7891;
    public int HttpPort { get; set; } = 7892;

    public string Mode { get; set; } = "rule"; // global / rule / direct

    public bool SystemProxyEnabled { get; set; }

    public bool AutoStart { get; set; }

    public string? LastSelectedNav { get; set; } = "home";
}

public sealed class SubscriptionItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");

    public string Name { get; set; } = "New Subscription";

    public string Url { get; set; } = string.Empty;

    public bool Enabled { get; set; } = true;

    public DateTimeOffset? LastUpdatedAt { get; set; }

    public SubscriptionTraffic? Traffic { get; set; }

    /// <summary>
    /// Basic Auth 用户名（可选）。
    /// </summary>
    public string? Username { get; set; }

    /// <summary>
    /// Basic Auth 密码（可选）。实际产品建议用 DPAPI 加密后存储。
    /// </summary>
    public string? Password { get; set; }
}

public sealed class SubscriptionTraffic
{
    public long? UploadBytes { get; set; }
    public long? DownloadBytes { get; set; }
    public long? TotalBytes { get; set; }
    public DateTimeOffset? ExpireAt { get; set; }
}

public sealed class WindowLayout
{
    public int X { get; set; } = 100;
    public int Y { get; set; } = 80;
    public int Width { get; set; } = 1100;
    public int Height { get; set; } = 720;

    public bool Maximized { get; set; }
}

public sealed class SystemProxySettings
{
    public string HttpProxy { get; set; } = "127.0.0.1:7890";
    public string? SocksProxy { get; set; } = "127.0.0.1:7891";
    public string? ProxyOverride { get; set; } = "<local>";
}

public sealed class SystemProxyState
{
    public bool Enabled { get; set; }
    public string? ProxyServer { get; set; }
    public string? ProxyOverride { get; set; }
}

