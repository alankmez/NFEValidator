using NFEValidator.Application.ProcessBatch.DTOs;

namespace NFEValidator.Application.Abstractions.IO;

public interface IFileWriterAdapter
{
    Task WriteAsync(string path, BatchDto result, CancellationToken cancellationToken);
}
