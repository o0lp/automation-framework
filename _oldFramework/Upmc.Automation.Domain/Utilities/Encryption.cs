using System.Security.Cryptography;

#pragma warning disable SYSLIB0023
#pragma warning disable SYSLIB0045

namespace Upmc.Automation.Domain.Utilities;

/// <summary>
/// Provides methods for encrypting, decrypting, hashing, and generating salts using cryptographic algorithms.
/// </summary>
public static class Encryption
{
    // Predefined key and initialization vector used for encryption and decryption
    private static readonly byte[] Key = [1, 2, 3, 4, 5, 6, 7, 8];
    private static readonly byte[] Iv = [1, 2, 3, 4, 5, 6, 7, 8];

    /// <summary>
    /// Encrypts the provided plain text using DES encryption algorithm.
    /// </summary>
    /// <param name="text">The plain text to encrypt.</param>
    /// <returns>Base64 encoded encrypted string.</returns>
    public static string Encrypt(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }
        SymmetricAlgorithm algorithm = DES.Create();
        var transform = algorithm.CreateEncryptor(Key, Iv);
        var inputBuffer = Encoding.Unicode.GetBytes(text);
        var outputBuffer = transform.TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);
        return Convert.ToBase64String(outputBuffer);
    }

    /// <summary>
    /// Attempts to decrypt <paramref name="text"/> using <see cref="Decrypt"/>.
    /// Returns the original value unchanged if decryption fails, allowing both encrypted
    /// and plain-text values to be used interchangeably.
    /// </summary>
    /// <param name="text">The value to decrypt.</param>
    /// <returns>The decrypted string, or <paramref name="text"/> if decryption throws.</returns>
    public static string TryDecrypt(string text)
    {
        try
        {
            return Decrypt(text);
        } catch (Exception ex) when (ex is FormatException or CryptographicException)
        {
            return text;
        }
    }

    /// <summary>
    /// Decrypts the provided encrypted text using DES encryption algorithm.
    /// </summary>
    /// <param name="text">The Base64 encoded encrypted string.</param>
    /// <returns>The decrypted plain text.</returns>
    private static string Decrypt(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }
        SymmetricAlgorithm algorithm = DES.Create();
        var transform = algorithm.CreateDecryptor(Key, Iv);
        var inputBuffer = Convert.FromBase64String(text);
        var outputBuffer = transform.TransformFinalBlock(inputBuffer, 0, inputBuffer.Length);

        return Encoding.Unicode.GetString(outputBuffer);
    }

    /// <summary>
    /// Generates a hash code for the provided text using a specified algorithm and salt.
    /// </summary>
    /// <param name="textToEncrypt">The text to hash.</param>
    /// <param name="salt">The salt value (Base64 encoded).</param>
    /// <param name="encryptionAlgorithm">The hashing algorithm (default is SHA1).</param>
    /// <returns>Base64 encoded hash code.</returns>
    public static string GenerateHashCode(string textToEncrypt, string salt, string encryptionAlgorithm = "SHA1")
    {
        var bytes = Encoding.Unicode.GetBytes(textToEncrypt);
        var numArray1 = Convert.FromBase64String(salt);
        byte[] inArray = [];

        var hashAlgorithm = HashAlgorithm.Create(encryptionAlgorithm);
        if (hashAlgorithm is KeyedHashAlgorithm algorithm)
        {
            if (algorithm.Key.Length == numArray1.Length)
            {
                algorithm.Key = numArray1;
            } else if (algorithm.Key.Length < numArray1.Length)
            {
                var numArray2 = new byte[algorithm.Key.Length];
                Buffer.BlockCopy(numArray1, 0, numArray2, 0, numArray2.Length);
                algorithm.Key = numArray2;
            } else
            {
                var numArray2 = new byte[algorithm.Key.Length];
                var dstOffset = 0;
                while (dstOffset < numArray2.Length)
                {
                    var count = Math.Min(numArray1.Length, numArray2.Length - dstOffset);
                    Buffer.BlockCopy(numArray1, 0, numArray2, dstOffset, count);
                    dstOffset += count;
                }
                algorithm.Key = numArray2;
            }

            inArray = algorithm.ComputeHash(bytes);
        } else
        {
            var buffer = new byte[numArray1.Length + bytes.Length];

            Buffer.BlockCopy(numArray1, 0, buffer, 0, numArray1.Length);
            Buffer.BlockCopy(bytes, 0, buffer, numArray1.Length, bytes.Length);

            if (hashAlgorithm != null)
            {
                inArray = hashAlgorithm.ComputeHash(buffer);
            }
        }

        return Convert.ToBase64String(inArray);
    }

    /// <summary>
    /// Generates a random salt value for cryptographic operations.
    /// </summary>
    /// <returns>Base64 encoded random salt value.</returns>
    public static string GenerateSalt()
    {
        var numArray = new byte[16];
        new RNGCryptoServiceProvider().GetBytes(numArray);
        return Convert.ToBase64String(numArray);
    }
}