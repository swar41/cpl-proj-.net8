namespace FNF.EscrowAutomation.CPL.Core.DTO.SmartView;

public class SmartViewUploadRequestDto
{
    public string OrderId { get; set; } = string.Empty;
    public string FolderId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public byte[] FileContent { get; set; } = [];
    public string ContentType { get; set; } = "application/pdf";
}
