using FNF.EscrowAutomation.CPL.Core.DTO.Orders;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace FNF.EscrowAutomation.CPL.Infrastructure.ExternalService;

public class SpsOrderServiceClient : ISpsOrderServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<SpsOrderServiceClient> _logger;

    public SpsOrderServiceClient(HttpClient http, ILogger<SpsOrderServiceClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<SpsOrderDetailsDto?> GetOrderDetailsAsync(string orderId, CancellationToken ct = default)
    {
        _logger.LogInformation("Retrieving order details from SPS for OrderId: {OrderId}", orderId);

        var request = new SpsOrderReadRequest
        {
            DocumentVersion = "2.0",
            Service = new SpsServiceInfo
            {
                Request = new SpsRequestInfo
                {
                    SourceSystem = "EscrowAutomation",
                    SourceAccount = "cpl.automation@fnf.com"
                },
                Select = new SpsSelectProfile { Profile = "Default" }
            },
            Payload = new SpsPayload
            {
                Select = new SpsSelectOrder
                {
                    Order = new SpsOrderReference
                    {
                        OrderNumber = orderId,
                        UseDefaults = true,
                        OrderData = new SpsOrderData
                        {
                            Properties = [new SpsProperty { Address = new SpsAddress() }],
                            Buyers = [new SpsBuyer { People = [new SpsPerson()] }]
                        }
                    }
                }
            }
        };

        var response = await _http.PostAsJsonAsync("/api/v1/Order/Read", request, ct);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("SPS returned {StatusCode} for OrderId: {OrderId}", response.StatusCode, orderId);
            return null;
        }
        return await response.Content.ReadFromJsonAsync<SpsOrderDetailsDto>(ct);
    }

    public async Task UpdateOrderAsync(string orderId, SpsOrderDetailsDto orderDetails, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating order in SPS for OrderId: {OrderId}", orderId);

        var request = new SpsOrderUpdateRequest
        {
            DocumentVersion = "2.0",
            Service = new SpsServiceInfo
            {
                Request = new SpsRequestInfo
                {
                    SourceSystem = "EscrowAutomation",
                    SourceAccount = "cpl.automation@fnf.com"
                },
                Select = new SpsSelectProfile { Profile = "Default" }
            },
            Payload = new SpsPayload
            {
                Select = new SpsSelectOrder
                {
                    Order = new SpsOrderReference
                    {
                        OrderNumber = orderId,
                        OrderData = new SpsOrderData
                        {
                            Buyers = [new SpsBuyer { Name = orderDetails.BuyerName }]
                        }
                    }
                }
            }
        };

        var response = await _http.PostAsJsonAsync("/api/v1/Order/Update", request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task UpdateLenderAsync(string orderId, SpsLender lender, CancellationToken ct = default)
    {
        _logger.LogInformation("Updating lender in SPS for OrderId: {OrderId}", orderId);

        var request = new SpsOrderUpdateRequest
        {
            DocumentVersion = "2.0",
            Service = new SpsServiceInfo
            {
                Request = new SpsRequestInfo
                {
                    SourceSystem = "EscrowAutomation",
                    SourceAccount = "cpl.automation@fnf.com"
                },
                Select = new SpsSelectProfile { Profile = "Default" }
            },
            Payload = new SpsPayload
            {
                Select = new SpsSelectOrder
                {
                    Order = new SpsOrderReference
                    {
                        OrderNumber = orderId,
                        OrderData = new SpsOrderData
                        {
                            Lenders = [lender]
                        }
                    }
                }
            }
        };

        var response = await _http.PostAsJsonAsync("/api/v1/Order/Update", request, ct);
        response.EnsureSuccessStatusCode();
    }

    public async Task SyncOrderStatusAsync(string orderId, SpsOrderStatusUpdateDto statusUpdate, CancellationToken ct = default)
    {
        _logger.LogInformation("Syncing order status to SPS for OrderId: {OrderId}, Status: {Status}", orderId, statusUpdate.Status);

        var request = new SpsOrderUpdateRequest
        {
            DocumentVersion = "2.0",
            Service = new SpsServiceInfo
            {
                Request = new SpsRequestInfo
                {
                    SourceSystem = "EscrowAutomation",
                    SourceAccount = "cpl.automation@fnf.com"
                },
                Select = new SpsSelectProfile { Profile = "Default" }
            },
            Payload = new SpsPayload
            {
                Select = new SpsSelectOrder
                {
                    Order = new SpsOrderReference
                    {
                        OrderNumber = orderId
                    }
                }
            }
        };

        var response = await _http.PostAsJsonAsync("/api/v1/Order/Update", request, ct);
        response.EnsureSuccessStatusCode();
    }
}
