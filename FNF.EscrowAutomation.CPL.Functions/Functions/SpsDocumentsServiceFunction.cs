using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class SpsDocumentsServiceFunction
{
    private readonly ISpsDocumentDistributionServiceClient _spsDocumentDistributionServiceClient;
    private readonly ISmartViewServiceClient _smartViewServiceClient;
    private readonly ILogger<SpsDocumentsServiceFunction> _logger;

    public SpsDocumentsServiceFunction(
        ISpsDocumentDistributionServiceClient spsDocumentDistributionServiceClient,
        ISmartViewServiceClient smartViewServiceClient,
        ILogger<SpsDocumentsServiceFunction> logger)
    {
        _spsDocumentDistributionServiceClient = spsDocumentDistributionServiceClient;
        _smartViewServiceClient = smartViewServiceClient;
        _logger = logger;
    }

    [Function(nameof(SpsDocumentsServiceFunction))]
    public async Task Run(
        [ServiceBusTrigger("sps-documents-service", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("SpsDocumentsService triggered for OrderId: {OrderId}", message.OrderId);

        var folders = await _smartViewServiceClient.GetOrderFoldersAsync(message.OrderId);
        var targetFolder = folders.FirstOrDefault();

        if (targetFolder is null)
        {
            _logger.LogWarning("No folders found for OrderId: {OrderId}", message.OrderId);
            return;
        }

        var result = await _spsDocumentDistributionServiceClient.UploadWireDocumentAsync(
            message.OrderId,
            targetFolder.FolderId,
            $"{message.OrderId}_cpl_document.pdf",
            Array.Empty<byte>());

        _logger.LogInformation("SPS Documents Service completed for OrderId: {OrderId}, Success: {Success}", message.OrderId, result.IsSuccess);
    }
}
