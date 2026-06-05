namespace FNF.EscrowAutomation.CPL.Core.DTO.Orders;

public class SpsOrderStatusUpdateDto
{
    public string OrderId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? StatusReason { get; set; }
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
}
