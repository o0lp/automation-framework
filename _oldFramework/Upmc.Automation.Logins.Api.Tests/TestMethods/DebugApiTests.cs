using Microsoft.VisualStudio.TestTools.UnitTesting;
using MimeKit.Text;
using Upmc.Automation.Api.Logins;

namespace Upmc.Automation.Logins.Api.Tests.TestMethods;

[TestClass]
public sealed class DebugApiTests : LoginsApiTestsBase
{
    [TestMethod, Description("Delete a message from message collection using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Debug)]
    public void Debug_CanDeleteMessage()
    {
        const string line = "──────────────────────────────────────────────";
        const string sender = "18324131523.18552368536.4PnddBG2gw@txt.voice.google.com";
        const string filter = $"from/emailAddress/address eq '{sender}'";
        var messages = MfaApis
            .FilterAllMessages(filter)
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .ToList();

        if (messages.IsEmpty())
        {
            Console.WriteLine("No messages meet the search criteria");
            return;
        }

        messages.ForEach(m =>
        {
            var address = m.From!.EmailAddress!.Address;

            Console.WriteLine(line);
            Console.WriteLine($"Deleting the following message from {address}");
            Console.WriteLine($"  Id: {m.Id}");
            Console.WriteLine($"  Received: {m.ReceivedDateTime}");
            Console.WriteLine($"  Subject: {m.Subject}");
            Console.WriteLine($"  Body (Preview): {m.BodyPreview}");
            // uncomment to actually delete specified messages
            //MfaApis.DeleteMessageFromCollection(m.Id);
        });
        Console.WriteLine(line);
    }

    [TestMethod, Description("Can delete messages by id using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Debug)]
    public void Debug_CanDeleteMessagesById()
    {
        const string subject = "";

        MfaApis
            .GetAllMessagesFromInbox()
            .Value!
            .Where(m => m.Subject!.HasValue(subject) && m.ReceivedDateTime > DateTime.Now.AddDays(-5).Date)
            .OrderByDescending(m => m.ReceivedDateTime)
            .ToList()
            .ForEach(actual =>
            {
                var preview = new HtmlTextPreviewer().GetPreviewText(actual.Body!.Content);

                Console.WriteLine("─────────────────────────────────────────────────");
                Console.WriteLine("Message");
                Console.WriteLine($"  Id: {actual.Id}");
                Console.WriteLine($"  Received: {actual.ReceivedDateTime}");
                Console.WriteLine($"  To: {actual.ToRecipients}");
                Console.WriteLine($"  From: {actual.From!.EmailAddress!}");
                Console.WriteLine($"  Subject: {actual.Subject}");
                Console.WriteLine($"  Body: {preview}");
                Console.WriteLine("─────────────────────────────────────────────────");
                MfaApis.DeleteMessageFromCollection(actual.Id);
            });
    }

    [TestMethod, Description("Can get the latest MFA code as a string value using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Debug)]
    public void Debug_CanGetLatestCode()
    {
        //const string from = "mholmfa@gmail.com"
        const string from = "msonlineservicesteam@microsoftonline.com";
        const string locator = "Your code is: ";
        var actual = MfaApis.GetLatestCode(locator, from);

        actual.Should().NotBeNullOrEmpty();
        Console.WriteLine("─────────────────────────────────────────────────");
        Console.WriteLine($"  Code: {actual}");
        Console.WriteLine("─────────────────────────────────────────────────");
    }

    [TestMethod, Description("Get latest message from inbox using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Debug)]
    public void Debug_CanGetLatestMessage()
    {
        const string line = "──────────────────────────────────────────────";
        var actual = MfaApis.GetLatestMessage();

        actual.Should().NotBeNull("because the endpoint should return the latest message!");
        Console.WriteLine(line);
        Console.WriteLine("Message");
        Console.WriteLine($"  Id: {actual.Id}");
        Console.WriteLine($"  From: {actual.From?.EmailAddress?.Address}");
        Console.WriteLine($"  Received: {actual.ReceivedDateTime}");
        Console.WriteLine($"  Subject: {actual.Subject}");
        Console.WriteLine($"  Body (Preview): {actual.BodyPreview}");
    }

    [TestMethod, Description("Get a list of messages using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Debug)]
    public void Debug_CanListSpecifiedNumberOfMessages()
    {
        MfaApis
            .GetAllMessagesFromInbox()
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .Take(5)
            .ToList()
            .ForEach(actual =>
            {
                var preview = new HtmlTextPreviewer().GetPreviewText(actual.Body!.Content);

                Console.WriteLine("─────────────────────────────────────────────────");
                Console.WriteLine("Message");
                Console.WriteLine($"  Id: {actual.Id}");
                Console.WriteLine($"  Received: {actual.ReceivedDateTime}");
                Console.WriteLine($"  To: {actual.ToRecipients}");
                Console.WriteLine($"  From: {actual.From!.EmailAddress!}");
                Console.WriteLine($"  Subject: {actual.Subject}");
                Console.WriteLine($"  Body: {preview}");
                Console.WriteLine("─────────────────────────────────────────────────");
            });
    }

    [TestMethod, Description("Can wait for latest message from inbox using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Debug)]
    public void Debug_CanWaitForNewEmail()
    {
        var first = MfaApis.GetLatestMessage();
        var from = first?.From?.EmailAddress?.Address;
        var initial = first?.ReceivedDateTime?.AddMinutes(-1);
        var latestMessage = MfaApis.WaitForNewEmail((DateTimeOffset)initial!, from, delay: ApplicationTimeouts.Quick, timeout: ApplicationTimeouts.Short);

        latestMessage.Should().NotBeNull();
        Console.WriteLine("─────────────────────────────────────────────────");
        Console.WriteLine("Message");
        Console.WriteLine($"  Id: {latestMessage.Id}");
        Console.WriteLine($"  Received: {latestMessage.ReceivedDateTime}");
        Console.WriteLine($"  From: {latestMessage.From?.EmailAddress?.Address}");
        Console.WriteLine($"  Subject: {latestMessage.Subject}");
        Console.WriteLine($"  Body (Preview): {latestMessage.BodyPreview}");
        Console.WriteLine("─────────────────────────────────────────────────");
    }
}