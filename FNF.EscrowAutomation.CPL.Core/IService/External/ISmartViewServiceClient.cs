using FNF.EscrowAutomation.CPL.Core.DTO.SmartView;

namespace FNF.EscrowAutomation.CPL.Core.IService.External;

public interface ISmartViewServiceClient
{
    Task<SmartViewOrderDetailsDto?> GetOrderDetailsAsync(string orderId, CancellationToken ct = default);
    Task<SmartViewOrderDetailsDto?> GetOrderWithOptionsAsync(string orderId, CancellationToken ct = default);
    Task<SmartViewEmailTemplateListDto> GetEmailTemplatesAsync(string orderId, CancellationToken ct = default);
    Task<SmartViewDistributionListDto> GetDistributionsAsync(string orderId, CancellationToken ct = default);
    Task<SmartViewOrderDto?> SearchOrderByIdAsync(string orderId, CancellationToken ct = default);
    Task<IReadOnlyList<SmartViewFolderDto>> GetOrderFoldersAsync(string orderId, CancellationToken ct = default);
    Task<SmartViewUploadResponseDto> UploadDocumentAsync(SmartViewUploadRequestDto request, CancellationToken ct = default);
}
