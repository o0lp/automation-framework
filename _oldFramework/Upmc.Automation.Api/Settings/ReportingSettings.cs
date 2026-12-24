using Microsoft.Data.SqlClient;

// ReSharper disable InconsistentNaming

namespace Upmc.Automation.Api.Settings;

/// <summary>
/// Provides configuration settings and utilities for Azure DevOps and database access.
/// </summary>
public class ReportingSettings
{
    /// <summary>
    /// Gets or sets the SQL database connection for Reporting Automation.
    /// </summary>
    public static SqlConnection REPORTING_AUTOMATION_DB_CONNECTION { get; set; }

    /// <summary>
    /// Gets or sets the database name for Reporting Automation.
    /// </summary>
    public static string REPORTING_AUTOMATION_DB_NAME { get; set; }

    /// <summary>
    /// Gets or sets the database password for Reporting Automation.
    /// </summary>
    public static string REPORTING_AUTOMATION_DB_PASSWORD { get; set; }

    /// <summary>
    /// Gets or sets the database server address for Reporting Automation.
    /// </summary>
    public static string REPORTING_AUTOMATION_DB_SERVER { get; set; }

    /// <summary>
    /// Gets or sets the database username for Reporting Automation.
    /// </summary>
    public static string REPORTING_AUTOMATION_DB_USERNAME { get; set; }

    /// <summary>
    /// Gets or sets the service URI for reporting automation.
    /// </summary>
    public static string REPORTING_AUTOMATION_SERVICE_URI { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReportingSettings"/> class using a property dictionary.
    /// </summary>
    /// <param name="properties">A dictionary containing configuration properties.</param>
    public ReportingSettings(IDictionary<string, object> properties)
    {
        var attributes = new List<string>
        {
            nameof(REPORTING_AUTOMATION_DB_NAME),
            nameof(REPORTING_AUTOMATION_DB_PASSWORD),
            nameof(REPORTING_AUTOMATION_DB_SERVER),
            nameof(REPORTING_AUTOMATION_DB_USERNAME),
            nameof(REPORTING_AUTOMATION_SERVICE_URI)
        };

        attributes.ForEach(attribute =>
        {
            var contextValue = properties.TryGetValue(attribute, out var tValue) ? tValue?.ToString() : null;
            switch (attribute)
            {
                case nameof(REPORTING_AUTOMATION_DB_NAME):
                    REPORTING_AUTOMATION_DB_NAME = contextValue;
                    break;
                case nameof(REPORTING_AUTOMATION_DB_PASSWORD):
                    REPORTING_AUTOMATION_DB_PASSWORD = contextValue;
                    break;
                case nameof(REPORTING_AUTOMATION_DB_SERVER):
                    REPORTING_AUTOMATION_DB_SERVER = contextValue;
                    break;
                case nameof(REPORTING_AUTOMATION_DB_USERNAME):
                    REPORTING_AUTOMATION_DB_USERNAME = contextValue;
                    break;
                case nameof(REPORTING_AUTOMATION_SERVICE_URI):
                    REPORTING_AUTOMATION_SERVICE_URI = contextValue;
                    break;
            }
        });

        REPORTING_AUTOMATION_DB_CONNECTION = new SqlConnection($"User Id={Encryption.TryDecrypt(REPORTING_AUTOMATION_DB_USERNAME)};Password={Encryption.TryDecrypt(REPORTING_AUTOMATION_DB_PASSWORD)};Server={REPORTING_AUTOMATION_DB_SERVER};Database={REPORTING_AUTOMATION_DB_NAME};MultipleActiveResultSets=True;TrustServerCertificate=true");
    }
}