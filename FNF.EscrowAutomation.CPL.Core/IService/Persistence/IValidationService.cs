using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;
using FNF.EscrowAutomation.CPL.Core.DTO.Orders;
using FNF.EscrowAutomation.CPL.Core.DTO.Validation;


namespace FNF.EscrowAutomation.CPL.Core.IService.Persistence;

public interface IValidationService
{
    Task<ValidationResultDto> ValidateAsync(ExtractedContentMessage extractedContentMessage);

    //Task<ValidationResultDto> ValidateOrderAsync(SpsOrderDetailsDto order, CancellationToken ct = default);
    //Task<ValidationResultDto> ValidateLoanNumberAsync(string loanNumber, CancellationToken ct = default);
    //Task<ValidationResultDto> ValidateLenderAsync(string lenderId, CancellationToken ct = default);
    //Task<ValidationResultDto> ValidateBuyerSellerAsync(string buyerName, string sellerName, CancellationToken ct = default);
}
