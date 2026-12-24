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
        async (context, services) =>
        {
            var config = context.Configuration;
            services.Configure<ApplicationSettings>(config)
                .AddConsoleAppDependencies()
                .AddServicesDependencies(config)
                .AddScoped<App>();
        }
    );

var builder = host.Build();

var app = builder.Services.GetRequiredService<App>();

var result = await app.RunAsync(cts.Token);
