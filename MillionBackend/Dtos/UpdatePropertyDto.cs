using System.ComponentModel.DataAnnotations;

namespace MillionBackend.Dtos;

/// <summary>
/// DTO for updating an existing property
/// </summary>
public class UpdatePropertyDto
{
    [Required(ErrorMessage = "Property name is required")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Address is required")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
    public string Address { get; set; } = string.Empty;

    [Required(ErrorMessage = "Price is required")]
    [Range(0, double.MaxValue, ErrorMessage = "Price must be greater than or equal to 0")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Internal code is required")]
    [StringLength(50, ErrorMessage = "Internal code cannot exceed 50 characters")]
    public string CodeInternal { get; set; } = string.Empty;

    [Required(ErrorMessage = "Year is required")]
    [Range(1800, 2100, ErrorMessage = "Year must be between 1800 and 2100")]
    public int Year { get; set; }

    [Required(ErrorMessage = "Owner information is required")]
    public UpdateOwnerDto Owner { get; set; } = new();

    public string? Image { get; set; }
}

public class UpdateOwnerDto
{
    [Required(ErrorMessage = "Owner name is required")]
    [StringLength(200, ErrorMessage = "Name cannot exceed 200 characters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Owner address is required")]
    [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
    public string Address { get; set; } = string.Empty;

    public string? Photo { get; set; }

    public DateTime? Birthday { get; set; }
}

