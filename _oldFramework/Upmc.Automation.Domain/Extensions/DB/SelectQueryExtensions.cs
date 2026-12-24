using System.Data;
using Microsoft.Data.SqlClient;
using Newtonsoft.Json;
using Upmc.Automation.Domain.DB;

namespace Upmc.Automation.Domain.Extensions.DB;

/// <summary>
/// Provides extension methods for executing select and non-select queries using a <see cref="SelectQuery"/> and an
/// active <see cref="SqlConnection"/>. These methods facilitate query execution, formatting, error handling, and
/// logging, returning results as <see cref="QueryResult"/> objects.
/// </summary>
/// <remarks>Use these extension methods to simplify database query execution workflows, including
/// handling query formatting and logging output. Methods in this class throw a <see cref="TestException"/> if the
/// query execution is unhealthy or encounters errors. Logging and formatting options can be controlled via method
/// parameters. All methods require a valid, open <see cref="SqlConnection"/> and a properly constructed <see
/// cref="SelectQuery"/>.</remarks>
public static class SelectQueryExtensions
{
    extension(SelectQuery query)
    {
        /// <summary>
        /// Executes a query and returns the result as a <see cref="QueryResult"/>.
        /// Handles query formatting, error checking, and logging as required.
        /// </summary>
        /// <param name="databaseConnection">The active <see cref="SqlConnection"/> to the database.</param>
        /// <param name="isNonSelect">Indicates if the query is non-select (e.g., an update or delete operation).</param>
        /// <param name="formatQuery">Determines if the query text should be formatted before execution.</param>
        /// <param name="suppressLogs">If true, suppresses query logs in the console.</param>
        /// <returns>A <see cref="QueryResult"/> containing the data or status of the query execution.</returns>
        /// <exception cref="TestException">Thrown if the query execution is unhealthy or encounters errors.</exception>
        public QueryResult RunQuery(
            SqlConnection databaseConnection,
            bool isNonSelect,
            bool formatQuery,
            bool suppressLogs)
        {
            if (formatQuery)
            {
                // Format the query text for readability and execution
                query.QueryText = query.QueryText.FormatQueryText();
            }

            // Execute the query using the private Runner method
            var queryResult = query.Runner(databaseConnection, isNonSelect, formatQuery, suppressLogs: suppressLogs);

            // Assert the test fails if the query execution is unhealthy or encounters errors
            if (queryResult.IsHealthy && !queryResult.HasErrors)
            {
                return queryResult;
            }

            var error = new StringBuilder().AppendLine("Test Failed. Query returned error");

            if (queryResult.IsHealthyText.IsNullOrEmpty())
            {
                error
                    .AppendLine($"{databaseConnection.DataSource} - {databaseConnection.Database}")
                    .AppendLine($"QUERY: {query.QueryText}");
            } else
            {
                error.AppendLine(queryResult.IsHealthyText);
            }

            throw new TestException(error.ToString());

        }

