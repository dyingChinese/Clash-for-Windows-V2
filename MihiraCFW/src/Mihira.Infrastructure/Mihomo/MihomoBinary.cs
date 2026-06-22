using System.Reflection;
using Microsoft.Extensions.Logging;
using Mihira.Infrastructure.Persistence;

namespace Mihira.Infrastructure.Mihomo;

/// <summary>
/// 内核二进制释放策略：
/// 1) 优先从 EmbeddedResource 释放（用于单文件发布）。
/// 2) 如果资源不存在，则尝试从应用目录的 `assets\\mihomo\\mihomo.exe` 复制（用于开发/调试）。
/// </summary>
public sealed class MihomoBinary
{
    private readonly ILogger<MihomoBinary> _logger;

    public MihomoBinary(ILogger<MihomoBinary> logger)
    {
        _logger = logger;
    }

    public async Task EnsureExtractedAsync(CancellationToken ct = default)
    {
        AppPaths.EnsureDirectories();

        if (File.Exists(AppPaths.KernelExePath))
            return;

        // 1) Embedded resource
        var asm = Assembly.GetExecutingAssembly();
        var resName = asm.GetManifestResourceNames()
            .FirstOrDefault(n => n.EndsWith(".assets.mihomo.mihomo.exe", StringComparison.OrdinalIgnoreCase)
                              || n.EndsWith(".mihomo.exe", StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(resName))
        {
            _logger.LogInformation("从资源释放 mihomo：{Res}", resName);
            await using var s = asm.GetManifestResourceStream(resName)
                ?? throw new InvalidOperationException("读取内核资源失败");
            await using var fs = File.Create(AppPaths.KernelExePath);
            await s.CopyToAsync(fs, ct);
            return;
        }

        // 2) Development fallback
        var devPath = Path.Combine(AppContext.BaseDirectory, "assets", "mihomo", "mihomo.exe");
        if (File.Exists(devPath))
        {
            _logger.LogInformation("从应用目录复制 mihomo：{Path}", devPath);
            File.Copy(devPath, AppPaths.KernelExePath, overwrite: true);
            return;
        }

        throw new FileNotFoundException(
            "未找到 mihomo.exe。请将 Windows x64 版本内核放到 assets\\mihomo\\mihomo.exe，或按文档将其嵌入为资源。",
            devPath);
    }
}

