using Task26Api.Common;
using Task26Api.Dtos;

namespace Task26Api.Services;

public interface IProductService
{
    IReadOnlyList<ProductDto> GetAll();
    Result<ProductDto> GetById(int id);
    Result<ProductDto> Create(ProductRequestDto dto);
    Result<ProductDto> Update(int id, ProductRequestDto dto);
    Result Delete(int id);
}
