using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;
using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class RuleValidationFunction
{
    private readonly IValidationService _validationService;
    private readonly ILogger<RuleValidationFunction> _logger;

    public RuleValidationFunction(
        IValidationService validationService,
        ILogger<RuleValidationFunction> logger)
    {
        _validationService = validationService;
        _logger = logger;
    }

    [Function(nameof(RuleValidationFunction))]
    public async Task Run(
        [ServiceBusTrigger("rule-validation", "cpl-subscription", Connection = "ServiceBusConnection")]
        ExtractedContentMessage message)
    {
        _logger.LogInformation("RuleValidation triggered for OrderId: {OrderId}", message.OrderId);

        var result = await _validationService.ValidateAsync(message);

        _logger.LogInformation("Validation completed for OrderId: {OrderId}, IsValid: {IsValid}",
            message.OrderId, result.IsValid);

        // Human-in-the-loop (cmd) — inline for demo, no new Function needed >CLARIFY ONCEEE////////////////////
        var reviewService = new FNF.EscrowAutomation.CPL.Persistence.Service.HumanReviewService();
        var verificationMessage = reviewService.Review(message, result);

        _logger.LogInformation("Human review decision for OrderId: {OrderId} — Status: {Status}",
            message.OrderId, verificationMessage.Status);

        if (verificationMessage.Status == "Rejected")
        {
            _logger.LogWarning("Order {OrderId} was REJECTED by reviewer. Process terminated.", message.OrderId);
            return;
        }

        _logger.LogInformation("Order {OrderId} proceeding with status: {Status}. Ready for downstream processing.",
            message.OrderId, verificationMessage.Status);
    }
}




//using FNF.EscrowAutomation.CPL.Core.IService.External;
//using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
//using FNF.EscrowAutomation.CPL.Functions.Models;
//using Microsoft.Azure.Functions.Worker;
//using Microsoft.Extensions.Logging;

//namespace FNF.EscrowAutomation.CPL.Functions.Functions;

//public class RuleValidationFunction
//{
//    private readonly ISpsOrderServiceClient _spsOrderServiceClient;
//    private readonly IValidationService _validationService;
//    private readonly ILogger<RuleValidationFunction> _logger;

//    public RuleValidationFunction(
//        ISpsOrderServiceClient spsOrderServiceClient,
//        IValidationService validationService,
//        ILogger<RuleValidationFunction> logger)
//    {
//        _spsOrderServiceClient = spsOrderServiceClient;
//        _validationService = validationService;
//        _logger = logger;
//    }

//    [Function(nameof(RuleValidationFunction))]
//    public async Task Run(
//        [ServiceBusTrigger("rule-validation", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
//    {
//        _logger.LogInformation("RuleValidation triggered for OrderId: {OrderId}", message.OrderId);

//        //var order = await _spsOrderServiceClient.GetOrderDetailsAsync(message.OrderId);
//        var order  = await _spsOrderServiceClient.GetOrderDetailsAsync(message.OrderId);
//        if (order is null)
//        {
//            _logger.LogWarning("Order not found for validation. OrderId: {OrderId}", message.OrderId);
//            return;
//        }

//        var result = await _validationService.ValidateOrderAsync(order);

//        _logger.LogInformation("Validation completed for OrderId: {OrderId}, IsValid: {IsValid}", message.OrderId, result.IsValid);
//    }
//}
