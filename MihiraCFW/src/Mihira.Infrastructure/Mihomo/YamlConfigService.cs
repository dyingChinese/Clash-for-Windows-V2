using Mihira.Domain.Abstractions;
using YamlDotNet.RepresentationModel;

namespace Mihira.Infrastructure.Mihomo;

public sealed class YamlConfigService : IYamlConfigService
{
    public async Task<string> ReadYamlAsync(string yamlPath, CancellationToken ct = default)
    {
        if (!File.Exists(yamlPath))
            return string.Empty;

        return await File.ReadAllTextAsync(yamlPath, ct);
    }

    public async Task WriteYamlAsync(string yamlPath, string yamlContent, CancellationToken ct = default)
    {
        // 需求要求使用 YamlDotNet：此处做一次 parse+emit，确保 YAML 结构有效。
        var stream = new YamlStream();
        using (var sr = new StringReader(yamlContent))
            stream.Load(sr);

        using var sw = new StringWriter();
        stream.Save(sw, assignAnchors: false);
        await File.WriteAllTextAsync(yamlPath, sw.ToString(), ct);
    }
}

