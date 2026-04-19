using NFEValidator.Domain.Entities;

namespace NFEValidator.UnitTests.Domain;

public class BatchTests
{
    private readonly Fixture _fixture;

    public BatchTests()
    {
        _fixture = new Fixture();
    }

    [Fact]
    public void Lote_ShouldCreateWithValidParameters()
    {
        // Arrange
        var loteId = "LOTE-001";
        var documentos = CreateDocumentosList(3);

        // Act
        var lote = new Batch 
        { 
            LoteId = loteId, 
            Documentos = documentos 
        };

        // Assert
        lote.LoteId.Should().Be(loteId);
        lote.Documentos.Should().HaveCount(3);
        lote.Documentos.Should().BeSameAs(documentos);
    }

    [Fact]
    public void Lote_ShouldAllowEmptyDocumentosList()
    {
        // Arrange
        var loteId = "LOTE-001";
        var documentos = new List<Document>();

        // Act
        var lote = new Batch 
        { 
            LoteId = loteId, 
            Documentos = documentos 
        };

        // Assert
        lote.LoteId.Should().Be(loteId);
        lote.Documentos.Should().BeEmpty();
    }

    private List<Document> CreateDocumentosList(int count)
    {
        var documentos = new List<Document>();

        for (int i = 0; i < count; i++)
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

        return documentos;
    }
}