using NFEValidator.Application.ProcessBatch.DTOs;

namespace NFEValidator.UnitTests.Application.DTOs;

public class ResultadoLoteTests
{
    [Fact]
    public void ResultadoLote_ShouldInitializeWithDefaultValues()
    {
        // Act
        var resultado = new BatchDto(null!, 0, 0, 0, []);

        // Assert
        resultado.LoteId.Should().BeNull();
        resultado.TotalDocumentos.Should().Be(0);
        resultado.Validos.Should().Be(0);
        resultado.Invalidos.Should().Be(0);
        resultado.Documentos.Should().NotBeNull();
        resultado.Documentos.Should().BeEmpty();
    }

    [Fact]
    public void ResultadoLote_ShouldAllowPropertyAssignment()
    {
        // Arrange & Act
        var resultado = new BatchDto(
            "LOTE-001",
            10,
            7,
            3,
            [
                new("DOC-001", "VALIDO", []),
                new("DOC-002", "INVALIDO", ["erro teste"])
            ]);

        // Assert
        resultado.LoteId.Should().Be("LOTE-001");
        resultado.TotalDocumentos.Should().Be(10);
        resultado.Validos.Should().Be(7);
        resultado.Invalidos.Should().Be(3);
        resultado.Documentos.Should().HaveCount(2);
    }

    [Fact]
    public void ResultadoLote_ShouldHandleNullValues()
    {
        // Arrange & Act
        var resultado = new BatchDto(null!, 0, 0, 0, null!);

        // Assert
        resultado.LoteId.Should().BeNull();
        resultado.Documentos.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("LOTE-001")]
    [InlineData("LOTE WITH SPACES")]
    [InlineData("123456789")]
    public void ResultadoLote_ShouldAcceptVariousLoteIdFormats(string loteId)
    {
        // Arrange & Act
        var resultado = new BatchDto(loteId, 0, 0, 0, []);

        // Assert
        resultado.LoteId.Should().Be(loteId);
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 1, 0)]
    [InlineData(1, 0, 1)]
    [InlineData(100, 50, 50)]
    [InlineData(1000, 999, 1)]
    public void ResultadoLote_ShouldAcceptVariousCountCombinations(int total, int validos, int invalidos)
    {
        // Arrange & Act
        var resultado = new BatchDto("LOTE-TEST", total, validos, invalidos, []);

        // Assert
        resultado.TotalDocumentos.Should().Be(total);
        resultado.Validos.Should().Be(validos);
        resultado.Invalidos.Should().Be(invalidos);
    }

    [Fact]
    public void ResultadoLote_ShouldAllowModificationOfDocumentosList()
    {
        // Arrange
        var documentos = new List<DocumentDto>();
        var resultado = new BatchDto("LOTE-TEST", 0, 0, 0, documentos);
        var documento = new DocumentDto("DOC-001", "VALIDO", []);

        // Act
        documentos.Add(documento);

        // Assert
        resultado.Documentos.Should().HaveCount(1);
        resultado.Documentos[0].Should().Be(documento);
    }
}