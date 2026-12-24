namespace Upmc.Automation.Api.Models;

/// <summary>
/// Base class for models that include a service response.
/// </summary>
public class GenericModelBase
{
    /// <summary>
    /// Gets or sets the response associated with the model.
    /// </summary>
    public Response<dynamic> Response { get; set; }
}