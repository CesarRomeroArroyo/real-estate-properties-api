namespace MillionBackend.Dtos;

/// <summary>
/// DTO for getting complete property details
/// </summary>
public class PropertyDetailDto
{
    public string IdProperty { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string CodeInternal { get; set; } = string.Empty;
    public int Year { get; set; }
    
    public OwnerDto Owner { get; set; } = new();
    
    public string? Image { get; set; }
    
    public List<PropertyTraceDto> PropertyTraces { get; set; } = new();
}

public class OwnerDto
{
    public string IdOwner { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string? Photo { get; set; }
    public DateTime? Birthday { get; set; }
}

public class PropertyTraceDto
{
    public string IdPropertyTrace { get; set; } = string.Empty;
    public DateTime DateSale { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Value { get; set; }
    public decimal Tax { get; set; }
}

