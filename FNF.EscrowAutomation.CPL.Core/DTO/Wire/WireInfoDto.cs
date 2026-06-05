namespace FNF.EscrowAutomation.CPL.Core.DTO.Wire;

public class WireInfoDto
{
    public string WireReference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string BankName { get; set; } = string.Empty;
    public string RoutingNumber { get; set; } = string.Empty;
    public string AccountNumber { get; set; } = string.Empty;
    public string BeneficiaryName { get; set; } = string.Empty;
    public DateTimeOffset? WireDate { get; set; }
}
