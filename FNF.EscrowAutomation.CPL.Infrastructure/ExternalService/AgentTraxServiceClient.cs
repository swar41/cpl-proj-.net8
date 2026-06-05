using FNF.EscrowAutomation.CPL.Core.DTO.AgentTrax;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace FNF.EscrowAutomation.CPL.Infrastructure.ExternalService;

public class AgentTraxServiceClient : IAgentTraxServiceClient
{
    private readonly HttpClient _http;
    private readonly ILogger<AgentTraxServiceClient> _logger;

    public AgentTraxServiceClient(HttpClient http, ILogger<AgentTraxServiceClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<AgentTraxTokenResponse> GetTokenAsync(AgentTraxTokenRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Requesting AgentTrax token");
        var response = await _http.PostAsJsonAsync("/api/FnfAuthIdentityProvider/GetToken", request, ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AgentTraxTokenResponse>(ct);
        return result!;
    }

    public async Task<AgentTraxUserTokenResponse> GetUserTokenAsync(AgentTraxUserTokenRequest request, CancellationToken ct = default)
    {
        _logger.LogInformation("Requesting AgentTrax user token for: {User}", request.OnBehalfOfUser);
        var response = await _http.PostAsJsonAsync("/o/oauth2/userToken", request, ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AgentTraxUserTokenResponse>(ct);
        return result!;
    }

    public async Task<IReadOnlyList<AgentTraxStateDto>> GetStatesAsync(CancellationToken ct = default)
    {
        _logger.LogInformation("Retrieving state list from AgentTrax");
        var response = await _http.GetAsync("/jacketTrax/titlepoint/v1.0/states", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<List<AgentTraxStateDto>>(ct);
        return result ?? [];
    }

    public async Task<IReadOnlyList<AgentTraxAgentDetailDto>> GetAgentsByStateAsync(string stateCode, CancellationToken ct = default)
    {
        _logger.LogInformation("Retrieving agents for state: {State}", stateCode);
        var response = await _http.GetAsync($"/agents/CPL/{stateCode}", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<List<AgentTraxAgentDetailDto>>(ct);
        return result ?? [];
    }

    public async Task<IReadOnlyList<AgentTraxAgentOptionDto>> GetAgentOptionsAsync(string stateCode, CancellationToken ct = default)
    {
        _logger.LogInformation("Retrieving agent options for state: {State}", stateCode);
        var response = await _http.GetAsync($"/jacketTrax/api/v2.0/agentOptions?state={stateCode}", ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<List<AgentTraxAgentOptionDto>>(ct);
        return result ?? [];
    }

    public async Task<AgentTraxCplResponseDto> GenerateCplAsync(AgentTraxCplRequestDto request, CancellationToken ct = default)
    {
        _logger.LogInformation("Generating CPL via AgentTrax for OrderId: {OrderId}", request.OrderId);
        var response = await _http.PostAsJsonAsync("/v3/CPLManagement.svc", request, ct);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AgentTraxCplResponseDto>(ct);
        return result!;
    }

    public async Task<AgentTraxCplResponseDto?> GetCplAsync(string cplId, CancellationToken ct = default)
    {
        _logger.LogInformation("Retrieving CPL from AgentTrax for CplId: {CplId}", cplId);
        var response = await _http.GetAsync($"/v3/CPLManagement.svc?cplId={cplId}", ct);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("AgentTrax returned {StatusCode} for CplId: {CplId}", response.StatusCode, cplId);
            return null;
        }
        return await response.Content.ReadFromJsonAsync<AgentTraxCplResponseDto>(ct);
    }
}
