namespace FNF.EscrowAutomation.CPL.Core.DTO.Cpl;

public class CplInfoDto
{
    public string CplNumber { get; set; } = string.Empty;
    public string IssuedTo { get; set; } = string.Empty;
    public string CoverageType { get; set; } = string.Empty;
    public decimal CoverageAmount { get; set; }
    public DateTimeOffset? EffectiveDate { get; set; }
    public DateTimeOffset? ExpirationDate { get; set; }
}
