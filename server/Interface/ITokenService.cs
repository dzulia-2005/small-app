using server.Models;

namespace server.Interface;

public interface ITokenService
{
    Task<string> CreateToken(User user);
    string GenerateRefreshToken();
    Task<string> GenerateRefreshTokenAsync(User user);
    string HashToken(string token);
}