namespace FNF.EscrowAutomation.CPL.Core.DTO.Verification;

public class DataVerificationResultDto
{
    public string OrderId { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public IReadOnlyList<string> DiscrepancyNotes { get; set; } = [];
    public DateTimeOffset VerifiedAt { get; set; } = DateTimeOffset.UtcNow;
}
public class DataVerificationMessage
{
    public Guid CorrelationId { get; set; }
    public Guid OrderId { get; set; }
    public string Message { get; set; }
}