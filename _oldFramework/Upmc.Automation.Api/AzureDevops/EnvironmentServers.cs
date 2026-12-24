using Newtonsoft.Json;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Library;
using Upmc.Automation.Api.AzureDevops.Areas.Pipelines.Models;

namespace Upmc.Automation.Api.AzureDevops;

/// <summary>
/// Represents environment servers and categorizes them based on their roles.
/// </summary>
public class EnvironmentServers
{
    /// <summary>
    /// Retrieves environment details based on the given environment name.
    /// If no name is provided, it determines the appropriate environment based on predefined settings.
    /// </summary>
    /// <param name="environmentName">The name of the environment.</param>
    /// <returns>An instance of <see cref="EnvironmentValue"/> representing environment details.</returns>
    public static async Task<EnvironmentValue> GetEnvironmentDetails(string environmentName)
    {
        // Fetch environment details from pipeline library
        var getAllEnvironmentsResponse = await PipelinesLibrary.GetEnvironmentsByName(environmentName, displayUrlLogging: true);
        if (getAllEnvironmentsResponse.Content!.Equals("{\"count\":0,\"value\":[]}"))
        {
            FailedMessage(getAllEnvironmentsResponse);
        }

        var allEnvironments = JsonConvert.DeserializeObject<GetAllEnvironments>(getAllEnvironmentsResponse.Content);
        if (allEnvironments.count == 0)
        {
            FailedMessage(getAllEnvironmentsResponse);
        }

        var environmentId = allEnvironments.value.FirstOrDefault()!.id;
        if (environmentId == 0)
        {
            FailedMessage(getAllEnvironmentsResponse);
        }

        var getEnvironmentResponse = await PipelinesLibrary.GetEnvironmentByEnvironmentId(environmentId, displayUrlLogging: true);
        if (getEnvironmentResponse.Content!.Equals("{\"count\":0,\"value\":[]}"))
        {
            FailedMessage(getAllEnvironmentsResponse);
        }

        var environmentValue = JsonConvert.DeserializeObject<EnvironmentValue>(getEnvironmentResponse.Content);
        TestLogs.Log.Info(environmentValue.GetJsonFromModel(formatting: Formatting.None));
        return environmentValue;
    }

    /// <summary>
    /// Logs a failed attempt to retrieve environment details and throws an exception.
    /// </summary>
    /// <param name="getAllEnvironmentsResponse">The response object containing failure details.</param>
    private static void FailedMessage(Response<dynamic> getAllEnvironmentsResponse)
    {
        var failedMessage = new StringBuilder();
        failedMessage.AppendLine("Failed to get Environment Detail");
        failedMessage.AppendLine(getAllEnvironmentsResponse.GetJsonFromModel());
        throw new TestException(failedMessage.ToString());
    }
}