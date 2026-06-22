using Mihira.Domain.Models;
using System.Threading;
using System.Threading.Tasks;

namespace Mihira.Domain.Abstractions;

public interface IAppConfigStore
{
    string ConfigPath { get; }

    Task<AppConfig> LoadAsync(CancellationToken ct = default);

    Task SaveAsync(AppConfig config, CancellationToken ct = default);
}

