using System.IdentityModel.Tokens.Jwt;

namespace Upmc.Automation.Api.Base;

/// <summary>
/// Provides methods for validating, encrypting, and decrypting bearer tokens.
/// </summary>
public class TokenValidation
{
    /// <summary>
    /// Validates the token expiration.
    /// </summary>
    /// <param name="token">The B2C token to validate.</param>
    /// <returns>
    /// <c>true</c> if the token is valid and not expired; otherwise, <c>false</c>.
    /// </returns>
    public static bool IsTokenValid(string token)
    {
        try
        {
            token = token.Replace("Bearer ", string.Empty).Trim();
            var jwtSecurityTokenHandler = new JwtSecurityTokenHandler();
            var validTo = jwtSecurityTokenHandler.ReadToken(token)?.ValidTo;
            return validTo > DateTime.UtcNow.AddMinutes(2);
        } catch (Exception e)
        {
            Console.WriteLine($"IsTokenExpired: {e.Message}");
            return false;
        }
    }
}