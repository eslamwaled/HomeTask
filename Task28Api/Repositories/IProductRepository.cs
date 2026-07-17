using Task28Api.Entities;

namespace Task28Api.Repositories;

/// <summary>
/// Data access operations for <see cref="Product"/> entities.
/// </summary>
public interface IProductRepository
{
    /// <summary>
    /// Returns a composable, untracked queryable over the product catalog for the service layer
    /// to apply filtering and sorting to before paging.
    /// </summary>
    IQueryable<Product> GetQueryable();

    /// <summary>
    /// Executes the given query with paging applied, returning the page of items and the total
    /// item count across the whole (unpaged) query.
    /// </summary>
    /// <param name="query">The filtered and sorted query to page over.</param>
    /// <param name="page">The 1-based page number.</param>
    /// <param name="pageSize">The number of items per page.</param>
    Task<(List<Product> Items, int TotalCount)> GetPagedAsync(IQueryable<Product> query, int page, int pageSize);

    /// <summary>Retrieves a product by identifier, or <c>null</c> if none exists.</summary>
    Task<Product?> GetByIdAsync(int id);

    /// <summary>Adds a new product to the context.</summary>
    Task AddAsync(Product product);

    /// <summary>Marks an existing product as modified.</summary>
    void Update(Product product);

    /// <summary>Removes a product from the context.</summary>
    void Delete(Product product);

    /// <summary>Persists pending changes to the database.</summary>
    Task SaveChangesAsync();
}
