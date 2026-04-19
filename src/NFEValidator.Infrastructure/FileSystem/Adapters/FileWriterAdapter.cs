using NFEValidator.Application.Abstractions.IO;
using NFEValidator.Application.ProcessBatch.DTOs;
using System.Text.Json;

namespace NFEValidator.Infrastructure.FileSystem.Adapters;

internal class FileWriterAdapter : IFileWriterAdapter
{
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };


    public async Task WriteAsync(string path, BatchDto result, CancellationToken cancellationToken)
    {
        var json = JsonSerializer.Serialize(result, _jsonOptions);

        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(path, json, cancellationToken);
    }
}
