namespace Upmc.Automation.Api.AzureDevops.Extensions;

/// <summary>
/// Provides extension methods for executing service requests with Azure DevOps-specific authentication and response handling.
/// </summary>
public static class ServiceRequestExtensions
{
    /// <summary>
    /// Executes a service request with additional headers based on the specified DevOps organization.
    /// </summary>
    /// <param name="serviceRequest">The service request to execute.</param>
    /// <param name="organization">The DevOps organization used to determine the appropriate token.</param>
    /// <param name="isHtml">Flag indicating whether the response content is expected to contain HTML (default is false).</param>
    /// <param name="displayUrlLogging">Flag to enable logging of the final URL (default is false).</param>
    /// <returns>An asynchronous task that returns the processed response.</returns>
    internal static async Task<Response<dynamic>> RunService(this ServiceRequest serviceRequest, DevOpsOrganization organization, bool isHtml = false, bool displayUrlLogging = false)
    {
        // Determine the personal access token based on the provided DevOps organization.
        var token = organization switch
        {
            DevOpsOrganization.Upmcappsvcs => AzureDevOpsSettings.DEV_OPS_PAT_UPMC_APP_SVCS,
            DevOpsOrganization.ITPayerApplications => AzureDevOpsSettings.DEV_OPS_PAT_IT_PAYER_APPLICATIONS,
            _ => AzureDevOpsSettings.DEV_OPS_PAT
        };

        // Add additional headers to the service request using the determined token.
        serviceRequest.Headers.Add("Authorization", $"Basic {Convert.ToBase64String(
            Encoding.ASCII.GetBytes(
                $":{token}"))}");

        // Execute the service request and return the response.
        var response = await serviceRequest.Execute<dynamic>();

        //Log the final URL if URL logging is enabled.
        if (displayUrlLogging)
        {
            Console.WriteLine($"Running: {response.FinalUrl}");
        }

        //Check the HTTP status code.If it's not OK (200), return the response as is.
        if (response.HttpStatusCode != HttpStatusCode.OK)
        {
            Console.WriteLine($"{response.Content}");
            return response;
        }

        //If the response does not contain HTML, return the response as is.
        if (!isHtml)
        {
            return response;
        }

        // Extract the JSON portion from the HTML response content.
        var jsonStart = response.Content!.IndexOf("type=\"application/json\">", StringComparison.Ordinal)
                        + "type=\"application/json\">".Length;
        var jsonEnd = response.Content.LastIndexOf("</script>", StringComparison.Ordinal);
        var result = response.Content.Substring(jsonStart, jsonEnd - jsonStart);

        // Update the response content with the extracted JSON and return it.
        response.Content = result;
        return response;
    }
}