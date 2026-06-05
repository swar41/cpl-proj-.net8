namespace FNF.EscrowAutomation.CPL.Core.DTO.SmartView;

public class SmartViewOrderDto
{
    public string SmartViewOrderId { get; set; } = string.Empty;
    public string ExternalOrderId { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public IReadOnlyList<SmartViewFolderDto> Folders { get; set; } = [];
}
