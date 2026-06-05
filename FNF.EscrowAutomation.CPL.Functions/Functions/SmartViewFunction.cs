using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class SmartViewFunction
{
    private readonly ISmartViewServiceClient _smartViewServiceClient;
    private readonly ILogger<SmartViewFunction> _logger;

    public SmartViewFunction(ISmartViewServiceClient smartViewServiceClient, ILogger<SmartViewFunction> logger)
    {
        _smartViewServiceClient = smartViewServiceClient;
        _logger = logger;
    }

    [Function(nameof(SmartViewFunction))]
    public async Task Run(
        [ServiceBusTrigger("smartview", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("SmartView triggered for OrderId: {OrderId}", message.OrderId);

        var orderDetails = await _smartViewServiceClient.GetOrderWithOptionsAsync(message.OrderId);
        if (orderDetails is null)
        {
            _logger.LogWarning("Order not found in SmartView for OrderId: {OrderId}", message.OrderId);
            return;
        }

        _logger.LogInformation("SmartView order retrieved: {OrderId}, Documents: {DocCount}, Folders: {FolderCount}",
            message.OrderId,
            orderDetails.Documents?.Count ?? 0,
            orderDetails.Folders?.Count ?? 0);

        var templates = await _smartViewServiceClient.GetEmailTemplatesAsync(message.OrderId);
        _logger.LogInformation("SmartView email templates retrieved for OrderId: {OrderId}, Count: {Count}", message.OrderId, templates.Templates.Count);
    }
}
