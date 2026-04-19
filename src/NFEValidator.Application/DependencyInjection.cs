using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using NFEValidator.Application.Abstractions.Messaging;
using NFEValidator.Application.Abstractions.Processing;
using NFEValidator.Application.ProcessBatch;
using NFEValidator.Application.ProcessBatch.Validators;
using NFEValidator.Domain.Entities;

namespace NFEValidator.Application;

public static class DependencyInjection
{

    public static IServiceCollection AddApplication(this IServiceCollection services) =>
        services
            .AddScoped<ICommandHandler<ProcessBatchCommand>, ProcessBatchCommandHandler>()
            .AddScoped<IValidator<Document>, DocumentValidator>()
            .AddScoped<IBatchProcessor, BatchProcessor>();
}
