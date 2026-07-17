using AutoMapper;
using Task27Api.Dtos;
using Task27Api.Entities;

namespace Task27Api.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterDto, User>();
        CreateMap<User, AuthResponseDto>();
        CreateMap<User, UserDto>();
        CreateMap<UpdateProfileDto, User>();
    }
}
