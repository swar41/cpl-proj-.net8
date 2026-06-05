namespace FNF.EscrowAutomation.CPL.Persistence.Entities;
public class ValidationRecord
{
    public Guid Id { get; set; }

    public Guid CorrelationId { get; set; }

    public Guid OrderId { get; set; } 

    public string LoanNumber { get; set; } = string.Empty;

    public string BuyerName { get; set; } = string.Empty;

    public string SellerName { get; set; } = string.Empty;

    public string LenderName { get; set; } = string.Empty;

    public bool IsValid { get; set; }

    public string ValidationComments { get; set; } = string.Empty;  

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}