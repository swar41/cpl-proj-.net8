using FNF.EscrowAutomation.CPL.Core.DTO.Orders;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class SpsUpdateStatusFunction
{
    private readonly ISpsOrderServiceClient _spsOrderServiceClient;
    private readonly ILogger<SpsUpdateStatusFunction> _logger;

    public SpsUpdateStatusFunction(ISpsOrderServiceClient spsOrderServiceClient, ILogger<SpsUpdateStatusFunction> logger)
    {
        _spsOrderServiceClient = spsOrderServiceClient;
        _logger = logger;
    }

    [Function(nameof(SpsUpdateStatusFunction))]
    public async Task Run(
        [ServiceBusTrigger("sps-updatestatus", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("SpsUpdateStatus triggered for OrderId: {OrderId}", message.OrderId);

        var statusUpdate = new SpsOrderStatusUpdateDto
        {
            OrderId = message.OrderId,
            Status = "Completed",
            StatusReason = "CPL processing completed successfully"
        };

        await _spsOrderServiceClient.SyncOrderStatusAsync(message.OrderId, statusUpdate);

        _logger.LogInformation("Status updated in SPS for OrderId: {OrderId}", message.OrderId);
    }
}
