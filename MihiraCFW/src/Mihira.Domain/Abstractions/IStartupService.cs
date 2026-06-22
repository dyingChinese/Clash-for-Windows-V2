using System.Threading;

namespace Mihira.Domain.Abstractions;

public interface IStartupService
{
    System.Threading.Tasks.Task<bool> IsEnabledAsync(CancellationToken ct = default);

    Task EnableAsync(string appName, string exePath, string args, CancellationToken ct = default);

    Task DisableAsync(string appName, CancellationToken ct = default);
}

