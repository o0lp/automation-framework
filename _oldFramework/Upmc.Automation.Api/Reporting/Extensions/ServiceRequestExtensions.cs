using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Extensions;

/// <summary>
/// Provides extension methods for executing reporting service requests using <see cref="ServiceRequest"/>.
/// Includes logic for setting the base URI, configuring headers, sending requests, and parsing responses.
/// </summary>
public static class ServiceRequestExtensions
{
    /// <summary>
    /// Executes a reporting service request using the specified <see cref="ServiceRequest"/> instance.
    /// Sets the base URI, configures headers for applicable HTTP methods, and sends the request.
    /// Parses the response content into a <see cref="DataResponse"/> object and returns a <see cref="ReportingResponse"/>
    /// containing the request, response, parsed data, and serialized data.
    /// </summary>
    /// <param name="serviceRequest"></param>
    /// <param name="suppressLogging"></param>
    /// <returns></returns>
    internal static async Task<ReportingResponse> RunService(this ServiceRequest serviceRequest, bool suppressLogging)
    {
        DataResponse data;
        serviceRequest.BaseUrl = ReportingSettings.REPORTING_AUTOMATION_SERVICE_URI;

        var response = await serviceRequest.Execute<DataResponse>();

        if (response.Result.Response.IsSuccessStatusCode)
        {
            if (!response.Content.IsNullOrEmpty())
            {
                data = JsonConvert.DeserializeObject<DataResponse>(response.Content);
            } else
            {
                data = new DataResponse
                {
                    Data = ""
                };
            }
        } else
        {
            data = new DataResponse
            {
                Data = ""
            };
        }

        return new ReportingResponse
        {
            Request = serviceRequest,
            IsPassed = response.Result.Response.IsSuccessStatusCode,
            RequestUrl = response.Result.Response.RequestMessage?.RequestUri?.AbsoluteUri,
            DataResponse = data,
            DataSerialized = JsonConvert.SerializeObject(data.Data),
            HttpStatusCode = response.Result.Response.StatusCode
        };
    }
}