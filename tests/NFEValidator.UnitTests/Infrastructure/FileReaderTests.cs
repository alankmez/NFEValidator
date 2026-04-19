using NFEValidator.Infrastructure.FileSystem.Adapters;
using System.Text.Json;

namespace NFEValidator.UnitTests.Infrastructure;

public class FileReaderTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly FileReaderAdapter _fileReader;

    public FileReaderTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        Directory.CreateDirectory(_tempDirectory);
        _fileReader = new FileReaderAdapter();
    }

    [Fact]
    public void ListFiles_ShouldReturnOnlyJsonFiles()
    {
        // Arrange
        var jsonFile1 = Path.Combine(_tempDirectory, "lote-001.json");
        var jsonFile2 = Path.Combine(_tempDirectory, "lote-002.json");
        var textFile = Path.Combine(_tempDirectory, "readme.txt");

        File.WriteAllText(jsonFile1, "{}");
        File.WriteAllText(jsonFile2, "{}");
        File.WriteAllText(textFile, "text");

        // Act
        var files = _fileReader.ListFiles(_tempDirectory);

        // Assert
        files.Should().HaveCount(2);
        files.Should().Contain(jsonFile1);
        files.Should().Contain(jsonFile2);
        files.Should().NotContain(textFile);
    }

    [Fact]
    public void ListFiles_ShouldReturnEmptyList_WhenNoJsonFilesExist()
    {
        // Arrange
        var textFile = Path.Combine(_tempDirectory, "readme.txt");
        File.WriteAllText(textFile, "text");

        // Act
        var files = _fileReader.ListFiles(_tempDirectory);

        // Assert
        files.Should().BeEmpty();
    }

    [Fact]
    public void ListFiles_ShouldReturnEmptyList_WhenDirectoryIsEmpty()
    {
        // Act
        var files = _fileReader.ListFiles(_tempDirectory);

        // Assert
        files.Should().BeEmpty();
    }

    [Fact]
    public async Task ReadAsync_ShouldReturnCorrectLote_WhenFileIsValid()
    {
        // Arrange
        var jsonContent = """
        {
            "loteId": "LOTE-001",
            "documentos": [
                {
                    "id": "DOC-001",
                    "tipo": "NFE",
                    "numero": "123456",
                    "serie": "1",
                    "valor": 1500.50,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T10:30:00"
                }
            ]
        }
        """;

        var filePath = Path.Combine(_tempDirectory, "lote-001.json");
        await File.WriteAllTextAsync(filePath, jsonContent);

        // Act
        var lote = await _fileReader.ReadAsync(filePath, CancellationToken.None);

        // Assert
        lote.LoteId.Should().Be("LOTE-001");
        lote.Documentos.Should().HaveCount(1);
        
        var documento = lote.Documentos[0];
        documento.Id.Should().Be("DOC-001");
        documento.Tipo.Should().Be("NFE");
        documento.Numero.Should().Be("123456");
        documento.Serie.Should().Be("1");
        documento.Valor.Should().Be(1500.50m);
        documento.CnpjEmitente.Should().Be("12345678901234");
        documento.CnpjDestinatario.Should().Be("98765432109876");
        documento.DataEmissao.Should().Be(new DateTime(2024, 1, 15, 10, 30, 0));
    }

    [Fact]
    public async Task ReadAsync_ShouldHandleCaseInsensitiveProperties()
    {
        // Arrange
        var jsonContent = """
        {
            "LOTEID": "LOTE-001",
            "DOCUMENTOS": [
                {
                    "ID": "DOC-001",
                    "TIPO": "NFE",
                    "NUMERO": "123456",
                    "SERIE": "1",
                    "VALOR": 1500.50,
                    "CNPJEMITENTE": "12345678901234",
                    "CNPJDESTINATARIO": "98765432109876",
                    "DATAEMISSAO": "2024-01-15T10:30:00"
                }
            ]
        }
        """;

        var filePath = Path.Combine(_tempDirectory, "lote-001.json");
        await File.WriteAllTextAsync(filePath, jsonContent);

        // Act
        var lote = await _fileReader.ReadAsync(filePath, CancellationToken.None);

        // Assert
        lote.LoteId.Should().Be("LOTE-001");
        lote.Documentos.Should().HaveCount(1);
        lote.Documentos[0].Id.Should().Be("DOC-001");
    }

    [Fact]
    public async Task ReadAsync_ShouldHandleNumericValuesAsStrings()
    {
        // Arrange
        var jsonContent = """
        {
            "loteId": "LOTE-001",
            "documentos": [
                {
                    "id": "DOC-001",
                    "tipo": "NFE",
                    "numero": "123456",
                    "serie": "1",
                    "valor": "1500.50",
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T10:30:00"
                }
            ]
        }
        """;

        var filePath = Path.Combine(_tempDirectory, "lote-001.json");
        await File.WriteAllTextAsync(filePath, jsonContent);

        // Act
        var lote = await _fileReader.ReadAsync(filePath, CancellationToken.None);

        // Assert
        lote.Documentos[0].Valor.Should().Be(1500.50m);
    }

    [Fact]
    public async Task ReadAsync_ShouldHandleEmptyDocumentsList()
    {
        // Arrange
        var jsonContent = """
        {
            "loteId": "LOTE-001",
            "documentos": []
        }
        """;

        var filePath = Path.Combine(_tempDirectory, "lote-001.json");
        await File.WriteAllTextAsync(filePath, jsonContent);

        // Act
        var lote = await _fileReader.ReadAsync(filePath, CancellationToken.None);

        // Assert
        lote.LoteId.Should().Be("LOTE-001");
        lote.Documentos.Should().BeEmpty();
    }

    [Fact]
    public async Task ReadAsync_ShouldHandleNullDocumentsList()
    {
        // Arrange
        var jsonContent = """
        {
            "loteId": "LOTE-001",
            "documentos": null
        }
        """;

        var filePath = Path.Combine(_tempDirectory, "lote-001.json");
        await File.WriteAllTextAsync(filePath, jsonContent);

        // Act
        var lote = await _fileReader.ReadAsync(filePath, CancellationToken.None);

        // Assert
        lote.LoteId.Should().Be("LOTE-001");
        lote.Documentos.Should().BeEmpty();
    }

    [Fact]
    public async Task ReadAsync_ShouldThrowException_WhenFileContentIsInvalid()
    {
        // Arrange
        var invalidJson = "{ invalid json content }";
        var filePath = Path.Combine(_tempDirectory, "invalid.json");
        await File.WriteAllTextAsync(filePath, invalidJson);

        // Act & Assert
        await Assert.ThrowsAsync<JsonException>(async () => await _fileReader.ReadAsync(filePath, CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ShouldThrowException_WhenFileDoesNotExist()
    {
        // Arrange
        var filePath = Path.Combine(_tempDirectory, "nonexistent.json");

        // Act & Assert
        await Assert.ThrowsAsync<FileNotFoundException>(async () => await _fileReader.ReadAsync(filePath, CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ShouldThrowException_WhenJsonIsNull()
    {
        // Arrange
        var jsonContent = "null";
        var filePath = Path.Combine(_tempDirectory, "null.json");
        await File.WriteAllTextAsync(filePath, jsonContent);

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(async () => await _fileReader.ReadAsync(filePath, CancellationToken.None));
        exception.Message.Should().Contain("Arquivo em formato inválido");
    }

    [Fact]
    public async Task ReadAsync_ShouldThrowException_WhenJsonIsEmpty()
    {
        // Arrange
        var filePath = Path.Combine(_tempDirectory, "empty.json");
        await File.WriteAllTextAsync(filePath, "");

        // Act & Assert
        await Assert.ThrowsAsync<JsonException>(async () => await _fileReader.ReadAsync(filePath, CancellationToken.None));
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
        {
            Directory.Delete(_tempDirectory, true);
        }
    }
}
