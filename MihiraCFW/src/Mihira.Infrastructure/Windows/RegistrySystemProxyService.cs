using Microsoft.Win32;
using Mihira.Domain.Abstractions;
using Mihira.Domain.Models;

namespace Mihira.Infrastructure.Windows;

/// <summary>
/// Windows Internet Settings 代理开关（对齐 CFW 行为：修改 HKCU 注册表）。
/// </summary>
public sealed class RegistrySystemProxyService : ISystemProxyService
{
    private const string InternetSettingsKey = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";

    public Task<SystemProxyState> GetStateAsync(CancellationToken ct = default)
    {
        using var key = Registry.CurrentUser.OpenSubKey(InternetSettingsKey, writable: false);
        if (key is null)
            return Task.FromResult(new SystemProxyState());

        var enabled = Convert.ToInt32(key.GetValue("ProxyEnable", 0)) == 1;
        return Task.FromResult(new SystemProxyState
        {
            Enabled = enabled,
            ProxyServer = key.GetValue("ProxyServer") as string,
            ProxyOverride = key.GetValue("ProxyOverride") as string
        });
    }

    public Task EnableAsync(SystemProxySettings settings, CancellationToken ct = default)
    {
        // 兼容 IE/WinHTTP 常见写法：ProxyServer = "http=127.0.0.1:7890;https=127.0.0.1:7890;socks=127.0.0.1:7891"
        var proxy = BuildProxyServer(settings);
        using var key = Registry.CurrentUser.OpenSubKey(InternetSettingsKey, writable: true)
            ?? throw new InvalidOperationException("无法打开 Internet Settings 注册表项");

        key.SetValue("ProxyEnable", 1, RegistryValueKind.DWord);
        key.SetValue("ProxyServer", proxy, RegistryValueKind.String);
        if (!string.IsNullOrWhiteSpace(settings.ProxyOverride))
            key.SetValue("ProxyOverride", settings.ProxyOverride, RegistryValueKind.String);

        // 让系统立即生效（这里不引入额外库；实际产品可 P/Invoke InternetSetOption 通知刷新）
        return Task.CompletedTask;
    }

    public Task DisableAsync(CancellationToken ct = default)
    {
        using var key = Registry.CurrentUser.OpenSubKey(InternetSettingsKey, writable: true)
            ?? throw new InvalidOperationException("无法打开 Internet Settings 注册表项");

        key.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
        key.DeleteValue("ProxyServer", throwOnMissingValue: false);
        return Task.CompletedTask;
    }

    private static string BuildProxyServer(SystemProxySettings s)
    {
        // CFW 默认使用 mixed-port，同一端口同时支持 http/https
        var http = s.HttpProxy;
        var list = new List<string>
        {
            $"http={http}",
            $"https={http}"
        };
        if (!string.IsNullOrWhiteSpace(s.SocksProxy))
            list.Add($"socks={s.SocksProxy}");
        return string.Join(";", list);
    }
}

