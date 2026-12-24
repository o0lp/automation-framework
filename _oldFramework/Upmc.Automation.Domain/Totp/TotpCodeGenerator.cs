using OtpNet;

namespace Upmc.Automation.Domain.Totp;

/// <summary>
/// Generates time-based one-time passwords for MFA using a Base32-encoded shared secret.
/// </summary>
public class TotpCodeGenerator
{
    /// <summary>
    /// Generates the current six-digit TOTP code using SHA-1 and a 30-second time step.
    /// </summary>
    /// <param name="base32Secret">The Base32-encoded shared secret. Spaces and hyphens are removed before decoding.</param>
    /// <param name="step">The time step in seconds.</param>
    /// <param name="mode">The hash mode to use.</param>
    /// <param name="totpSize">The number of digits in the TOTP code.</param>
    /// <returns>The current six-digit verification code, including any leading zeros.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="base32Secret"/> is null, empty, or whitespace.</exception>
    public static string GenerateCode(
        string base32Secret,
        int step = 30,
        OtpHashMode mode = OtpHashMode.Sha1,
        int totpSize = 6)
    {
        if (string.IsNullOrWhiteSpace(base32Secret))
        {
            throw new ArgumentException(
                "The TOTP secret is required.",
                nameof(base32Secret));
        }

        var normalizedSecret = base32Secret
            .Trim()
            .Replace(" ", string.Empty)
            .Replace("-", string.Empty)
            .ToUpperInvariant();

        var secretBytes = Base32Encoding.ToBytes(normalizedSecret);
        var totp = new OtpNet.Totp(
            secretBytes,
            step: step,
            mode: mode,
            totpSize: totpSize);

        return totp.ComputeTotp();
    }
}
