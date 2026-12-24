using System.Runtime.CompilerServices;
using System.Text;

namespace Upmc.Automation.Logins.Api.Tests.TestExtensions;

internal static class MemberSiteExtensions
{
    /// <summary>
    /// Formats a log event message and appends it to the provided <see cref="StringBuilder"/>.
    /// </summary>
    /// <param name="sb">The <see cref="StringBuilder"/> to which the formatted message will be appended.</param>
    /// <param name="message">The log message to format and append.</param>
    /// A boolean value indicating whether to include a timestamp in the formatted message.
    /// If <c>true</c>, the current timestamp will be included.
    /// <param name="logEventType"></param>
    /// <param name="callerName">
    /// The name of the calling member. This parameter is automatically populated by the compiler
    /// if not explicitly provided.
    /// </param>
    /// <returns>The updated <see cref="StringBuilder"/> containing the formatted log message.</returns>
    public static StringBuilder FormatLogEventMessage(
        this StringBuilder sb,
        string message,
        LogEventType logEventType = LogEventType.Information,
        [CallerMemberName] string callerName = "") => sb.AppendLine($"{DateTime.Now.ConvertToFormattedDate("MMM/dd HH:mm:ss.fff")} {callerName} [{logEventType}] {message}");
}