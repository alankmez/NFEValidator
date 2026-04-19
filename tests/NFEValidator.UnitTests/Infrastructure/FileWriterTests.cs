using NFEValidator.Application.ProcessBatch.DTOs;
using NFEValidator.Infrastructure.FileSystem.Adapters;
using System.Text.Json;

namespace NFEValidator.UnitTests.Infrastructure;

public class FileWriterTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly FileWriterAdapter _fileWriter;

    public FileWriterTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDirectory);
        _fileWriter = new FileWriterAdapter();
    }

    [Fact]
    public async Task WriteAsync_ShouldCreateFileWithCorrectContent()
    {
        // Arrange
        var resultadoLote = CreateResultadoLote();
        var filePath = Path.Combine(_tempDirectory, "output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        File.Exists(filePath).Should().BeTrue();
        
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().NotBeNullOrEmpty();
        
        var deserializedResult = JsonSerializer.Deserialize<BatchDto>(fileContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });
        
        deserializedResult.Should().NotBeNull();
        deserializedResult!.LoteId.Should().Be(resultadoLote.LoteId);
        deserializedResult.TotalDocumentos.Should().Be(resultadoLote.TotalDocumentos);
        deserializedResult.Validos.Should().Be(resultadoLote.Validos);
        deserializedResult.Invalidos.Should().Be(resultadoLote.Invalidos);
        deserializedResult.Documentos.Should().HaveCount(resultadoLote.Documentos.Count);
    }

    [Fact]
    public async Task WriteAsync_ShouldUseIndentedJson()
    {
        // Arrange
        var resultadoLote = CreateResultadoLote();
        var filePath = Path.Combine(_tempDirectory, "output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().Contain("{" + Environment.NewLine);
        fileContent.Should().Contain("  ");
        fileContent.Should().NotContain("}{");
    }

    [Fact]
    public async Task WriteAsync_ShouldUseCamelCasePropertyNames()
    {
        // Arrange
        var resultadoLote = CreateResultadoLote();
        var filePath = Path.Combine(_tempDirectory, "output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().Contain("\"loteId\"");
        fileContent.Should().Contain("\"totalDocumentos\"");
        fileContent.Should().Contain("\"validos\"");
        fileContent.Should().Contain("\"invalidos\"");
        fileContent.Should().Contain("\"documentos\"");
        
        fileContent.Should().NotContain("\"LoteId\"");
        fileContent.Should().NotContain("\"TotalDocumentos\"");
    }

    [Fact]
    public async Task WriteAsync_ShouldCreateDirectoryIfNotExists()
    {
        // Arrange
        var resultadoLote = CreateResultadoLote();
        var subDirectory = Path.Combine(_tempDirectory, "new", "subdirectory");
        var filePath = Path.Combine(subDirectory, "output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        Directory.Exists(subDirectory).Should().BeTrue();
        File.Exists(filePath).Should().BeTrue();
    }

    [Fact]
    public async Task WriteAsync_ShouldOverwriteExistingFile()
    {
        // Arrange
        var filePath = Path.Combine(_tempDirectory, "output.json");
        await File.WriteAllTextAsync(filePath, "existing content");
        
        var resultadoLote = CreateResultadoLote();

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().NotContain("existing content");
        fileContent.Should().Contain(resultadoLote.LoteId);
    }

    [Fact]
    public async Task WriteAsync_ShouldHandleEmptyDocumentosList()
    {
        // Arrange
        var resultadoLote = new BatchDto(
            LoteId : "LOTE-001",
            TotalDocumentos : 0,
            Validos : 0,
            Invalidos : 0,
            Documentos: []);
        var filePath = Path.Combine(_tempDirectory, "output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        File.Exists(filePath).Should().BeTrue();
        
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().Contain("\"documentos\": []");
    }

    [Fact]
    public async Task WriteAsync_ShouldHandleNullDocumentosList()
    {
        // Arrange
        var resultadoLote = new BatchDto(
            LoteId: "LOTE-001",
            TotalDocumentos: 0,
            Validos: 0,
            Invalidos: 0,
            Documentos: null);

        var filePath = Path.Combine(_tempDirectory, "output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        File.Exists(filePath).Should().BeTrue();
        
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().Contain("\"documentos\": null");
    }

    [Fact]
    public async Task WriteAsync_ShouldHandleFileNameOnly()
    {
        // Arrange
        var resultadoLote = CreateResultadoLote();
        var fileName = "output.json";

        // Act & Assert
        await _fileWriter.WriteAsync(fileName, resultadoLote, CancellationToken.None);
        
        // O arquivo deve ser criado no diretório atual
        File.Exists(fileName).Should().BeTrue();
        
        // Limpeza
        if (File.Exists(fileName))
        {
            File.Delete(fileName);
        }
    }

    [Fact]
    public async Task WriteAsync_ShouldHandleLargeResultadoLote()
    {
        // Arrange
        var documentos = new List<DocumentDto>();
        for (int i = 1; i <= 1000; i++)
        {
            documentos.Add(new DocumentDto(
                $"DOC-{i:D4}",
                i % 2 == 0 ? "VALIDO" : "INVALIDO",
                i % 2 == 0 ? [] : [$"erro no documento {i}"]));
        }

        var resultadoLote = new BatchDto(
            LoteId: "LOTE-LARGE",
            TotalDocumentos: 1000,
            Validos: 500,
            Invalidos: 500,
            Documentos: documentos
        );

        var filePath = Path.Combine(_tempDirectory, "large_output.json");

        // Act
        await _fileWriter.WriteAsync(filePath, resultadoLote, CancellationToken.None);

        // Assert
        File.Exists(filePath).Should().BeTrue();
        
        var fileInfo = new FileInfo(filePath);
        fileInfo.Length.Should().BeGreaterThan(0);
        
        var fileContent = await File.ReadAllTextAsync(filePath);
        fileContent.Should().Contain("DOC-0001");
        fileContent.Should().Contain("DOC-1000");
    }

    private static BatchDto CreateResultadoLote()
    {
        return new(
            LoteId : "LOTE-001",
            TotalDocumentos : 3,
            Validos : 2,
            Invalidos : 1,
            Documentos : [
                new("DOC-001", "VALIDO", []),
                new("DOC-002", "VALIDO", []),
                new("DOC-003", "INVALIDO", ["tipo invalido", "valor deve ser maior que zero"])
            ]
        );
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, true);
        }
    }
}
