using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class SpsDocServiceFunction
{
    private readonly ISpsDocumentDistributionServiceClient _spsDocumentDistributionServiceClient;
    private readonly ILogger<SpsDocServiceFunction> _logger;

    public SpsDocServiceFunction(ISpsDocumentDistributionServiceClient spsDocumentDistributionServiceClient, ILogger<SpsDocServiceFunction> logger)
    {
        _spsDocumentDistributionServiceClient = spsDocumentDistributionServiceClient;
        _logger = logger;
    }

    [Function(nameof(SpsDocServiceFunction))]
    public async Task Run(
        [ServiceBusTrigger("sps-docservice", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("SpsDocService triggered for OrderId: {OrderId}", message.OrderId);

        var result = await _spsDocumentDistributionServiceClient.UploadWireDocumentAsync(
            message.OrderId,
            "default-folder",
            $"{message.OrderId}_document.pdf",
            Array.Empty<byte>());

        _logger.LogInformation("Document distribution completed for OrderId: {OrderId}, Success: {Success}", message.OrderId, result.IsSuccess);
    }
}
