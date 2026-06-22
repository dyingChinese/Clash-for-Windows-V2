using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Mihira.Domain.Models.Mihomo;

public enum LogLevelFilter
{
    Debug,
    Info,
    Warning,
    Error,
    Silent
}

public sealed class VersionInfo
{
    [JsonPropertyName("version")]
    public string Version { get; set; } = string.Empty;
}

public sealed class TrafficSnapshot
{
    [JsonPropertyName("up")]
    public long Up { get; set; }

    [JsonPropertyName("down")]
    public long Down { get; set; }
}

public sealed class LogMessage
{
    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("payload")]
    public string Payload { get; set; } = string.Empty;
}

public sealed class DelayResult
{
    [JsonPropertyName("delay")]
    public int Delay { get; set; }
}

public sealed class ProxiesSnapshot
{
    [JsonPropertyName("proxies")]
    public Dictionary<string, ProxyItem> Proxies { get; set; } = new();
}

public sealed class ProxyItem
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty; // Selector / URLTest / Fallback / LoadBalance / Vmess / ...

    [JsonPropertyName("now")]
    public string? Now { get; set; }

    [JsonPropertyName("all")]
    public List<string>? All { get; set; }

    [JsonPropertyName("history")]
    public List<ProxyHistory>? History { get; set; }
}

public sealed class ProxyHistory
{
    [JsonPropertyName("time")]
    public DateTimeOffset Time { get; set; }

    [JsonPropertyName("delay")]
    public int Delay { get; set; }
}

public sealed class ConnectionsSnapshot
{
    [JsonPropertyName("downloadTotal")]
    public long DownloadTotal { get; set; }

    [JsonPropertyName("uploadTotal")]
    public long UploadTotal { get; set; }

    [JsonPropertyName("connections")]
    public List<ConnectionItem> Connections { get; set; } = new();
}

public sealed class ConnectionItem
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("metadata")]
    public ConnectionMeta Metadata { get; set; } = new();

    [JsonPropertyName("upload")]
    public long Upload { get; set; }

    [JsonPropertyName("download")]
    public long Download { get; set; }

    [JsonPropertyName("start")]
    public DateTimeOffset Start { get; set; }

    [JsonPropertyName("chains")]
    public List<string> Chains { get; set; } = new();
}

public sealed class ConnectionMeta
{
    [JsonPropertyName("network")]
    public string? Network { get; set; }

    [JsonPropertyName("type")]
    public string? Type { get; set; }

    [JsonPropertyName("sourceIP")]
    public string? SourceIP { get; set; }

    [JsonPropertyName("destinationIP")]
    public string? DestinationIP { get; set; }

    [JsonPropertyName("host")]
    public string? Host { get; set; }

    [JsonPropertyName("destinationPort")]
    public int DestinationPort { get; set; }
}

