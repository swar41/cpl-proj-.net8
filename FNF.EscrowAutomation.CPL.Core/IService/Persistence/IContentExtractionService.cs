using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;

namespace FNF.EscrowAutomation.CPL.Core.IService.Persistence;

public interface IContentExtractionService
{
    Task<ExtractedOrderDataDto> ExtractOrderDataAsync(string orderId, string notes, CancellationToken ct = default);
}
