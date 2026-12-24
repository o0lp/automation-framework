#nullable enable
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Net.Sockets;
using System.Runtime.CompilerServices;

namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// general extension methods
/// </summary>
public static class GeneralExtensions
{
    /// <param name="timeout"></param>
    extension(ApplicationTimeouts timeout)
    {
        /// <summary>
        /// Converts an ApplicationTimeout value to an integer
        /// </summary>
        /// <returns>A <see cref="Int32">int</see> value.</returns>
        public int TimeoutToInt() => (int)timeout;

        /// <summary>
        /// Converts an ApplicationTimeouts value to a TimeSpan representing the equivalent duration in milliseconds.
        /// </summary>
        /// <returns>A TimeSpan that represents the duration specified by the timeout parameter.</returns>
        public TimeSpan TimeoutToTimeSpan() => TimeSpan.FromMilliseconds((int)timeout);

        /// <summary>
        /// Converts an <see cref="ApplicationTimeouts"/> value to a <see cref="TimeSpan"/> that
        /// represents a specified number of microseconds.
        /// </summary>
        /// <returns>A <see cref="TimeSpan"/> object that represents <paramref name="timeout"/>.</returns>
        public TimeSpan ToTimeSpanAsMilliseconds() => TimeSpan.FromMicroseconds(timeout.TimeoutToInt());
    }

    /// <summary>
    /// Provides extension methods for setting the value of a property on an object using reflection.
    /// </summary>
    /// <remarks>These extension methods enable setting property values dynamically at runtime, converting the
    /// provided string value to the appropriate property type. Use caution when setting property values via reflection,
    /// as type mismatches or invalid conversions may result in exceptions.</remarks>
    /// <param name="property">The property metadata that identifies which property to set on the target object.</param>
    extension(PropertyInfo property)
    {
        /// <summary>
        /// Sets an object property value
        /// </summary>
        /// <param name="target"></param>
        /// <param name="value"></param>
        public void SetObjectProperty(object target, string value)
        {
            var propertyType = property.PropertyType;
            var typeCode = Type.GetTypeCode(propertyType);

            switch (typeCode)
            {
                case TypeCode.Boolean:
                    property.SetValue(target, Convert.ToBoolean(value));
                    break;
                case TypeCode.Byte:
                    property.SetValue(target, Convert.ToBoolean(value));
                    break;
                case TypeCode.Char:
                    property.SetValue(target, Convert.ToChar(value));
                    break;
                case TypeCode.DateTime:
                    property.SetValue(target, Convert.ToDateTime(value));
                    break;
                case TypeCode.Decimal:
                    property.SetValue(target, Convert.ToDecimal(value));
                    break;
                case TypeCode.Double:
                    property.SetValue(target, Convert.ToDouble(value));
                    break;
                case TypeCode.Int16:
                    property.SetValue(target, Convert.ToInt16(value));
                    break;
                case TypeCode.Int32:
                    property.SetValue(target, Convert.ToInt32(value));
                    break;
                case TypeCode.Int64:
                    property.SetValue(target, Convert.ToInt64(value));
                    break;
                case TypeCode.Empty:
                case TypeCode.DBNull:
                    property.SetValue(target, string.Empty);
                    break;
                case TypeCode.Object:
                    if (propertyType == typeof(Guid) || propertyType == typeof(Guid?))
                    {
                        property.SetValue(target, Guid.Parse(value));
                    }

                    break;
                case TypeCode.SByte:
                    break;
                case TypeCode.Single:
                    property.SetValue(target, Convert.ToSingle(value));
                    break;
                case TypeCode.String:
                    property.SetValue(target, value);
                    break;
                case TypeCode.UInt16:
                    property.SetValue(target, Convert.ToUInt16(value));
                    break;
                case TypeCode.UInt32:
                    property.SetValue(target, Convert.ToUInt32(value));
                    break;
                case TypeCode.UInt64:
                    property.SetValue(target, Convert.ToUInt64(value));
                    break;
                default:
                    property.SetValue(target, value);
                    break;
            }
        }
    }

    /// <summary>
    /// Determines if there are any non-null elements in the collection. <see cref="T:JSType.Any"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumerable"></param>
    /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
    public static bool AnyNotNull<T>(this IEnumerable<T>? enumerable) => enumerable?.ToList().IsNotEmpty() ?? false;

    /// <summary>
    /// Returns a string representation of a Guid structure in the specified format.
    /// </summary>
    /// <param name="guid"></param>
    /// <param name="format">A single format specifier that indicates how to format the value of this Guid.
    /// The format parameter can be "N", "D", "B", "P", or "X". If format is null or an empty string (""), "D" is used</param>
    /// <returns>A <see cref="String"/> value</returns>
    public static string ConvertGuidToString(this Guid guid, string format = "D") => true switch
    {
        { } when format.HasValue("b") => $"{guid:B}",
        { } when format.HasValue("d") => $"{guid:D}",
        { } when format.HasValue("n") => $"{guid:N}",
        { } when format.HasValue("p") => $"{guid:P}",
        { } when format.HasValue("x") => $"{guid:X}",
        _ => $"{guid:D}"
    };

