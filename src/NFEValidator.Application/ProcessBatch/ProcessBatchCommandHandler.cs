using Microsoft.Extensions.Logging;
using NFEValidator.Application.Abstractions.IO;
using NFEValidator.Application.Abstractions.Messaging;
using NFEValidator.Application.Abstractions.Processing;

namespace NFEValidator.Application.ProcessBatch;

internal sealed class ProcessBatchCommandHandler(
    ILogger<ProcessBatchCommandHandler> logger,
    IFileReaderAdapter reader,
    IFileWriterAdapter writer,
    IBatchProcessor processor
    )
    : ICommandHandler<ProcessBatchCommand>
{
    public async Task HandleAsync(ProcessBatchCommand command, CancellationToken cancellationToken)
    {
        var files = reader.ListFiles(command.PathInput);

        logger.LogInformation("Arquivos encontrados: {count}", files.Count());

        foreach (var file in files)
        {
            logger.LogInformation("Iniciando arquivo {file}", file);

            var batch = await reader.ReadAsync(file, cancellationToken);

            var resultado = processor.Process(batch);

            logger.LogInformation("Resultado do lote {loteId}: {total} processados, {validos} válidos, {invalidos} inválidos",
                resultado.LoteId,
                resultado.TotalDocumentos,
                resultado.Validos,
                resultado.Invalidos);

            var outputFile = Path.Combine(command.PathOutput, Path.GetFileName(file));

            await writer.WriteAsync(outputFile, resultado, cancellationToken);

            logger.LogInformation("Finalizando arquivo {file}", file);
        }
    }
}