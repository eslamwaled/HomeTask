using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Task27Api.Common;
using Task27Api.Dtos;
using Task27Api.Entities;
using Task27Api.Options;
using Task27Api.Repositories;

namespace Task27Api.Services;

public class AuthService : IAuthService
{
    private const string DefaultRole = "User";

    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUserRepository users,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IMapper mapper,
        IOptions<JwtOptions> jwtOptions)
    {
        _users = users;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
        _mapper = mapper;
        _jwtOptions = jwtOptions.Value;
    }

    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        if (await _users.ExistsByEmailAsync(dto.Email))
            return Result<AuthResponseDto>.Failure(ErrorType.Conflict, "Email is already registered.");

        var user = _mapper.Map<User>(dto);
        user.Role = DefaultRole;
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(IssueToken(user));
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email);
        if (user is null)
            return Result<AuthResponseDto>.Failure(ErrorType.Unauthorized, "Invalid credentials.");

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verification == PasswordVerificationResult.Failed)
            return Result<AuthResponseDto>.Failure(ErrorType.Unauthorized, "Invalid credentials.");

        return Result<AuthResponseDto>.Success(IssueToken(user));
    }

    private AuthResponseDto IssueToken(User user)
    {
        var response = _mapper.Map<AuthResponseDto>(user);
        response.AccessToken = _tokenService.GenerateAccessToken(user);
        response.AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);
        return response;
    }
}
