using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Logging;
using NFEValidator.Application.ProcessBatch;
using NFEValidator.Domain.Entities;

namespace NFEValidator.UnitTests.Application;

public class BatchProcessorTests
{
    private readonly Mock<ILogger<BatchProcessor>> _loggerMock;
    private readonly Mock<IValidator<Document>> _validatorMock;
    private readonly BatchProcessor _batchProcessor;
    private readonly Fixture _fixture;

    public BatchProcessorTests()
    {
        _loggerMock = new Mock<ILogger<BatchProcessor>>();
        _validatorMock = new Mock<IValidator<Document>>();
        _batchProcessor = new BatchProcessor(_loggerMock.Object, _validatorMock.Object);
        _fixture = new Fixture();
    }

    [Fact]
    public void Process_ShouldReturnCorrectResult_WhenAllDocumentsAreValid()
    {
        // Arrange
        var documentos = CreateDocumentos(3);
        var lote = new Batch 
        { 
            LoteId = "LOTE-001", 
            Documentos = documentos 
        };

        _validatorMock.Setup(v => v.Validate(It.IsAny<Document>()))
                     .Returns(new ValidationResult());

        // Act
        var resultado = _batchProcessor.Process(lote);

        // Assert
        resultado.LoteId.Should().Be("LOTE-001");
        resultado.TotalDocumentos.Should().Be(3);
        resultado.Validos.Should().Be(3);
        resultado.Invalidos.Should().Be(0);
        resultado.Documentos.Should().HaveCount(3);
        resultado.Documentos.Should().OnlyContain(d => d.Status == "VALIDO");
        resultado.Documentos.Should().OnlyContain(d => d.Erros.Count == 0);
    }

    [Fact]
    public void Process_ShouldReturnCorrectResult_WhenAllDocumentsAreInvalid()
    {
        // Arrange
        var documentos = CreateDocumentos(2);
        var lote = new Batch 
        { 
            LoteId = "LOTE-001", 
            Documentos = documentos 
        };

        var validationErrors = new List<ValidationFailure>
        {
            new("Tipo", "tipo invalido"),
            new("Valor", "valor deve ser maior que zero")
        };

        _validatorMock.Setup(v => v.Validate(It.IsAny<Document>()))
                     .Returns(new ValidationResult(validationErrors));

        // Act
        var resultado = _batchProcessor.Process(lote);

        // Assert
        resultado.LoteId.Should().Be("LOTE-001");
        resultado.TotalDocumentos.Should().Be(2);
        resultado.Validos.Should().Be(0);
        resultado.Invalidos.Should().Be(2);
        resultado.Documentos.Should().HaveCount(2);
        resultado.Documentos.Should().OnlyContain(d => d.Status == "INVALIDO");
        resultado.Documentos.Should().OnlyContain(d => d.Erros.Contains("tipo invalido"));
        resultado.Documentos.Should().OnlyContain(d => d.Erros.Contains("valor deve ser maior que zero"));
    }

    [Fact]
    public void Process_ShouldDetectDuplicateDocuments()
    {
        // Arrange
        var documento1 = new Document { 
            Id = "DOC-001", 
            Tipo = "NFE", 
            Numero = "123",
            Serie = "1", 
            Valor = 100m, 
            CnpjEmitente = "12345678901234", 
            CnpjDestinatario = null, 
            DataEmissao = DateTime.Now 
        };

        var documento2 = new Document { 
            Id = "DOC-002", 
            Tipo = "NFE", 
            Numero = "123", 
            Serie = "1", 
            Valor = 200m, 
            CnpjEmitente = "12345678901234", 
            CnpjDestinatario = null, 
            DataEmissao = DateTime.Now 
        }; // Mesmo tipo, serie, numero e cnpjEmitente

        var lote = new Batch 
        { 
            LoteId = "LOTE-001", 
            Documentos = [documento1, documento2] 
        };

        _validatorMock.Setup(v => v.Validate(It.IsAny<Document>()))
                     .Returns(new ValidationResult());

        // Act
        var resultado = _batchProcessor.Process(lote);

        // Assert
        resultado.TotalDocumentos.Should().Be(2);
        resultado.Validos.Should().Be(1);
        resultado.Invalidos.Should().Be(1);
        
        var documentoValido = resultado.Documentos.Single(d => d.Status == "VALIDO");
        var documentoInvalido = resultado.Documentos.Single(d => d.Status == "INVALIDO");
        
        documentoValido.Id.Should().Be("DOC-001");
        documentoInvalido.Id.Should().Be("DOC-002");
        documentoInvalido.Erros.Should().Contain("documento duplicado");
    }

