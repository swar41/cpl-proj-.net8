using FNF.EscrowAutomation.CPL.Core.DTO.Cpl;
using FNF.EscrowAutomation.CPL.Core.DTO.Lender;
using FNF.EscrowAutomation.CPL.Core.DTO.Wire;

namespace FNF.EscrowAutomation.CPL.Core.DTO.Orders;

public class SpsOrderDetailsDto
{
    public string OrderId { get; set; } = string.Empty;
    public string LoanNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string BuyerName { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string PropertyAddress { get; set; } = string.Empty;
    public LenderInfoDto? Lender { get; set; }
    public CplInfoDto? Cpl { get; set; }
    public WireInfoDto? Wire { get; set; }
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}
