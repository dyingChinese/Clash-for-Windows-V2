using System.Threading;
using System.Threading.Tasks;

namespace Mihira.Domain.Abstractions;

/// <summary>
/// Mihomo 配置（YAML）读写抽象。
/// 注：只负责读写与合并，不负责业务决策。
/// </summary>
public interface IYamlConfigService
{
    Task<string> ReadYamlAsync(string yamlPath, CancellationToken ct = default);

    Task WriteYamlAsync(string yamlPath, string yamlContent, CancellationToken ct = default);
}

