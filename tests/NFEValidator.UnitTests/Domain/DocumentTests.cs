using NFEValidator.Domain.Entities;

namespace NFEValidator.UnitTests.Domain;

public class DocumentTests
{
    [Fact]
    public void Documento_ShouldCreateWithValidParameters()
    {
        // Arrange
        var id = "DOC-001";
        var tipo = "NFE";
        var numero = "123456";
        var serie = "1";
        var valor = 1500.50m;
        var cnpjEmitente = "12345678901234";
        var cnpjDestinatario = "98765432109876";
        var dataEmissao = DateTime.Now;

        // Act
        var documento = new Document
        {
            Id = id,
            Tipo = tipo,
            Numero = numero,
            Serie = serie,
            Valor = valor,
            CnpjEmitente = cnpjEmitente,
            CnpjDestinatario = cnpjDestinatario,
            DataEmissao = dataEmissao
        };

        // Assert
        documento.Id.Should().Be(id);
        documento.Tipo.Should().Be(tipo);
        documento.Numero.Should().Be(numero);
        documento.Serie.Should().Be(serie);
        documento.Valor.Should().Be(valor);
        documento.CnpjEmitente.Should().Be(cnpjEmitente);
        documento.CnpjDestinatario.Should().Be(cnpjDestinatario);
        documento.DataEmissao.Should().Be(dataEmissao);
    }

    [Fact]
    public void Documento_ShouldAllowNullCnpjDestinatario()
    {
        // Arrange & Act
        var documento = new Document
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

        // Assert
        documento.CnpjDestinatario.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Documento_ShouldAllowEmptyOrWhitespaceStrings(string value)
    {
        // Arrange & Act
        var documento = new Document
        {
            Id = value,
            Tipo = value,
            Numero = value,
            Serie = value,
            Valor = 100m,
            CnpjEmitente = value,
            CnpjDestinatario = value,
            DataEmissao = DateTime.Now
        };

        // Assert
        documento.Should().NotBeNull();
    }
}