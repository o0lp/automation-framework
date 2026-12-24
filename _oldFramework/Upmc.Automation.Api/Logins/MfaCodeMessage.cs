namespace Upmc.Automation.Api.Logins;

/// <summary>
/// 
/// </summary>
public class MfaCodeMessage
{
    /// <summary>
    /// MFA Code message body content. The code is expected to be a 6 digit number, but this is not guaranteed and should be parsed from the message body.
    /// </summary>
    public string Code { get; set; }

    /// <summary>
    /// From address of the MFA code message. This can be used to filter messages from the inbox that are expected to contain MFA codes.
    /// </summary>
    public string FromAddress { get; set; }

    /// <summary>
    /// id of the MFA code message. This can be used to retrieve the full message details from the API if needed.
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// subject of the MFA code message. This can be used to filter messages from the inbox that are expected to contain MFA codes, 
    /// as well as to validate that the correct message was retrieved from the API.
    /// </summary>
    public string Subject { get; set; }

    /// <summary>
    /// recieved date and time of the MFA code message. This can be used to filter messages from the inbox that are expected to contain MFA codes,
    /// </summary>
    public DateTimeOffset ReceivedDateTime { get; set; }
}