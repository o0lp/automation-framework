using System.Data;
using Newtonsoft.Json;
using Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Models;
using Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.Queries;
using Upmc.Automation.Api.Reporting.Runner;

namespace Upmc.Automation.Api.Reporting.Areas.DataAccess.V1.SharedSteps;

/// <summary>
/// Provides shared utility methods for handling DataAccess values, including deserialization from service responses and database retrieval.
/// </summary>
public static class DataAccessSharedSteps
{
    /// <summary>
    /// Deserializes all <see cref="DataAccessModel"/> values from the specified service response.
    /// </summary>
    /// <param name="response">The service response containing serialized data access values.</param>
    /// <returns>A list of <see cref="DataAccessModel"/> objects representing the deserialized data access records.</returns>
    public static List<DataAccessModel> GetAllDataAccessValuesFromGet(ReportingResponse response)
    {
        return JsonConvert.DeserializeObject<List<DataAccessModel>>(response.DataSerialized);
    }

    /// <summary>
    /// Retrieves the first data access record from the database.
    /// </summary>
    /// <returns>
    /// A <see cref="DataAccess"/> object representing the first data access record, or null if no records exist.
    /// </returns>
    public static DataAccessModel GetDataAccessDb()
    {
        var result = DataAccessQueries.GetDataAccess();
        return result.Rows.Select(row => new DataAccessModel
        {
            Key = row.Field<int>("Id"),
            Resource = row.Field<string>("Resource"),
            Value = row.Field<string>("Value")
        }).ToList().FirstOrDefault();
    }

    /// <summary>
    /// Retrieves all data access records from the database.
    /// </summary>
    /// <returns>
    /// A list of <see cref="DataAccessModel"/> objects representing all data access records in the database.
    /// </returns>
    public static List<DataAccessModel> GetAllDataAccessDb()
    {
        var result = DataAccessQueries.GetDataAccess();
        return result.Rows.Select(row => new DataAccessModel
        {
            Key = row.Field<int>("Id"),
            Resource = row.Field<string>("Resource"),
            Value = row.Field<string>("Value")
        }).ToList();
    }
}