using EDI837.Common.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EDI837.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServicesDependencies(this IServiceCollection services)
    {
        services
            .AddTransient<IEDI837ParserService, EDI837ParserService>()
            .AddTransient<IEdiFabricLicenseService, EdiFabricLicenseService>();

        return services;
    }
}
