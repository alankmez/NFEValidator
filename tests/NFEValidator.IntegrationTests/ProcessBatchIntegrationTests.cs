using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NFEValidator.Application;
using NFEValidator.Application.Abstractions.Messaging;
using NFEValidator.Application.ProcessBatch;
using System.Text.Json;

namespace NFEValidator.IntegrationTests;

public class ProcessBatchIntegrationTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _inputDirectory;
    private readonly string _outputDirectory;
    private readonly IServiceProvider _serviceProvider;

    public ProcessBatchIntegrationTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"NFEValidator_Integration_{Guid.NewGuid()}");
        _inputDirectory = Path.Combine(_tempDirectory, "input");
        _outputDirectory = Path.Combine(_tempDirectory, "output");

        Directory.CreateDirectory(_inputDirectory);
        Directory.CreateDirectory(_outputDirectory);

        // Configurar DI com todas as dependências
        var services = new ServiceCollection();
        services.AddLogging(builder => builder.AddConsole());
        services.AddApplication();
        services.AddInfrastructure();

        _serviceProvider = services.BuildServiceProvider();
    }

    [Fact]
    public async Task ProcessBatch_ShouldProcessValidJsonFile_AndCreateOutputFile()
    {
        // Arrange
        var inputFile = Path.Combine(_inputDirectory, "lote-001.json");
        var expectedOutputFile = Path.Combine(_outputDirectory, "lote-001.json");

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
                },
                {
                    "id": "DOC-002",
                    "tipo": "NFE",
                    "numero": "123457",
                    "serie": "1",
                    "valor": 2500.75,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T11:00:00"
                }
            ]
        }
        """;

        await File.WriteAllTextAsync(inputFile, jsonContent);

        var handler = _serviceProvider.GetRequiredService<ICommandHandler<ProcessBatchCommand>>();
        var command = new ProcessBatchCommand(_inputDirectory, _outputDirectory);

        // Act
        await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        File.Exists(expectedOutputFile).Should().BeTrue();

        var resultContent = await File.ReadAllTextAsync(expectedOutputFile);
        var result = JsonSerializer.Deserialize<JsonElement>(resultContent);

        result.GetProperty("loteId").GetString().Should().Be("LOTE-001");
        result.GetProperty("totalDocumentos").GetInt32().Should().Be(2);
        result.GetProperty("validos").GetInt32().Should().Be(2);
        result.GetProperty("invalidos").GetInt32().Should().Be(0);
        result.GetProperty("documentos").GetArrayLength().Should().Be(2);
    }

    [Fact]
    public async Task ProcessBatch_ShouldProcessMultipleFiles()
    {
        // Arrange
        var file1 = Path.Combine(_inputDirectory, "lote-001.json");
        var file2 = Path.Combine(_inputDirectory, "lote-002.json");

        var jsonContent1 = """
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

        var jsonContent2 = """
        {
            "loteId": "LOTE-002",
            "documentos": [
                {
                    "id": "DOC-001",
                    "tipo": "NFE",
                    "numero": "789012",
                    "serie": "2",
                    "valor": 3000.00,
                    "cnpjEmitente": "98765432109876",
                    "cnpjDestinatario": "12345678901234",
                    "dataEmissao": "2024-01-16T09:00:00"
                }
            ]
        }
        """;

        await File.WriteAllTextAsync(file1, jsonContent1);
        await File.WriteAllTextAsync(file2, jsonContent2);

        var handler = _serviceProvider.GetRequiredService<ICommandHandler<ProcessBatchCommand>>();
        var command = new ProcessBatchCommand(_inputDirectory, _outputDirectory);

        // Act
        await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var outputFiles = Directory.GetFiles(_outputDirectory, "*.json");
        outputFiles.Should().HaveCount(2);

        var output1 = Path.Combine(_outputDirectory, "lote-001.json");
        var output2 = Path.Combine(_outputDirectory, "lote-002.json");

        File.Exists(output1).Should().BeTrue();
        File.Exists(output2).Should().BeTrue();
    }

    [Fact]
    public async Task ProcessBatch_ShouldHandleEmptyDirectory()
    {
        // Arrange
        var handler = _serviceProvider.GetRequiredService<ICommandHandler<ProcessBatchCommand>>();
        var command = new ProcessBatchCommand(_inputDirectory, _outputDirectory);

        // Act
        await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var outputFiles = Directory.GetFiles(_outputDirectory, "*.json");
        outputFiles.Should().BeEmpty();
    }

    [Fact]
    public async Task ProcessBatch_ShouldCreateOutputDirectory_IfNotExists()
    {
        // Arrange
        var newOutputDir = Path.Combine(_tempDirectory, "new_output");
        var inputFile = Path.Combine(_inputDirectory, "lote-001.json");

        var jsonContent = """
        {
            "loteId": "LOTE-001",
            "documentos": []
        }
        """;

        await File.WriteAllTextAsync(inputFile, jsonContent);

        var handler = _serviceProvider.GetRequiredService<ICommandHandler<ProcessBatchCommand>>();
        var command = new ProcessBatchCommand(_inputDirectory, newOutputDir);

        // Act
        await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        Directory.Exists(newOutputDir).Should().BeTrue();
        var outputFile = Path.Combine(newOutputDir, "lote-001.json");
        File.Exists(outputFile).Should().BeTrue();
    }

    public void Dispose()
    {
        if (Directory.Exists(_tempDirectory))
        {
            try
            {
                Directory.Delete(_tempDirectory, true);
            }
            catch
            {
                // Ignore cleanup errors
            }
        }

        if (_serviceProvider is IDisposable disposable)
        {
            disposable.Dispose();
        }
    }
}
