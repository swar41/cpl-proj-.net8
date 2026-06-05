namespace FNF.EscrowAutomation.CPL.Core.DTO.Orders;

public class SpsOrderReadRequest
{
    public string DocumentVersion { get; set; } = "2.0";
    public SpsServiceInfo Service { get; set; } = new();
    public SpsPayload Payload { get; set; } = new();
}

public class SpsOrderUpdateRequest
{
    public string DocumentVersion { get; set; } = "2.0";
    public SpsServiceInfo Service { get; set; } = new();
    public SpsPayload Payload { get; set; } = new();
}

public class SpsServiceInfo
{
    public SpsRequestInfo Request { get; set; } = new();
    public SpsSelectProfile Select { get; set; } = new();
}

public class SpsRequestInfo
{
    public string SourceSystem { get; set; } = string.Empty;
    public string SourceAccount { get; set; } = string.Empty;
}

public class SpsSelectProfile
{
    public string Profile { get; set; } = "Default";
}

public class SpsPayload
{
    public SpsSelectOrder Select { get; set; } = new();
}

public class SpsSelectOrder
{
    public SpsOrderReference Order { get; set; } = new();
}

public class SpsOrderReference
{
    public string? OrderNumber { get; set; }
    public string? OrderGuid { get; set; }
    public bool UseDefaults { get; set; } = true;
    public SpsOrderData? OrderData { get; set; }
}

public class SpsOrderData
{
    public List<SpsProperty>? Properties { get; set; }
    public List<SpsBuyer>? Buyers { get; set; }
    public List<SpsLender>? Lenders { get; set; }
}

public class SpsProperty
{
    public SpsAddress? Address { get; set; }
    public string Type { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
}

public class SpsBuyer
{
    public string BuyerSellerType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public SpsAddress? Address { get; set; }
    public List<SpsPerson>? People { get; set; }
}

public class SpsLender
{
    public string? Guid { get; set; }
    public string Name { get; set; } = string.Empty;
    public SpsAddress? Address { get; set; }
}

public class SpsPerson
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Cell { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

public class SpsAddress
{
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string? Zip { get; set; }
}
