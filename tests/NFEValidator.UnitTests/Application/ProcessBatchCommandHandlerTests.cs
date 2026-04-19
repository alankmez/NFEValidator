using Microsoft.Extensions.Logging;
using NFEValidator.Application.Abstractions.IO;
using NFEValidator.Application.Abstractions.Processing;
using NFEValidator.Application.ProcessBatch;
using NFEValidator.Application.ProcessBatch.DTOs;
using NFEValidator.Domain.Entities;

namespace NFEValidator.UnitTests.Application;

public class ProcessBatchCommandHandlerTests
{
    private readonly Mock<ILogger<ProcessBatchCommandHandler>> _loggerMock;
    private readonly Mock<IFileReaderAdapter> _fileReaderMock;
    private readonly Mock<IFileWriterAdapter> _fileWriterMock;
    private readonly Mock<IBatchProcessor> _batchProcessorMock;
    private readonly ProcessBatchCommandHandler _handler;
    private readonly Fixture _fixture;

    public ProcessBatchCommandHandlerTests()
    {
        _loggerMock = new Mock<ILogger<ProcessBatchCommandHandler>>();
        _fileReaderMock = new Mock<IFileReaderAdapter>();
        _fileWriterMock = new Mock<IFileWriterAdapter>();
        _batchProcessorMock = new Mock<IBatchProcessor>();
        _handler = new ProcessBatchCommandHandler(
            _loggerMock.Object,
            _fileReaderMock.Object,
            _fileWriterMock.Object,
            _batchProcessorMock.Object);
        _fixture = new Fixture();
    }

