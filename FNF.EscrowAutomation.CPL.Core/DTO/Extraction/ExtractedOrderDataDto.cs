namespace FNF.EscrowAutomation.CPL.Core.DTO.Extraction;

public class ExtractedContentMessage
{
    public Guid CorrelationId { get; set; }

    public Guid OrderId { get; set; }

    public ExtractedOrderDataDto ExtractedContent { get; set; } = new ExtractedOrderDataDto();
}
public class ExtractedOrderDataDto
{
    public string OrderId { get; set; } = string.Empty;
    public string LoanNumber { get; set; } = string.Empty;
    public string BuyerName { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string PropertyAddress { get; set; } = string.Empty;
    public string LenderName { get; set; } = string.Empty;
    public string LenderContactName { get; set; } = string.Empty;
    public string LenderEmail { get; set; } = string.Empty;
    public string CplIssuedTo { get; set; } = string.Empty;
    public string CplCoverageType { get; set; } = string.Empty;
    public decimal CplCoverageAmount { get; set; }
    public string WireReference { get; set; } = string.Empty;
    public decimal WireAmount { get; set; }
    public string WireBankName { get; set; } = string.Empty;
    public string RawNotes { get; set; } = string.Empty;
    public DateTimeOffset ExtractedAt { get; set; } = DateTimeOffset.UtcNow;
}
