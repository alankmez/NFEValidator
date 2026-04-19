namespace NFEValidator.Application.ProcessBatch.DTOs;

public record DocumentDto(
    string Id,
    string Status,
    List<string> Erros
);