using FNF.EscrowAutomation.CPL.Core.DTO.Orders;

namespace FNF.EscrowAutomation.CPL.Core.IService.External;

public interface ISpsOrderServiceClient
{
    Task<SpsOrderDetailsDto?> GetOrderDetailsAsync(string orderId, CancellationToken ct = default);
    Task UpdateOrderAsync(string orderId, SpsOrderDetailsDto orderDetails, CancellationToken ct = default);
    Task UpdateLenderAsync(string orderId, SpsLender lender, CancellationToken ct = default);
    Task SyncOrderStatusAsync(string orderId, SpsOrderStatusUpdateDto statusUpdate, CancellationToken ct = default);
}
