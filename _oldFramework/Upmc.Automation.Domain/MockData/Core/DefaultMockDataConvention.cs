#nullable enable
namespace Upmc.Automation.Domain.MockData.Core;

using Abstractions;
using Aliases;

/// <summary>
/// Implements default alias resolution and primitive fallback generation rules.
/// </summary>
public sealed class DefaultMockDataConvention : IMockDataConvention
{
    /// <summary>
    /// Resolves a property alias using attribute-first, then property-name fallback behavior.
    /// </summary>
    /// <param name="property">
    /// Property metadata.
    /// </param>
    /// <returns>
    /// The resolved alias value, or null when none applies.
    /// </returns>
    public string? ResolveAlias(PropertyInfo property)
    {
        var aliasAttribute = property.GetCustomAttribute<FakerAliasAttribute>();
        if (aliasAttribute != null && !string.IsNullOrWhiteSpace(aliasAttribute.Alias))
        {
            return aliasAttribute.Alias;
        }

        return property.Name;
    }

    /// <summary>
    /// Generates fallback values for primitive and common framework types.
    /// </summary>
    /// <param name="property">
    /// Target property metadata.
    /// </param>
    /// <param name="faker">
    /// Faker instance.
    /// </param>
    /// <param name="context">
    /// Current generation context.
    /// </param>
    /// <returns>
    /// A generated fallback value, or null when no fallback rule exists.
    /// </returns>
    public object? GenerateFallback(PropertyInfo property, Faker faker, MockDataGenerationContext context)
    {
        var propertyType = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

        if (propertyType == typeof(string))
        {
            return faker.Lorem.Word();
        }

        if (propertyType == typeof(int))
        {
            return faker.Random.Int(1, 9999);
        }

        if (propertyType == typeof(long))
        {
            return faker.Random.Long(1, int.MaxValue);
        }

        if (propertyType == typeof(bool))
        {
            return faker.Random.Bool();
        }

        if (propertyType == typeof(DateTime))
        {
            return faker.Date.Recent();
        }

        if (propertyType == typeof(DateOnly))
        {
            return DateOnly.FromDateTime(faker.Date.Past());
        }

        if (propertyType == typeof(TimeOnly))
        {
            return TimeOnly.FromDateTime(faker.Date.Recent());
        }

        if (propertyType == typeof(decimal))
        {
            return faker.Random.Decimal(0.01m, 10000m);
        }

        if (propertyType == typeof(double))
        {
            return faker.Random.Double(0, 10000);
        }

        if (propertyType == typeof(float))
        {
            return faker.Random.Float(0, 10000);
        }

        if (propertyType == typeof(Guid))
        {
            return Guid.NewGuid();
        }

        if (propertyType.IsEnum)
        {
            var values = Enum.GetValues(propertyType);
            return values.GetValue(faker.Random.Int(0, values.Length - 1));
        }

        return null;
    }
}
