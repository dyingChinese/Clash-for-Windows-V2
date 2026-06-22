using Mihira.Application.Services;
using Mihira.Application.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace Mihira.Application;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMihiraApplication(this IServiceCollection services)
    {
        services.AddSingleton<AppRuntime>();

        services.AddHttpClient<UpdateSubscriptionsUseCase>(client =>
        {
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }
}

