namespace Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Service;

/// <summary>
/// Provides service methods for interacting with Data Access API endpoints.
/// </summary>
public class DataAccessService
{
    /// <summary>
    /// Creates a service request configuration for retrieving data access information from the API.
    /// </summary>
    /// <returns>
    /// A <see cref="ServiceRequest"/> object containing the endpoint URL and HTTP method for the data access API.
    /// </returns>
    public ServiceRequest GetDataAccess()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/dataAccess",
            Method = Method.Get
        };
    }

    // Not adding any non-GETs or validate APIs here. They are for local debugging/helpers.
    // We cannot have any test data in dbo.DataAccess.
}