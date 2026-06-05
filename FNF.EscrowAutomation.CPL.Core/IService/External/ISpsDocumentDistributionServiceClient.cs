using FNF.EscrowAutomation.CPL.Core.DTO.SmartView;

namespace FNF.EscrowAutomation.CPL.Core.IService.External;

public interface ISpsDocumentDistributionServiceClient
{
    Task<SmartViewUploadResponseDto> UploadWireDocumentAsync(string orderId, string folderId, string fileName, byte[] fileContent, CancellationToken ct = default);
}
