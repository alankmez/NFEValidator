using NFEValidator.Domain.Entities;
using NFEValidator.Infrastructure.FileSystem.DTOs;

namespace NFEValidator.Infrastructure.FileSystem.Mappers;

internal static class DocumentoMapper
{
    public static Document ToDomain(this DocumentDto dto) =>
        new()
        {
            Id = dto.Id,
            Tipo = dto.Tipo,
            Numero = dto.Numero,
            Serie = dto.Serie,
            Valor = dto.Valor ?? 0m,
            CnpjEmitente = dto.CnpjEmitente,
            CnpjDestinatario = ParseNullable(dto.CnpjDestinatario),
            DataEmissao = ParseDate(dto.DataEmissao)
        };

    private static DateTime ParseDate(string? value) =>
        DateTime.TryParse(value, out var result)
            ? result
            : default;

    private static string? ParseNullable(string? value) => 
        string.IsNullOrWhiteSpace(value)
            ? null
            : value;
}
