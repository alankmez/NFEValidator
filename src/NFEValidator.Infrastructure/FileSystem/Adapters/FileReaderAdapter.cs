using NFEValidator.Application.Abstractions.IO;
using NFEValidator.Domain.Entities;
using NFEValidator.Infrastructure.FileSystem.DTOs;
using NFEValidator.Infrastructure.FileSystem.Mappers;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NFEValidator.Infrastructure.FileSystem.Adapters;

internal class FileReaderAdapter : IFileReaderAdapter
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public IEnumerable<string> ListFiles(string path) =>
        Directory.GetFiles(path, "*.json");

    public async Task<Batch> ReadAsync(string path, CancellationToken cancellationToken)
    {
        var content = await File.ReadAllTextAsync(path, cancellationToken);

        var resultDto = JsonSerializer.Deserialize<BatchDto>(content, _jsonOptions);

        var result = resultDto?.ToDomain();

        return result ?? throw new InvalidOperationException("Arquivo em formato inválido");
    }
}
