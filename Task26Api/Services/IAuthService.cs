using Task26Api.Common;
using Task26Api.Dtos;

namespace Task26Api.Services;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto dto);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto dto);
    Task<Result<AuthResponseDto>> RefreshAsync(RefreshRequestDto dto);
    Task<Result> LogoutAsync(RefreshRequestDto dto);
    Task<Result> RevokeAllAsync(int userId);
}
