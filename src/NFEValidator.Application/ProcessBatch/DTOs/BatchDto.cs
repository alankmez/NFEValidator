namespace NFEValidator.Application.ProcessBatch.DTOs;

public record BatchDto(
    string LoteId,
    int TotalDocumentos,
    int Validos,
    int Invalidos,
    List<DocumentDto> Documentos);

//public class BatchDto
//{
//    public string LoteId { get; set; }
//    public int TotalDocumentos { get; set; }
//    public int Validos { get; set; }
//    public int Invalidos { get; set; }
//    public List<DocumentDto> Documentos { get; set; } = [];
//}