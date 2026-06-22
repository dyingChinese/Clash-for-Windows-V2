using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Mihira.Application;
using Mihira.Application.Services;
using Mihira.Domain.Models;
using Mihira.Infrastructure;
using Mihira.Infrastructure.Persistence;
using System.Text.Json;
using WinFormsApp = System.Windows.Forms.Application;

namespace Mihira.UI;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        AppPaths.EnsureDirectories();
        var bootstrapConfig = LoadBootstrapConfig();

        var services = new ServiceCollection();
        services.AddLogging(b =>
        {
            b.ClearProviders();
            b.AddConsole();
            b.SetMinimumLevel(LogLevel.Information);
        });

        services.AddMihiraInfrastructure(bootstrapConfig.Settings);
        services.AddMihiraApplication();

        using var sp = services.BuildServiceProvider();
        var runtime = sp.GetRequiredService<AppRuntime>();
        runtime.InitializeAsync().GetAwaiter().GetResult();

        using var mainForm = new UI.MainForm(runtime, sp.GetRequiredService<ILogger<MainForm>>());
        WinFormsApp.Run(mainForm);

        // 退出时尽最大努力清理系统代理（防止残留导致断网）
        try { runtime.ToggleSystemProxyAsync(false).GetAwaiter().GetResult(); } catch { /* ignore */ }
    }

    private static AppConfig LoadBootstrapConfig()
    {
        try
        {
            if (!File.Exists(AppPaths.AppConfigPath))
                return new AppConfig();

            var json = File.ReadAllText(AppPaths.AppConfigPath);
            return JsonSerializer.Deserialize<AppConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new AppConfig();
        }
        catch
        {
            return new AppConfig();
        }
    }
}
