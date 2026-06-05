namespace FNF.EscrowAutomation.CPL.Core.DTO.SmartView;

public class SmartViewOrderDetailsDto
{
    public int Id { get; set; }
    public string ProductionOrderId { get; set; } = string.Empty;
    public SmartViewPropertyAddress? PropertyAddr { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedOn { get; set; } = string.Empty;
    public string? CustomerReferenceNumber1 { get; set; }
    public List<SmartViewContactDto>? Contacts { get; set; }
    public List<string>? Folders { get; set; }
    public List<SmartViewDocumentDto>? Documents { get; set; }
}

public class SmartViewPropertyAddress
{
    public string AddrLine1 { get; set; } = string.Empty;
    public string? AddrLine2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string StateCode { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
}

public class SmartViewContactDto
{
    public string Id { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string? CompanyName { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class SmartViewDocumentDto
{
    public int Id { get; set; }
    public string Guid { get; set; } = string.Empty;
    public string Path { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Extension { get; set; } = string.Empty;
    public long Size { get; set; }
    public bool HasSvoLinks { get; set; }
    public string Url { get; set; } = string.Empty;
    public string CreatedOn { get; set; } = string.Empty;
    public string UpdatedOn { get; set; } = string.Empty;
    public int Version { get; set; }
    public bool HasComments { get; set; }
}

public class SmartViewEmailTemplateListDto
{
    public List<SmartViewEmailTemplateDto> Templates { get; set; } = [];
}

public class SmartViewEmailTemplateDto
{
    public string Id { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class SmartViewDistributionListDto
{
    public int OrderId { get; set; }
    public bool HasMoreItems { get; set; }
    public List<object> Distributions { get; set; } = [];
}
