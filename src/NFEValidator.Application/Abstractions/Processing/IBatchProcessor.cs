using NFEValidator.Application.ProcessBatch.DTOs;
using NFEValidator.Domain.Entities;

namespace NFEValidator.Application.Abstractions.Processing;

public interface IBatchProcessor
{
    BatchDto Process(Batch lote);
}
