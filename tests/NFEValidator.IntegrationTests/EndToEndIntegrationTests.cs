using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NFEValidator.Application;
using NFEValidator.Worker;
using System.Text.Json;

namespace NFEValidator.IntegrationTests;

public class EndToEndIntegrationTests : IDisposable
{
    private readonly string _tempDirectory;
    private readonly string _inputDirectory;
    private readonly string _outputDirectory;

    public EndToEndIntegrationTests()
    {
        _tempDirectory = Path.Combine(Path.GetTempPath(), $"NFEValidator_E2E_{Guid.NewGuid()}");
        _inputDirectory = Path.Combine(_tempDirectory, "input");
        _outputDirectory = Path.Combine(_tempDirectory, "output");

        Directory.CreateDirectory(_inputDirectory);
        Directory.CreateDirectory(_outputDirectory);
    }

    [Fact]
    public async Task EndToEnd_RealWorldScenario_ProcessMultipleBatchesWithMixedResults()
    {
        // Arrange - Simulate 3 different batches with various scenarios
        await CreateBatchWithValidDocuments();
        await CreateBatchWithInvalidDocuments();
        await CreateBatchWithMixedDocuments();

        using var host = CreateHost();

        // Act
        await host.StartAsync();
        await Task.Delay(2000); // Wait for Worker to process
        await host.StopAsync();

        // Assert
        var outputFiles = Directory.GetFiles(_outputDirectory, "*.json");
        outputFiles.Should().HaveCount(3);

        // Verify batch with valid documents
        await VerifyValidBatch();

        // Verify batch with invalid documents
        await VerifyInvalidBatch();

        // Verify batch with mixed documents
        await VerifyMixedBatch();
    }

    [Fact]
    public async Task EndToEnd_LargeVolume_ProcessThousandsOfDocuments()
    {
        // Arrange - Create a batch with many documents
        var documentos = new List<object>();
        for (int i = 1; i <= 10000; i++)
        {
            documentos.Add(new
            {
                id = $"DOC-{i:D4}",
                tipo = "NFE",
                numero = $"{100000 + i}",
                serie = "1",
                valor = 1000m + i,
                cnpjEmitente = "12345678901234",
                cnpjDestinatario = "98765432109876",
                dataEmissao = DateTime.Now.AddDays(-i).ToString("yyyy-MM-ddTHH:mm:ss")
            });
        }

        var lote = new
        {
            loteId = "LARGE-001",
            documentos
        };

        var filePath = Path.Combine(_inputDirectory, "large-batch.json");
        var json = JsonSerializer.Serialize(lote, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);

        using var host = CreateHost();

        // Act
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        await host.StartAsync();
        await Task.Delay(2500); // Wait for Worker to process
        await host.StopAsync();
        stopwatch.Stop();

        // Assert
        var outputFile = Path.Combine(_outputDirectory, "large-batch.json");
        File.Exists(outputFile).Should().BeTrue();

        var resultContent = await File.ReadAllTextAsync(outputFile);
        var result = JsonSerializer.Deserialize<JsonElement>(resultContent);

        result.GetProperty("totalDocumentos").GetInt32().Should().Be(10000);
        result.GetProperty("validos").GetInt32().Should().Be(10000);
        result.GetProperty("invalidos").GetInt32().Should().Be(0);

        // Performance check - should process in reasonable time
        stopwatch.ElapsedMilliseconds.Should().BeLessThan(2600, "processing should be fast");
    }

    [Fact]
    public async Task EndToEnd_EmptyInputDirectory_ShouldCompleteWithoutErrors()
    {
        // Arrange - Empty directory
        using var host = CreateHost();

        // Act
        await host.StartAsync();
        await Task.Delay(1000); // Wait for Worker to process
        await host.StopAsync();

        // Assert
        var outputFiles = Directory.GetFiles(_outputDirectory, "*.json");
        outputFiles.Should().BeEmpty();
    }

    // Helper Methods

    private IHost CreateHost()
    {
        var pathOptions = new PathOptions
        {
            Input = _inputDirectory,
            Output = _outputDirectory
        };

        return Host.CreateDefaultBuilder()
            .ConfigureServices((context, services) =>
            {
                services.AddSingleton<Microsoft.Extensions.Options.IOptions<PathOptions>>(
                    new Microsoft.Extensions.Options.OptionsWrapper<PathOptions>(pathOptions));

                services.AddLogging(builder =>
                {
                    builder.AddConsole();
                    builder.SetMinimumLevel(LogLevel.Information);
                });

                services.AddApplication();
                services.AddInfrastructure();
                services.AddHostedService<Worker.Worker>();
            })
            .Build();
    }

