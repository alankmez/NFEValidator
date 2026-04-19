using NFEValidator.Domain.Entities;
using NFEValidator.Infrastructure.FileSystem.DTOs;

namespace NFEValidator.Infrastructure.FileSystem.Mappers;

internal static class LoteMapper
{
    public static Batch ToDomain(this BatchDto dto)
    {
        var documentos = dto.Documentos?
            .Select(d => d.ToDomain())
            .ToList()
            ?? new();

        return new Batch
        {
            LoteId = dto.LoteId,
            Documentos = documentos
        };
    }
}
