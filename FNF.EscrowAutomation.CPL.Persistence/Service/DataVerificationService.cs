using FNF.EscrowAutomation.CPL.Core.DTO.Orders;
using FNF.EscrowAutomation.CPL.Core.DTO.Verification;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Persistence.Service;

public class DataVerificationService : IDataVerificationService
{
    private readonly ISpsOrderServiceClient _spsOrderServiceClient;
    private readonly ILogger<DataVerificationService> _logger;

    public DataVerificationService(
        ISpsOrderServiceClient spsOrderServiceClient,
        ILogger<DataVerificationService> logger)
    {
        _spsOrderServiceClient = spsOrderServiceClient;
        _logger = logger;
    }

    public async Task<DataVerificationResultDto> VerifyOrderDataAsync(SpsOrderDetailsDto order, CancellationToken ct = default)
    {
        _logger.LogInformation("Verifying order data for OrderId: {OrderId}", order.OrderId);

        var discrepancies = new List<string>();

        var spsOrder = await _spsOrderServiceClient.GetOrderDetailsAsync(order.OrderId, ct);
        if (spsOrder is null)
        {
            discrepancies.Add($"Order {order.OrderId} not found in SPS.");
        }
        else
        {
            if (!string.Equals(spsOrder.LoanNumber, order.LoanNumber, StringComparison.OrdinalIgnoreCase))
                discrepancies.Add($"Loan number mismatch: expected '{spsOrder.LoanNumber}', found '{order.LoanNumber}'.");

            if (!string.Equals(spsOrder.BuyerName, order.BuyerName, StringComparison.OrdinalIgnoreCase))
                discrepancies.Add($"Buyer name mismatch: expected '{spsOrder.BuyerName}', found '{order.BuyerName}'.");

            if (!string.Equals(spsOrder.SellerName, order.SellerName, StringComparison.OrdinalIgnoreCase))
                discrepancies.Add($"Seller name mismatch: expected '{spsOrder.SellerName}', found '{order.SellerName}'.");
        }

        return new DataVerificationResultDto
        {
            OrderId = order.OrderId,
            IsVerified = discrepancies.Count == 0,
            DiscrepancyNotes = discrepancies,
            VerifiedAt = DateTimeOffset.UtcNow
        };
    }

    public async Task StoreVerificationResultAsync(DataVerificationResultDto result, CancellationToken ct = default)
    {
        _logger.LogInformation("Storing verification result for OrderId: {OrderId}, IsVerified: {IsVerified}", result.OrderId, result.IsVerified);

        // Persistence logic (e.g., DbContext save) goes here.
        await Task.CompletedTask;
    }
}
