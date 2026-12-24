using System.Data;

namespace Upmc.Automation.Domain.Extensions.DB;

/// <summary>
/// Provides extension methods for the <see cref="DataRow"/> class to retrieve values by column name or column index, with robust type handling and conversion.
/// </summary>
public static class DataRowExtensions
{
    extension(DataRow row)
    {
        /// <summary>
        /// Retrieves the value of the specified column in the <see cref="DataRow"/> by column name, with type conversion and special handling for <see cref="string"/> and <see cref="int"/> types.
        /// </summary>
        /// <typeparam name="T">The expected type of the value.</typeparam>
        /// <param name="columnName">The name of the column to retrieve the value from.</param>
        /// <returns>The value of the specified column, converted to the expected type. Returns <c>default(T)</c> if an exception occurs.</returns>
        public T GetValue<T>(string columnName)
        {
            try
            {
                switch (true)
                {
                    case { } when typeof(T) == typeof(string):
                        try
                        {
                            // Special handling for string type values.
                            return row.Field<T>(columnName); // Attempt to retrieve the field value as string.
                        } catch (InvalidCastException)
                        {
                            var intTryVal = row.Field<int>(columnName); // If the field is actually an int, convert it to string.
                            var strVal = intTryVal.ToString();

                            return (T)Convert.ChangeType(strVal, typeof(T));
                        } catch (ArgumentOutOfRangeException)
                        {
                            return (T)Convert.ChangeType("NULL", typeof(T)); // If the field does not exist, return "NULL" as string.
                        }
                    case { } when typeof(T) == typeof(int):
                        try
                        {
                            // handler for int type values.
                            return row.Field<T>(columnName); // Attempt to retrieve the field value as int.
                        } catch (InvalidCastException)
                        {
                            var strTryVal = row.Field<string>(columnName); // If the field is actually a string, attempt to parse it as int.
                            var intValue = int.TryParse(strTryVal, out var intVal) ? intVal : 0;

                            return (T)Convert.ChangeType(intValue, typeof(T));
                        } catch (ArgumentOutOfRangeException)
                        {
                            return (T)Convert.ChangeType(0, typeof(T)); // If the field does not exist, return 0 as int.
                        }
                    default:
                        // General case for other types.
                        return row.Field<T>(columnName);
                }
            } catch (Exception)
            {
                return default; // Return default value for type T if an error occurs.
            }
        }

        /// <summary>
        /// Retrieves the value of the specified column in the <see cref="DataRow"/> by column index, with type conversion and special handling for <see cref="string"/> and <see cref="int"/> types.
        /// </summary>
        /// <typeparam name="T">The expected type of the value.</typeparam>
        /// <param name="columnNumber">The index of the column to retrieve the value from.</param>
        /// <returns>The value of the specified column, converted to the expected type. Returns <c>default(T)</c> if an exception occurs.</returns>
        public T GetValue<T>(int columnNumber)
        {
            try
            {
                switch (true)
                {
                    case { } when typeof(T) == typeof(string):
                        try
                        {
                            // handler for string type values.
                            return row.Field<T>(columnNumber); // Attempt to retrieve the field value as string.
                        } catch (InvalidCastException)
                        {
                            var intTryVal = row.Field<int>(columnNumber); // If the field is actually an int, convert it to string.
                            var strVal = intTryVal.ToString();
                            var convertedString = (T)Convert.ChangeType(strVal, typeof(T));

                            return convertedString;
                        } catch (ArgumentOutOfRangeException)
                        {
                            return (T)Convert.ChangeType("NULL", typeof(T)); // If the field does not exist, return "NULL" as string.
                        }
                    case { } when typeof(T) == typeof(int):
                        try
                        {
                            // handler for int type values.
                            return row.Field<T>(columnNumber); // Attempt to retrieve the field value as int.
                        } catch (InvalidCastException)
                        {
                            var strTryVal = row.Field<string>(columnNumber); // If the field is actually a string, attempt to parse it as int.
                            var intValue = int.TryParse(strTryVal, out var intVal) ? intVal : 0;

                            return (T)Convert.ChangeType(intValue, typeof(T));
                        } catch (ArgumentOutOfRangeException)
                        {
                            return (T)Convert.ChangeType(0, typeof(T)); // If the field does not exist, return 0 as int.
                        }
                    default:
                        // General case for other types.
                        return row.Field<T>(columnNumber);
                }
            } catch (Exception)
            {
                return default; // Return default value for type T if an error occurs.
            }
        }
    }
}