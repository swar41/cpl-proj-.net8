namespace FNF.EscrowAutomation.CPL.Core.DTO.SmartView;

public class SmartViewUploadResponseDto
{
    public string DocumentId { get; set; } = string.Empty;
    public string DocumentUrl { get; set; } = string.Empty;
    public bool IsSuccess { get; set; }
    public string? ErrorMessage { get; set; }
}
