using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.UtilityTests;

[TestClass]
public class EncryptionTests : BaseTest
{
    private const string TestPassword = "TestPassword";
    private const string Text1 = "Text1";
    private const string Text2 = "Text2";

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GenerateHashCode_ReturnsConsistentHash_ForSameInputAndSalt()
    {
        Logging.Info("Verifies that GenerateHashCode returns consistent hash for same input and salt.");
        // Arrange
        var salt = Encryption.GenerateSalt();

        // Act
        var hash1 = Encryption.GenerateHashCode(TestPassword, salt);
        var hash2 = Encryption.GenerateHashCode(TestPassword, salt);

        // Assert
        Verify(hash1).Equals(hash2, "Hash codes should be consistent for same input and salt.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GenerateHashCode_ReturnsDifferentHash_ForDifferentSalts()
    {
        Logging.Info("Verifies that GenerateHashCode returns different hashes for different salts.");
        // Arrange
        var salt1 = Encryption.GenerateSalt();
        var salt2 = Encryption.GenerateSalt();

        // Act
        var hash1 = Encryption.GenerateHashCode(TestPassword, salt1);
        var hash2 = Encryption.GenerateHashCode(TestPassword, salt2);

        // Assert
        Verify(hash1).DoesNotEqual(hash2, "Hash codes should differ for different salts.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GenerateHashCode_ReturnsDifferentHash_ForDifferentText()
    {
        Logging.Info("Verifies that GenerateHashCode returns different hashes for different input text.");
        // Arrange
        var salt = Encryption.GenerateSalt();

        // Act
        var hash1 = Encryption.GenerateHashCode(Text1, salt);
        var hash2 = Encryption.GenerateHashCode(Text2, salt);

        // Assert
        Verify(hash1).DoesNotEqual(hash2, "Hash codes should differ for different input text.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Encrypt_Then_Decrypt_ReturnsOriginalText()
    {
        Logging.Info("Verifies that Encrypt then Decrypt returns the original text.");
        // Arrange
        const string originalText = "SensitiveData123!@#";

        // Act
        var encrypted = Encryption.Encrypt(originalText);
        var decrypted = Encryption.TryDecrypt(encrypted);

        // Assert
        Verify(decrypted).Equals(originalText, "Decrypted text should match the original text.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Encrypt_ReturnsDifferentValueThanInput()
    {
        Logging.Info("Verifies that Encrypt returns a different value than the input.");
        // Arrange
        const string originalText = "SomeText";

        // Act
        var encrypted = Encryption.Encrypt(originalText);

        // Assert
        Verify(encrypted).DoesNotEqual(originalText, "Encrypted text should not match the original text.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void Decrypt_ReturnsOriginalText_ForKnownEncryptedValue()
    {
        Logging.Info("Verifies that Decrypt returns the original text for a known encrypted value.");
        // Arrange
        const string originalText = "KnownText";
        var encrypted = Encryption.Encrypt(originalText);

        // Act
        var decrypted = Encryption.TryDecrypt(encrypted);

        // Assert
        Verify(decrypted).Equals(originalText, "Decrypted text should match the original text.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GenerateSalt_ReturnsUniqueValues()
    {
        Logging.Info("Verifies that GenerateSalt returns unique values.");
        // Arrange

        // Act
        var salt1 = Encryption.GenerateSalt();
        var salt2 = Encryption.GenerateSalt();

        // Assert
        Verify(salt1).DoesNotEqual(salt2, "Generated salts should be unique.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Domain, TestTrait.PR, TestTrait.Unit)]
    public void GenerateSalt_ReturnsBase64StringOfExpectedLength()
    {
        Logging.Info("Verifies that GenerateSalt returns a Base64 string of expected length.");
        // Arrange
        var salt = Encryption.GenerateSalt();

        // Act
        var bytes = Convert.FromBase64String(salt);

        // Assert
        Verify(bytes.Length).Equals(16, "Salt should be 16 bytes in length.");
    }
}