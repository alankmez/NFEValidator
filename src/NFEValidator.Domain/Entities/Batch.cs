namespace NFEValidator.Domain.Entities;

public class Batch
{
    public string LoteId { get; init; }
    public List<Document> Documentos { get; init; }
}