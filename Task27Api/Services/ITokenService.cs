using Task27Api.Entities;

namespace Task27Api.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
}
