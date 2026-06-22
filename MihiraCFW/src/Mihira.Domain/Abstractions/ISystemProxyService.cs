using Mihira.Domain.Models;
using System.Threading;
using System.Threading.Tasks;

namespace Mihira.Domain.Abstractions;

public interface ISystemProxyService
{
    Task<SystemProxyState> GetStateAsync(CancellationToken ct = default);

    Task EnableAsync(SystemProxySettings settings, CancellationToken ct = default);

    Task DisableAsync(CancellationToken ct = default);
}

