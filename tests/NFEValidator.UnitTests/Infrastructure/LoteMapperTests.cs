using NFEValidator.Infrastructure.FileSystem.DTOs;
using NFEValidator.Infrastructure.FileSystem.Mappers;

namespace NFEValidator.UnitTests.Infrastructure;

public class LoteMapperTests
{
    [Fact]
    public void ToDomain_ShouldMapAllProperties_WhenDtoIsValid()
    {
        // Arrange
        var documentosDto = new List<DocumentDto>
        {
            new("DOC-001", "NFE", "123", "1", 100m, "12345678901234", "98765432109876", "2024-01-15T10:30:00"),
            new("DOC-002", "NFE", "456", "2", 200m, "12345678901234", null, "2024-01-16T10:30:00")
        };

        var loteDto = new BatchDto("LOTE-001", documentosDto);

        // Act
        var domain = loteDto.ToDomain();

        // Assert
        domain.LoteId.Should().Be("LOTE-001");
        domain.Documentos.Should().HaveCount(2);
        
        domain.Documentos[0].Id.Should().Be("DOC-001");
        domain.Documentos[0].Tipo.Should().Be("NFE");
        domain.Documentos[0].Numero.Should().Be("123");
        domain.Documentos[0].Serie.Should().Be("1");
        domain.Documentos[0].Valor.Should().Be(100m);
        domain.Documentos[0].CnpjEmitente.Should().Be("12345678901234");
        domain.Documentos[0].CnpjDestinatario.Should().Be("98765432109876");
        
        domain.Documentos[1].Id.Should().Be("DOC-002");
        domain.Documentos[1].CnpjDestinatario.Should().BeNull();
    }

    [Fact]
    public void ToDomain_ShouldHandleNullDocumentosList()
    {
        // Arrange
        var loteDto = new BatchDto("LOTE-001", null);

        // Act
        var domain = loteDto.ToDomain();

        // Assert
        domain.LoteId.Should().Be("LOTE-001");
        domain.Documentos.Should().BeEmpty();
    }

    [Fact]
    public void ToDomain_ShouldHandleEmptyDocumentosList()
    {
        // Arrange
        var loteDto = new BatchDto("LOTE-001", new List<DocumentDto>());

        // Act
        var domain = loteDto.ToDomain();

        // Assert
        domain.LoteId.Should().Be("LOTE-001");
        domain.Documentos.Should().BeEmpty();
    }

    [Fact]
    public void ToDomain_ShouldMapLargeDocumentsList()
    {
        // Arrange
        var documentosDto = new List<DocumentDto>();
        
        for (int i = 1; i <= 1000; i++)
        {
            documentosDto.Add(new DocumentDto(
                $"DOC-{i:D4}",
                "NFE",
                $"NUM-{i}",
                "1",
                i * 100m,
                "12345678901234",
                i % 2 == 0 ? "98765432109876" : null,
                $"2024-01-{(i % 28) + 1:D2}T10:30:00"));
        }

        var loteDto = new BatchDto("LOTE-001", documentosDto);

        // Act
        var domain = loteDto.ToDomain();

        // Assert
        domain.LoteId.Should().Be("LOTE-001");
        domain.Documentos.Should().HaveCount(1000);
        domain.Documentos.Should().OnlyContain(d => d.Tipo == "NFE");
        domain.Documentos.Count(d => d.CnpjDestinatario != null).Should().Be(500);
        domain.Documentos.Count(d => d.CnpjDestinatario == null).Should().Be(500);
    }

    [Fact]
    public void ToDomain_ShouldHandleDocumentosWithDifferentDataTypes()
    {
        // Arrange
        var documentosDto = new List<DocumentDto>
        {
            new("DOC-001", "NFE", "123", "1", 100.50m, "12345678901234", "98765432109876", "2024-01-15T10:30:00"),
            new("DOC-002", "NFE", "456", "2", null, "12345678901234", "", "invalid-date"),
            new("DOC-003", "NFE", "789", "3", 0m, "12345678901234", "   ", null)
        };

        var loteDto = new BatchDto("LOTE-001", documentosDto);

        // Act
        var domain = loteDto.ToDomain();

        // Assert
        domain.Documentos.Should().HaveCount(3);
        
        domain.Documentos[0].Valor.Should().Be(100.50m);
        domain.Documentos[0].CnpjDestinatario.Should().Be("98765432109876");
        domain.Documentos[0].DataEmissao.Should().Be(new DateTime(2024, 1, 15, 10, 30, 0));
        
        domain.Documentos[1].Valor.Should().Be(0m);
        domain.Documentos[1].CnpjDestinatario.Should().BeNull();
        domain.Documentos[1].DataEmissao.Should().Be(default);
        
        domain.Documentos[2].Valor.Should().Be(0m);
        domain.Documentos[2].CnpjDestinatario.Should().BeNull();
        domain.Documentos[2].DataEmissao.Should().Be(default);
    }
}