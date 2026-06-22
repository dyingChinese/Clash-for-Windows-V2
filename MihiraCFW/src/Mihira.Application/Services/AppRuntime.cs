using Mihira.Domain.Abstractions;
using Mihira.Domain.Models;
using Mihira.Domain.Models.Mihomo;
using Microsoft.Extensions.Logging;

namespace Mihira.Application.Services;

/// <summary>
/// 应用运行时编排层：把 UI 事件转换为对基础设施的调用，并把内核状态/流量/日志变成 UI 可订阅的事件流。
/// </summary>
public sealed class AppRuntime : IAsyncDisposable
{
    private readonly ICoreProcessManager _process;
    private readonly IMihomoApiClient _api;
    private readonly ISystemProxyService _systemProxy;
    private readonly IStartupService _startup;
    private readonly IAppConfigStore _configStore;
    private readonly ILogger<AppRuntime> _logger;

    private CancellationTokenSource? _watchCts;

    public AppRuntime(
        ICoreProcessManager process,
        IMihomoApiClient api,
        ISystemProxyService systemProxy,
        IStartupService startup,
        IAppConfigStore configStore,
        ILogger<AppRuntime> logger)
    {
        _process = process;
        _api = api;
        _systemProxy = systemProxy;
        _startup = startup;
        _configStore = configStore;
        _logger = logger;
        _process.Exited += OnMihomoExited;
    }

    public AppConfig Config { get; private set; } = new();

    public bool KernelRunning => _process.IsRunning;

    public event EventHandler? KernelStateChanged;
    public event EventHandler<TrafficSnapshot>? TrafficUpdated;
    public event EventHandler<LogMessage>? LogReceived;
    public event EventHandler<string>? UserNotify; // UI 用弹窗展示

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        Config = await _configStore.LoadAsync(ct);
    }

    public async Task StartKernelAsync(CancellationToken ct = default)
    {
        try
        {
            await _process.StartAsync(ct);
            KernelStateChanged?.Invoke(this, EventArgs.Empty);
            StartWatchers();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "启动 mihomo 失败");
            UserNotify?.Invoke(this, $"启动内核失败：{ex.Message}");
        }
    }

    public async Task StopKernelAsync(CancellationToken ct = default)
    {
        try
        {
            await _process.StopAsync(ct);
            KernelStateChanged?.Invoke(this, EventArgs.Empty);
            StopWatchers();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "停止 mihomo 失败");
            UserNotify?.Invoke(this, $"停止内核失败：{ex.Message}");
        }
    }

    public async Task RestartKernelAsync(CancellationToken ct = default)
    {
        try
        {
            await _process.RestartAsync(ct);
            KernelStateChanged?.Invoke(this, EventArgs.Empty);
            StopWatchers();
            StartWatchers();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重启 mihomo 失败");
            UserNotify?.Invoke(this, $"重启内核失败：{ex.Message}");
        }
    }

    public async Task ToggleSystemProxyAsync(bool enabled, CancellationToken ct = default)
    {
        try
        {
            if (enabled)
            {
                await _systemProxy.EnableAsync(new SystemProxySettings
                {
                    HttpProxy = $"127.0.0.1:{Config.Settings.MixedPort}",
                    SocksProxy = $"127.0.0.1:{Config.Settings.SocksPort}",
                    ProxyOverride = "<local>"
                }, ct);
            }
            else
            {
                await _systemProxy.DisableAsync(ct);
            }

            Config.Settings.SystemProxyEnabled = enabled;
            await _configStore.SaveAsync(Config, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "系统代理切换失败");
            UserNotify?.Invoke(this, $"系统代理切换失败：{ex.Message}");
        }
    }

    public async Task ToggleAutoStartAsync(bool enabled, string appName, string exePath, string args, CancellationToken ct = default)
    {
        try
        {
            if (enabled)
                await _startup.EnableAsync(appName, exePath, args, ct);
            else
                await _startup.DisableAsync(appName, ct);

            Config.Settings.AutoStart = enabled;
            await _configStore.SaveAsync(Config, ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "开机自启设置失败");
            UserNotify?.Invoke(this, $"开机自启设置失败：{ex.Message}");
        }
    }

    public async Task SaveLayoutAsync(WindowLayout layout, CancellationToken ct = default)
    {
        Config.Layout = layout;
        await _configStore.SaveAsync(Config, ct);
    }

    private void StartWatchers()
    {
        _watchCts?.Cancel();
        _watchCts = new CancellationTokenSource();
        var ct = _watchCts.Token;

        _ = Task.Run(async () =>
        {
            try
            {
                await foreach (var t in _api.WatchTrafficAsync(ct))
                    TrafficUpdated?.Invoke(this, t);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Traffic watcher stopped unexpectedly");
            }
        }, ct);

        _ = Task.Run(async () =>
        {
            try
            {
                await foreach (var l in _api.WatchLogsAsync(LogLevelFilter.Info, ct))
                    LogReceived?.Invoke(this, l);
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Logs watcher stopped unexpectedly");
            }
        }, ct);
    }

    private void StopWatchers()
    {
        _watchCts?.Cancel();
        _watchCts?.Dispose();
        _watchCts = null;
    }

    private async void OnMihomoExited(object? sender, CoreProcessExitedEventArgs e)
    {
        KernelStateChanged?.Invoke(this, EventArgs.Empty);
        StopWatchers();

        if (!e.Expected)
        {
            UserNotify?.Invoke(this, "内核异常退出，正在尝试自动重启…");
            try
            {
                await RestartKernelAsync();
            }
            catch
            {
                // RestartKernelAsync 自己会通知
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        _process.Exited -= OnMihomoExited;
        StopWatchers();
        await _process.DisposeAsync();
    }
}

