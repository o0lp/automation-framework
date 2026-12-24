using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Api.Tests.TestMethods.AuthorizationTests.Data;

[TestClass]
public class DataUnitTests : ApiBaseTest
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Unit)]
    public void Encrypt()
    {
        var textToEncrypt = "Text";
        //Do not check in unless the value below is Text.
        Console.Write(Encryption.Encrypt(textToEncrypt));
        Verify(textToEncrypt).Equals("Text", "Reminder to revert back to Text");
    }
}