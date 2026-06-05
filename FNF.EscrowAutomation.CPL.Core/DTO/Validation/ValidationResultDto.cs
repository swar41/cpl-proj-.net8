namespace FNF.EscrowAutomation.CPL.Core.DTO.Validation;

public class ValidationResultDto
{
    public Guid OrderId { get; set; } = Guid.Empty;
    public bool IsValid { get; set; }
    public IReadOnlyList<ValidationErrorDto> Errors { get; set; } = [];
    public DateTimeOffset ValidatedAt { get; set; } = DateTimeOffset.UtcNow;
}
