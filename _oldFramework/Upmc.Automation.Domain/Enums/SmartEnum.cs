namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Provides base functionality for smart enums.
/// </summary>
/// <typeparam name="TEnum">The smart enum type.</typeparam>
/// <typeparam name="TValue">The value type for the enum.</typeparam>
public abstract class SmartEnum<TEnum, TValue>(int index, TValue value)
    where TEnum : SmartEnum<TEnum, TValue>
    where TValue : IEquatable<TValue>, IComparable<TValue>
{
    /// <summary>
    /// Gets the index of the smart enum.
    /// </summary>
    public int Index { get; } = index;
    /// <summary>
    /// Gets the value of the smart enum.
    /// </summary>
    public TValue Value { get; } = value;

    /// <summary>
    /// Gets the smart enum instance by index.
    /// </summary>
    /// <param name="index">The index to search for.</param>
    /// <returns>The smart enum instance with the specified index.</returns>
    public static TEnum FromIndex(int index) => Values
        .First(t => t.Index.Equals(index));

    /// <summary>
    /// Gets the smart enum instance by value.
    /// </summary>
    /// <param name="value">The value to search for.</param>
    /// <returns>The smart enum instance with the specified value.</returns>
    public static TEnum FromValue(string value) => Values
        .First(t => t.Value.ToString().HasValue(value));

    /// <summary>
    /// Gets all smart enum values.
    /// </summary>
    public static IEnumerable<TEnum> Values
    {
        get
        {
            return typeof(TEnum).GetProperties(BindingFlags.Public | BindingFlags.Static)
                .Where(p => p.PropertyType == typeof(TEnum))
                .Select(pi => (TEnum)pi.GetValue(null, null))
                .ToList();
        }
    }
}