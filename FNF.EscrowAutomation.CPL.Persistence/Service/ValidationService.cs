using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;
using FNF.EscrowAutomation.CPL.Core.DTO.Validation;
using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
using FNF.EscrowAutomation.CPL.Persistence.Context;
using FNF.EscrowAutomation.CPL.Persistence.Entities;
using Microsoft.Extensions.Logging;

namespace FNF.EscrowAutomation.CPL.Persistence.Service;

public class ValidationService : IValidationService
{
    private readonly ILogger<ValidationService> _logger;
    private readonly CplDbContext _db;

    public ValidationService(ILogger<ValidationService> logger, CplDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public async Task<ValidationResultDto> ValidateAsync(ExtractedContentMessage extractedContentMessage)
    {
        _logger.LogInformation("Validating extracted content for OrderId: {OrderId}", extractedContentMessage.OrderId);

        var errors = new List<ValidationErrorDto>();
        var content = extractedContentMessage.ExtractedContent;

        if (content is null)
        {
            errors.Add(new ValidationErrorDto
            {
                Field = "ExtractedContent",
                ErrorMessage = "Extracted content is required."
            });
        }
        else
        {
            if (string.IsNullOrWhiteSpace(content.LoanNumber))
                errors.Add(new ValidationErrorDto { Field = "LoanNumber", ErrorMessage = "Loan number is required." });

            if (string.IsNullOrWhiteSpace(content.LenderName))
                errors.Add(new ValidationErrorDto { Field = "LenderName", ErrorMessage = "Lender information is required." });

            if (string.IsNullOrWhiteSpace(content.BuyerName))
                errors.Add(new ValidationErrorDto { Field = "BuyerName", ErrorMessage = "Buyer name is required." });

            if (string.IsNullOrWhiteSpace(content.SellerName))
                errors.Add(new ValidationErrorDto { Field = "SellerName", ErrorMessage = "Seller name is required." });
        }

        // Save to ValidationRecords table
        var record = new ValidationRecord
        {
            Id = Guid.NewGuid(),
            CorrelationId = extractedContentMessage.CorrelationId,
            OrderId = extractedContentMessage.OrderId,
            LoanNumber = content?.LoanNumber ?? string.Empty,
            BuyerName = content?.BuyerName ?? string.Empty,
            SellerName = content?.SellerName ?? string.Empty,
            LenderName = content?.LenderName ?? string.Empty,
            IsValid = errors.Count == 0,
            ValidationComments = errors.Count > 0
                ? string.Join("; ", errors.Select(e => $"{e.Field}: {e.ErrorMessage}"))
                : "Validation successful.",
            CreatedDate = DateTime.UtcNow
        };

        _db.ValidationRecords.Add(record);
        await _db.SaveChangesAsync();

        _logger.LogInformation("Validation record saved. OrderId: {OrderId}, IsValid: {IsValid}",
            extractedContentMessage.OrderId, record.IsValid);

        // *** THE FIX — was missing this return ***
        return new ValidationResultDto
        {
            OrderId = extractedContentMessage.OrderId,
            IsValid = errors.Count == 0,
            Errors = errors,
            ValidatedAt = DateTimeOffset.UtcNow
        };
    }
}

//using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;
//using FNF.EscrowAutomation.CPL.Core.DTO.Orders;
//using FNF.EscrowAutomation.CPL.Core.DTO.Validation;
//using FNF.EscrowAutomation.CPL.Core.IService.Persistence;
//using FNF.EscrowAutomation.CPL.Persistence.Context;
//using FNF.EscrowAutomation.CPL.Persistence.Entities;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System.ComponentModel.DataAnnotations;

//namespace FNF.EscrowAutomation.CPL.Persistence.Service;

//public class ValidationService : IValidationService
//{
//    private readonly ILogger<ValidationService> _logger;
//        private readonly CplDbContext _db;
//    public ValidationService(ILogger<ValidationService> logger, CplDbContext db)
//    {
//        _logger = logger;
//        _db = db;
//    }

//    public async Task<ValidationResultDto> ValidateAsync(ExtractedContentMessage extractedContentMessage)
//    {
//        _logger.LogInformation("Validating extracted content for OrderId: {OrderId}", extractedContentMessage.OrderId);

//        // For demonstration, we'll perform some basic validation checks on the extracted content.
//        var errors = new List<ValidationErrorDto>();
//        if (extractedContentMessage.ExtractedContent is null)
//        {
//            errors.Add(new ValidationErrorDto { Field = "ExtractedContent", ErrorMessage = "Extracted content is required." });
//            _logger.LogWarning("Validation failed for OrderId: {OrderId}. Extracted content is null.", extractedContentMessage.OrderId);

//        }
//        else
//        {
//            if (string.IsNullOrWhiteSpace(extractedContentMessage.ExtractedContent.LoanNumber))
//                errors.Add(new ValidationErrorDto { Field = nameof(extractedContentMessage.ExtractedContent.LoanNumber), ErrorMessage = "Loan number is required." });
//            if (string.IsNullOrWhiteSpace(extractedContentMessage.ExtractedContent.LenderName))
//                errors.Add(new ValidationErrorDto { Field = nameof(extractedContentMessage.ExtractedContent.LenderName), ErrorMessage = "Lender information is required." });
//            if (string.IsNullOrWhiteSpace(extractedContentMessage.ExtractedContent.BuyerName))
//                errors.Add(new ValidationErrorDto { Field = nameof(extractedContentMessage.ExtractedContent.BuyerName), ErrorMessage = "Buyer name is required." });
//            if (string.IsNullOrWhiteSpace(extractedContentMessage.ExtractedContent.SellerName))
//                errors.Add(new ValidationErrorDto { Field = nameof(extractedContentMessage.ExtractedContent.SellerName), ErrorMessage = "Seller name is required." });
//        }

//        var record = new ValidationRecord
//        {
//            Id = Guid.NewGuid(),

//            CorrelationId = extractedContentMessage.CorrelationId,

//            OrderId = extractedContentMessage.OrderId,

//            LoanNumber = extractedContentMessage.ExtractedContent.LoanNumber,
//            BuyerName = extractedContentMessage.ExtractedContent.BuyerName,

//            SellerName = extractedContentMessage.ExtractedContent.SellerName,

//            LenderName = extractedContentMessage.ExtractedContent.LenderName,
//            IsValid = errors.Count == 0,
//            ValidationComments = errors.Count > 0 ? string.Join("; ", errors.Select(e => $"{e.Field}: {e.ErrorMessage}")) : "Validation successful.",

//            CreatedDate = DateTime.UtcNow
//        };
//        _db.ValidationRecords.Add(record);
//        await _db.SaveChangesAsync();
//    }





//    //public async Task<ValidationResultDto> ValidateOrderAsync(SpsOrderDetailsDto order, CancellationToken ct = default)
//    //{
//    //    _logger.LogInformation("Validating order for OrderId: {OrderId}", order.OrderId);

//    //    var errors = new List<ValidationErrorDto>();

//    //    if (string.IsNullOrWhiteSpace(order.OrderId))
//    //        errors.Add(new ValidationErrorDto { Field = nameof(order.OrderId), ErrorCode = "REQUIRED", Message = "Order ID is required." });

//    //    if (string.IsNullOrWhiteSpace(order.LoanNumber))
//    //        errors.Add(new ValidationErrorDto { Field = nameof(order.LoanNumber), ErrorCode = "REQUIRED", Message = "Loan number is required." });

//    //    if (order.Lender is null)
//    //        errors.Add(new ValidationErrorDto { Field = nameof(order.Lender), ErrorCode = "REQUIRED", Message = "Lender information is required." });

//    //    await Task.CompletedTask;
//    //    return new ValidationResultDto
//    //    {
//    //        OrderId = order.OrderId,
//    //        IsValid = errors.Count == 0,
//    //        Errors = errors,
//    //        ValidatedAt = DateTimeOffset.UtcNow
//    //    };
//    //}

//    //public async Task<ValidationResultDto> ValidateLoanNumberAsync(string loanNumber, CancellationToken ct = default)
//    //{
//    //    _logger.LogInformation("Validating loan number: {LoanNumber}", loanNumber);

//    //    var errors = new List<ValidationErrorDto>();

//    //    if (string.IsNullOrWhiteSpace(loanNumber))
//    //        errors.Add(new ValidationErrorDto { Field = "LoanNumber", ErrorCode = "REQUIRED", Message = "Loan number is required." });

//    //    await Task.CompletedTask;
//    //    return new ValidationResultDto
//    //    {
//    //        IsValid = errors.Count == 0,
//    //        Errors = errors,
//    //        ValidatedAt = DateTimeOffset.UtcNow
//    //    };
//    //}

//    //public async Task<ValidationResultDto> ValidateLenderAsync(string lenderId, CancellationToken ct = default)
//    //{
//    //    _logger.LogInformation("Validating lender for LenderId: {LenderId}", lenderId);

//    //    var errors = new List<ValidationErrorDto>();

//    //    if (string.IsNullOrWhiteSpace(lenderId))
//    //        errors.Add(new ValidationErrorDto { Field = "LenderId", ErrorCode = "REQUIRED", Message = "Lender ID is required." });

//    //    await Task.CompletedTask;
//    //    return new ValidationResultDto
//    //    {
//    //        IsValid = errors.Count == 0,
//    //        Errors = errors,
//    //        ValidatedAt = DateTimeOffset.UtcNow
//    //    };
//    //}

//    //public async Task<ValidationResultDto> ValidateBuyerSellerAsync(string buyerName, string sellerName, CancellationToken ct = default)
//    //{
//    //    _logger.LogInformation("Validating buyer/seller. Buyer: {BuyerName}, Seller: {SellerName}", buyerName, sellerName);

//    //    var errors = new List<ValidationErrorDto>();

//    //    if (string.IsNullOrWhiteSpace(buyerName))
//    //        errors.Add(new ValidationErrorDto { Field = "BuyerName", ErrorCode = "REQUIRED", Message = "Buyer name is required." });

//    //    if (string.IsNullOrWhiteSpace(sellerName))
//    //        errors.Add(new ValidationErrorDto { Field = "SellerName", ErrorCode = "REQUIRED", Message = "Seller name is required." });

//    //    await Task.CompletedTask;
//    //    return new ValidationResultDto
//    //    {
//    //        IsValid = errors.Count == 0,
//    //        Errors = errors,
//    //        ValidatedAt = DateTimeOffset.UtcNow
//    //    };
//    //}


//}
