using System.Diagnostics;
using Mihira.Domain.Abstractions;
using Mihira.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace Mihira.Infrastructure.Mihomo;

public sealed class MihomoProcessManager : ICoreProcessManager
{
    private readonly MihomoBinary _binary;
    private readonly ILogger<MihomoProcessManager> _logger;

    private Process? _process;
    private bool _expectedStop;

    public MihomoProcessManager(MihomoBinary binary, ILogger<MihomoProcessManager> logger)
    {
        _binary = binary;
        _logger = logger;
    }

    public event EventHandler<CoreProcessExitedEventArgs>? Exited;

    public bool IsRunning => _process is { HasExited: false };

    public string WorkingDirectory => AppPaths.KernelRoot;

    public async Task StartAsync(CancellationToken ct = default)
    {
        if (IsRunning) return;

        await _binary.EnsureExtractedAsync(ct);

        // 默认配置文件位置：%AppData%\MihiraCFW\mihomo\config.yaml
        // 这里提供一个最小可运行配置的兜底：如果 config.yaml 不存在，则写入示例。
        if (!File.Exists(AppPaths.KernelConfigPath))
        {
            var minimal = """
mixed-port: 7890
socks-port: 7891
port: 7892
allow-lan: false
mode: rule
log-level: info
external-controller: 127.0.0.1:9090
""";
            await File.WriteAllTextAsync(AppPaths.KernelConfigPath, minimal, ct);
        }

        _expectedStop = false;

        var psi = new ProcessStartInfo
        {
            FileName = AppPaths.KernelExePath,
            WorkingDirectory = WorkingDirectory,
            Arguments = $"-d \"{WorkingDirectory}\" -f \"{AppPaths.KernelConfigPath}\"",
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        var p = new Process { StartInfo = psi, EnableRaisingEvents = true };
        p.Exited += (_, _) =>
        {
            var code = TryGetExitCode(p);
            _logger.LogWarning("mihomo exited. code={Code}, expected={Expected}", code, _expectedStop);
            Exited?.Invoke(this, new CoreProcessExitedEventArgs(code, _expectedStop));
        };

        p.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
                _logger.LogInformation("[mihomo] {Line}", e.Data);
        };
        p.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
                _logger.LogWarning("[mihomo] {Line}", e.Data);
        };

        if (!p.Start())
            throw new InvalidOperationException("启动 mihomo 失败：Process.Start 返回 false");

        p.BeginOutputReadLine();
        p.BeginErrorReadLine();
        _process = p;
    }

    public Task StopAsync(CancellationToken ct = default)
    {
        if (!IsRunning) return Task.CompletedTask;

        _expectedStop = true;

        try
        {
            _process!.Kill(entireProcessTree: true);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "停止 mihomo 失败");
        }

        return Task.CompletedTask;
    }

    public async Task RestartAsync(CancellationToken ct = default)
    {
        await StopAsync(ct);
        await Task.Delay(350, ct);
        await StartAsync(ct);
    }

    private static int? TryGetExitCode(Process p)
    {
        try
        {
            return p.HasExited ? p.ExitCode : null;
        }
        catch
        {
            return null;
        }
    }

    public ValueTask DisposeAsync()
    {
        try
        {
            _expectedStop = true;
            if (_process is { HasExited: false })
                _process.Kill(entireProcessTree: true);
            _process?.Dispose();
        }
        catch
        {
            // ignore
        }
        return ValueTask.CompletedTask;
    }
}

