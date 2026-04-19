using NFEValidator.Application.ProcessBatch.Validators;
using NFEValidator.Domain.Entities;

namespace NFEValidator.UnitTests.Application;

public class DocumentoValidatorTests
{
    private readonly DocumentValidator _validator;

    public DocumentoValidatorTests()
    {
        _validator = new DocumentValidator();
    }

    [Fact]
    public void DocumentoValidator_ShouldPassValidation_WhenDocumentIsValid()
    {
        // Arrange
        var documento = CreateValidDocumento();

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    [Theory]
    [InlineData("ABC")]
    [InlineData("")]
    [InlineData("nfe")]
    [InlineData("NF-e")]
    public void DocumentoValidator_ShouldFailValidation_WhenTipoIsInvalid(string tipo)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = tipo,
            Numero = "123456",
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = "98765432109876",
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "tipo invalido");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void DocumentoValidator_ShouldFailValidation_WhenNumeroIsEmpty(string numero)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = numero,
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = "98765432109876",
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "numero nao informado");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void DocumentoValidator_ShouldFailValidation_WhenSerieIsEmpty(string serie)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "123456",
            Serie = serie,
            Valor = 1500.50m,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = "98765432109876",
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "serie nao informada");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100.50)]
    public void DocumentoValidator_ShouldFailValidation_WhenValorIsZeroOrNegative(decimal valor)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "123456",
            Serie = "1",
            Valor = valor,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = "98765432109876",
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "valor deve ser maior que zero");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    [InlineData("123")]
    [InlineData("1234567890123")]
    [InlineData("123456789012345")]
    [InlineData("abcd1234567890")]
    [InlineData("12.345.678/0001-90")]
    public void DocumentoValidator_ShouldFailValidation_WhenCnpjEmitenteIsInvalid(string cnpjEmitente)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "123456",
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = cnpjEmitente,
            CnpjDestinatario = "98765432109876",
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "cnpjEmitente invalido");
    }

    [Theory]
    [InlineData("123")]
    [InlineData("1234567890123")]
    [InlineData("123456789012345")]
    [InlineData("abcd1234567890")]
    [InlineData("12.345.678/0001-90")]
    public void DocumentoValidator_ShouldFailValidation_WhenCnpjDestinatarioIsInvalid(string cnpjDestinatario)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "123456",
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = cnpjDestinatario,
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "cnpjDestinatario invalido");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void DocumentoValidator_ShouldPassValidation_WhenCnpjDestinatarioIsEmptyOrWhitespace(string cnpjDestinatario)
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "123456",
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = cnpjDestinatario,
            DataEmissao = DateTime.Now
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void DocumentoValidator_ShouldFailValidation_WhenDataEmissaoIsDefault()
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "NFE",
            Numero = "123456",
            Serie = "1",
            Valor = 1500.50m,
            CnpjEmitente = "12345678901234",
            CnpjDestinatario = "98765432109876",
            DataEmissao = default
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "dataEmissao invalida");
    }

    [Fact]
    public void DocumentoValidator_ShouldAccumulateMultipleErrors()
    {
        // Arrange
        var documento = new Document
        {
            Id = "DOC-001",
            Tipo = "INVALID_TYPE",
            Numero = "",
            Serie = "",
            Valor = -100m,
            CnpjEmitente = "invalid_cnpj",
            CnpjDestinatario = "invalid_cnpj_dest",
            DataEmissao = default
        };

        // Act
        var result = _validator.Validate(documento);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().HaveCount(7);
        result.Errors.Select(e => e.ErrorMessage).Should().Contain(
        [
            "tipo invalido",
            "numero nao informado",
            "serie nao informada",
            "valor deve ser maior que zero",
            "cnpjEmitente invalido",
            "cnpjDestinatario invalido",
            "dataEmissao invalida"
        ]);
    }

    private static Document CreateValidDocumento() => new()
    {
        Id = "DOC-001",
        Tipo = "NFE",
        Numero = "123456",
        Serie = "1",
        Valor = 1500.50m,
        CnpjEmitente = "12345678901234",
        CnpjDestinatario = "98765432109876",
        DataEmissao = DateTime.Now
    };
}