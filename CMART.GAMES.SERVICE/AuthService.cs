using CMART.GAMES.CORE.Settings;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CMART.GAMES.SERVICE
{// IAuthService defines methods for generating authentication tokens.
    public interface IAuthService
    {
        string GenerateToken(string username, string role);
    }
    // AuthService implements IAuthService to generate JWT tokens based on user credentials and roles.
    public class AuthService : IAuthService
    {
        private readonly JwtSettings _jwtSettings;

        public AuthService(JwtSettings jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }
        // GenerateToken creates a JWT token containing the username and role claims.
        public string GenerateToken(string username, string role)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role)
            };

            // Create signing credentials using the secret key from settings.
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create the JWT token with issuer, audience, claims, expiration, and signing credentials.

            var token = new JwtSecurityToken(
                issuer: _jwtSettings.Issuer,
                audience: _jwtSettings.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwtSettings.DurationInMinutes),
                signingCredentials: creds);

            // Serialize the token to a string and return it.

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
