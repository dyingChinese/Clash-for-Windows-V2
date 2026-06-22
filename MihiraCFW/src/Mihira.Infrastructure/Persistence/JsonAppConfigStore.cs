using System.Text.Json;
using Mihira.Domain.Abstractions;
using Mihira.Domain.Models;
using Microsoft.Extensions.Logging;

namespace Mihira.Infrastructure.Persistence;

public sealed class JsonAppConfigStore : IAppConfigStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true
    };

    private readonly ILogger<JsonAppConfigStore> _logger;

    public JsonAppConfigStore(ILogger<JsonAppConfigStore> logger)
    {
        _logger = logger;
        ConfigPath = AppPaths.AppConfigPath;
    }

    public string ConfigPath { get; }

    public async Task<AppConfig> LoadAsync(CancellationToken ct = default)
    {
        AppPaths.EnsureDirectories();
        if (!File.Exists(ConfigPath))
            return new AppConfig();

        try
        {
            var json = await File.ReadAllTextAsync(ConfigPath, ct);
            return JsonSerializer.Deserialize<AppConfig>(json, JsonOptions) ?? new AppConfig();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "读取本地配置失败，将使用默认配置");
            return new AppConfig();
        }
    }

    public async Task SaveAsync(AppConfig config, CancellationToken ct = default)
    {
        AppPaths.EnsureDirectories();
        var json = JsonSerializer.Serialize(config, JsonOptions);
        await File.WriteAllTextAsync(ConfigPath, json, ct);
    }
}

