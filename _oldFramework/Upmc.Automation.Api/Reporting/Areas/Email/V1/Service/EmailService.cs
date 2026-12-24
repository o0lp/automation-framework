namespace Upmc.Automation.Api.Reporting.Areas.Email.V1.Service;

/// <summary>
/// Provides service methods for interacting with email API endpoints to send various types of emails.
/// </summary>
public class EmailService
{
    /// <summary>
    /// Creates a service request configuration for sending a snapshot email or performing a test run.
    /// </summary>
    /// <param name="sendEmail">If <c>true</c>, the email will be sent; otherwise, only a test run is performed.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for the snapshot email API.
    /// </returns>
    public ServiceRequest GetSendSnapShotEmail(bool sendEmail)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "runEmail", sendEmail.ToString() },
            { "emailAddresses", "gismondigm@upmc.edu" }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/email/sendSnapShotEmail",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }

    /// <summary>
    /// Creates a service request configuration for sending a committed work items email or performing a test run.
    /// </summary>
    /// <param name="sendEmail">If <c>true</c>, the email will be sent; otherwise, only a test run is performed.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for the committed work items email API.
    /// </returns>
    public ServiceRequest GetSendCommittedWorkItemsEmail(bool sendEmail)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "runEmail", sendEmail.ToString() },
            { "emailAddresses", "gismondigm@upmc.edu" }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/email/sendCommittedWorkItemsEmail",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}