    [Fact]
    public async Task Handle_ShouldProcessSingleFile_Successfully()
    {
        // Arrange
        var command = new ProcessBatchCommand("input", "output");
        var files = new[] { "input/lote-001.json" };
        var lote = CreateLote("LOTE-001", 2);
        var resultado = CreateResultadoLote("LOTE-001", 2, 1, 1);

        _fileReaderMock.Setup(r => r.ListFiles("input")).Returns(files);
        _fileReaderMock.Setup(r => r.ReadAsync("input/lote-001.json", CancellationToken.None)).ReturnsAsync(lote);
        _batchProcessorMock.Setup(p => p.Process(lote)).Returns(resultado);
        _fileWriterMock.Setup(w => w.WriteAsync(It.IsAny<string>(), resultado, It.IsAny<CancellationToken>()))
                      .Returns(Task.CompletedTask);

        // Act
       await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var expectedOutputPath = Path.Combine("output", "lote-001.json");
        _fileReaderMock.Verify(r => r.ListFiles("input"), Times.Once);
        _fileReaderMock.Verify(r => r.ReadAsync("input/lote-001.json", CancellationToken.None), Times.Once);
        _batchProcessorMock.Verify(p => p.Process(lote), Times.Once);
        _fileWriterMock.Verify(w => w.WriteAsync(expectedOutputPath, resultado, CancellationToken.None), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldProcessMultipleFiles_Successfully()
    {
        // Arrange
        var command = new ProcessBatchCommand("input", "output");
        var files = new[] { "input/lote-001.json", "input/lote-002.json" };
        
        var lote1 = CreateLote("LOTE-001", 1);
        var lote2 = CreateLote("LOTE-002", 3);
        var resultado1 = CreateResultadoLote("LOTE-001", 1, 1, 0);
        var resultado2 = CreateResultadoLote("LOTE-002", 3, 2, 1);

        _fileReaderMock.Setup(r => r.ListFiles("input")).Returns(files);
        _fileReaderMock.Setup(r => r.ReadAsync("input/lote-001.json", It.IsAny<CancellationToken>())).ReturnsAsync(lote1);
        _fileReaderMock.Setup(r => r.ReadAsync("input/lote-002.json", It.IsAny<CancellationToken>())).ReturnsAsync(lote2);
        _batchProcessorMock.Setup(p => p.Process(lote1)).Returns(resultado1);
        _batchProcessorMock.Setup(p => p.Process(lote2)).Returns(resultado2);
        _fileWriterMock.Setup(w => w.WriteAsync(It.IsAny<string>(), It.IsAny<BatchDto>(), It.IsAny<CancellationToken>()))
                      .Returns(Task.CompletedTask);

        // Act
        await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var expectedOutput1 = Path.Combine("output", "lote-001.json");
        var expectedOutput2 = Path.Combine("output", "lote-002.json");
        _fileReaderMock.Verify(r => r.ReadAsync("input/lote-001.json", It.IsAny<CancellationToken>()), Times.Once);
        _fileReaderMock.Verify(r => r.ReadAsync("input/lote-002.json", It.IsAny<CancellationToken>()), Times.Once);
        _batchProcessorMock.Verify(p => p.Process(lote1), Times.Once);
        _batchProcessorMock.Verify(p => p.Process(lote2), Times.Once);
        _fileWriterMock.Verify(w => w.WriteAsync(expectedOutput1, resultado1, It.IsAny<CancellationToken>()), Times.Once);
        _fileWriterMock.Verify(w => w.WriteAsync(expectedOutput2, resultado2, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldHandleEmptyFilesList()
    {
        // Arrange
        var command = new ProcessBatchCommand("input", "output");
        var files = Array.Empty<string>();

        _fileReaderMock.Setup(r => r.ListFiles("input")).Returns(files);

        // Act
        await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        _fileReaderMock.Verify(r => r.ListFiles("input"), Times.Once);
        _fileReaderMock.Verify(r => r.ReadAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        _batchProcessorMock.Verify(p => p.Process(It.IsAny<Batch>()), Times.Never);
        _fileWriterMock.Verify(w => w.WriteAsync(It.IsAny<string>(), It.IsAny<BatchDto>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_ShouldConstructCorrectOutputPath()
    {
        // Arrange
        var command = new ProcessBatchCommand("C:/input/path", "C:/output/path");
        var files = new[] { "C:/input/path/subfolder/lote-001.json" };
        var lote = CreateLote("LOTE-001", 1);
        var resultado = CreateResultadoLote("LOTE-001", 1, 1, 0);

        _fileReaderMock.Setup(r => r.ListFiles("C:/input/path")).Returns(files);
        _fileReaderMock.Setup(r => r.ReadAsync("C:/input/path/subfolder/lote-001.json", It.IsAny<CancellationToken>())).ReturnsAsync(lote);
        _batchProcessorMock.Setup(p => p.Process(lote)).Returns(resultado);
        _fileWriterMock.Setup(w => w.WriteAsync(It.IsAny<string>(), resultado, It.IsAny<CancellationToken>()))
                      .Returns(Task.CompletedTask);

        // Act
        await _handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var expectedOutputPath = Path.Combine("C:/output/path", "lote-001.json");
        _fileWriterMock.Verify(w => w.WriteAsync(expectedOutputPath, resultado, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldHandleCancellationToken()
    {
        // Arrange
        var command = new ProcessBatchCommand("input", "output");
        var files = Array.Empty<string>();
        var cancellationToken = new CancellationToken();

        _fileReaderMock.Setup(r => r.ListFiles("input")).Returns(files);

        // Act
        await _handler.HandleAsync(command, cancellationToken);

        // Assert
        _fileReaderMock.Verify(r => r.ListFiles("input"), Times.Once);
    }

    private Batch CreateLote(string loteId, int documentCount)
    {
        var documentos = new List<Document>();
        for (int i = 1; i <= documentCount; i++)
        {
            documentos.Add(new Document
            {
                Id = $"DOC-{i:D3}",
                Tipo = "NFE",
                Numero = $"NUM-{i}",
                Serie = "1",
                Valor = _fixture.Create<decimal>(),
                CnpjEmitente = _fixture.Create<string>(),
                CnpjDestinatario = _fixture.Create<string>(),
                DataEmissao = _fixture.Create<DateTime>()
            });
        }

        return new Batch 
        { 
            LoteId = loteId, 
            Documentos = documentos 
        };
    }

    private static BatchDto CreateResultadoLote(string loteId, int total, int validos, int invalidos)
    {
        var documentos = new List<DocumentDto>();
        
        for (int i = 1; i <= validos; i++)
        {
            documentos.Add(new DocumentDto($"DOC-{i:D3}", "VALIDO", new List<string>()));
        }
        
        for (int i = validos + 1; i <= total; i++)
        {
            documentos.Add(new DocumentDto($"DOC-{i:D3}", "INVALIDO", new List<string> { "erro teste" }));
        }

        return new(
            LoteId: loteId,
            TotalDocumentos: total,
            Validos: validos,
            Invalidos: invalidos,
            Documentos: documentos
        );
    }
}