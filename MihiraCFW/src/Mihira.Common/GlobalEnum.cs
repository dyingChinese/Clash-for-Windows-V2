using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Mihira.Common;
public enum KernelType
{
    Mihomo,
    ClashMeta,
    SingBox,
    Clash,
    ClashPremium
}

public enum SystemPlatform
{
    Windows,
    Linux,
    Darwin,
    Harmony
}

public enum CpuArch
{
    Amd64,
    Arm64,
    X86,
    X64,
    X86_64
}


public static class Application
{
    public const string ProductId = "top.exdragon.mihira";

    public const string ProductName = "Mihira";

    public const string DisplayProductName = "Mihira";

    public const string VersionId = "v1.0.0";

    public const string VersionName = "v1.0.0";

    public const string DisplayVersionName = "杜木兹";
    public static string AppRoot => AppContext.BaseDirectory;

    public static KernelType CurKernel = KernelType.Mihomo;


    #region 系统/架构信息获取方法
    /// <summary>
    /// 获取当前操作系统标识：win / linux / macos
    /// </summary>
    public static string GetOsPlatform()
    {
        if (PlatformHelper.IsOSPlatform(OSPlatform.Windows))
            return "win";
        if (PlatformHelper.IsOSPlatform(OSPlatform.Linux))
            return "linux";
        if (PlatformHelper.IsOSPlatform(OSPlatform.OSX))
            return "macos";
        if (PlatformHelper.IsOSPlatform(OSPlatform.Harmony))
            return "harmony";
        return "unknown";
    }

    /// <summary>
    /// 获取CPU架构标识：x64 / arm64 / x86
    /// </summary>
    public static string GetCpuArch()
    {
        return RuntimeInformation.ProcessArchitecture switch
        {
            Architecture.X86 => "x86",
            Architecture.X64 => "x64",
            Architecture.Arm => "arm",
            Architecture.Arm64 => "arm64",
            Architecture.Wasm => "wsam",
            Architecture.S390x => "s390x",
            Architecture.LoongArch64 => "LArch64",
            Architecture.Armv6 => "armv6",
            Architecture.Ppc64le => "ppc64le",
            _ => "unknown"
        };
    }

    /// <summary>
    /// 获取系统位数：64 / 32
    /// </summary>
    public static int GetSystemBit()
    {
        return Environment.Is64BitOperatingSystem ? 64 : 32;
    }

    /// <summary>
    /// 获取系统内核
    /// </summary>
    public static string GetCurrKernel()
    {
        return Application.CurKernel switch
        {
            KernelType.Clash => "clash",
            KernelType.ClashPremium => "clash-premium",
            KernelType.ClashMeta => "clash-meta",
            KernelType.SingBox => "singbox",
            _ => "mihomo"
        };

    }

    /// <summary>
    /// 聚合获取内核可执行文件名，格式：{Kernel}-{os}-{arch}.exe
    /// Windows下带.exe后缀，Linux/macOS无后缀
    /// </summary>
    public static string GetKernelExeFileName()
    {
        string os = GetOsPlatform();
        string arch = GetCpuArch();
        string kernel = GetCurrKernel();
        string baseName = $"{kernel}-{os}-{arch}";

        // Windows系统追加exe后缀
        return os == "win" ? $"{baseName}.exe" : baseName;
    }
    #endregion
}

public static class AppPaths
{
    public static string DataRoot => Path.Combine(AppContext.BaseDirectory, "data");

    public static string CacheRoot => Path.Combine(DataRoot, "cache");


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
    public static string KernelRoot => Path.Combine(DataRoot, "kernels");

    public static string AppConfigPath => Path.Combine(DataRoot, "appsettings.json");

    public static string SubscriptionsRoot => Path.Combine(DataRoot, "subscriptions");

    public static string CurrentExePath => Path.Combine(DataRoot,  Application.CurKernel.ToString(), Application.GetKernelExeFileName());

    public static void EnsureDirectories()
    {
        Directory.CreateDirectory(DataRoot);
        Directory.CreateDirectory(CacheRoot);
        Directory.CreateDirectory(KernelRoot);
        Directory.CreateDirectory(SubscriptionsRoot);
    }
}