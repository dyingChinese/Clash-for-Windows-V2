using Mihira.Domain.Abstractions;
using Mihira.Domain.Models;
using Mihira.Infrastructure.Mihomo;
using Mihira.Infrastructure.Persistence;
using Mihira.Infrastructure.Windows;
using Microsoft.Extensions.DependencyInjection;

namespace Mihira.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMihiraInfrastructure(this IServiceCollection services, AppSettings settings)
    {
        services.AddSingleton(settings);
        services.AddSingleton<IAppConfigStore, JsonAppConfigStore>();
        services.AddSingleton<ISystemProxyService, RegistrySystemProxyService>();
        services.AddSingleton<IStartupService, RegistryStartupService>();
        services.AddSingleton<IYamlConfigService, YamlConfigService>();

        services.AddSingleton<MihomoBinary>();
        services.AddSingleton<ICoreProcessManager, MihomoProcessManager>();

        services.AddHttpClient<IMihomoApiClient, MihomoApiClient>(client =>
        {
            client.BaseAddress = new Uri($"http://127.0.0.1:{settings.ControllerPort}");
            client.Timeout = TimeSpan.FromSeconds(15);
        })
        .ConfigurePrimaryHttpMessageHandler(() => new SocketsHttpHandler
        {
            // 避免因代理环境导致回环请求被系统代理“套娃”
            UseProxy = false
        });

        return services;
    }
}
