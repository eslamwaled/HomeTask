using Task27Api.Common;
using Task27Api.Dtos;
using Task27Api.Entities;

namespace Task27Api.Services;

public interface IUserService
{
    Task<Result<List<UserDto>>> GetAllAsync();
    Task<Result<User>> GetEntityByIdAsync(int id);
    Task<Result> DeleteAsync(int id);
    Task<Result<UserDto>> UpdateProfileAsync(int id, UpdateProfileDto dto);
}
