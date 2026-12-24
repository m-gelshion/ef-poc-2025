using dotenv.net.Configuration;
using EDI837.ConsoleApp;
using EDI837.ConsoleApp.Settings;
using EDI837.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

using var cts = new CancellationTokenSource();

var host = Host.CreateDefaultBuilder(args)
    .ConfigureAppConfiguration(configuration => configuration.AddDotNetEnv())
    .ConfigureServices(
        (context, services) =>
        {
            var config = context.Configuration;
            services.AddConsoleAppDependencies()
                .AddServicesDependencies(config)
                .AddScoped<App>();
        }
    );

var builder = host.Build();

using var scope = builder.Services.CreateScope();
var app = scope.ServiceProvider.GetRequiredService<App>();

await app.RunAsync(cts.Token);
