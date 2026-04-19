using FluentValidation;
using Microsoft.Extensions.Logging;
using NFEValidator.Application.Abstractions.Processing;
using NFEValidator.Application.ProcessBatch.DTOs;
using NFEValidator.Domain.Entities;

namespace NFEValidator.Application.ProcessBatch;

internal sealed class BatchProcessor(
    ILogger<BatchProcessor> logger,
    IValidator<Document> documentValidator) : IBatchProcessor
{
    public BatchDto Process(Batch lote)
    {
        var hash = new HashSet<string>();
        var resultados = new List<DocumentDto>();

        foreach (var doc in lote.Documentos)
        {
            var key = $"{doc.Tipo}|{doc.CnpjEmitente}|{doc.Serie}|{doc.Numero}";

            logger.LogInformation($"Processando documento: {key}");

            var errors = documentValidator.Validate(doc)
                .Errors
                .Select(e => e.ErrorMessage)
                .ToList();

            if (!hash.Add(key))
                errors.Add("documento duplicado");

            resultados.Add(new DocumentDto(
                doc.Id,
                errors.Count > 0 ? "INVALIDO" : "VALIDO",
                errors
            ));
        }

        return new(
            LoteId: lote.LoteId,
            Documentos: resultados,
            TotalDocumentos: lote.Documentos.Count,
            Validos: resultados.Count(x => x.Status == "VALIDO"),
            Invalidos: resultados.Count(x => x.Status == "INVALIDO")
        );
    }
}
