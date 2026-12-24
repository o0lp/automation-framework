namespace Upmc.Automation.Api.Authentication.UserSessions;

/// <summary>
/// Represents an active client with associated details.
/// </summary>
public class ActiveClient
{
    /// <summary>
    /// Gets or sets the unique key for the client.
    /// </summary>
    public int? ClientKey { get; set; }

    /// <summary>
    /// Gets or sets the name of the client.
    /// </summary>
    public string ClientName { get; set; }

    /// <summary>
    /// Gets or sets the specialty associated with the client.
    /// </summary>
    public string Specialty { get; set; }

    /// <summary>
    /// Gets or sets the unique key for the specialty.
    /// </summary>
    public int? SpecialtyKey { get; set; }

    /// <summary>
    /// Gets or sets the department associated with the client.
    /// </summary>
    public string Department { get; set; }

    /// <summary>
    /// Gets or sets the unique key for the department.
    /// </summary>
    public int? DepartmentKey { get; set; }
}