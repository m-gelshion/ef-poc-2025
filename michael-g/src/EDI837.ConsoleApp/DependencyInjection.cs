using EDI837.Common.Settings;
using EDI837.ConsoleApp.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace EDI837.ConsoleApp;

public static class DependencyInjection
{
    public static IServiceCollection AddConsoleAppDependencies(this IServiceCollection services)
    {
        services.AddScoped<IApplicationSettings, ApplicationSettings>();

        return services;
    }
}
