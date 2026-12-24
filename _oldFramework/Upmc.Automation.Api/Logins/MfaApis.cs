using Microsoft.Graph.Models;
using System.Threading;

namespace Upmc.Automation.Api.Logins;

/// <summary>
/// This class handles several Multi factor Authentication (MFA) related operations that interact with the Microsoft Graph API 
/// to manage and retrieve messages from a specified mailbox. The methods provided allow for filtering, searching, and waiting 
/// for specific MFA code messages based on various criteria such as sender, content, and received time. 
/// The class utilizes application credentials to authenticate with the Graph API and perform the necessary operations on the mailbox.
/// </summary>
public abstract class MfaApis
{
    /// <summary>
    /// Deletes a message from the collection for the specified account    
    /// </summary>
    /// <param name="messageId">The id of the message that is to be deleted from the inbox/message store</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    public static void DeleteMessageFromCollection(
        string messageId,
        string accountFqdn = "ctqa_mail@upmc.edu")
    {
        AccountFqdn = accountFqdn;
        DeleteMessage(messageId).AsTaskResult();
    }

    /// <summary>
    /// Filters all messages for the specified account using the provided filter criteria.
    /// </summary>
    /// <param name="filter">The filter expression used to select messages. This may include search terms or conditions supported by the
    /// message filtering system.</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <returns>A <see cref="MessageCollectionResponse"/> containing the messages that match the filter criteria for the specified account.</returns>
    public static MessageCollectionResponse FilterAllMessages(
        string filter,
        string accountFqdn = "ctqa_mail@upmc.edu")
    {
        AccountFqdn = accountFqdn;
        return FilterMessages(filter);
    }

    /// <summary>
    /// Returns all messages from the inbox of the specified account
    /// </summary>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <returns>A <see cref="MessageCollectionResponse"/> containing all messages for the specified account.</returns>
    public static MessageCollectionResponse GetAllMessagesFromInbox(string accountFqdn = "ctqa_mail@upmc.edu")
    {
        AccountFqdn = accountFqdn;
        return GetListOfMessages().Result;
    }

    /// <summary>
    /// Retrieves up to 75 of the most recent inbox messages across at most five Graph pages.
    /// </summary>
    /// <param name="accountFqdn">The mailbox to query.</param>
    /// <returns>The messages returned in descending received-time order.</returns>
    public static async Task<List<Message>> GetRecentInboxMessagesAsync(string accountFqdn = "ctqa_mail@upmc.edu")
    {
        var client = GraphClient;
        var messages = new List<Message>();
        string nextLink = null;
        for (var pageIndex = 0; pageIndex < MfaInboxSearch.MaxPages && messages.Count < MfaInboxSearch.MaxMessages; pageIndex++)
        {
            var page = await GetInboxPageAsync(client, accountFqdn, nextLink, CancellationToken.None);
            if (page?.Value == null)
            {
                throw new TestException("Microsoft Graph returned an empty or invalid inbox response.");
            }

            messages.AddRange(page.Value.Take(MfaInboxSearch.MaxMessages - messages.Count));
            nextLink = page.OdataNextLink;
            if (string.IsNullOrEmpty(nextLink))
            {
                break;
            }
        }

        return messages;
    }

    /// <summary>
    /// Searches existing messages in the inbox for the latest MFA code
    /// </summary>
    /// <param name="locator">The phrase to search for in that will be used to search for the required message</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not
    /// specified.</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <returns>A <see cref="string"/> representation of the latest code</returns>
    public static string GetLatestCode(
        string locator = "Use verification code ",
        string from = "voice-noreply@google.com",
        string accountFqdn = "ctqa_mail@upmc.edu")
    {
        AccountFqdn = accountFqdn;
        var searchQuery = $"\"from:{from}\"";
        var content = SearchMessages(searchQuery)
            .Value?
            .OrderByDescending(m => m.ReceivedDateTime)
            .FirstOrDefault(m => m.Body!.Content!.HasValue(locator))?
            .Body?
            .Content;

        return content.IsNullOrEmpty() ? string.Empty : MfaCode(content, locator);
    }

    /// <summary>
    /// Sends a request to retrieve the latest message from the Mailbox.
    /// This method will return a null instance of a <see cref="Message"/> object
    /// if no messages found
    /// </summary>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <returns><see cref="Message"/> or null if not found</returns>
    public static Message GetLatestMessage(string accountFqdn = "ctqa_mail@upmc.edu")
    {
        AccountFqdn = accountFqdn;
        return GetAllMessagesFromInbox()
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .FirstOrDefault();
    }

    /// <summary>
    /// Retrieves the latest matching message from up to 75 recent inbox messages across five pages.
    /// Returns null if no message matches the sender and search text.
    /// </summary>
    /// <param name="searchParam">The phrase to search for in the subject and, when enabled, the body.</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="searchInBody">When true, search the body as well as the subject; otherwise search the subject only.</param>
    /// <returns>A <see cref="Message"/> or null if not found</returns>
    public static Message GetLatestMessageFromInbox(
        string from = "voice-noreply@google.com",
        string searchParam = "Use verification code ",
        string accountFqdn = "ctqa_mail@upmc.edu",
        bool searchInBody = true)
    {
        return GetRecentInboxMessagesAsync(accountFqdn).GetAwaiter().GetResult()
            .OrderByDescending(m => m.ReceivedDateTime)
            .FirstOrDefault(m => m.From?.EmailAddress?.Address?.HasValue(from) == true
                && (m.Subject?.HasValue(searchParam) == true
                    || (searchInBody && m.Body?.Content?.HasValue(searchParam) == true)));
    }

    /// <summary>
    /// Searches the inbox messages for the latest MFA code message
    /// </summary>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="searchParam">The phrase to search for in that will be used to search for the required message</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not</param>
    /// <returns>An <see cref="MfaCodeMessage"/> object</returns>
    public static MfaCodeMessage GetLatestMfaCodeMessage(
        string accountFqdn = "ctqa_mail@upmc.edu",
        string searchParam = "Use verification code ",
        string from = "voice-noreply@google.com")
    {
        AccountFqdn = accountFqdn;

        var searchQuery = $"\"from:{from}\"";
        var message = SearchMessages(searchQuery)
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .FirstOrDefault(m => m.Body!.Content!.HasValue(searchParam));

        if (message == null)
        {
            throw new TestException(new StringBuilder()
                .AppendLine("Unable to find an MFA code message in Microsoft Graph.")
                .AppendLine($"Mailbox: {AccountFqdn}")
                .AppendLine($"Sender: {from}")
                .AppendLine($"Message text: {searchParam}")
                .AppendLine("Confirm that a matching Google Voice message was received and that the Graph mailbox query returned it.")
                .ToString());
        }

        var emailAddress = message.From!.EmailAddress!;
        var mfaCode = ParseMfaCode(message.Body!.Content, searchParam);

        return new MfaCodeMessage
        {
            Code = mfaCode,
            Id = message.Id,
            FromAddress = emailAddress.Address,
            ReceivedDateTime = (DateTimeOffset)message.ReceivedDateTime!,
            Subject = message.Subject
        };
    }

    /// <summary>
    /// Retrieves a collection of <see cref="MfaCodeMessage">MFA code messages</see>/> from the inbox
    /// </summary>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="searchParam">The phrase to search for in that will be used to search for the required message</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not</param>
    /// <returns>Collection of <see cref="MfaCodeMessage"/> objects</returns>
    public static IEnumerable<MfaCodeMessage> GetListOfMfaCodeMessages(
        string accountFqdn = "ctqa_mail@upmc.edu",
        string searchParam = "Use verification code ",
        string from = "voice-noreply@google.com")
    {
        AccountFqdn = accountFqdn;
        var codeMessages = new List<MfaCodeMessage>();
        var searchQuery = $"\"from:{from}\"";
        var messages = SearchMessages(searchQuery)
            .Value!
            .Where(m => m.Body!.Content!.HasValue(searchParam))
            .OrderByDescending(m => m.ReceivedDateTime)
            .ToList();

        messages
            .ForEach(msg =>
            {
                var emailAddress = msg.From!.EmailAddress!;
                var mfaCode = ParseMfaCode(msg.Body!.Content, searchParam);

                if (mfaCode.IsNullOrEmpty())
                {
                    return;
                }

                codeMessages
                    .Add(new MfaCodeMessage
                    {
                        Code = mfaCode,
                        Id = msg.Id,
                        FromAddress = emailAddress.Address,
                        ReceivedDateTime = (DateTimeOffset)msg.ReceivedDateTime!,
                        Subject = msg.Subject
                    });
            });
        return codeMessages;
    }

    /// <summary>
    /// Parses the content of the message to extract the MFA code
    /// </summary>
    /// <param name="content">Content of the body of the message from which to extract the MFA code</param>
    /// <param name="delimiter">A delimiting character used in conjunction with the Split method to extract the code from the content <see cref="string"/></param>
    /// <returns><see cref="string"/> representing the MFA code</returns>
    public static string ParseMfaCode(string content, string delimiter) => content.IsNullOrEmpty()
        ? string.Empty
        : MfaCode(content, delimiter);

    /// <summary>
    /// Searches existing messages in the inbox for the specified search query
    /// </summary>
    /// <param name="searchQuery">The phrase to search for in that will be used to search for the required message</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <returns><see cref="MessageCollectionResponse"/> that holds a paged collection of <see cref="Message"/> objects</returns>
    public static MessageCollectionResponse SearchForMessages(
        string searchQuery,
        string accountFqdn = "ctqa_mail@upmc.edu")
    {
        AccountFqdn = accountFqdn;
        return SearchMessages(searchQuery);
    }

    /// <summary>
    /// Waits for the latest matching MFA code to differ from the supplied code, scanning up to 75 inbox messages per poll.
    /// This overload cannot establish message freshness by timestamp; use <see cref="WaitForNewMfaCodeMessage"/> when freshness matters.
    /// </summary>
    /// <param name="lastCode">The <see cref="string"/> value representing the previous MFA code message</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="locator">The phrase to search for in that will be used to search for the required message</param>
    /// <param name="delay">An ApplicationTimeouts value that is used as the delay value between each iteration</param>
    /// <param name="timeout">An ApplicationTimeouts value that is used as the maximum amount of time to wait for the expected result</param>
    /// <returns><see cref="string"/></returns>
    public static string WaitForNewCode(
        string lastCode,
        string accountFqdn = "ctqa_mail@upmc.edu",
        string locator = "Use verification code ",
        ApplicationTimeouts delay = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.Extended)
    {
        const string sender = "voice-noreply@google.com";
        return WaitForMfaCode(lastCode, null, accountFqdn, locator, sender, delay.TimeoutToInt(), timeout.TimeoutToInt())
            .GetAwaiter().GetResult().Code;
    }

    /// <summary>
    /// Uses <see cref="TaskEx"/> extension methods to wait while attempting to retrieve
    /// the properties and relationships of a specified <see cref="Message"/> object.
    /// </summary>
    /// <param name="receivedDateTime">The <see cref="DateTimeOffset"/> value corresponding to the timestamp of the message containing the previous MFA code</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="delay">An ApplicationTimeouts value that is used as the increment of time to delay before beginning the next iteration</param>
    /// <param name="timeout">An ApplicationTimeouts value that is used as the maximum increment of time to wait for the expected result</param>
    /// <returns><see cref="Message"/> object</returns>
    public static Message WaitForNewEmail(
        DateTimeOffset receivedDateTime,
        string from,
        string accountFqdn = "ctqa_mail@upmc.edu",
        ApplicationTimeouts delay = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate)
    {
        AccountFqdn = accountFqdn;
        return WaitForEmail(receivedDateTime, from, delay.TimeoutToInt(), timeout.TimeoutToInt()).Result;
    }

    /// <summary>
    /// Leverages the TaskEx extension to wait for the expected result
    /// </summary>
    /// <param name="receivedDateTime">The <see cref="DateTimeOffset"/> value corresponding to the timestamp of the message containing the previous MFA code</param>
    /// <param name="body">Word of phrase used to search the body of messages in the inbox</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="delay">An ApplicationTimeouts value that is used as the increment of time to delay before beginning the next iteration</param>
    /// <param name="timeout">An ApplicationTimeouts value that is used as the maximum increment of time to wait for the expected result</param>
    /// <returns><see cref="Message"/> object</returns>
    public static Message WaitForLatestMessage(
        DateTimeOffset receivedDateTime,
        string body,
        string from,
        string accountFqdn = "ctqa_mail@upmc.edu",
        ApplicationTimeouts delay = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.Intermediate)
    {
        AccountFqdn = accountFqdn;
        return WaitForMessage(receivedDateTime, body, from, delay.TimeoutToInt(), timeout.TimeoutToInt()).Result;
    }

    /// <summary>
    /// Waits for a matching message with a later received timestamp and a different code than <paramref name="initial"/>.
    /// Scans at most 75 inbox messages across five pages per poll.
    /// </summary>
    /// <param name="initial"><see cref="MfaCodeMessage"/> object from the previous MFA response</param>
    /// <param name="accountFqdn">The fully qualified domain name of the account to filter messages for. Defaults to "ctqa_mail@upmc.edu" if not
    /// specified.</param>
    /// <param name="locator">The phrase to search for in that will be used to search for the required message</param>
    /// <param name="from">The email address of the sender. Defaults to "voice-noreply@google.com" if not</param>
    /// <param name="delay">An ApplicationTimeouts value that is used as the increment of time to delay before beginning the next iteration</param>
    /// <param name="timeout">An ApplicationTimeouts value that is used as the maximum increment of time to wait for the expected result</param>
    /// <returns><see cref="MfaCodeMessage"/></returns>
    public static MfaCodeMessage WaitForNewMfaCodeMessage(
        MfaCodeMessage initial,
        string accountFqdn = "ctqa_mail@upmc.edu",
        string locator = "Use verification code ",
        string from = "voice-noreply@google.com",
        ApplicationTimeouts delay = ApplicationTimeouts.Fast,
        ApplicationTimeouts timeout = ApplicationTimeouts.Extended)
    {
        ArgumentNullException.ThrowIfNull(initial);
        return WaitForMfaCode(initial.Code, initial.ReceivedDateTime, accountFqdn, locator, from,
            delay.TimeoutToInt(), timeout.TimeoutToInt()).GetAwaiter().GetResult();
    }

    private static string AccountFqdn { get; set; }
    private const string ClientSecret = "56RV9PFQ2oVLd7Svea0lpY+KDvBqWeG6+wwxRkg/H268vzNjN7pxq0Aq/GWwvFrnoZSgmJt6ducXdFjsZ58VOVgrWo5Mdn6flhX/EhLgnDvoBTRjSstgyw==";
    private static readonly Guid ClientId = new("891a3e76-7ede-407b-8c97-fb87b4bb4748");
    private static readonly Guid TenantId = new("8b3dd73e-4e72-4679-b191-56da1588712b");

    private static async Task DeleteMessage(string messageId) => await GraphClient
        .Users[AccountFqdn]
        .MailFolders["inbox"]
        .Messages[messageId]
        .DeleteAsync();

    private static MessageCollectionResponse FilterMessages(string filter) => GraphClient
        .Users[AccountFqdn]
        .MailFolders["inbox"]
        .Messages
        .GetAsync(cfg =>
        {
            cfg.QueryParameters.Filter = filter;
            cfg.QueryParameters.Count = true;
            cfg.Headers.Add("ConsistencyLevel", "eventual");
            cfg.Headers.Add("Prefer", "outlook.body-content-type=\"text\"");
        }).Result;

    private static ClientSecretCredential GetGraphCredentials()
    {
        var clientSecret = Encryption.TryDecrypt(ClientSecret);
        var options = new ClientSecretCredentialOptions
        {
            AuthorityHost = AzureAuthorityHosts.AzurePublicCloud
        };

        return new ClientSecretCredential(TenantId.ToString(), ClientId.ToString(), clientSecret, options);
    }

    private static async Task<MessageCollectionResponse> GetListOfMessages() => await GraphClient
            .Users[AccountFqdn]
            .MailFolders["inbox"]
            .Messages
            .GetAsync(cfg =>
            {
                cfg.QueryParameters.Top = 15;
                cfg.QueryParameters.Select = ["id", "receivedDateTime", "from", "subject", "body", "bodyPreview", "webLink"];
                cfg.QueryParameters.Orderby = ["receivedDateTime desc"];
                cfg.Headers.Add("Prefer", "outlook.body-content-type=\"text\"");
            });

    private static GraphServiceClient GraphClient => InitGraphServiceClient();

    private static GraphServiceClient InitGraphServiceClient()
    {
        var clientCredentials = GetGraphCredentials();
        var scopes = new[] { "https://graph.microsoft.com/.default" };

        return new GraphServiceClient(clientCredentials, scopes);
    }

    private static string MfaCode(string content, string locator)
    {
        var startIndex = content.IndexOf(locator, StringComparison.InvariantCultureIgnoreCase) + locator.Length;
        return content.Substring(startIndex, 6);
    }

    private static MessageCollectionResponse SearchMessages(string searchQuery) => GraphClient
        .Users[AccountFqdn]
        .MailFolders["inbox"]
        .Messages
        .GetAsync(cfg =>
        {
            cfg.Headers.Add("ConsistencyLevel", "eventual");
            cfg.Headers.Add("Prefer", "outlook.body-content-type=\"text\"");
            cfg.QueryParameters.Search = searchQuery;
        }).Result;

    private static async Task<Message> WaitForEmail(
        DateTimeOffset receivedDateTime,
        string from,
        int delay,
        int timeout)
    {
        var searchQuery = $"\"from:{from}\"";

        await TaskEx.WaitUntil(Task, delay, timeout);
        return SearchForMessages(searchQuery)
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .First(m => m.ReceivedDateTime > receivedDateTime);
        bool Task()
        {
            var latest = SearchForMessages(searchQuery)
                .Value!
                .OrderByDescending(m => m.ReceivedDateTime)
                .FirstOrDefault(m => m.ReceivedDateTime > receivedDateTime);
            return latest is not null;
        }
    }

    private static async Task<Message> WaitForMessage(
        DateTimeOffset receivedDateTime,
        string body,
        string from,
        int delay,
        int timeout)
    {
        var searchQuery = $"\"from:{from}\"";

        await TaskEx.WaitUntil(Task, delay, timeout);
        return SearchForMessages(searchQuery)
            .Value!
            .OrderByDescending(m => m.ReceivedDateTime)
            .First(m => m.BodyPreview!.HasValue(body));
        bool Task()
        {
            var latest = SearchForMessages(searchQuery)
                .Value!
                .OrderByDescending(m => m.ReceivedDateTime)
                .FirstOrDefault(m => m.BodyPreview!.HasValue(body));
            return latest is not null && latest.ReceivedDateTime > receivedDateTime;
        }
    }

    private static async Task<MessageCollectionResponse> GetInboxPageAsync(
        GraphServiceClient client, string accountFqdn, string nextLink, CancellationToken cancellationToken)
    {
        var messages = client.Users[accountFqdn].MailFolders["inbox"].Messages;
        var request = nextLink == null ? messages : messages.WithUrl(nextLink);
        return await request.GetAsync(cfg =>
        {
            cfg.Headers.Add("Prefer", "outlook.body-content-type=\"text\"");
            if (nextLink == null)
            {
                cfg.QueryParameters.Top = MfaInboxSearch.PageSize;
                cfg.QueryParameters.Select = ["id", "receivedDateTime", "from", "subject", "body", "bodyPreview", "webLink"];
                cfg.QueryParameters.Orderby = ["receivedDateTime desc"];
            }
        }, cancellationToken);
    }

    private static Task<MfaCodeMessage> WaitForMfaCode(
        string initialCode, DateTimeOffset? initialReceived, string accountFqdn,
        string locator, string from, int delay, int timeout)
    {
        var client = GraphClient;
        return MfaInboxSearch.WaitAsync(
            token => MfaInboxSearch.FindLatestAsync(
                (nextLink, cancellationToken) => GetInboxPageAsync(client, accountFqdn, nextLink, cancellationToken),
                from, locator, token),
            initialCode, initialReceived, accountFqdn, from, delay, timeout);
    }
}