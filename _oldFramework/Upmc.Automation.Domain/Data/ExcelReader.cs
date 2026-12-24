using System.Data;
using ExcelDataReader;

namespace Upmc.Automation.Domain.Data;

/// <summary>
/// https://github.com/ExcelDataReader/ExcelDataReader
/// </summary>
public class ExcelReader
{
    /// <summary>
    /// excel reader constructor
    /// </summary>
    public ExcelReader()
    {
    }

    /// <summary>
    /// read excel work sheet
    /// </summary>
    /// <param name="path"></param>
    /// <param name="file"></param>
    /// <param name="sheetNumber"></param>
    /// <returns></returns>
    public DataTable ReadExcelWorkSheet(string path, string file = null, int sheetNumber = 0)
    {
        var filePath = file.IsNullOrEmpty() ? path : Path.Combine(path, file ?? string.Empty);
        using var stream = File.Open(filePath, FileMode.Open, FileAccess.Read);
        using var reader = ExcelReaderFactory.CreateReader(stream);
        var excelDataSet = reader.AsDataSet(new ExcelDataSetConfiguration()
        {
            UseColumnDataType = true,
            // Gets or sets a callback to obtain configuration options for a DataTable. 
            ConfigureDataTable = tableReader => new ExcelDataTableConfiguration()
            {
                EmptyColumnNamePrefix = string.Empty,
                UseHeaderRow = true,
            }
        });

        return excelDataSet.Tables[sheetNumber];
    }
}