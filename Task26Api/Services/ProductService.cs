using AutoMapper;
using Task26Api.Common;
using Task26Api.Dtos;
using Task26Api.Entities;

namespace Task26Api.Services;

public class ProductService : IProductService
{
    private static readonly object Sync = new();
    private static int _nextId = 4;
    private static readonly List<Product> Products = new()
    {
        new Product { Id = 1, Name = "Keyboard", Price = 49.99m },
        new Product { Id = 2, Name = "Mouse", Price = 19.99m },
        new Product { Id = 3, Name = "Monitor", Price = 179.99m }
    };

    private readonly IMapper _mapper;

    public ProductService(IMapper mapper)
    {
        _mapper = mapper;
    }

    public IReadOnlyList<ProductDto> GetAll()
    {
        lock (Sync)
        {
            return _mapper.Map<List<ProductDto>>(Products);
        }
    }

    public Result<ProductDto> GetById(int id)
    {
        lock (Sync)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            return product is null
                ? Result<ProductDto>.Failure(ErrorType.NotFound, "Product not found.")
                : Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
        }
    }

    public Result<ProductDto> Create(ProductRequestDto dto)
    {
        lock (Sync)
        {
            var product = _mapper.Map<Product>(dto);
            product.Id = _nextId++;
            Products.Add(product);
            return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
        }
    }

    public Result<ProductDto> Update(int id, ProductRequestDto dto)
    {
        lock (Sync)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product is null)
                return Result<ProductDto>.Failure(ErrorType.NotFound, "Product not found.");

            _mapper.Map(dto, product);
            return Result<ProductDto>.Success(_mapper.Map<ProductDto>(product));
        }
    }

    public Result Delete(int id)
    {
        lock (Sync)
        {
            var product = Products.FirstOrDefault(p => p.Id == id);
            if (product is null)
                return Result.Failure(ErrorType.NotFound, "Product not found.");

            Products.Remove(product);
            return Result.Success();
        }
    }
}
