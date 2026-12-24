using Upmc.Automation.Api.Reporting.Areas.Email.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.Email.V1.Library;

/// <summary>
/// Provides static methods for executing email-related service operations and retrieving results.
/// </summary>
public static class EmailLibrary
{
    /// <summary>
    /// Executes the service operation to send a snapshot email or perform a test run asynchronously.
    /// </summary>
    /// <param name="sendEmail">If <c>true</c>, the email will be sent; otherwise, only a test run is performed.</param>
    /// <param name="suppressLogging">If <c>true</c>, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the snapshot email service operation.
    /// </returns>
    public static async Task<ReportingResponse> GetSendSnapShotEmail(bool sendEmail, bool suppressLogging = true)
    {
        return await new EmailService()
            .GetSendSnapShotEmail(sendEmail)
            .RunService(suppressLogging);
    }

    /// <summary>
    /// Executes the service operation to send a committed work items email or perform a test run asynchronously.
    /// </summary>
    /// <param name="sendEmail">If <c>true</c>, the email will be sent; otherwise, only a test run is performed.</param>
    /// <param name="suppressLogging">If <c>true</c>, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the result of the committed work items email service operation.
    /// </returns>
    public static async Task<ReportingResponse> GetSendCommittedWorkItemsEmail(bool sendEmail, bool suppressLogging = true)
    {
        return await new EmailService()
            .GetSendCommittedWorkItemsEmail(sendEmail)
            .RunService(suppressLogging);
    }
}