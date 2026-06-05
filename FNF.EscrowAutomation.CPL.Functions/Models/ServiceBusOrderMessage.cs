namespace FNF.EscrowAutomation.CPL.Functions.Models;

public class ServiceBusOrderMessage
{
    public string OrderId { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? CorrelationId { get; set; }
}