    /// <summary>
    /// Gets the next available port
    /// </summary>
    /// <returns>An <see cref="Int32"/> value.</returns>
    public static int GetAvailablePort()
    {
        using var udp = new UdpClient(0, AddressFamily.InterNetwork);
        var localEp = (IPEndPoint)udp.Client.LocalEndPoint!;
        return localEp.Port;
    }

    /// <summary>
    /// Obtains the method or property name of the caller to the method.
    /// </summary>
    /// <param name="callerName"></param>
    /// <returns>A <see cref="String"/> value</returns>
    public static string? GetCurrentMethod([CallerMemberName] string? callerName = null) => callerName;

    /// <summary>
    /// Creates a globally unique identifier (GUID).
    /// </summary>
    /// <returns>A globally unique identifier. (<see cref="Guid"/>)</returns>
    public static Guid GetNewGuid(bool isEmptyGuid = false) => AsNewGuid(isEmptyGuid);

    /// <summary>
    /// Universally Unique Lexicographically Sortable Identifier (<see cref="Ulid"/>).
    /// </summary>
    /// <returns><see cref="Ulid">A Universally Unique Lexicographically Sortable Identifier</see>/></returns>
    public static Ulid GetNewUlid(bool isEmptyUlid = false) => AsNewUlid(isEmptyUlid);

    /// <summary>
    /// String representation of a Guid structure in the specified format (<see cref="Guid"/>.
    /// </summary>
    /// <param name="emptyGuid"></param>
    /// <param name="format">A single format specifier that indicates how to format the value of this Guid.
    /// The format parameter can be "N", "D", "B", "P", or "X". If format is null or an empty string (""), "D" is used</param>
    /// <param name="upperCase"></param>
    /// <returns>A <see cref="String"/> value</returns>
    public static string GetNewGuidAsString(
        bool emptyGuid = false,
        string format = "D",
        bool upperCase = false)
    {
        var guid = AsNewGuid(emptyGuid);
        var value = true switch
        {
            { } when format.HasValue("b") => $"{guid:B}",
            { } when format.HasValue("d") => $"{guid:D}",
            { } when format.HasValue("n") => $"{guid:N}",
            { } when format.HasValue("p") => $"{guid:P}",
            { } when format.HasValue("x") => $"{guid:X}",
            _ => $"{guid:D}"
        };
        return upperCase ? value.ToUpper() : value;
    }

    /// <summary>
    /// String representation of a Universally Unique Lexicographically Sortable Identifier (<see cref="Ulid"/>)
    /// </summary>
    /// <param name="isEmptyUlid"></param>
    /// <returns>A <see cref="String"/> value</returns>
    public static string GetNewUlidAsString(bool isEmptyUlid = false) => AsNewUlid(isEmptyUlid).ToString();

    /// <summary>
    /// Checks if the target value is contained 'in' the source value
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="val"></param>
    /// <param name="vals"></param>
    /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
    public static bool In<T>(this T val, params T[] vals) => Enumerable.Contains(vals, val);

    /// <summary>
    /// Returns true if an integer value is even, otherwise false
    /// </summary>
    /// <param name="value"></param>
    /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
    public static bool IsEven(this int value) => value % 2 == 0;

    /// <summary>
    /// Returns true if the collection is not empty.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="collection"></param>
    /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
    public static bool IsNotEmpty<T>(this ICollection<T> collection) => collection.Count > 0;

    /// <summary>
    /// Returns true if an integer value is odd, otherwise false
    /// </summary>
    /// <param name="value"></param>
    /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
    public static bool IsOdd(this int value) => value % 2 != 0;

    /// <summary>
    /// Parses and converts the string <paramref name="valueToConvert"/> into the specified object <paramref name="dataType"/>.
    /// </summary>
    /// <param name="valueToConvert"></param>
    /// <param name="dataType"></param>
    /// <returns></returns>
    public static object ParseValue(this string valueToConvert, Type dataType)
    {
        var obj = TypeDescriptor.GetConverter(dataType);
        return obj.ConvertFromString(null, CultureInfo.InvariantCulture, valueToConvert)!;
    }

    /// <summary>
    /// Wrapper to create Regex expressions
    /// </summary>
    /// <param name="pattern"></param>
    /// <param name="options"></param>
    /// <returns><see cref="Regex"/></returns>
    public static Regex RegExGenerator(string pattern, RegexOptions options = RegexOptions.None) => new(pattern, options);

