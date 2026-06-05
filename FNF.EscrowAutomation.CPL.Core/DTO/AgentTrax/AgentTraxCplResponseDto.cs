namespace FNF.EscrowAutomation.CPL.Core.DTO.AgentTrax;

public class AgentTraxCplResponseDto
{
    public string CplId { get; set; } = string.Empty;
    public string CplNumber { get; set; } = string.Empty;
    public string DocumentUrl { get; set; } = string.Empty;
    public byte[]? DocumentContent { get; set; }
    public string ContentType { get; set; } = "application/pdf";
    public DateTimeOffset GeneratedAt { get; set; } = DateTimeOffset.UtcNow;
}
