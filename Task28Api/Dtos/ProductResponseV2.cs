namespace Task28Api.Dtos;

/// <summary>
/// The v2 paged product list response, wrapping items with a dedicated metadata envelope.
/// </summary>
public class ProductResponseV2
{
    /// <summary>
    /// Paging metadata describing the returned page.
    /// </summary>
    public ProductResponseMetaV2 Meta { get; set; } = new();

    /// <summary>
    /// The products contained in the current page.
    /// </summary>
    public IReadOnlyList<ProductDto> Data { get; set; } = Array.Empty<ProductDto>();
}

/// <summary>
/// Paging metadata included in the v2 product list response.
/// </summary>
public class ProductResponseMetaV2
{
    /// <summary>
    /// The 1-based current page number.
    /// </summary>
    public int Page { get; set; }

    /// <summary>
    /// The number of items requested per page.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// The total number of items across all pages.
    /// </summary>
    public int TotalCount { get; set; }

    /// <summary>
    /// The total number of pages available.
    /// </summary>
    public int TotalPages { get; set; }
}
