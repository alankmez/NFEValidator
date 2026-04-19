using Microsoft.Extensions.DependencyInjection;

namespace NFEValidator.Worker;

public static class DependencyInjection
{
    public static IServiceCollection AddPresentation(this IServiceCollection services) => 
        services.AddHostedService<Worker>();
}
