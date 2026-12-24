using System.Data;
using Upmc.Automation.Domain.Extensions.DB;

namespace Upmc.Automation.Domain.DB;

/// <summary>
/// Represents the result of a database query, providing utility methods for accessing and manipulating query data.
/// </summary>
public class QueryResult : DataTable
{
    /// <summary>
    /// Indicates the health status of the query result.
    /// </summary>
    public bool IsHealthy = true;

    /// <summary>
    /// Holds a text representation of the health status.
    /// </summary>
    public string IsHealthyText { get; set; }

    /// <summary>
    /// Stores the query text that was executed.
    /// </summary>
    public string QueryText { get; set; }

    /// <summary>
    /// Stores the connection string used to execute the query.
    /// </summary>
    public string ConnectionString { get; set; }

    /// <summary>
    /// Retrieves a value of type <typeparamref name="T"/> from a specific row and column name.
    /// </summary>
    /// <typeparam name="T">The type of the value to retrieve.</typeparam>
    /// <param name="rowNum">The row index.</param>
    /// <param name="columnName">The column name.</param>
    /// <returns>The value of type <typeparamref name="T"/> if found; otherwise, the default value for type <typeparamref name="T"/>.</returns>
    public T GetValue<T>(int rowNum, string columnName)
    {
        try
        {
            var val = Rows[rowNum].GetValue<T>(columnName);
            return val;
        } catch (ArgumentOutOfRangeException)
        {
            return default;
        }
    }

    /// <summary>
    /// Retrieves a value of type <typeparamref name="T"/> from a specific row and column index.
    /// </summary>
    /// <typeparam name="T">The type of the value to retrieve.</typeparam>
    /// <param name="rowNum">The row index.</param>
    /// <param name="colNum">The column index.</param>
    /// <returns>The value of type <typeparamref name="T"/> if found; otherwise, the default value for type <typeparamref name="T"/>.</returns>
    public T GetValue<T>(int rowNum, int colNum)
    {
        try
        {
            var val = Rows[rowNum].GetValue<T>(colNum);
            return val;
        } catch (ArgumentOutOfRangeException)
        {
            return default;
        }
    }

    /// <summary>
    /// Retrieves a value from a specific row and column index.
    /// </summary>
    /// <param name="rowNum">The row index.</param>
    /// <param name="colNum">The column index.</param>
    /// <returns>The value if found; otherwise, a string indicating the row is empty.</returns>
    public object GetValue(int rowNum, int colNum)
    {
        try
        {
            var val = Rows[rowNum][colNum];
            return val;
        } catch (ArgumentOutOfRangeException)
        {
            return "Row is Empty";
        }
    }

    /// <summary>
    /// Retrieves the first value from a specified column name.
    /// </summary>
    /// <param name="columnName">The column name.</param>
    /// <returns>The value if found; otherwise, a string indicating the row is empty.</returns>
    public object GetFirstValue(string columnName)
    {
        try
        {
            var val = Rows[0][columnName];
            return val;
        } catch (ArgumentOutOfRangeException)
        {
            return "Row is Empty";
        }
    }

    /// <summary>
    /// Retrieves the first value of type <typeparamref name="T"/> from a specified column name.
    /// </summary>
    /// <typeparam name="T">The type of the value to retrieve.</typeparam>
    /// <param name="columnName">The column name.</param>
    /// <returns>The value of type <typeparamref name="T"/> if found; otherwise, the default value for type <typeparamref name="T"/>.</returns>
    public T GetFirstValue<T>(string columnName)
    {
        try
        {
            return GetValueByRow<T>(0, columnName);
        } catch (ArgumentOutOfRangeException)
        {
            return default;
        }
    }

    /// <summary>
    /// Helper method to retrieve a value of type <typeparamref name="T"/> from a specific row and column name.
    /// </summary>
    /// <typeparam name="T">The type of the value to retrieve.</typeparam>
    /// <param name="row">The row index.</param>
    /// <param name="columnName">The column name.</param>
    /// <returns>The value of type <typeparamref name="T"/> if found; otherwise, the default value for type <typeparamref name="T"/>.</returns>
    private T GetValueByRow<T>(int row, string columnName)
    {
        try
        {
            return Rows[row].GetValue<T>(columnName);
        } catch (ArgumentOutOfRangeException)
        {
            return default;
        }
    }

    /// <summary>
    /// Retrieves a list of strings from a specified column name.
    /// </summary>
    /// <param name="columnName">The column name.</param>
    /// <returns>A list of string values from the specified column.</returns>
    public List<string> GetListByColumnName(string columnName)
    {
        var getListByColumnName = new List<string>();
        foreach (var t in Rows)
        {
            getListByColumnName.Add(t.GetValue<string>(columnName).Trim());
        }
        return getListByColumnName;
    }

    /// <summary>
    /// Retrieves a list of integers from a specified column name.
    /// </summary>
    /// <param name="columnName">The column name.</param>
    /// <returns>A list of integer values from the specified column.</returns>
    public List<int> GetIntListByColumnName(string columnName)
    {
        var getListByColumnName = new List<int>();
        foreach (var t in Rows)
        {
            getListByColumnName.Add(t.GetValue<int>(columnName));
        }
        return getListByColumnName;
    }

    /// <summary>
    /// Retrieves all values from the first row as a list of strings.
    /// </summary>
    /// <returns>A list of string values from the first row.</returns>
    public List<string> GetFirstRowValues()
    {
        var firstRow = new List<string>();

        for (var i = 0; i < Columns.Count; i++)
        {
            firstRow.Add(Rows[0][i].ToString().Trim());
        }

        return firstRow;
    }

    /// <summary>
    /// Gets a list of all rows in the DataTable.
    /// </summary>
    public new List<DataRow> Rows
    {
        get
        {
            var rows = this.AsEnumerable().ToList();
            return rows;
        }
    }

    /// <summary>
    /// Retrieves all column names from the DataTable.
    /// </summary>
    /// <returns>A list of column names.</returns>
    public List<string> GetColumnNames()
    {
        var columns = new List<string>();

        for (var i = 0; i < Columns.Count; i++)
        {
            columns.Add(Rows[0].Table.Columns[i].ColumnName.Trim());
        }

        return columns;
    }

    /// <summary>
    /// Retrieves a list of lists where each inner list represents values from specific column names.
    /// </summary>
    /// <param name="columnNames">A list of column names to retrieve values from.</param>
    /// <returns>A list of lists of string values for the specified columns.</returns>
    public List<List<string>> GetListByColumnNames(List<string> columnNames)
    {
        var getListByColumnNames = new List<List<string>>();
        foreach (var t in Rows)
        {
            var tempList = new List<string>();
            foreach (var column in columnNames)
            {
                tempList.Add(t.GetValue<string>(column).Trim());
            }
            getListByColumnNames.Add(tempList);
        }
        return getListByColumnNames;
    }

    /// <summary>
    /// Retrieves the first row from the DataTable.
    /// </summary>
    /// <returns>The first <see cref="DataRow"/> if available; otherwise, null.</returns>
    public DataRow GetFirstRow()
    {
        return Rows.FirstOrDefault();
    }

    /// <summary>
    /// Retrieves the first row as a <see cref="DataTable"/>.
    /// </summary>
    /// <returns>The <see cref="DataTable"/> of the first row if available; otherwise, null.</returns>
    public DataTable GetFirstRowDataTable()
    {
        return Rows.FirstOrDefault()?.Table;
    }
}