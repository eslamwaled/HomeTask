namespace Task28Api.Entities;

/// <summary>
/// A product available for sale in the catalog.
/// </summary>
public class Product
{
    /// <summary>
    /// The unique identifier of the product.
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// The product name.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The category the product belongs to.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// The unit price of the product.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// The date and time the product was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }
}
