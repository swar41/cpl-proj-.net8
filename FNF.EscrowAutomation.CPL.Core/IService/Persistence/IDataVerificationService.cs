using FNF.EscrowAutomation.CPL.Core.DTO.Orders;
using FNF.EscrowAutomation.CPL.Core.DTO.Verification;

namespace FNF.EscrowAutomation.CPL.Core.IService.Persistence;

public interface IDataVerificationService
{
    Task<DataVerificationResultDto> VerifyOrderDataAsync(SpsOrderDetailsDto order, CancellationToken ct = default);
    Task StoreVerificationResultAsync(DataVerificationResultDto result, CancellationToken ct = default);
}
