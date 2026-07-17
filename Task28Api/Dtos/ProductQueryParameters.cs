namespace Task28Api.Dtos;

/// <summary>
/// Query string parameters accepted by the product listing endpoint for paging, filtering, and sorting.
/// </summary>
public class ProductQueryParameters
{
    /// <summary>
    /// The 1-based page number to return. Values below 1 are clamped to 1.
    /// </summary>
    public int Page { get; set; } = 1;

    /// <summary>
    /// The number of items per page. Clamped to a maximum of 50 by the service layer.
    /// </summary>
    public int PageSize { get; set; } = 10;

    /// <summary>
    /// Filters results to an exact category match, when specified.
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Filters results to products priced at or above this value, when specified.
    /// </summary>
    public decimal? MinPrice { get; set; }

    /// <summary>
    /// Filters results to products priced at or below this value, when specified.
    /// </summary>
    public decimal? MaxPrice { get; set; }

    /// <summary>
    /// The field to sort by. Supported values: "name", "price".
    /// </summary>
    public string? SortBy { get; set; }

    /// <summary>
    /// The sort direction. Supported values: "asc", "desc". Defaults to "asc".
    /// </summary>
    public string? SortDirection { get; set; }
}
