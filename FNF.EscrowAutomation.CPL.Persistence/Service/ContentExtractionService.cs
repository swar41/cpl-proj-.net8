using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;
using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Persistence.Service;

public class ContentExtractionService : IContentExtractionService
{
    private readonly ILogger<ContentExtractionService> _logger;

    public ContentExtractionService(ILogger<ContentExtractionService> logger)
    {
        _logger = logger;
    }

    public async Task<ExtractedOrderDataDto> ExtractOrderDataAsync(string orderId, string notes, CancellationToken ct = default)
    {
        _logger.LogInformation("Extracting order data from notes for OrderId: {OrderId}", orderId);

        // LLM-based extraction and structuring logic goes here.
        // This method reads notes and extracts order details, CPL, wire, and lender information.
        var extracted = new ExtractedOrderDataDto
        {
            OrderId = orderId,
            RawNotes = notes,
            ExtractedAt = DateTimeOffset.UtcNow
        };

        await Task.CompletedTask;
        return extracted;
    }
}
