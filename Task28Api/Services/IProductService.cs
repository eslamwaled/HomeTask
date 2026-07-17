using Task28Api.Common;
using Task28Api.Dtos;

namespace Task28Api.Services;

/// <summary>
/// Business logic for querying and managing the product catalog.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Returns a filtered, sorted, and paged list of products.
    /// </summary>
    /// <returns>A validation failure if an unsupported <c>SortBy</c> value is supplied.</returns>
    Task<Result<PagedResult<ProductDto>>> GetPagedAsync(ProductQueryParameters parameters);

    /// <summary>
    /// Returns the same filtered, sorted, and paged product list as <see cref="GetPagedAsync"/>,
    /// wrapped in the v2 <see cref="ProductResponseV2"/> envelope.
    /// </summary>
    /// <returns>A validation failure if an unsupported <c>SortBy</c> value is supplied.</returns>
    Task<Result<ProductResponseV2>> GetPagedV2Async(ProductQueryParameters parameters);

    /// <summary>Retrieves a single product by identifier.</summary>
    /// <returns>A not-found failure if the product does not exist.</returns>
    Task<Result<ProductDto>> GetByIdAsync(int id);

    /// <summary>Creates a new product.</summary>
    Task<Result<ProductDto>> CreateAsync(CreateProductDto dto);

    /// <summary>Updates an existing product.</summary>
    /// <returns>A not-found failure if the product does not exist.</returns>
    Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto);

    /// <summary>Deletes an existing product.</summary>
    /// <returns>A not-found failure if the product does not exist.</returns>
    Task<Result> DeleteAsync(int id);
}
