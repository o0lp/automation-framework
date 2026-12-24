using System.ComponentModel;

namespace Upmc.Automation.Domain.Extensions;

/// <summary>
/// Provides extension methods for <see cref="Enum"/> types to retrieve description attributes and descriptions.
/// </summary>
public static class EnumExtensions
{
    extension(Enum value)
    {
        /// <summary>
        /// Retrieves the <see cref="DescriptionAttribute"/> text of an <see cref="Enum"/> value, if available.
        /// </summary>
        /// <returns>The description attribute's text if present, otherwise the <see cref="Enum"/>'s string representation.</returns>
        public string ToDescription()
        {
            var customAttributes = (DescriptionAttribute[])value.GetType().GetField(value.ToString())!.GetCustomAttributes(typeof(DescriptionAttribute), false);
            return customAttributes.Length > 0 ? customAttributes[0].Description : value.ToString();
        }
    }

    /// <summary>
    /// Retrieves the description of an enum value using the <see cref="DescriptionAttribute"/>.
    /// </summary>
    /// <typeparam name="TEnum">The enum type.</typeparam>
    /// <param name="value">The enum value for which the description is needed.</param>
    /// <returns>The description associated with the enum value, or an empty string if no description is found.</returns>
    public static string GetDescription<TEnum>(this TEnum value)
    {
        var fieldInfo = value.GetType().GetField(value.ToString()!); // Get field information for the enum value.

        if (fieldInfo is null)
        {
            return null; // Return null if field information is not found.
        }

        var attribute = fieldInfo.GetCustomAttribute<DescriptionAttribute>();

        // check/return DescriptionAttribute applied to the field.
        return true switch
        {
            { } when attribute is null => "",
            { } when attribute.Description.IsNullOrEmpty() => "",
            _ => attribute.Description // Return the description from the attribute.
        };
    }
}