    /// <summary>
    /// Verify server is available
    /// </summary>
    /// <param name="address"></param>
    /// <param name="port"></param>
    /// <param name="timeout"></param>
    /// <returns>A <see cref="Boolean"/> value. (<see langword="true"/> or <see langword="false"/>) value.</returns>
    /// <exception><cref>WebDriverException</cref></exception>
    public static bool ServerIsAvailable(
        this string address,
        int port,
        ApplicationTimeouts timeout = ApplicationTimeouts.Fast)
    {
        using var socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        try
        {
            var host = Dns.GetHostAddresses(address).First();
            return socket.BeginConnect(host, port, null, null).AsyncWaitHandle.WaitOne(timeout.TimeoutToInt(), true);
        } catch (Exception)
        {
            return false;
        } finally
        {
            socket.Close();
        }
    }

    /// <summary>
    /// Converts a string expression to the equivalent value of type double
    /// </summary>
    /// <param name="value"></param>
    /// <returns>A <see cref="double">int</see> value.</returns>
    public static double? StringToDouble(this string value) => double.TryParse(value, out var t) ? t : null;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    /// <returns>A <see cref="Int32">int</see> value.</returns>
    public static int ToInteger(this string? value) => int.TryParse(value, out var t) ? t : 0;

    extension(DataTable table)
    {
        /// <summary>
        /// Translate DataTable to a list containing the specified objects
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public List<T> ToListOfObjects<T>()
        {
            var columns = table.Columns;
            var list = new List<T>();
            var properties = typeof(T).GetProperties();
            var tableRows = table.AsEnumerable().Cast<DataRow>();

            tableRows
                .AsEnumerable()
                .ForEach(row =>
                {
                    var obj = Activator.CreateInstance<T>();

                    properties.ForEach(property =>
                    {
                        var attrs = property.GetCustomAttributes(typeof(AliasAttribute), true);

                        if (attrs is [])
                        {
                            return;
                        }

                        var column = ((AliasAttribute)attrs.First()).Names[0];

                        if (!columns.Contains(column))
                        {
                            return;
                        }

                        var index = columns.IndexOf(column);

                        if (index == -1)
                        {
                            return;
                        }

                        var value = row.ItemArray.ElementAt(index)!.ToString();

                        if (value.IsNullOrEmpty())
                        {
                            return;
                        }

                        if (value!.Contains("Byte[]"))
                        {
                            var bytes = (byte[])row.ItemArray.ElementAt(index)!;
                            value = Encoding.ASCII.GetString(bytes, 0, bytes.Length).Equals("1").ToString();
                        }

                        property.SetObjectProperty(obj!, value);
                    });

                    list.Add(obj);
                });

            return list;
        }
    }

    /// <summary>
    /// Converts an IEnumerable of key-value pairs to an object of type T
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="items"></param>
    /// <returns></returns>
    public static T ToObject<T>(this IEnumerable<KeyValuePair<string, string>> items)
    {
        var instance = Activator.CreateInstance<T>();
        var properties = typeof(T).GetProperties();

        properties.ForEach(property =>
        {
            var attributes = property.GetCustomAttributes(typeof(AliasAttribute), true);

            if (attributes.IsEmpty())
            {
                return;
            }

            var alias = ((AliasAttribute)attributes.First()).Names[0];
            var item = items.FirstOrDefault(a => a.Key == alias);
            var value = item.Value;

            property.SetObjectProperty(instance!, value);
        });

        return instance;
    }

    /// <summary>
    /// Converts an IEnumerable collection to a ReadOnlyCollection
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="coll"></param>
    /// <returns>A <see cref="ReadOnlyCollection{T}"/></returns>
    public static ReadOnlyCollection<T> ToReadOnlyCollection<T>(this IEnumerable<T> coll) => new([.. coll]);

    /// <summary>
    /// Wrapper for appending an index for each item while iterating collections
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="self"></param>
    /// <returns>An <see cref="IEnumerable{T}"/> collection of T</returns>
    public static IEnumerable<(T item, int index)> WithIndex<T>(this IEnumerable<T>? self) => self?.Select((item, index) => (item, index)) ?? new List<(T, int)>();

    /// <summary>
    /// Create a globally unique identifier (GUID).
    /// </summary>
    /// <param name="emptyGuid"></param>
    /// <returns></returns>
    private static Guid AsNewGuid(bool emptyGuid) => emptyGuid ? Guid.Empty : Guid.NewGuid();

    /// <summary>
    /// Create a universally unique lexicographically sortable identifier (ULID).
    /// </summary>
    /// <param name="emptyUlid"></param>
    /// <returns></returns>
    private static Ulid AsNewUlid(bool emptyUlid) => emptyUlid ? Ulid.Empty : Ulid.NewUlid();
}