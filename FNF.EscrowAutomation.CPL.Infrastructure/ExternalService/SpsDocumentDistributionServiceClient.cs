using FNF.EscrowAutomation.CPL.Core.DTO.SmartView;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Infrastructure.ExternalService;

public class SpsDocumentDistributionServiceClient : ISpsDocumentDistributionServiceClient
{
    private readonly ISmartViewServiceClient _smartViewServiceClient;
    private readonly ILogger<SpsDocumentDistributionServiceClient> _logger;

    public SpsDocumentDistributionServiceClient(
        ISmartViewServiceClient smartViewServiceClient,
        ILogger<SpsDocumentDistributionServiceClient> logger)
    {
        _smartViewServiceClient = smartViewServiceClient;
        _logger = logger;
    }

    public async Task<SmartViewUploadResponseDto> UploadWireDocumentAsync(
        string orderId,
        string folderId,
        string fileName,
        byte[] fileContent,
        CancellationToken ct = default)
    {
        _logger.LogInformation("Distributing wire document for OrderId: {OrderId}, FolderId: {FolderId}", orderId, folderId);

        var request = new SmartViewUploadRequestDto
        {
            OrderId = orderId,
            FolderId = folderId,
            FileName = fileName,
            FileContent = fileContent,
            ContentType = "application/pdf"
        };

        return await _smartViewServiceClient.UploadDocumentAsync(request, ct);
    }
}
