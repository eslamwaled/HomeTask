using AutoMapper;
using Task27Api.Common;
using Task27Api.Dtos;
using Task27Api.Entities;
using Task27Api.Repositories;

namespace Task27Api.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public UserService(IUserRepository users, IMapper mapper)
    {
        _users = users;
        _mapper = mapper;
    }

    public async Task<Result<List<UserDto>>> GetAllAsync()
    {
        var users = await _users.GetAllAsync();
        return Result<List<UserDto>>.Success(_mapper.Map<List<UserDto>>(users));
    }

    public async Task<Result<User>> GetEntityByIdAsync(int id)
    {
        var user = await _users.GetByIdAsync(id);
        return user is null
            ? Result<User>.Failure(ErrorType.NotFound, "User not found.")
            : Result<User>.Success(user);
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null)
            return Result.Failure(ErrorType.NotFound, "User not found.");

        await _users.RemoveAsync(user);
        await _users.SaveChangesAsync();

        return Result.Success();
    }

    public async Task<Result<UserDto>> UpdateProfileAsync(int id, UpdateProfileDto dto)
    {
        var user = await _users.GetByIdAsync(id);
        if (user is null)
            return Result<UserDto>.Failure(ErrorType.NotFound, "User not found.");

        _mapper.Map(dto, user);

        await _users.UpdateAsync(user);
        await _users.SaveChangesAsync();

        return Result<UserDto>.Success(_mapper.Map<UserDto>(user));
    }
}
