namespace Upmc.Automation.Api.Reporting.Areas.RabbitMqMonitor.V1.Service;

/// <summary>
/// Provides service methods for interacting with RabbitMQ monitoring API endpoints.
/// </summary>
public class RabbitMqMonitorService
{
    /// <summary>
    /// Creates a service request configuration to run the RabbitMQ monitor for a specified virtual host.
    /// </summary>
    /// <param name="rabbitMqMonitorUrl">The URL of the RabbitMQ monitor service.</param>
    /// <param name="rabbitMqMonitorVirtualHost">The name of the RabbitMQ virtual host to monitor.</param>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL, HTTP method, and query parameters for running the RabbitMQ monitor.
    /// </returns>
    public ServiceRequest Run(string rabbitMqMonitorUrl,
        string rabbitMqMonitorVirtualHost)
    {
        var queryParams = new Dictionary<string, string>
        {
            { "rabbitMqMonitorUrl", rabbitMqMonitorUrl },
            { "rabbitMqMonitorVirtualHost", rabbitMqMonitorVirtualHost }
        };
        return new ServiceRequest
        {
            Route = "/api/v1/rabbitMqMonitor/run",
            Method = Method.Get,
            QueryParams = queryParams
        };
    }
}