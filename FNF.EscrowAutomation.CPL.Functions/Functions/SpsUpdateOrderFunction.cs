using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class SpsUpdateOrderFunction
{
    private readonly ISpsOrderServiceClient _spsOrderServiceClient;
    private readonly ILogger<SpsUpdateOrderFunction> _logger;

    public SpsUpdateOrderFunction(ISpsOrderServiceClient spsOrderServiceClient, ILogger<SpsUpdateOrderFunction> logger)
    {
        _spsOrderServiceClient = spsOrderServiceClient;
        _logger = logger;
    }

    [Function(nameof(SpsUpdateOrderFunction))]
    public async Task Run(
        [ServiceBusTrigger("sps-updateorder", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("SpsUpdateOrder triggered for OrderId: {OrderId}", message.OrderId);

        var order = await _spsOrderServiceClient.GetOrderDetailsAsync(message.OrderId);
        if (order is null)
        {
            _logger.LogWarning("Order not found for update. OrderId: {OrderId}", message.OrderId);
            return;
        }

        await _spsOrderServiceClient.UpdateOrderAsync(message.OrderId, order);

        _logger.LogInformation("Order updated in SPS for OrderId: {OrderId}", message.OrderId);
    }
}
