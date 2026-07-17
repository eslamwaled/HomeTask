using AutoMapper;
using Task28Api.Common;
using Task28Api.Dtos;
using Task28Api.Entities;
using Task28Api.Repositories;

namespace Task28Api.Services;

/// <summary>
/// Default <see cref="IProductService"/> implementation. Owns all filtering, sorting, and
/// paging logic; the repository only executes the composed query.
/// </summary>
public class ProductService : IProductService
{
    private const int DefaultPageSize = 10;
    private const int MaxPageSize = 50;

    private static readonly HashSet<string> AllowedSortFields =
        new(StringComparer.OrdinalIgnoreCase) { "name", "price" };

    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    /// <summary>
    /// Initializes a new instance of the <see cref="ProductService"/> class.
    /// </summary>
    public ProductService(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    /// <inheritdoc />
    public Task<Result<PagedResult<ProductDto>>> GetPagedAsync(ProductQueryParameters parameters)
        => BuildPagedResultAsync(parameters);

    /// <inheritdoc />
    public async Task<Result<ProductResponseV2>> GetPagedV2Async(ProductQueryParameters parameters)
    {
        var result = await BuildPagedResultAsync(parameters);
        if (!result.IsSuccess)
            return Result<ProductResponseV2>.Failure(result.ErrorType, result.Error!);

        var paged = result.Value!;
        var response = new ProductResponseV2
        {
            Meta = new ProductResponseMetaV2
            {
                Page = paged.Page,
                PageSize = paged.PageSize,
                TotalCount = paged.TotalCount,
                TotalPages = paged.TotalPages
            },
            Data = paged.Items
        };

        return Result<ProductResponseV2>.Success(response);
    }

    private async Task<Result<PagedResult<ProductDto>>> BuildPagedResultAsync(ProductQueryParameters parameters)
    {
        if (!string.IsNullOrWhiteSpace(parameters.SortBy) && !AllowedSortFields.Contains(parameters.SortBy))
        {
            return Result<PagedResult<ProductDto>>.Failure(
                ErrorType.Validation,
                $"Invalid sortBy value '{parameters.SortBy}'. Allowed values: name, price.");
        }

        var page = Math.Max(parameters.Page, 1);
        var pageSize = Math.Clamp(parameters.PageSize <= 0 ? DefaultPageSize : parameters.PageSize, 1, MaxPageSize);

        var query = _repository.GetQueryable();
        query = ApplyFilters(query, parameters);
        query = ApplySorting(query, parameters);

        var (items, totalCount) = await _repository.GetPagedAsync(query, page, pageSize);

        var result = new PagedResult<ProductDto>
        {
            Items = _mapper.Map<List<ProductDto>>(items),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Result<PagedResult<ProductDto>>.Success(result);
    }

    /// <inheritdoc />
    public async Task<Result<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null)
            return Result<ProductDto>.Failure(ErrorType.NotFound, $"Product with id {id} was not found.");

        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
    }

    /// <inheritdoc />
    public async Task<Result<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);
        product.CreatedAt = DateTime.UtcNow;

        await _repository.AddAsync(product);
        await _repository.SaveChangesAsync();

        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
    }

    /// <inheritdoc />
    public async Task<Result<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null)
            return Result<ProductDto>.Failure(ErrorType.NotFound, $"Product with id {id} was not found.");

        _mapper.Map(dto, product);
        _repository.Update(product);
        await _repository.SaveChangesAsync();

        return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
    }

    /// <inheritdoc />
    public async Task<Result> DeleteAsync(int id)
    {
        var product = await _repository.GetByIdAsync(id);
        if (product is null)
            return Result.Failure(ErrorType.NotFound, $"Product with id {id} was not found.");

        _repository.Delete(product);
        await _repository.SaveChangesAsync();

        return Result.Success();
    }

    private static IQueryable<Product> ApplyFilters(IQueryable<Product> query, ProductQueryParameters parameters)
    {
        if (!string.IsNullOrWhiteSpace(parameters.Category))
            query = query.Where(p => p.Category == parameters.Category);

        if (parameters.MinPrice.HasValue)
            query = query.Where(p => p.Price >= parameters.MinPrice.Value);

        if (parameters.MaxPrice.HasValue)
            query = query.Where(p => p.Price <= parameters.MaxPrice.Value);

        return query;
    }

    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, ProductQueryParameters parameters)
    {
        var descending = string.Equals(parameters.SortDirection, "desc", StringComparison.OrdinalIgnoreCase);

        return parameters.SortBy?.ToLowerInvariant() switch
        {
            "price" => descending ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "name" => descending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            _ => query.OrderBy(p => p.Id)
        };
    }
}
