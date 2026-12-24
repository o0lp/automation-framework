namespace Upmc.Automation.Domain.DB;

/// <summary>
/// Represents a SELECT query, derived from the base QueryModel class.
/// This class is intended to provide specific configurations for SELECT queries.
/// </summary>
public class SelectQuery : QueryModel
{
    /// <summary>
    /// Initializes a new instance of the SelectQuery class with the given parameters.
    /// </summary>
    /// <param name="queryText">The SQL query text to be executed.</param>
    /// <param name="queryName">An optional name for the query, useful for logging or debugging.</param>
    /// <param name="suppressQueryOutputToLog">Determines whether to suppress query output in the logs.</param>
    /// <param name="timeoutInSeconds">Specifies the query timeout duration in seconds (default is 480 seconds).</param>
    /// <param name="useIntegratedSecurity">Indicates whether to use integrated security for the database connection (default is true).</param>
    public SelectQuery(
        string queryText,
        string queryName = "",
        bool suppressQueryOutputToLog = false,
        int timeoutInSeconds = 480,
        bool useIntegratedSecurity = true)
        : base(queryText, queryName, suppressQueryOutputToLog, timeoutInSeconds, useIntegratedSecurity)
    {
        // The constructor passes all parameters to the base class (QueryModel).
    }
}