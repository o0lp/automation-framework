namespace Upmc.Automation.Api.Reporting.Areas.TestingPage.V1.Service;

/// <summary>
/// Provides service methods for Testing Page operations in version 1.
/// </summary>
public class TestingPageService
{
    /// <summary>
    /// Gets Testing Page by key.
    /// </summary>
    /// <param name="key">The unique key identifying the Testing Page record.</param>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving the Testing Page.</returns>
    public ServiceRequest GetTestingPageByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/testingPage/{key}",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Deletes Testing Page by key.
    /// </summary>
    /// <param name="key">The unique key identifying the Testing Page record to delete.</param>
    /// <returns>A <see cref="ServiceRequest"/> for deleting the Testing Page.</returns>
    public ServiceRequest DeleteTestingPageByKey(int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/testingPage/{key}",
            Method = Method.Delete
        };
    }

    /// <summary>
    /// Gets all Testing Pages.
    /// </summary>
    /// <returns>A <see cref="ServiceRequest"/> for retrieving all Testing Pages.</returns>
    public ServiceRequest GetTestingPages()
    {
        return new ServiceRequest
        {
            Route = "/api/v1/testingPage",
            Method = Method.Get
        };
    }

    /// <summary>
    /// Inserts a new Testing Page.
    /// </summary>
    /// <param name="data">The data object representing the Testing Page to insert.</param>
    /// <returns>A <see cref="ServiceRequest"/> for inserting the Testing Page.</returns>
    public ServiceRequest InsertTestingPage(object data)
    {
        return new ServiceRequest
        {
            Route = "/api/v1/testingPage",
            Method = Method.Post,
            DataObject = data
        };
    }

    /// <summary>
    /// Updates an existing Testing Page by key.
    /// </summary>
    /// <param name="data">The data object representing the updated Testing Page.</param>
    /// <param name="key">The unique key identifying the Testing Page record to update.</param>
    /// <returns>A <see cref="ServiceRequest"/> for updating the Testing Page.</returns>
    public ServiceRequest UpdateTestingPage(object data, int key)
    {
        return new ServiceRequest
        {
            Route = $"/api/v1/testingPage/{key}",
            Method = Method.Put,
            DataObject = data
        };
    }
}