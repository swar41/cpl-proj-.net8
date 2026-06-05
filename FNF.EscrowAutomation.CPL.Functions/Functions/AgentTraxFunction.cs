using FNF.EscrowAutomation.CPL.Core.DTO.AgentTrax;
using FNF.EscrowAutomation.CPL.Core.IService.External;
using FNF.EscrowAutomation.CPL.Functions.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Functions.Functions;

public class AgentTraxFunction
{
    private readonly IAgentTraxServiceClient _agentTraxServiceClient;
    private readonly ILogger<AgentTraxFunction> _logger;

    public AgentTraxFunction(IAgentTraxServiceClient agentTraxServiceClient, ILogger<AgentTraxFunction> logger)
    {
        _agentTraxServiceClient = agentTraxServiceClient;
        _logger = logger;
    }

    [Function(nameof(AgentTraxFunction))]
    public async Task Run(
        [ServiceBusTrigger("agenttrax", "cpl-subscription", Connection = "ServiceBusConnection")] ServiceBusOrderMessage message)
    {
        _logger.LogInformation("AgentTrax triggered for OrderId: {OrderId}", message.OrderId);

        var tokenRequest = new AgentTraxTokenRequest
        {
            ClientID = Environment.GetEnvironmentVariable("AgentTrax__ClientId") ?? string.Empty,
            SecretKey = Environment.GetEnvironmentVariable("AgentTrax__SecretKey") ?? string.Empty
        };

        var tokenResponse = await _agentTraxServiceClient.GetTokenAsync(tokenRequest);
        _logger.LogInformation("AgentTrax token acquired, expires at: {ExpiresAt}", tokenResponse.ExpiresAt);

        var userTokenRequest = new AgentTraxUserTokenRequest
        {
            AccessToken = tokenResponse.JwtToken,
            OnBehalfOfUser = Environment.GetEnvironmentVariable("AgentTrax__ServiceAccount") ?? string.Empty
        };

        var userTokenResponse = await _agentTraxServiceClient.GetUserTokenAsync(userTokenRequest);
        _logger.LogInformation("AgentTrax user token acquired for: {Username}", userTokenResponse.Username);

        var request = new AgentTraxCplRequestDto
        {
            OrderId = message.OrderId
        };

        var result = await _agentTraxServiceClient.GenerateCplAsync(request);

        _logger.LogInformation("AgentTrax CPL generated for OrderId: {OrderId}, CplId: {CplId}", message.OrderId, result.CplId);
    }
}
