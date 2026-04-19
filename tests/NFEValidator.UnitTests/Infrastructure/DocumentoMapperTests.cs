using NFEValidator.Infrastructure.FileSystem.DTOs;
using NFEValidator.Infrastructure.FileSystem.Mappers;

namespace NFEValidator.UnitTests.Infrastructure;

public class DocumentoMapperTests
{
    [Fact]
    public void ToDomain_ShouldMapAllProperties_WhenDtoIsValid()
    {
        // Arrange
        var dto = new DocumentDto(
            Id: "DOC-001",
            Tipo: "NFE",
            Numero: "123456",
            Serie: "1",
            Valor: 1500.50m,
            CnpjEmitente: "12345678901234",
            CnpjDestinatario: "98765432109876",
            DataEmissao: "2024-01-15T10:30:00");

        // Act
        var domain = dto.ToDomain();

        // Assert
        domain.Id.Should().Be("DOC-001");
        domain.Tipo.Should().Be("NFE");
        domain.Numero.Should().Be("123456");
        domain.Serie.Should().Be("1");
        domain.Valor.Should().Be(1500.50m);
        domain.CnpjEmitente.Should().Be("12345678901234");
        domain.CnpjDestinatario.Should().Be("98765432109876");
        domain.DataEmissao.Should().Be(new DateTime(2024, 1, 15, 10, 30, 0));
    }

    [Fact]
    public void ToDomain_ShouldHandleNullValor()
    {
        // Arrange
        var dto = new DocumentDto(
            Id: "DOC-001",
            Tipo: "NFE",
            Numero: "123456",
            Serie: "1",
            Valor: null,
            CnpjEmitente: "12345678901234",
            CnpjDestinatario: "98765432109876",
            DataEmissao: "2024-01-15T10:30:00");

        // Act
        var domain = dto.ToDomain();

        // Assert
        domain.Valor.Should().Be(0m);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ToDomain_ShouldHandleNullOrEmptyCnpjDestinatario(string cnpjDestinatario)
    {
        // Arrange
        var dto = new DocumentDto(
            Id: "DOC-001",
            Tipo: "NFE",
            Numero: "123456",
            Serie: "1",
            Valor: 1500.50m,
            CnpjEmitente: "12345678901234",
            CnpjDestinatario: cnpjDestinatario,
            DataEmissao: "2024-01-15T10:30:00");

        // Act
        var domain = dto.ToDomain();

        // Assert
        domain.CnpjDestinatario.Should().BeNull();
    }

    [Fact]
    public void ToDomain_ShouldHandleValidCnpjDestinatario()
    {
        // Arrange
        var dto = new DocumentDto(
            Id: "DOC-001",
            Tipo: "NFE",
            Numero: "123456",
            Serie: "1",
            Valor: 1500.50m,
            CnpjEmitente: "12345678901234",
            CnpjDestinatario: "98765432109876",
            DataEmissao: "2024-01-15T10:30:00");

        // Act
        var domain = dto.ToDomain();

        // Assert
        domain.CnpjDestinatario.Should().Be("98765432109876");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("invalid-date")]
    [InlineData("2024-13-45")]
    public void ToDomain_ShouldReturnDefaultDateTime_WhenDataEmissaoIsInvalid(string dataEmissao)
    {
        // Arrange
        var dto = new DocumentDto(
            Id: "DOC-001",
            Tipo: "NFE",
            Numero: "123456",
            Serie: "1",
            Valor: 1500.50m,
            CnpjEmitente: "12345678901234",
            CnpjDestinatario: "98765432109876",
            DataEmissao: dataEmissao);

        // Act
        var domain = dto.ToDomain();

        // Assert
        domain.DataEmissao.Should().Be(default);
    }

    [Theory]
    [InlineData("2024-01-15")]
    [InlineData("2024-01-15T10:30:00")]
    [InlineData("2024-01-15T10:30:00Z")]
    [InlineData("2024-01-15 10:30:00")]
    public void ToDomain_ShouldParseValidDateFormats(string dataEmissao)
    {
        // Arrange
        var dto = new DocumentDto(
            Id: "DOC-001",
            Tipo: "NFE",
            Numero: "123456",
            Serie: "1",
            Valor: 1500.50m,
            CnpjEmitente: "12345678901234",
            CnpjDestinatario: "98765432109876",
            DataEmissao: dataEmissao);

        // Act
        var domain = dto.ToDomain();

        // Assert
        domain.DataEmissao.Should().NotBe(default);
        domain.DataEmissao.Year.Should().Be(2024);
        domain.DataEmissao.Month.Should().Be(1);
        domain.DataEmissao.Day.Should().Be(15);
    }
}