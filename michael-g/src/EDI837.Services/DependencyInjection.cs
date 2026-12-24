using EDI837.Common.Services;
using EDI837.Data.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EDI837.Services;

public static class DependencyInjection
{
    public static IServiceCollection AddServicesDependencies(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddRepositoryDependencies(configuration)
            .AddTransient<IEDI837ParserService, EDI837ParserService>()
            .AddTransient<IEdiFabricLicenseService, EdiFabricLicenseService>();

        return services;
    }
}
