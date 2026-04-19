namespace NFEValidator.Domain.Entities;

public class Document
{
    public string Id { get; init; }
    public string Tipo { get; init; }
    public string Numero { get; init; }
    public string Serie { get; init; }
    public decimal Valor { get; init; }
    public string CnpjEmitente { get; init; }
    public string? CnpjDestinatario { get; init; }
    public DateTime DataEmissao { get; init; }
}