using NFEValidator.Domain.Entities;

namespace NFEValidator.Application.Abstractions.IO;

public interface IFileReaderAdapter
{
    IEnumerable<string> ListFiles(string path);
    Task<Batch> ReadAsync(string path, CancellationToken cancellationToken);   
}
