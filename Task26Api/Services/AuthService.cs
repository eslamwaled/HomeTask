using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Task26Api.Common;
using Task26Api.Dtos;
using Task26Api.Entities;
using Task26Api.Options;
using Task26Api.Repositories;

namespace Task26Api.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRefreshTokenRepository _refreshTokens;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;
    private readonly IMapper _mapper;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IUserRepository users,
        IRefreshTokenRepository refreshTokens,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IMapper mapper,
        IOptions<JwtOptions> jwtOptions)
    {
        _users = users;
        _refreshTokens = refreshTokens;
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
        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        await _users.AddAsync(user);
        await _users.SaveChangesAsync();

        return Result<AuthResponseDto>.Success(await IssueTokensAsync(user));
    }

    public async Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var user = await _users.GetByEmailAsync(dto.Email);
        if (user is null)
            return Result<AuthResponseDto>.Failure(ErrorType.Unauthorized, "Invalid credentials.");

        var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        if (verification == PasswordVerificationResult.Failed)
            return Result<AuthResponseDto>.Failure(ErrorType.Unauthorized, "Invalid credentials.");

        return Result<AuthResponseDto>.Success(await IssueTokensAsync(user));
    }

    public async Task<Result<AuthResponseDto>> RefreshAsync(RefreshRequestDto dto)
    {
        var existing = await _refreshTokens.GetByTokenAsync(dto.RefreshToken);
        if (existing is null || existing.IsRevoked || existing.ExpiresAt <= DateTime.UtcNow)
            return Result<AuthResponseDto>.Failure(ErrorType.Unauthorized, "Invalid refresh token.");

        existing.IsRevoked = true;

        return Result<AuthResponseDto>.Success(await IssueTokensAsync(existing.User));
    }

    public async Task<Result> LogoutAsync(RefreshRequestDto dto)
    {
        var existing = await _refreshTokens.GetByTokenAsync(dto.RefreshToken);
        if (existing is not null && !existing.IsRevoked)
        {
            existing.IsRevoked = true;
            await _refreshTokens.SaveChangesAsync();
        }

        return Result.Success();
    }

    public async Task<Result> RevokeAllAsync(int userId)
    {
        var activeTokens = await _refreshTokens.GetActiveByUserIdAsync(userId);
        foreach (var token in activeTokens)
            token.IsRevoked = true;

        await _refreshTokens.SaveChangesAsync();

        return Result.Success();
    }

    private async Task<AuthResponseDto> IssueTokensAsync(User user)
    {
        var now = DateTime.UtcNow;
        var accessToken = _tokenService.GenerateAccessToken(user);

        var refreshToken = new RefreshToken
        {
            Token = _tokenService.GenerateRefreshToken(),
            UserId = user.Id,
            ExpiresAt = now.AddDays(_jwtOptions.RefreshTokenExpiryDays),
            IsRevoked = false,
            CreatedAt = now
        };

        await _refreshTokens.AddAsync(refreshToken);
        await _refreshTokens.SaveChangesAsync();

        var response = _mapper.Map<AuthResponseDto>(user);
        response.AccessToken = accessToken;
        response.AccessTokenExpiresAt = now.AddMinutes(_jwtOptions.AccessTokenExpiryMinutes);
        response.RefreshToken = refreshToken.Token;
        response.RefreshTokenExpiresAt = refreshToken.ExpiresAt;

        return response;
    }
}
