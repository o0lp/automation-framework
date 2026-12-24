using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Upmc.Automation.Domain.Helpers;

/// <summary>
/// enumeration helper methods
/// </summary>
public static class EnumHelpers
{
    /// <summary T="where T is the type specified">
    /// Returns the input typed as IEnumerable
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="enumType"></param>
    /// <returns><see cref="IEnumerable"/> collection of the specified type</returns>
    /// <exception cref="ArgumentException"></exception>
    public static IEnumerable<T> AsEnumerable<T>(this Type enumType)
    {
        if (enumType.BaseType != null && enumType.BaseType.Name != "Enum")
        {
            // Can't use generic type constraints on value types
            throw new ArgumentException($"typeof({enumType}) is not of type System.Enum");
        }

        return Enum.GetValues(enumType).Cast<T>();
    }

    /// <summary>
    /// Gets a description for the specified enumeration.
    /// </summary>
    /// <param name="value"></param>
    /// <returns><see cref="string"/></returns>
    public static string Description(this Enum value) => GetDescription(value);

    /// <summary>
    /// Converts and enumeration to a Dictionary
    /// </summary>
    /// <typeparam name="TEnum"></typeparam>
    /// <param name="type"></param>
    /// <returns>.Dictionary <see><cref>System.Collections.Generic</cref></see> y</returns>
    public static Dictionary<TEnum, string> EnumToDictionary<TEnum>(this Type type)
        where TEnum : struct, IComparable, IFormattable, IConvertible
    {
        return Enum.GetValues(type)
            .OfType<TEnum>()
            .ToDictionary(value => value, value => GetDescription(value as Enum));
    }

    /// <summary>
    /// enumeration to list
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static List<T> EnumToList<T>() => GetList<T>();

    /// <summary>
    /// Returns a value based on the string <paramref name="description"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="description"></param>
    /// <returns>value of the specified type</returns>
    /// <exception cref="KeyNotFoundException"></exception>
    public static T FromDescription<T>(string description) where T : Enum
    {
        var err = $"No member of the {typeof(T).Name} enumeration has a matching description for \"{description}\"";
        return EnumToList<T>().FirstOrDefault(l => l.Description().HasValue(description)) ?? throw new KeyNotFoundException(err);
    }

    /// <summary>
    /// Returns a value based on the string description but if
    /// not match is found, returns the <paramref name="defaultValue"/>
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="description"></param>
    /// <param name="defaultValue"></param>
    /// <returns>value of the specified type</returns>
    public static T FromDescription<T>(
        string description,
        T defaultValue) where T : Enum => EnumToList<T>().FirstOrDefault(l => l.Description().HasValue(description), defaultValue);

    /// <summary>
    /// Returns a value based on the string <paramref name="displayName"/> of
    /// the enum but if not value matches, throws an exception
    /// </summary>
    /// <remarks>If the DisplayAttribute is not defined for the enum and exception is thrown</remarks>
    /// <typeparam name="T"></typeparam>
    /// <param name="displayName"></param>
    /// <returns>value of the specified type</returns>
    /// <exception cref="ArgumentException"></exception>
    public static T FromDisplayName<T>(string displayName) where T : Enum
    {
        var result = GetList<T>().FirstOrDefault(val => GetAttribute<DisplayAttribute>(val).Name == displayName);
        return result ?? throw new ArgumentException("Not found.", nameof(displayName));
    }

    /// <summary>
    /// Gets a random value from the specified enumeration
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>value of the specified type</returns>
    public static T GetRandomEnum<T>()
    {
        var values = Enum.GetValues(typeof(T));
        return (T)values.GetValue(Randomization.GetRandom().Next(values.Length));
    }

    /// <summary>
    /// Gets a random value from the specified enumeration
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns>value of the specified type</returns>
    public static T RandomEnum<T>()
    {
        return GetList<T>()
            .OrderBy(_ => Guid.NewGuid()) // use Guid to set rnd order
            .FirstOrDefault(); // take first item in result
    }

    /// <summary>
    /// Converts a string to the applicable enum value, otherwise the specified default value
    /// </summary>
    /// <typeparam name="TEnum"></typeparam>
    /// <param name="value"></param>
    /// <param name="defaultValue"></param>
    /// <returns>Returns the specified or default value</returns>
    public static TEnum ToEnum<TEnum>(string value, TEnum defaultValue) where TEnum : struct
    {
        if (Enum.TryParse(typeof(TEnum), value, true, out var enumValue))
        {
            return (TEnum)enumValue;
        }

        return defaultValue;
    }

    /// <summary>
    /// Returns an IEnumerable collection of the specified enumeration
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns><see cref="IEnumerable"/> collection</returns>
    public static IEnumerable<T> ToIEnumerable<T>() => GetList<T>();

    /// <summary>
    /// Returns the specified enumeration as a list
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    public static List<Enum> ToListOf<T>() where T : struct, IConvertible
    {
        var enumType = typeof(T);

        if (enumType.BaseType is not null && enumType.BaseType != typeof(Enum))
        {
            throw new ArgumentException($"typeof({enumType}) must be an enumerated type (System.Enum)!");
        }

        return [.. Enum.GetValues(enumType).Cast<Enum>()];
    }

    private static TAttribute GetAttribute<TAttribute>(Enum enumValue)
        where TAttribute : Attribute => enumValue.GetType()
            .GetMember(enumValue.ToString())
            .First()
            .GetCustomAttribute<TAttribute>();

    private static string GetDescription(Enum value) => value
            .GetType()
            .GetField(value.ToString())?
            .GetCustomAttributes<DescriptionAttribute>(false)
            .SingleOrDefault() is not { } attribute ? value.ToString() : attribute.Description;

    private static List<T> GetList<T>()
    {
        var enumType = typeof(T);

        if (enumType.BaseType != null && enumType.BaseType != typeof(Enum))
        {
            // Can't use generic type constraints on value types
            throw new ArgumentException($"typeof({enumType}) must be an enumerated type (of type System.Enum)!");
        }

        return [.. Enum.GetValues(enumType).Cast<T>()];
    }
}