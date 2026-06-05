using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class SpsGetOrderFunction
{
    private readonly ISpsOrderServiceClient _spsOrderServiceClient;
    private readonly ILogger<SpsGetOrderFunction> _logger;

    public SpsGetOrderFunction(ISpsOrderServiceClient spsOrderServiceClient, ILogger<SpsGetOrderFunction> logger)
    {
        _spsOrderServiceClient = spsOrderServiceClient;
        _logger = logger;
    }

    [Function(nameof(SpsGetOrderFunction))]
    public async Task Run(
        [ServiceBusTrigger("sps-getorder", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("SpsGetOrder triggered for OrderId: {OrderId}", message.OrderId);

        var orderDetails = await _spsOrderServiceClient.GetOrderDetailsAsync(message.OrderId);

        if (orderDetails is null)
        {
            _logger.LogWarning("Order not found in SPS for OrderId: {OrderId}", message.OrderId);
            return;
        }

        _logger.LogInformation("Successfully retrieved order from SPS for OrderId: {OrderId}", message.OrderId);
    }
}
