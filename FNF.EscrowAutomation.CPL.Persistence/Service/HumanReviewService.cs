
using FNF.EscrowAutomation.CPL.Core.DTO.Extraction;
using FNF.EscrowAutomation.CPL.Core.DTO.Validation;
using FNF.EscrowAutomation.CPL.Core.DTO.Verification;
namespace FNF.EscrowAutomation.CPL.Persistence.Service;

public class HumanReviewService
{
    public VerificationMessage Review(
        ExtractedContentMessage data,
        ValidationResultDto validationResult)
    {
        Console.WriteLine();
        Console.WriteLine("===== HUMAN REVIEW =====");

        foreach (var error in validationResult.Errors)
        {
            Console.WriteLine(
                $"{error.Field} : {error.ErrorMessage}");
        }

        Console.WriteLine();
        Console.WriteLine("1 - Approve");
        Console.WriteLine("2 - Reject");
        Console.WriteLine("3 - Update");

        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":

                Console.WriteLine("Approved");

                return new VerificationMessage
                {
                    OrderId = data.OrderId,
                    CorrelationId = data.CorrelationId,
                    Status = "Approved"
                };

            case "2":

                Console.WriteLine("Rejected");

                return new VerificationMessage
                {
                    OrderId = data.OrderId,
                    CorrelationId = data.CorrelationId,
                    Status = "Rejected"
                };

            case "3":

                UpdateFields(data);

                return new VerificationMessage
                {
                    OrderId = data.OrderId,
                    CorrelationId = data.CorrelationId,
                    Status = "Updated"
                };

            default:

                return new VerificationMessage
                {
                    OrderId = data.OrderId,
                    CorrelationId = data.CorrelationId,
                    Status = "Rejected"
                };
        }
    }

    // FNF.EscrowAutomation.CPL.Persistence\Service\HumanReviewService.cs
    private static void UpdateFields(ExtractedContentMessage data)
    {
        var content = data.ExtractedContent;
        Console.WriteLine();
        Console.WriteLine("Which field to update?");
        Console.WriteLine("  1 - LoanNumber    (current: " + content.LoanNumber + ")");
        Console.WriteLine("  2 - LenderName    (current: " + content.LenderName + ")");
        Console.WriteLine("  3 - BuyerName     (current: " + content.BuyerName + ")");
        Console.WriteLine("  4 - SellerName    (current: " + content.SellerName + ")");

        var fieldChoice = Console.ReadLine();
        Console.Write("Enter new value: ");
        var newValue = Console.ReadLine() ?? string.Empty;

        switch (fieldChoice)
        {
            case "1": content.LoanNumber = newValue; break;
            case "2": content.LenderName = newValue; break;
            case "3": content.BuyerName = newValue; break;
            case "4": content.SellerName = newValue; break;
            default: Console.WriteLine("Invalid choice, no field updated."); break;
        }

        Console.WriteLine("Field updated.");
    }
}