using FNF.EscrowAutomation.CPL.Core.DTO.SmartView;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FNF.EscrowAutomation.CPL.Infrastructure.ExternalService;

public class SmartViewServiceClient : ISmartViewServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<SmartViewServiceClient> _logger;

    public SmartViewServiceClient(HttpClient http, ILogger<SmartViewServiceClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<SmartViewOrderDetailsDto?> GetOrderDetailsAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting SmartView order details for OrderId: {OrderId}", orderId);
        var response = await _http.GetAsync($"/SmartOrder/Orders/{orderId}", ct);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("SmartView returned {StatusCode} for OrderId: {OrderId}", response.StatusCode, orderId);
            return null;
        }
        return await response.Content.ReadFromJsonAsync<SmartViewOrderDetailsDto>(ct);
    }

    public async Task<SmartViewOrderDetailsDto?> GetOrderWithOptionsAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting SmartView order with documents, contacts, folders for OrderId: {OrderId}", orderId);
        var response = await _http.GetAsync($"/SmartOrder/Orders/{orderId}?options=documents,contacts,folders", ct);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("SmartView returned {StatusCode} for OrderId: {OrderId}", response.StatusCode, orderId);
            return null;
        }
        return await response.Content.ReadFromJsonAsync<SmartViewOrderDetailsDto>(ct);
    }

    public async Task<SmartViewEmailTemplateListDto> GetEmailTemplatesAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting email templates for OrderId: {OrderId}", orderId);
        var response = await _http.GetAsync($"/SmartOrder/Orders/{orderId}/EmailTemplates", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SmartViewEmailTemplateListDto>(ct);
        return result ?? new SmartViewEmailTemplateListDto();
    }

    public async Task<SmartViewDistributionListDto> GetDistributionsAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Getting distributions for OrderId: {OrderId}", orderId);
        var response = await _http.GetAsync($"/SmartOrder/Orders/{orderId}/Messages", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<SmartViewDistributionListDto>(ct);
        return result ?? new SmartViewDistributionListDto();
    }

    public async Task<SmartViewOrderDto?> SearchOrderByIdAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Searching SmartView for OrderId: {OrderId}", orderId);
        var response = await _http.GetAsync($"/SmartOrder/Orders/{orderId}", ct);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("SmartView returned {StatusCode} for OrderId: {OrderId}", response.StatusCode, orderId);
            return null;
        }
        var details = await response.Content.ReadFromJsonAsync<SmartViewOrderDetailsDto>(ct);
        if (details is null) return null;

        return new SmartViewOrderDto
        {
            SmartViewOrderId = details.Id.ToString(),
            ExternalOrderId = details.ProductionOrderId,
            OrderStatus = details.Status,
            Folders = details.Folders?.Select(f => new SmartViewFolderDto { FolderId = f, FolderName = f }).ToList() ?? []
        };
    }

    public async Task<IReadOnlyList<SmartViewFolderDto>> GetOrderFoldersAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Retrieving folders from SmartView for OrderId: {OrderId}", orderId);
        var details = await GetOrderWithOptionsAsync(orderId, ct);
        if (details?.Folders is null) return [];

        return details.Folders.Select(f => new SmartViewFolderDto
        {
            FolderId = f,
            FolderName = f,
            FolderType = "Document"
        }).ToList();
    }

    public async Task<SmartViewUploadResponseDto> UploadDocumentAsync(SmartViewUploadRequestDto request, CancellationToken ct = default)
    {
        _logger.LogInformation("Uploading document to SmartView for OrderId: {OrderId}, FolderId: {FolderId}", request.OrderId, request.FolderId);

        using var content = new MultipartFormDataContent();
        using var fileContent = new ByteArrayContent(request.FileContent);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(request.ContentType);
        content.Add(fileContent, "file", request.FileName);
        content.Add(new StringContent(request.OrderId), "orderId");
        content.Add(new StringContent(request.FolderId), "folderId");

        var response = await _http.PostAsync($"/SmartOrder/Orders/{request.OrderId}/Documents", content, ct);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("SmartView upload failed with {StatusCode} for OrderId: {OrderId}", response.StatusCode, request.OrderId);
            return new SmartViewUploadResponseDto { IsSuccess = false, ErrorMessage = response.ReasonPhrase };
        }

        var result = await response.Content.ReadFromJsonAsync<SmartViewUploadResponseDto>(ct);
        return result ?? new SmartViewUploadResponseDto { IsSuccess = false, ErrorMessage = "Empty response from SmartView." };
    }
}
