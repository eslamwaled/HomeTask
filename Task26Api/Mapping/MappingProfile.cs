using AutoMapper;
using Task26Api.Dtos;
using Task26Api.Entities;

namespace Task26Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterDto, User>();
        CreateMap<User, AuthResponseDto>();
        CreateMap<ProductRequestDto, Product>();
        CreateMap<Product, ProductDto>();
    }
}
