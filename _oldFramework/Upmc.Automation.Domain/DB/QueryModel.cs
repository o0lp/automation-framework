namespace Upmc.Automation.Domain.DB;

/// <summary>
/// Represents a base model for database queries.
/// It provides common properties and behaviors for query classes (e.g., SelectQuery, NonSelectQuery).
/// </summary>
public abstract class QueryModel
{
    /// <summary>
    /// The name of the query, used to identify it.
    /// </summary>
    public string QueryName { get; }

    /// <summary>
    /// The name of the originating class that invoked this query.
    /// </summary>
    public string OriginatingClassName { get; }

    /// <summary>
    /// The text of the query to be executed.
    /// </summary>
    public string QueryText { get; set; }

    /// <summary>
    /// The maximum timeout in seconds for the query execution.
    /// </summary>
    public int TimeoutInSeconds { get; protected set; }

    /// <summary>
    /// Indicates whether to suppress logging of query output.
    /// </summary>
    public bool SuppressQueryOutputToLog { get; protected set; }

    /// <summary>
    /// Indicates whether to use integrated security for the query.
    /// </summary>
    public bool UseIntegratedSecurity { get; protected set; }

    /// <summary>
    /// Constructor to initialize a QueryModel object with its query details and configuration.
    /// </summary>
    /// <param name="queryText">The text of the query to execute.</param>
    /// <param name="queryName">An optional name for the query. Defaults to an empty string.</param>
    /// <param name="suppressQueryOutputToLog">Indicates whether to suppress query output logging. Defaults to false.</param>
    /// <param name="timeoutInSeconds">The timeout for the query in seconds. Defaults to 480 seconds.</param>
    /// <param name="useIntegratedSecurity">Indicates whether to use integrated security. Defaults to true.</param>
    protected QueryModel(
        string queryText,
        string queryName = "",
        bool suppressQueryOutputToLog = false,
        int timeoutInSeconds = 480,
        bool useIntegratedSecurity = true)
    {
        // Initialize properties with the provided arguments.
        QueryName = queryName;
        QueryText = queryText;
        TimeoutInSeconds = timeoutInSeconds;
        SuppressQueryOutputToLog = suppressQueryOutputToLog;
        UseIntegratedSecurity = useIntegratedSecurity;

        // Get the calling method or class two levels up in the stack trace 
        // (e.g., when inherited by classes like SelectQuery or NonSelectQuery).
        var callStack = new StackTrace();
        var originatingMethod = callStack.GetFrame(2)?.GetMethod();
        OriginatingClassName = originatingMethod?.ReflectedType?.Name;

        // If no query name is explicitly provided, use the calling method name
        // as the query name (useful for shared steps or models).
        if (!queryName.IsNullOrEmpty())
        {
            var methodName = originatingMethod?.Name;
            QueryName = methodName;
        } else
        {
            QueryName = queryName;
        }
    }
}