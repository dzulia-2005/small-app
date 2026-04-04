using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using server.Data;
using server.Interface;
using server.Models;

namespace server.Service;

public class TokenService : ITokenService
{
    private readonly IConfiguration _configuration;
    private readonly SymmetricSecurityKey _securityKey;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<User> _userManager;

    public TokenService(
        IConfiguration configuration,
        ApplicationDbContext context,
        UserManager<User> userManager)
    {
        _configuration = configuration;
        _context = context;
        _userManager = userManager;
        var signInKey = _configuration["JWT:Secret"];
        if (string.IsNullOrWhiteSpace((signInKey)))
        {
            throw new InvalidOperationException("signinkey is missing configuration in env or appsettings");
        }

        _securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signInKey));
    }

    public string GenerateRefreshToken()
    {
        var rndNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(rndNumber);
        return Convert.ToBase64String(rndNumber);
    }

    public async Task<string> CreateToken(User user)
    {
        if (string.IsNullOrWhiteSpace(user.Email))
        {
            throw new InvalidOperationException("user email is missing");
        }

        if (string.IsNullOrWhiteSpace(user.Name))
        {
            throw new InvalidOperationException("user name is missing");
        }
        

        var issuer = _configuration["JWT:Issuer"];
        if (string.IsNullOrWhiteSpace(issuer))
        {
            throw new InvalidOperationException("jwt issuer is missing");
        }

        var audience = _configuration["JWT:Audience"];
        if (string.IsNullOrWhiteSpace(audience))
        {
            throw new InvalidOperationException("JWT audience is missing");
        }

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,user.Email),
            new Claim(JwtRegisteredClaimNames.GivenName,user.Name),
            new Claim(JwtRegisteredClaimNames.Sub,user.Id.ToString())
        };

        var roles = await _userManager.GetRolesAsync(user);
        foreach (var role in roles)
        {
            claims.Add(new Claim(ClaimTypes.Role,role));
        }

        var cred = new SigningCredentials(_securityKey, SecurityAlgorithms.HmacSha512Signature);
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddDays(3),
            SigningCredentials = cred,
            Issuer = issuer,
            Audience = audience
        };

        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string HashToken(string token)
    {
        using var sha = System.Security.Cryptography.SHA3_256.Create();
        var bytes = Encoding.UTF8.GetBytes(token);
        var hash = sha.ComputeHash(bytes);
        return Convert.ToBase64String(hash);
    }

    public async Task<string> GenerateRefreshTokenAsync(User user)
    {
        var rndBytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(rndBytes);
        var refreshToken = Convert.ToBase64String(rndBytes);
        
        user.RefreshTokenExpires = DateTime.UtcNow.AddDays(3);
        await _context.SaveChangesAsync();
        return refreshToken;
    }
}