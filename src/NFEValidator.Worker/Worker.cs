using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NFEValidator.Application.Abstractions.Messaging;
using NFEValidator.Application.ProcessBatch;

namespace NFEValidator.Worker;

public class Worker(
    ILogger<Worker> logger,
    IOptions<PathOptions> pathOptions,
    ICommandHandler<ProcessBatchCommand> handler
) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        logger.LogInformation("Worker Iniciado");

        var paths = pathOptions.Value;

        var command = new ProcessBatchCommand(paths.Input, paths.Output);

        await handler.HandleAsync(command, cancellationToken);

        logger.LogInformation("Worker Finalizado");
    }
}