    [Fact]
    public void Process_ShouldHandleMixedValidAndInvalidDocuments()
    {
        // Arrange
        var documentos = CreateDocumentos(3);
        var lote = new Batch 
        { 
            LoteId = "LOTE-001", 
            Documentos = documentos 
        };

        _validatorMock.SetupSequence(v => v.Validate(It.IsAny<Document>()))
                     .Returns(new ValidationResult()) // Válido
                     .Returns(new ValidationResult(new List<ValidationFailure> { new("Valor", "valor invalido") })) // Inválido
                     .Returns(new ValidationResult()); // Válido

        // Act
        var resultado = _batchProcessor.Process(lote);

        // Assert
        resultado.TotalDocumentos.Should().Be(3);
        resultado.Validos.Should().Be(2);
        resultado.Invalidos.Should().Be(1);
        resultado.Documentos.Count(d => d.Status == "VALIDO").Should().Be(2);
        resultado.Documentos.Count(d => d.Status == "INVALIDO").Should().Be(1);
    }

    [Fact]
    public void Process_ShouldHandleEmptyDocumentsList()
    {
        // Arrange
        var lote = new Batch 
        { 
            LoteId = "LOTE-001", 
            Documentos = [] 
        };

        // Act
        var resultado = _batchProcessor.Process(lote);

        // Assert
        resultado.LoteId.Should().Be("LOTE-001");
        resultado.TotalDocumentos.Should().Be(0);
        resultado.Validos.Should().Be(0);
        resultado.Invalidos.Should().Be(0);
        resultado.Documentos.Should().BeEmpty();
    }

    [Fact]
    public void Processar_ShouldHandleDocumentWithValidationAndDuplicateErrors()
    {
        // Arrange
        var documento1 = new Document 
        { 
            Id = "DOC-001", 
            Tipo = "NFE", 
            Numero = "123",
            Serie = "1", 
            Valor = 100m, 
            CnpjEmitente = "12345678901234", 
            CnpjDestinatario = null, 
            DataEmissao = DateTime.Now 
        };

        var documento2 = new Document 
        { 
            Id = "DOC-002", 
            Tipo = "NFE", 
            Numero = "123",
            Serie = "1", 
            Valor = 0m, 
            CnpjEmitente = "12345678901234", 
            CnpjDestinatario = null, 
            DataEmissao = DateTime.Now 
        }; // Mesmo documento + valor inválido

        var lote = new Batch 
        { 
            LoteId = "LOTE-001", 
            Documentos = new List<Document> { documento1, documento2 } 
        };

        _validatorMock.SetupSequence(v => v.Validate(It.IsAny<Document>()))
                     .Returns(new ValidationResult()) // Documento1: válido
                     .Returns(new ValidationResult(new List<ValidationFailure> { new("Valor", "valor deve ser maior que zero") })); // Documento2: valor inválido

        // Act
        var resultado = _batchProcessor.Process(lote);

        // Assert
        resultado.Validos.Should().Be(1);
        resultado.Invalidos.Should().Be(1);
        
        var documentoInvalido = resultado.Documentos.Single(d => d.Id == "DOC-002");
        documentoInvalido.Erros.Should().Contain("valor deve ser maior que zero");
        documentoInvalido.Erros.Should().Contain("documento duplicado");
        documentoInvalido.Erros.Should().HaveCount(2);
    }

    private List<Document> CreateDocumentos(int count)
    {
        var documentos = new List<Document>();

        for (int i = 1; i <= count; i++)
        {
            documentos.Add(new Document
            {
                Id = $"DOC-{i:D3}",
                Tipo = "NFE",
                Numero = $"NUM-{i}",
                Serie = $"SERIE-{i}",
                Valor = _fixture.Create<decimal>(),
                CnpjEmitente = $"CNPJ-{i:D14}",
                CnpjDestinatario = i % 2 == 0 ? $"CNPJ-DEST-{i:D14}" : null,
                DataEmissao = DateTime.Now.AddDays(-i)
            });
        }

        return documentos;
    }
}