        /// <summary>
        /// Handles the core logic for executing a query.
        /// Can handle both select and non-select queries, and manages logging and error handling.
        /// </summary>
        /// <param name="databaseConnection">The active <see cref="SqlConnection"/> to the database.</param>
        /// <param name="isNonSelect">Indicates if the query is non-select (e.g., update, delete).</param>
        /// <param name="formatQuery">Determines if the query text should be formatted before execution.</param>
        /// <param name="suppressLogs">If true, suppresses query logs in the console.</param>
        /// <returns>A <see cref="QueryResult"/> object containing the data or status of the query execution.</returns>
        private QueryResult Runner(
            SqlConnection databaseConnection,
            bool isNonSelect = false,
            bool formatQuery = true,
            bool suppressLogs = false)
        {
            if (formatQuery)
            {
                // Format the query text if required
                query.QueryText = query.QueryText.FormatQueryText();
            }

            var lines = new StringBuilder();

            // Log the query's originating class and name
            if (!query.OriginatingClassName.StartsWith("<"))
            {
                lines.AppendLine($"RUNNING: {query.OriginatingClassName} - {query.QueryName}");
            }

            // Log connection and query details
            if (!query.SuppressQueryOutputToLog)
            {
                lines
                    .AppendLine($"CONNECTION: {databaseConnection.DataSource} - {databaseConnection.Database}")
                    .AppendLine($"QUERY: {query.QueryText}");
            }

            var dataAdapter = new SqlDataAdapter();
            var resultTable = new QueryResult
            {
                QueryText = query.QueryText,
                ConnectionString = CredentialMaskRegex().Replace(databaseConnection.ConnectionString, "").Trim()
            };

            if (isNonSelect)
            {
                // Handle non-select queries (e.g., update, delete)
                try
                {
                    dataAdapter.UpdateCommand = new SqlCommand
                    {
                        CommandText = query.QueryText,
                        CommandType = CommandType.Text,
                        Connection = new SqlConnection(databaseConnection.ConnectionString),
                        CommandTimeout = query.TimeoutInSeconds
                    };
                    dataAdapter.SelectCommand.Connection.Open();
                    dataAdapter.UpdateCommand.ExecuteNonQuery();
                    dataAdapter.SelectCommand.Connection.Close();
                } catch (Exception e)
                {
                    // Handle errors during query execution
                    resultTable.IsHealthy = false;

                    var error = new StringBuilder()
                        .AppendLine($"CONNECTION: {databaseConnection.DataSource} - {databaseConnection.Database}")
                        .AppendLine($"QUERY: {query.QueryText}")
                        .AppendLine($"USER: {CredentialMaskRegex().Replace(databaseConnection.ConnectionString, "").Trim()}")
                        .AppendLine($"MESSAGE: {e.Message}")
                        .ToString();

                    resultTable.IsHealthyText = error;
                    TestLogs.Log.WriteLine(resultTable.IsHealthyText);
                }
            } else
            {
                // Handle select queries
                try
                {
                    dataAdapter.SelectCommand = new SqlCommand
                    {
                        CommandText = query.QueryText,
                        CommandType = CommandType.Text,
                        Connection = new SqlConnection(databaseConnection.ConnectionString),
                        CommandTimeout = query.TimeoutInSeconds
                    };

                    dataAdapter.SelectCommand.Connection.Open();
                    dataAdapter.Fill(resultTable);
                    dataAdapter.SelectCommand.Connection.Close();
                } catch (Exception e)
                {
                    // Handle errors during query execution
                    resultTable.IsHealthy = false;

                    var error = new StringBuilder()
                        .AppendLine($"CONNECTION: {databaseConnection.DataSource} - {databaseConnection.Database}")
                        .AppendLine($"QUERY: {query.QueryText}")
                        .AppendLine($"USER: {CredentialMaskRegex().Replace(databaseConnection.ConnectionString, "").Trim()}")
                        .AppendLine($"MESSAGE: {e.Message}")
                        .ToString();

                    resultTable.IsHealthyText = error;
                    TestLogs.Log.WriteLine(resultTable.IsHealthyText);
                } finally
                {
                    // Ensure the connection is closed
                    dataAdapter.SelectCommand.Connection.Close();
                }
            }

            if (suppressLogs)
            {
                return resultTable;
            }

            // Log results and handle lengthy result output
            var results = CredentialMaskRegex()
                .Replace(resultTable.GetFirstRowDataTable().GetJsonFromModel(formatting: Formatting.None), "");

            const int maxLength = 3000;

            if (results.Length > maxLength)
            {
                results = results[..maxLength] + "...";
            }

            lines
                .AppendLine($"RESULTS: {results}")
                .AppendLine();
            TestLogs.Log.Write(lines.ToString());

            return resultTable;
        }
    }

    private static Regex CredentialMaskRegex() => GeneralExtensions.RegExGenerator("Password=(.*?);");
}