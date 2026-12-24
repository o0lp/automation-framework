using Upmc.Automation.Api.Reporting.Areas.RabbitMqMonitor.V1.Service;
using Upmc.Automation.Api.Reporting.Extensions;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.RabbitMqMonitor.V1.Library;

/// <summary>
/// Provides static methods for executing RabbitMQ monitoring service operations and retrieving results.
/// </summary>
public static class RabbitMqMonitorLibrary
{
    /// <summary>
    /// Executes the service operation to run the RabbitMQ monitor for a specified virtual host asynchronously.
    /// </summary>
    /// <param name="rabbitMqMonitorUrl">The URL of the RabbitMQ monitor service. Default is "http://hp-dev-gf-rabbitmq.upmchp.com:15672/".</param>
    /// <param name="rabbitMqMonitorVirtualHost">The name of the RabbitMQ virtual host to monitor. Default is "HP-Lab".</param>
    /// <param name="suppressLogging">If true, suppresses console logging during execution. Default is <c>true</c>.</param>
    /// <returns>
    /// A task representing the asynchronous operation, which returns a <see cref="ReportingResponse"/> containing the monitoring result.
    /// </returns>
    public static async Task<ReportingResponse> Run(string rabbitMqMonitorUrl = "http://hp-dev-gf-rabbitmq.upmchp.com:15672/",
        string rabbitMqMonitorVirtualHost = "HP-Lab", bool suppressLogging = true)
    {
        return await new RabbitMqMonitorService()
            .Run(rabbitMqMonitorUrl, rabbitMqMonitorVirtualHost)
            .RunService(suppressLogging);
    }
}