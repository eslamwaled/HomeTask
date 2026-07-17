using Microsoft.EntityFrameworkCore;
using Task28Api.Data;
using Task28Api.Entities;

namespace Task28Api.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IProductRepository"/>.
/// </summary>
public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductRepository"/> class.
    /// </summary>
    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    /// <inheritdoc />
    public IQueryable<Product> GetQueryable()
        => _context.Products.AsNoTracking();

    /// <inheritdoc />
    public async Task<(List<Product> Items, int TotalCount)> GetPagedAsync(IQueryable<Product> query, int page, int pageSize)
    {
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }

    /// <inheritdoc />
    public Task<Product?> GetByIdAsync(int id)
        => _context.Products.FirstOrDefaultAsync(p => p.Id == id);

    /// <inheritdoc />
    public async Task AddAsync(Product product)
        => await _context.Products.AddAsync(product);

    /// <inheritdoc />
    public void Update(Product product)
        => _context.Products.Update(product);

    /// <inheritdoc />
    public void Delete(Product product)
        => _context.Products.Remove(product);

    /// <inheritdoc />
    public Task SaveChangesAsync()
        => _context.SaveChangesAsync();
}
