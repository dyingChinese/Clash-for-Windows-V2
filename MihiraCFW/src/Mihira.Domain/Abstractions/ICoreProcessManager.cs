using System.Threading.Tasks;
namespace Mihira.Domain.Abstractions;

public interface ICoreProcessManager : System.IAsyncDisposable
{
    event System.EventHandler<CoreProcessExitedEventArgs>? Exited;

    bool IsRunning { get; }

    /// <summary>
    /// 内核运行目录（例如 %AppData%\MihiraCFW\mihomo\）。
    /// </summary>
    string WorkingDirectory { get; }

    /// <summary>
    /// 启动内核（需要提前确保 exe 已释放到 WorkingDirectory）。
    /// </summary>
    Task StartAsync(System.Threading.CancellationToken ct = default);

    Task StopAsync(System.Threading.CancellationToken ct = default);

    Task RestartAsync(System.Threading.CancellationToken ct = default);
}

public sealed class CoreProcessExitedEventArgs : System.EventArgs
{
    public CoreProcessExitedEventArgs(int? exitCode, bool expected)
    {
        ExitCode = exitCode;
        Expected = expected;
    }

    public int? ExitCode { get; }
    public bool Expected { get; }
}

