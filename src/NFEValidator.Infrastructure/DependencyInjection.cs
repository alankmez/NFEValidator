using Microsoft.Extensions.DependencyInjection;
using NFEValidator.Application.Abstractions.IO;
using NFEValidator.Infrastructure.FileSystem.Adapters;

namespace NFEValidator.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services) =>
        services.AddServices();

    private static IServiceCollection AddServices(this IServiceCollection services) =>
        services
            .AddSingleton<IFileReaderAdapter, FileReaderAdapter>()
            .AddSingleton<IFileWriterAdapter, FileWriterAdapter>();
}