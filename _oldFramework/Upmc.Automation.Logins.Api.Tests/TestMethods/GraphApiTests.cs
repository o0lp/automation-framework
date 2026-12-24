using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Threading.Tasks;
using Upmc.Automation.Api.Logins;

namespace Upmc.Automation.Logins.Api.Tests.TestMethods;

[TestClass]
public sealed class GraphApiTests : LoginsApiTestsBase
{
    [TestMethod, Description("Get a list of messages using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public async Task TC201_Get_All_Messages_Forwarded_From()
    {
        const string mailbox = "ctqa_mail@upmc.edu";
        var inboxMessages = await MfaApis.GetRecentInboxMessagesAsync(mailbox);
        var messages = inboxMessages
            .Where(m => m.From?.EmailAddress?.Address?.HasValue(FromGoogleVoice) == true)
            .ToList();

        messages.Count.Should().BeGreaterThan(0,
            $"because none of the {inboxMessages.Count} most recent inbox messages returned by Microsoft Graph " +
            $"for {mailbox} matched sender {FromGoogleVoice}. The query checks up to 75 messages across five pages; " +
            "confirm a matching message was delivered to the inbox and is among those messages");
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion)
            .FormatLogEventMessage("Messages:");
        messages
            .OrderByDescending(m => m.ReceivedDateTime)
            .ToList()
            .ForEach(actual =>
            {
                var emailAddress = actual.From!.EmailAddress!;
                var mfaCode = MfaApis.ParseMfaCode(actual.Body!.Content, SearchParamGoogleVoice);

                LogBuilder
                    .FormatLogEventMessage("Message:")
                    .AppendLine(Line)
                    .AppendLine($"  Id: {actual.Id}")
                    .AppendLine($"  Received: {actual.ReceivedDateTime}")
                    .AppendLine($"  From: {emailAddress.Address}")
                    .AppendLine($"  Subject: {actual.Subject}")
                    .AppendLine($"  Code: {SearchParamGoogleVoice}{mfaCode}")
                    .AppendLine();
            });
        LogBuilder.AppendLine(Line);
    }

    [TestMethod, Description("Get a list of messages using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC202_Get_A_List_Of_The_Latest_Mfa_Code_Messages()
    {
        const string preface = "Use verification code";
        var assertions = new List<string>
        {
            "The messages collection does not have enough messages for this test",
            $"Verified the consumer {TestDescription}"
        };
        var messages = MfaApis
            .GetListOfMfaCodeMessages()
            .Take(10)
            .ToList();

        foreach (var (assertion, index) in assertions.WithIndex())
        {
            switch (index)
            {
                case 0:
                    if (!messages.Count.Equals(0))
                    {
                        continue;
                    }

                    Assert.Inconclusive("No messages meet the search criteria");
                    return;
                default:
                    LogBuilder
                        .FormatLogEventMessage(assertion, LogEventType.Assertion)
                        .FormatLogEventMessage("Messages:");
                    messages
                        .ForEach(actual =>
                        {
                            LogBuilder
                                .FormatLogEventMessage("Message")
                                .AppendLine(Line)
                                .AppendLine($"  Id: {actual.Id}")
                                .AppendLine($"  Received: {actual.ReceivedDateTime}")
                                .AppendLine($"  From: {actual.FromAddress!}")
                                .AppendLine($"  Subject: {actual.Subject}")
                                .AppendLine($"  Code: {preface} {actual.Code}")
                                .AppendLine();
                        });
                    LogBuilder.AppendLine(Line);
                    break;
            }
        }
    }

    [TestMethod, Description("Get latest message from inbox using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC203_Get_Latest_Message()
    {
        var actual = MfaApis.GetLatestMessage();

        actual.Should().NotBeNull("because the endpoint should return the latest message!");
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion)
            .FormatLogEventMessage("Message:")
            .AppendLine(Line)
            .AppendLine($"  Id: {actual.Id}")
            .AppendLine($"  Received: {actual.ReceivedDateTime}")
            .AppendLine($"  From: {actual.Sender?.EmailAddress}")
            .AppendLine($"  Subject: {actual.Subject}")
            .AppendLine($"  Body (Preview): {actual.BodyPreview}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Get the latest message matching the sender and text in the subject or body using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC204_Get_Latest_Message_Sent_From_With_Subject()
    {
        const string mailbox = "ctqa_mail@upmc.edu";
        const string searchParam = "Use verification code";
        var actual = MfaApis.GetLatestMessageFromInbox(FromGoogleVoice, searchParam, mailbox);

        actual.Should().NotBeNull(
            $"because no message from {FromGoogleVoice} containing '{searchParam}' in its subject or body " +
            $"was found among up to 75 recent inbox messages for {mailbox}. " +
            "Confirm that a matching message was delivered to the inbox within those messages");
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion)
            .FormatLogEventMessage("Message:")
            .AppendLine(Line)
            .AppendLine($"  Id: {actual.Id}")
            .AppendLine($"  Received: {actual.ReceivedDateTime}")
            .AppendLine($"  From: {actual.From!.EmailAddress?.Address}")
            .AppendLine($"  Subject: {actual.Subject}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Get a list of messages using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC205_Get_The_Latest_Mfa_Code_Message()
    {
        var message = MfaApis.GetLatestMfaCodeMessage();

        message.Code.Should().NotBeNullOrEmpty("because the code was not expected to be null!");
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion)
            .FormatLogEventMessage("Message:")
            .AppendLine(Line)
            .AppendLine($"  Id: {message.Id}")
            .AppendLine($"  Received: {message.ReceivedDateTime}")
            .AppendLine($"  From: {message.FromAddress}")
            .AppendLine($"  Subject: {message.Subject}")
            .AppendLine($"  Code: Use verification code {message.Code}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Filter all messages in the collection using Graph API")]
    [DataRow(FromGoogleVoice)]
    [DataRow(FromMicrosoftOnline)]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC206_Filter_All_Messages(string from)
    {
        var filter = $"from/emailAddress/address eq '{from}'"; // https://learn.microsoft.com/en-us/graph/filter-query-parameter
        var messages = MfaApis
            .FilterAllMessages(filter)
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .ToList();

        messages.Should().NotBeEmpty(" the collection in the response object should not be empty");
        LogBuilder.FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion);
        messages
            .ForEach(m =>
            {
                var address = m.From!.EmailAddress!.Address;

                LogBuilder
                    .FormatLogEventMessage($"Found message from {address}:")
                    .AppendLine(Line)
                    .AppendLine($"  Id: {m.Id}")
                    .AppendLine($"  Received: {m.ReceivedDateTime}")
                    .AppendLine($"  Subject: {m.Subject}")
                    .AppendLine($"  Body (Preview): {m.BodyPreview}")
                    .AppendLine();
            });
        LogBuilder.AppendLine(Line);
    }

    [TestMethod, Description("Search for messages in collection using Graph API")]
    [DataRow(FromGoogleVoice)]
    [DataRow(FromMicrosoftOnline)]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC207_Search_For_Messages(string from)
    {
        // https://learn.microsoft.com/en-us/graph/search-query-parameter
        var searchQuery = $"\"from:{from}\"";
        var messages = MfaApis
            .SearchForMessages(searchQuery)
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .ToList();

        messages.Should().NotBeEmpty(" the collection in the response object should not be empty!");
        LogBuilder.FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion);
        messages
            .ForEach(m =>
            {
                var address = m.From!.EmailAddress!.Address;

                LogBuilder
                    .FormatLogEventMessage($"Found message from {address}:")
                    .AppendLine(Line)
                    .AppendLine($"  Id: {m.Id}")
                    .AppendLine($"  Received: {m.ReceivedDateTime}")
                    .AppendLine($"  Subject: {m.Subject}")
                    .AppendLine($"  Body (Preview): {m.BodyPreview}")
                    .AppendLine(Line);
            });
    }

    [TestMethod, Description("Wait for a new message using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC208_Wait_For_A_New_Message()
    {
        const string body = "Use verification code ";
        var assertions = new List<string>
        {
            "The messages collection does not have enough messages for this test",
            $"Verified the consumer {TestDescription}"
        };
        var messages = MfaApis.GetAllMessagesFromInbox()
            .Value!
            .Where(m => m.From!.EmailAddress!.Address!.HasValue(FromGoogleVoice))
            .OrderBy(m => m.ReceivedDateTime)
            .ToList();

        foreach (var (assertion, index) in assertions.WithIndex())
        {
            switch (index)
            {
                case 0:
                    if (!messages.IsEmpty() && messages.Count >= 2)
                    {
                        continue;
                    }

                    Assert.Inconclusive(assertion);
                    return;
                default:
                    var expected = messages.First();
                    var receivedDateTime = expected.ReceivedDateTime!.Value;

                    LogBuilder
                        .AppendLine(Line)
                        .AppendLine("Initial Message")
                        .AppendLine($"  Id: \"{expected.Id}\"")
                        .AppendLine($"  Received: \"{receivedDateTime}\"")
                        .AppendLine($"  From: {expected.From!.EmailAddress!.Address}")
                        .AppendLine($"  Subject: {expected.Subject}")
                        .AppendLine($"  Body (preview): {expected.BodyPreview}")
                        .AppendLine(Line);

                    var actual = MfaApis.WaitForLatestMessage(receivedDateTime, body, FromGoogleVoice);

                    actual.Should().NotBeNull("because the response was not expected to be null!");
                    LogBuilder
                        .FormatLogEventMessage(assertion, LogEventType.Assertion)
                        .FormatLogEventMessage("Latest Message")
                        .AppendLine(Line)
                        .AppendLine($"  Id: \"{actual.Id}\"")
                        .AppendLine($"  Received: \"{actual.ReceivedDateTime}\"")
                        .AppendLine($"  From: {actual.From!.EmailAddress!.Address}")
                        .AppendLine($"  Subject: {actual.Subject}")
                        .AppendLine($"  Body (preview): {actual.BodyPreview}")
                        .AppendLine(Line);
                    return;
            }
        }
    }

    [TestMethod, Description("Get a list of messages using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC209_Wait_For_New_MFA_Code()
    {
        const string expected = "185526";
        var actual = MfaApis.WaitForNewCode(expected);

        actual.Should().NotBeNullOrEmpty("because the code was not expected to be null");
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion)
            .AppendLine(Line)
            .AppendLine($"  New Code: {actual}")
            .AppendLine(Line);
    }

    [TestMethod, Description("Wait for a new MFA code message using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC210_Wait_For_A_New_Mfa_Code_Message()
    {
        var assertions = new List<string>
        {
            "The messages collection does not have enough messages for this test",
            $"Verified the consumer {TestDescription}"
        };
        var messages = MfaApis
            .GetListOfMfaCodeMessages()
            .Where(m => m.FromAddress.HasValue(FromGoogleVoice))
            .OrderByDescending(m => m.ReceivedDateTime)
            .Take(2)
            .ToList();

        foreach (var (assertion, index) in assertions.WithIndex())
        {
            switch (index)
            {
                case 0:
                    if (!messages.IsEmpty() && messages.Count >= 2)
                    {
                        continue;
                    }

                    LogBuilder.FormatLogEventMessage(assertion);
                    Assert.Inconclusive(assertion);
                    return;
                default:
                    var expected = messages.Last();
                    var actual = MfaApis.WaitForNewMfaCodeMessage(expected, timeout: ApplicationTimeouts.MediumFast);

                    actual.Should().NotBeNull("because the response was not expected to be null");
                    LogBuilder
                        .FormatLogEventMessage(assertion, LogEventType.Assertion)
                        .FormatLogEventMessage("Message")
                        .AppendLine(Line)
                        .AppendLine($"  Id: \"{actual.Id}\"")
                        .AppendLine($"  Received: \"{actual.ReceivedDateTime}\"")
                        .AppendLine($"  From: {actual.FromAddress}")
                        .AppendLine($"  Subject: {actual.Subject}")
                        .AppendLine($"  New Code: {actual.Code}")
                        .AppendLine(Line);
                    return;
            }
        }
    }

    [TestMethod, Description("Wait for the latest email message using Graph API")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC211_Wait_For_The_Latest_Email_Message()
    {
        const string body = "Use verification code ";
        var assertions = new List<string>
        {
            "The GetAllMessagesFromInbox method returned no results that matched the specified search criteria",
            $"Verified the consumer {TestDescription}"
        };
        var first = MfaApis.GetAllMessagesFromInbox()
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .Where(m => m.From!.EmailAddress!.Address!.HasValue(FromGoogleVoice) && m.BodyPreview!.HasValue(body))
            .OrderBy(m => m.ReceivedDateTime)
            .FirstOrDefault();
        var from = first?.From?.EmailAddress?.Address;

        foreach (var (assertion, index) in assertions.WithIndex())
        {
            switch (index)
            {
                case 0:
                    if (!from.IsNullOrEmpty())
                    {
                        continue;
                    }

                    Assert.Inconclusive(assertion);
                    return;
                default:
                    var initial = first?.ReceivedDateTime?.AddMinutes(-1);
                    var latest = MfaApis.WaitForLatestMessage((DateTimeOffset)initial!, "Use verification code ", from: from, delay: ApplicationTimeouts.MediumQuick, timeout: ApplicationTimeouts.PageLoad);

                    latest.Should().NotBeNull();
                    LogBuilder
                        .FormatLogEventMessage(assertion, LogEventType.Assertion)
                        .FormatLogEventMessage("Message")
                        .AppendLine(Line)
                        .AppendLine($"  Id: {latest.Id}")
                        .AppendLine($"  Received: {latest.ReceivedDateTime}")
                        .AppendLine($"  From: {latest.From?.EmailAddress?.Address}")
                        .AppendLine($"  Subject: {latest.Subject}")
                        .AppendLine($"  Body (Preview): {latest.BodyPreview}")
                        .AppendLine(Line);
                    return;
            }
        }
    }

    [TestMethod, Description("Wait for the latest email message from google voice using Graph API")]
    [DataRow(FromGoogleVoice)]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke, LoginApiTrait.TwoFactorAuthentication)]
    public void TC212_Wait_For_The_Latest_Email_Message_From(string from)
    {
        var assertions = new List<string>
        {
            "The messages collection does not have enough messages for this test",
            $"Verified the consumer {TestDescription}"
        };
        var messages = MfaApis.GetAllMessagesFromInbox()
            .Value!
            .Where(m => m.From!.EmailAddress!.Address!.HasValue(from))
            .OrderByDescending(m => m.ReceivedDateTime)
            .Take(2)
            .ToList();

        foreach (var (assertion, index) in assertions.WithIndex())
        {
            switch (index)
            {
                case 0:
                    if (messages.Count >= 2)
                    {
                        continue;
                    }

                    Assert.Inconclusive(assertion);
                    return;
                default:
                    var body = messages.First().BodyPreview!.Split(["\r\n"], StringSplitOptions.RemoveEmptyEntries).First();
                    var expected = messages.Last();
                    var receivedDateTime = expected.ReceivedDateTime!.Value;

                    LogBuilder
                        .FormatLogEventMessage("Expected:")
                        .AppendLine(Line)
                        .AppendLine("Initial Message")
                        .AppendLine($"  Id: \"{expected.Id}\"")
                        .AppendLine($"  Received: \"{expected.ReceivedDateTime}\"")
                        .AppendLine($"  From: {expected.From!.EmailAddress!.Address}")
                        .AppendLine($"  Subject: {expected.Subject}")
                        .AppendLine($"  Body (preview): {expected.BodyPreview}")
                        .AppendLine(Line);

                    var actual = MfaApis.WaitForLatestMessage(receivedDateTime, body, from);

                    actual.Should().NotBeNull("because the response was not expected to be null");
                    LogBuilder
                        .FormatLogEventMessage(assertion, LogEventType.Assertion)
                        .FormatLogEventMessage("Latest Message")
                        .AppendLine(Line)
                        .AppendLine($"  Id: \"{actual.Id}\"")
                        .AppendLine($"  Received: \"{actual.ReceivedDateTime}\"")
                        .AppendLine($"  From: {actual.From!.EmailAddress!.Address}")
                        .AppendLine($"  Subject: {actual.Subject}")
                        .AppendLine($"  Body (preview): {actual.BodyPreview}")
                        .AppendLine(Line);
                    return;
            }
        }
    }

    [TestMethod, Description("Can wait for new email")]
    [TestProperty(LoginsTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginApiTrait>(LoginApiTrait.Graph, LoginApiTrait.LoginsApi, LoginApiTrait.Smoke)]
    public void TC213_Wait_For_New_Email()
    {
        var first = MfaApis.GetLatestMessage();
        var from = first?.From?.EmailAddress?.Address;
        var initial = first?.ReceivedDateTime?.AddMinutes(-1);
        var latestMessage = MfaApis.WaitForNewEmail((DateTimeOffset)initial!, from, delay: ApplicationTimeouts.Quick, timeout: ApplicationTimeouts.Short);

        latestMessage.Should().NotBeNull();
        LogBuilder
            .FormatLogEventMessage($"Verified the consumer {TestDescription}", LogEventType.Assertion)
            .FormatLogEventMessage("New Message:")
            .AppendLine(Line)
            .AppendLine($"  Id: {latestMessage.Id}")
            .AppendLine($"  Received: {latestMessage.ReceivedDateTime}")
            .AppendLine($"  From: {latestMessage.From?.EmailAddress?.Address}")
            .AppendLine($"  Subject: {latestMessage.Subject}")
            .AppendLine($"  Body (Preview): {latestMessage.BodyPreview}")
            .AppendLine(Line);
    }

    private const LogEventType LogEvent = LogEventType.Information;
    private const string FromGoogleVoice = "voice-noreply@google.com";
    private const string FromMicrosoftOnline = "msonlineservicesteam@microsoftonline.com";
    private const string SearchParamGoogleVoice = "Use verification code ";
    private const string SearchParamMicrosoftOnline = "Your code is: ";
}