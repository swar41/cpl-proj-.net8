using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class ContentExtractionFunction
{
    private readonly IContentExtractionService _contentExtractionService;
    private readonly ILogger<ContentExtractionFunction> _logger;

    public ContentExtractionFunction(IContentExtractionService contentExtractionService, ILogger<ContentExtractionFunction> logger)
    {
        _contentExtractionService = contentExtractionService;
        _logger = logger;
    }

    [Function(nameof(ContentExtractionFunction))]
    public async Task Run(
        [ServiceBusTrigger("content-extraction", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("ContentExtraction triggered for OrderId: {OrderId}", message.OrderId);

        var extractedData = await _contentExtractionService.ExtractOrderDataAsync(message.OrderId, message.Notes ?? string.Empty);

        _logger.LogInformation("Content extraction completed for OrderId: {OrderId}, LoanNumber: {LoanNumber}", message.OrderId, extractedData.LoanNumber);
    }
}
