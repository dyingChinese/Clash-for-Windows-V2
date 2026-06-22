using System.Reflection;

namespace Mihira.Infrastructure.Persistence;

public static class AppPaths
{
    public const string ProductId = "top.exdragon.mihira";

    public const string ProductName = "Mihira";

    public const string DisplayProductName = "Mihira";

    public static string AppDataRoot => Path.Combine(AppContext.BaseDirectory, ProductName);

    public static string CacheRoot => Path.Combine(AppDataRoot, "cache");


    /// <summary>
    ///  ├─ mihomo/
    ///│  ├─ win/
    ///│  │  ├─ amd64/
    ///│  │  │  ├─ mihomo.exe
    ///│  │  │  ├─ config.yaml
    ///│  │  │  ├─ cache/
    ///│  │  │  └─ logs/
    ///│  │  └─ arm64/
    ///│  │     └─ mihomo.exe
    /// </summary>
    public static string KernelRoot => Path.Combine(AppDataRoot, "kernels");

    public static string AppConfigPath => Path.Combine(AppDataRoot, "appsettings.json");

    public static string SubscriptionsRoot => Path.Combine(AppDataRoot, "subscriptions");

    public static string CurrentExePath =>
        Assembly.GetEntryAssembly()?.Location ?? Environment.ProcessPath ?? "mihira.exe";

    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(AppDataRoot);
        Directory.CreateDirectory(CacheRoot);
        Directory.CreateDirectory(KernelRoot);
        Directory.CreateDirectory(SubscriptionsRoot);
    }
}

