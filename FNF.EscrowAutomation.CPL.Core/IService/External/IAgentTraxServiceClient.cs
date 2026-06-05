using FNF.EscrowAutomation.CPL.Core.DTO.AgentTrax;

namespace FNF.EscrowAutomation.CPL.Core.IService.External;

public interface IAgentTraxServiceClient
{
    Task<AgentTraxTokenResponse> GetTokenAsync(AgentTraxTokenRequest request, CancellationToken ct = default);
    Task<AgentTraxUserTokenResponse> GetUserTokenAsync(AgentTraxUserTokenRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<AgentTraxStateDto>> GetStatesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<AgentTraxAgentDetailDto>> GetAgentsByStateAsync(string stateCode, CancellationToken ct = default);
    Task<IReadOnlyList<AgentTraxAgentOptionDto>> GetAgentOptionsAsync(string stateCode, CancellationToken ct = default);
    Task<AgentTraxCplResponseDto> GenerateCplAsync(AgentTraxCplRequestDto request, CancellationToken ct = default);
    Task<AgentTraxCplResponseDto?> GetCplAsync(string cplId, CancellationToken ct = default);
}
