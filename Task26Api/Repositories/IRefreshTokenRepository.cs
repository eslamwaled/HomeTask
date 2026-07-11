using Task26Api.Entities;

namespace Task26Api.Repositories;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByTokenAsync(string token);
    Task<List<RefreshToken>> GetActiveByUserIdAsync(int userId);
    Task AddAsync(RefreshToken refreshToken);
    Task SaveChangesAsync();
}
