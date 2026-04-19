namespace NFEValidator.Infrastructure.FileSystem.DTOs;

internal record DocumentDto(
    string Id,
    string Tipo,
    string Numero,
    string Serie,
    decimal? Valor,
    string CnpjEmitente,
    string CnpjDestinatario,
    string DataEmissao
);
