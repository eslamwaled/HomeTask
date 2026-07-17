namespace Task28Api.Common;

/// <summary>
/// A page of items together with paging metadata.
/// </summary>
/// <typeparam name="T">The type of the items contained in the page.</typeparam>
public class PagedResult<T>
{
    /// <summary>
    /// The items contained in the current page.
    /// </summary>
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    /// <summary>
    /// The 1-based current page number.
    /// </summary>
    public int Page { get; init; }

    /// <summary>
    /// The number of items requested per page.
    /// </summary>
    public int PageSize { get; init; }

    /// <summary>
    /// The total number of items across all pages.
    /// </summary>
    public int TotalCount { get; init; }

    /// <summary>
    /// The total number of pages available.
    /// </summary>
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
