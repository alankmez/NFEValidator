using NFEValidator.Application.ProcessBatch.DTOs;

namespace NFEValidator.UnitTests.Application.DTOs;

public class ResultadoDocumentoTests
{
    [Fact]
    public void ResultadoDocumento_ShouldCreateWithAllProperties()
    {
        // Arrange
        var id = "DOC-001";
        var status = "VALIDO";
        var erros = new List<string> { "erro1", "erro2" };

        // Act
        var resultado = new DocumentDto(id, status, erros);

        // Assert
        resultado.Id.Should().Be(id);
        resultado.Status.Should().Be(status);
        resultado.Erros.Should().BeSameAs(erros);
        resultado.Erros.Should().HaveCount(2);
        resultado.Erros.Should().Contain("erro1");
        resultado.Erros.Should().Contain("erro2");
    }

    [Fact]
    public void ResultadoDocumento_ShouldHandleEmptyErrorsList()
    {
        // Arrange & Act
        var resultado = new DocumentDto("DOC-001", "VALIDO", []);

        // Assert
        resultado.Erros.Should().BeEmpty();
    }

    [Fact]
    public void ResultadoDocumento_ShouldHandleNullErrorsList()
    {
        // Arrange & Act
        var resultado = new DocumentDto("DOC-001", "VALIDO", null!);

        // Assert
        resultado.Erros.Should().BeNull();
    }

    [Theory]
    [InlineData("VALIDO")]
    [InlineData("INVALIDO")]
    [InlineData("PENDENTE")]
    [InlineData("")]
    [InlineData("   ")]
    public void ResultadoDocumento_ShouldAcceptVariousStatusValues(string status)
    {
        // Arrange & Act
        var resultado = new DocumentDto("DOC-001", status, []);

        // Assert
        resultado.Status.Should().Be(status);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("DOC-001")]
    [InlineData("DOCUMENTO_COM_UNDERSCORE")]
    [InlineData("123456789")]
    [InlineData("DOC WITH SPACES")]
    public void ResultadoDocumento_ShouldAcceptVariousIdFormats(string id)
    {
        // Arrange & Act
        var resultado = new DocumentDto(id, "VALIDO", []);

        // Assert
        resultado.Id.Should().Be(id);
    }

    [Fact]
    public void ResultadoDocumento_ShouldHandleSpecialCharactersInErrors()
    {
        // Arrange
        var erros = new List<string>
        {
            "erro com acentuação",
            "erro com \"aspas\"",
            "erro com 'apostrofes'",
            "erro com\nnova linha",
            "erro com\ttab"
        };

        // Act
        var resultado = new DocumentDto("DOC-001", "INVALIDO", erros);

        // Assert
        resultado.Erros.Should().HaveCount(5);
        resultado.Erros.Should().Contain("erro com acentuação");
        resultado.Erros.Should().Contain("erro com \"aspas\"");
        resultado.Erros.Should().Contain("erro com 'apostrofes'");
        resultado.Erros.Should().Contain("erro com\nnova linha");
        resultado.Erros.Should().Contain("erro com\ttab");
    }

    [Fact]
    public void ResultadoDocumento_ShouldHandleLargeErrorsList()
    {
        // Arrange
        var erros = new List<string>();
        for (int i = 1; i <= 1000; i++)
        {
            erros.Add($"Erro número {i}");
        }

        // Act
        var resultado = new DocumentDto("DOC-001", "INVALIDO", erros);

        // Assert
        resultado.Erros.Should().HaveCount(1000);
        resultado.Erros[0].Should().Be("Erro número 1");
        resultado.Erros[999].Should().Be("Erro número 1000");
    }

    [Fact]
    public void ResultadoDocumento_ShouldAllowErrorsListModification()
    {
        // Arrange
        var erros = new List<string> { "erro inicial" };
        var resultado = new DocumentDto("DOC-001", "INVALIDO", erros);

        // Act
        resultado.Erros.Add("novo erro");

        // Assert
        resultado.Erros.Should().HaveCount(2);
        resultado.Erros.Should().Contain("erro inicial");
        resultado.Erros.Should().Contain("novo erro");
    }
}