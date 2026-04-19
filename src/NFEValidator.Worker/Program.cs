using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using NFEValidator.Application;
using NFEValidator.Worker;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 15,
        shared: true)
    .CreateLogger();

var host = Host.CreateDefaultBuilder(args)
    .UseSerilog()
    .ConfigureServices((context, services) =>
    {
        services
            .Configure<PathOptions>(context.Configuration.GetSection("FilePaths"))
            .AddApplication()
            .AddInfrastructure()
            .AddPresentation();
    })
    .Build();

await host.RunAsync();

