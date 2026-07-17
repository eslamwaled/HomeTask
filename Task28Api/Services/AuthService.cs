using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Task28Api.Common;
using Task28Api.Dtos;
using Task28Api.Entities;
using Task28Api.Options;
using Task28Api.Repositories;

namespace Task28Api.Services;

/// <summary>
/// Default <see cref="IAuthService"/> implementation.
/// </summary>
public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly JwtOptions _jwtOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthService"/> class.
    /// </summary>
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

    /// <inheritdoc />
    public async Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        if (await _users.ExistsByEmailAsync(dto.Email))
            return Result<AuthResponseDto>.Failure(ErrorType.Conflict, "Email is already registered.");

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(IssueToken(user));
    }

    /// <inheritdoc />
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
        response.Token = _tokenService.GenerateAccessToken(user);
        response.ExpiresAt = DateTime.UtcNow.AddMinutes(_jwtOptions.ExpiryMinutes);
        return response;
    }
}
