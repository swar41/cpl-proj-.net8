namespace FNF.EscrowAutomation.CPL.Core.DTO.AgentTrax;

public class AgentTraxTokenRequest
{
    public string ClientID { get; set; } = string.Empty;
    public string SecretKey { get; set; } = string.Empty;
}

public class AgentTraxTokenResponse
{
    public string ExpiresAt { get; set; } = string.Empty;
    public string JwtToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
}

public class AgentTraxUserTokenRequest
{
    public string AccessToken { get; set; } = string.Empty;
    public string OnBehalfOfUser { get; set; } = string.Empty;
}

public class AgentTraxUserTokenResponse
{
    public bool InternalUser { get; set; }
    public string Username { get; set; } = string.Empty;
    public string UserToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public bool Authenticated { get; set; }
    public List<AgentTraxApplication>? Applications { get; set; }
    public int ExpiresIn { get; set; }
    public bool ApprovedAttorneyAllowed { get; set; }
    public bool EditCplLiabilityAmountAllowed { get; set; }
}

public class AgentTraxApplication
{
    public string Name { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}

public class AgentTraxStateDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LegacyNumber { get; set; } = string.Empty;
}

public class AgentTraxAgentDetailDto
{
    public string AgentNumber { get; set; } = string.Empty;
    public string AgentStatus { get; set; } = string.Empty;
    public string AgentAccountType { get; set; } = string.Empty;
    public string ContractDocumentType { get; set; } = string.Empty;
    public string CustomerBusinessName { get; set; } = string.Empty;
    public string CustomerNumber { get; set; } = string.Empty;
    public string CustomerStatus { get; set; } = string.Empty;
    public string DbaName { get; set; } = string.Empty;
    public string LocationNumber { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string LocationAddress1 { get; set; } = string.Empty;
    public string? LocationAddress2 { get; set; }
    public string LocationCity { get; set; } = string.Empty;
    public string LocationStateCode { get; set; } = string.Empty;
    public string LocationZipCode { get; set; } = string.Empty;
    public string LocationPhoneNumber { get; set; } = string.Empty;
    public string LocationFaxNumber { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public string RollupUnderwriterCode { get; set; } = string.Empty;
    public string RollUpUnderwriterBusinessName { get; set; } = string.Empty;
    public string UnderwriterNumber { get; set; } = string.Empty;
    public string UnderwriterCode { get; set; } = string.Empty;
    public string Underwriter { get; set; } = string.Empty;
    public string CustomerTypeCode { get; set; } = string.Empty;
    public string FlatRemit { get; set; } = string.Empty;
    public string LiabilityLimitAmount { get; set; } = string.Empty;
    public string IsDbaName { get; set; } = string.Empty;
    public string AgentContractLiabilityAmount { get; set; } = string.Empty;
    public string ProfitCenterEnvironmentName { get; set; } = string.Empty;
}

public class AgentTraxAgentOptionDto
{
    public int CustomerId { get; set; }
    public string Customer { get; set; } = string.Empty;
    public string LocationId { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string CityStateZip { get; set; } = string.Empty;
    public string UnderwriterCode { get; set; } = string.Empty;
    public string Underwriter { get; set; } = string.Empty;
    public string UnderwriterID { get; set; } = string.Empty;
    public string AutoReports { get; set; } = string.Empty;
    public string AgentNumber { get; set; } = string.Empty;
    public string ContractName { get; set; } = string.Empty;
    public string UseDba { get; set; } = string.Empty;
    public string FlatRemit { get; set; } = string.Empty;
    public string LiabilityLimitAmount { get; set; } = string.Empty;
    public string AgentContractLiabilityAmount { get; set; } = string.Empty;
    public string ProfitCenterEnvironmentName { get; set; } = string.Empty;
}
