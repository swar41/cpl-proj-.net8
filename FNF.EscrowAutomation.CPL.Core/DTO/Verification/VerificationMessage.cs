using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FNF.EscrowAutomation.CPL.Core.DTO.Verification;

public class VerificationMessage
{
    public Guid CorrelationId { get; set; }
    public Guid OrderId { get; set; }
    public string Status { get; set; } = string.Empty; // "Approved" | "Updated" | "Rejected"
}
