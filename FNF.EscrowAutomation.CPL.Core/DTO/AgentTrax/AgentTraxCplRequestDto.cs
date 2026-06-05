namespace FNF.EscrowAutomation.CPL.Core.DTO.AgentTrax;

public class AgentTraxCplRequestDto
{
    public string OrderId { get; set; } = string.Empty;
    public string LoanNumber { get; set; } = string.Empty;
    public string LenderName { get; set; } = string.Empty;
    public string IssuedTo { get; set; } = string.Empty;
    public string CoverageType { get; set; } = string.Empty;
    public decimal CoverageAmount { get; set; }
    public string BuyerName { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string PropertyAddress { get; set; } = string.Empty;
}
