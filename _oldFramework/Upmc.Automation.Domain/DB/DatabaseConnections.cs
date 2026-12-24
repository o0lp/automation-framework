namespace Upmc.Automation.Domain.DB;

/// <summary>
/// Represents database connection information including server and database name.
/// </summary>
public class DatabaseConnections
{
    /// <summary>
    /// Gets or sets the database server name or address.
    /// </summary>
    public string Server { get; set; }

    /// <summary>
    /// Gets or sets the database name.
    /// </summary>
    public string Database { get; set; }
}