    private async Task CreateBatchWithValidDocuments()
    {
        var json = """
        {
            "loteId": "VALID-001",
            "documentos": [
                {
                    "id": "DOC-001",
                    "tipo": "NFE",
                    "numero": "111111",
                    "serie": "1",
                    "valor": 1000,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T10:00:00"
                },
                {
                    "id": "DOC-002",
                    "tipo": "NFE",
                    "numero": "222222",
                    "serie": "1",
                    "valor": 2000,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T11:00:00"
                }
            ]
        }
        """;

        await File.WriteAllTextAsync(Path.Combine(_inputDirectory, "valid-batch.json"), json);
    }

    private async Task CreateBatchWithInvalidDocuments()
    {
        var json = """
        {
            "loteId": "INVALID-001",
            "documentos": [
                {
                    "id": "DOC-001",
                    "tipo": "INVALID",
                    "numero": "",
                    "serie": "1",
                    "valor": 0,
                    "cnpjEmitente": "123",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T10:00:00"
                },
                {
                    "id": "DOC-002",
                    "tipo": "NFE",
                    "numero": "123456",
                    "serie": "",
                    "valor": -100,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "invalid",
                    "dataEmissao": "0001-01-01T00:00:00"
                }
            ]
        }
        """;

        await File.WriteAllTextAsync(Path.Combine(_inputDirectory, "invalid-batch.json"), json);
    }

    private async Task CreateBatchWithMixedDocuments()
    {
        var json = """
        {
            "loteId": "MIXED-001",
            "documentos": [
                {
                    "id": "DOC-001",
                    "tipo": "NFE",
                    "numero": "333333",
                    "serie": "1",
                    "valor": 1000,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T10:00:00"
                },
                {
                    "id": "DOC-002",
                    "tipo": "INVALID",
                    "numero": "444444",
                    "serie": "1",
                    "valor": 2000,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T11:00:00"
                },
                {
                    "id": "DOC-003",
                    "tipo": "NFE",
                    "numero": "333333",
                    "serie": "1",
                    "valor": 3000,
                    "cnpjEmitente": "12345678901234",
                    "cnpjDestinatario": "98765432109876",
                    "dataEmissao": "2024-01-15T12:00:00"
                }
            ]
        }
        """;

        await File.WriteAllTextAsync(Path.Combine(_inputDirectory, "mixed-batch.json"), json);
    }

    private async Task VerifyValidBatch()
    {
        var outputFile = Path.Combine(_outputDirectory, "valid-batch.json");
        var content = await File.ReadAllTextAsync(outputFile);
        var result = JsonSerializer.Deserialize<JsonElement>(content);

        result.GetProperty("loteId").GetString().Should().Be("VALID-001");
        result.GetProperty("totalDocumentos").GetInt32().Should().Be(2);
        result.GetProperty("validos").GetInt32().Should().Be(2);
        result.GetProperty("invalidos").GetInt32().Should().Be(0);
    }

    private async Task VerifyInvalidBatch()
    {
        var outputFile = Path.Combine(_outputDirectory, "invalid-batch.json");
        var content = await File.ReadAllTextAsync(outputFile);
        var result = JsonSerializer.Deserialize<JsonElement>(content);

        result.GetProperty("loteId").GetString().Should().Be("INVALID-001");
        result.GetProperty("totalDocumentos").GetInt32().Should().Be(2);
        result.GetProperty("validos").GetInt32().Should().Be(0);
        result.GetProperty("invalidos").GetInt32().Should().Be(2);
    }

    private async Task VerifyMixedBatch()
    {
        var outputFile = Path.Combine(_outputDirectory, "mixed-batch.json");
        var content = await File.ReadAllTextAsync(outputFile);
        var result = JsonSerializer.Deserialize<JsonElement>(content);

        result.GetProperty("loteId").GetString().Should().Be("MIXED-001");
        result.GetProperty("totalDocumentos").GetInt32().Should().Be(3);
        result.GetProperty("validos").GetInt32().Should().Be(1);
        result.GetProperty("invalidos").GetInt32().Should().Be(2);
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
    }
}
