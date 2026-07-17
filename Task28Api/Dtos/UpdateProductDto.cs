using System.ComponentModel.DataAnnotations;

namespace Task28Api.Dtos;

/// <summary>
/// The payload required to update an existing product.
/// </summary>
public class UpdateProductDto
{
    /// <summary>
    /// The product name.
    /// </summary>
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The category the product belongs to.
    /// </summary>
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// The unit price of the product. Must be greater than zero.
    /// </summary>
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
}
