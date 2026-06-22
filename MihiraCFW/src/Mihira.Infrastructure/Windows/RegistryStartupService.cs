using Microsoft.Win32;
using Mihira.Domain.Abstractions;

namespace Mihira.Infrastructure.Windows;

/// <summary>
/// 开机自启（HKCU\Software\Microsoft\Windows\CurrentVersion\Run）。
/// </summary>
public sealed class RegistryStartupService : IStartupService
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";

    public Task<bool> IsEnabledAsync(CancellationToken ct = default)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: false);
        var val = key?.GetValue(AppNamePlaceholder) as string;
        return Task.FromResult(!string.IsNullOrWhiteSpace(val));
    }

    private static string AppNamePlaceholder => "MihiraCFW";

    public Task EnableAsync(string appName, string exePath, string args, CancellationToken ct = default)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true)
            ?? throw new InvalidOperationException("无法打开 Run 注册表项");

        var value = $"\"{exePath}\" {args}".Trim();
        key.SetValue(appName, value, RegistryValueKind.String);
        return Task.CompletedTask;
    }

    public Task DisableAsync(string appName, CancellationToken ct = default)
    {
        using var key = Registry.CurrentUser.OpenSubKey(RunKey, writable: true)
            ?? throw new InvalidOperationException("无法打开 Run 注册表项");

        key.DeleteValue(appName, throwOnMissingValue: false);
        return Task.CompletedTask;
    }
}

