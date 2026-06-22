using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Mihira.Common;

/// <summary>
/// 操作系统信息实体，承载 /etc/os-release 全部解析数据
/// </summary>
public class OSPlatform
{
    #region 基础内置属性

    /// <summary>
    /// 系统短ID
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// 系统全称
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 系统版本号
    /// </summary>
    public string Version { get; set; } = string.Empty;

    /// <summary>
    /// 版本友好名称
    /// </summary>
    public string VersionCodename { get; set; } = string.Empty;

    /// <summary>
    /// 发行商
    /// </summary>
    public string PrettyName { get; set; } = string.Empty;

    /// <summary>
    /// 原始全部键值对缓存
    /// </summary>
    public IReadOnlyDictionary<string, string> RawData { get; set; } = new Dictionary<string, string>();
    #endregion

    #region 内置静态平台实例
    public static OSPlatform FreeBSD { get; } = Create("FREEBSD");
    public static OSPlatform Linux { get; } = Create("LINUX");
    public static OSPlatform OSX { get; } = Create("OSX");
    public static OSPlatform Windows { get; } = Create("WINDOWS");
    public static OSPlatform Harmony { get; } = Create("HARMONY");
    #endregion

    public OSPlatform() { }
    // 私有构造，仅允许通过 Create 创建实例
    private OSPlatform(string name)
    {
        this.Name = name;
    }



    /// <summary>
    /// 创建自定义操作系统平台标识
    /// </summary>
    /// <param name="osPlatform">平台名称，非空</param>
    /// <returns>OSPlatform 实例</returns>
    /// <exception cref="ArgumentNullException">osPlatform 为 null</exception>
    /// <exception cref="ArgumentException">osPlatform 为空字符串</exception>
    public static OSPlatform Create(string osPlatform)
    {
        if (osPlatform == null)
            throw new ArgumentNullException(nameof(osPlatform));
        if (string.IsNullOrWhiteSpace(osPlatform))
            throw new ArgumentException("Operating system platform names cannot be empty or whitespace characters", nameof(osPlatform));

        return new OSPlatform(osPlatform.ToUpperInvariant());
    }


    #region 相等判断
    // 1. 同类型对比
    public bool Equals(OSPlatform? other)
    {
        if (other == null)
            return false;
        return string.Equals(this.Name, other.Name, StringComparison.Ordinal);
    }

    // 2. 自定义OSPlatform 与系统原生OSPlatform 对比
    public bool Equals(System.Runtime.InteropServices.OSPlatform systemPlatform)
    {
        string sysName = systemPlatform.ToString().ToUpperInvariant();
        return string.Equals(this.Name, sysName, StringComparison.Ordinal);
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        if (obj is OSPlatform selfPlatform)
            return Equals(selfPlatform);

        if (obj is System.Runtime.InteropServices.OSPlatform sysPlatform)
            return Equals(sysPlatform);

        return false;
    }

    public override int GetHashCode()
    {
        return this.Name.GetHashCode(StringComparison.Ordinal);
    }

    public override string ToString()
    {
        return this.Name;
    }

    public string ToShortString()
    {
        return this.Id;
    }



    #endregion

    #region 与系统原生OSPlatform 互转
    /// <summary>
    /// 自定义OSPlatform 转换为 System.Runtime.InteropServices.OSPlatform
    /// </summary>
    public System.Runtime.InteropServices.OSPlatform ToSystemOSPlatform()
    {
        return System.Runtime.InteropServices.OSPlatform.Create(this.Name);
    }

    /// <summary>
    /// 从系统原生OSPlatform 转为自定义OSPlatform
    /// </summary>
    public static OSPlatform FromSystemOSPlatform(System.Runtime.InteropServices.OSPlatform systemPlatform)
    {
        return Create(systemPlatform.ToString());
    }
    #region 运算符重载 == / !=
    public static bool operator ==(OSPlatform? left, OSPlatform? right)
    {
        if (ReferenceEquals(left, right))
            return true;
        if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
            return false;

        return left.Equals(right);
    }

    public static bool operator !=(OSPlatform? left, OSPlatform? right)
    {
        return !(left == right);
    }
    #endregion
    #endregion
}

public class PlatformHelper
{
    #region 自定义OSPlatform标识（与原生API风格统一）
    public static readonly OSPlatform HarmonyOS = OSPlatform.Create("Harmony");
    public static readonly OSPlatform Android = OSPlatform.Create("Android");
    #endregion

    // 缓存系统信息，仅读取一次文件
    private static OSPlatform? _cachedOsInfo;

    /// <summary>
    /// 获取完整操作系统发行版信息
    /// </summary>
    public static OSPlatform GetOsReleaseInfo()
    {
        if (_cachedOsInfo != null)
            return _cachedOsInfo;

        var info =  new OSPlatform();
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        // 仅Linux内核环境读取os-release
        if (!RuntimeInformation.IsOSPlatform(System.Runtime.InteropServices.OSPlatform.Linux))
        {
            info.RawData = dict;
            _cachedOsInfo = info;
            return info;
        }

        try
        {
            var lines = File.ReadAllLines("/etc/os-release");
            foreach (var line in lines)
            {
                var trimLine = line.Trim();
                if (string.IsNullOrEmpty(trimLine) || trimLine.StartsWith('#'))
                    continue;

                var eqIndex = trimLine.IndexOf('=');
                if (eqIndex <= 0) continue;

                var key = trimLine.Substring(0, eqIndex).Trim();
                var value = trimLine.Substring(eqIndex + 1).Trim();

                // 去除首尾引号
                if ((value.StartsWith('"') && value.EndsWith('"'))
                    || (value.StartsWith('\'') && value.EndsWith('\'')))
                {
                    value = value[1..^1];
                }

                dict[key] = value;
            }

            // 映射标准字段
            info.Id = dict.TryGetValue("ID", out var id) ? id : string.Empty;
            info.Name = dict.TryGetValue("NAME", out var name) ? name : string.Empty;
            info.Version = dict.TryGetValue("VERSION_ID", out var ver) ? ver : string.Empty;
            info.VersionCodename = dict.TryGetValue("VERSION_CODENAME", out var code) ? code : string.Empty;
            info.PrettyName = dict.TryGetValue("PRETTY_NAME", out var pretty) ? pretty : string.Empty;
        }
        catch
        {

        }

        info.RawData = dict;
        _cachedOsInfo = info;
        return info;
    }

    /// <summary>
    /// 统一判断当前是否为指定平台
    /// 兼容 Windows/macOS/Linux 原生 + Harmony/Android 自定义平台
    /// </summary>
    public static bool IsOSPlatform(OSPlatform targetPlatform)
    {
        // 1. 先走原生内核判断（Windows/macOS/纯Linux内核）
        if (RuntimeInformation.IsOSPlatform(targetPlatform.ToSystemOSPlatform()))
            return true;

        // 2. 处理自定义发行版标识（Linux内核细分）
        OSPlatform osInfo = GetOsReleaseInfo();

        if (targetPlatform == HarmonyOS)
            return true;

        if (targetPlatform == Android)
            return true;

        return false;
    }
}
