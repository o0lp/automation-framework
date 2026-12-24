namespace Upmc.Automation.Api.AzureDevops.Settings;

/// <summary>
/// Represents a data access setting retrieved from the database.
/// </summary>
internal class DataAccessSettings
{
    /// <summary>
    /// The unique key identifier for the data access setting.
    /// </summary>
    public int Key { get; set; }

    /// <summary>
    /// The name or resource associated with the data access setting.
    /// </summary>
    public string Resource { get; set; }

    /// <summary>
    /// The value of the data access setting, typically encrypted.
    /// </summary>
    public string Value { get; set; }
}