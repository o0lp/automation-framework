#nullable enable
namespace Upmc.Automation.Api.Models;

/// <summary>
/// Base class for all responses from service.
/// </summary>
public class GenericResponseModel : GenericModelBase
{
    /// <summary>
    /// Collection of all error messages.
    /// </summary>
    public List<MessageModel> ErrorMessages { get; set; } = [];

    /// <summary>
    /// Collection of all warning messages.
    /// </summary>
    public List<MessageModel> WarningMessages { get; set; } = [];

    /// <summary>
    /// Collection of all information messages.
    /// </summary>
    public List<MessageModel> InformationMessages { get; set; } = [];

    /// <summary>
    /// Collection of all success messages.
    /// </summary>
    public List<MessageModel> SuccessMessages { get; set; } = [];

    /// <summary>
    /// The response data to return
    /// </summary>
    public object? Data { get; set; }

    /// <summary>
    /// The response data to return
    /// </summary>
    public string? DataSerialized { get; set; }
}