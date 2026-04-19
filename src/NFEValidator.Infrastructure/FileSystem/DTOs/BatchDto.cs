namespace NFEValidator.Infrastructure.FileSystem.DTOs;

internal record BatchDto(
    string LoteId,
    List<DocumentDto> Documentos
);
