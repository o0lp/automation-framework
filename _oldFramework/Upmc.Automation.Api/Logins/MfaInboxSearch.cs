using System.Diagnostics;
using System.Threading;
using Microsoft.Graph.Models;

namespace Upmc.Automation.Api.Logins;

internal static class MfaInboxSearch
{
    internal const int PageSize = 15;
    internal const int MaxPages = 5;
    internal const int MaxMessages = PageSize * MaxPages;

    internal enum MatchStatus { None, InvalidCode, Found }
    internal record SearchResult(MatchStatus Status, MfaCodeMessage Message);

    internal static async Task<SearchResult> FindLatestAsync(
        Func<string, CancellationToken, Task<MessageCollectionResponse>> fetchPage,
        string sender, string locator, CancellationToken cancellationToken)
    {
        string nextLink = null;
        var examined = 0;
        for (var pageIndex = 0; pageIndex < MaxPages && examined < MaxMessages; pageIndex++)
        {
            var page = await fetchPage(nextLink, cancellationToken);
            if (page?.Value == null)
            {
                throw new TestException("Microsoft Graph returned an empty or invalid inbox response.");
            }

            foreach (var message in page.Value.Take(MaxMessages - examined))
            {
                examined++;
                var content = message.Body?.Content;
                if (message.From?.EmailAddress?.Address?.HasValue(sender) != true || content?.HasValue(locator) != true)
                {
                    continue;
                }

                var index = content.IndexOf(locator, StringComparison.OrdinalIgnoreCase) + locator.Length;
                if (content.Length - index < 6 || !content.Substring(index, 6).All(char.IsAsciiDigit))
                {
                    return new SearchResult(MatchStatus.InvalidCode, null);
                }

                return new SearchResult(MatchStatus.Found, new MfaCodeMessage
                {
                    Code = content.Substring(index, 6),
                    Id = message.Id,
                    FromAddress = message.From.EmailAddress.Address,
                    Subject = message.Subject,
                    ReceivedDateTime = message.ReceivedDateTime ?? default
                });
            }

            nextLink = page.OdataNextLink;
            if (string.IsNullOrEmpty(nextLink))
            {
                break;
            }
        }

        return new SearchResult(MatchStatus.None, null);
    }

    internal static async Task<MfaCodeMessage> WaitAsync(
        Func<CancellationToken, Task<SearchResult>> search, string previousCode, DateTimeOffset? previousReceived,
        string mailbox, string sender, int delay, int timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        var stopwatch = Stopwatch.StartNew();
        var sawMatch = false;
        var sawInvalidCode = false;
        var sawMissingTimestamp = false;
        var searchInProgress = false;

        try
        {
            while (true)
            {
                searchInProgress = true;
                var result = await search(cts.Token);
                searchInProgress = false;
                sawInvalidCode |= result.Status == MatchStatus.InvalidCode;
                if (result.Status == MatchStatus.Found)
                {
                    sawMatch = true;
                    var message = result.Message;
                    sawMissingTimestamp |= previousReceived.HasValue && message.ReceivedDateTime == default;
                    if (message.Code != previousCode && (!previousReceived.HasValue || message.ReceivedDateTime > previousReceived.Value))
                    {
                        return message;
                    }
                }

                var remaining = timeout - stopwatch.ElapsedMilliseconds;
                if (remaining <= 0)
                {
                    break;
                }
                await Task.Delay((int)Math.Min(delay, remaining), cts.Token);
            }
        } catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            // The deadline applies to both Graph requests and polling delays.
        }

        var reason = sawMatch
            ? previousReceived.HasValue
                ? "A matching message was found, but no message with a different code and a newer timestamp was found."
                : "A matching message was found, but its code did not differ from the previous code."
            : sawInvalidCode
                ? "A matching message was found, but it did not contain six ASCII digits immediately after the locator."
                : "No completed search found a matching sender and message text in the scanned inbox messages.";
        if (sawMissingTimestamp)
        {
            reason += " A matching message did not have a received timestamp.";
        }
        if (searchInProgress)
        {
            reason += " The final Graph search did not complete before the timeout.";
        }
        throw new TestException(new StringBuilder()
            .AppendLine("Unable to find a new MFA code message in Microsoft Graph before the timeout.")
            .AppendLine($"Mailbox: {mailbox}")
            .AppendLine($"Sender: {sender}")
            .AppendLine($"Timeout: {timeout} ms. Scanned up to {MaxMessages} messages across {MaxPages} pages per poll.")
            .AppendLine(reason)
            .AppendLine("Confirm that a new matching message was sent and delivered to the inbox.")
            .ToString());
    }
}
