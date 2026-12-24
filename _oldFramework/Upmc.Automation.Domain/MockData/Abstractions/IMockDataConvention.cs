#nullable enable
namespace Upmc.Automation.Domain.MockData.Abstractions;

using Core;
using Bogus;
using System.Reflection;

/// <summary>
/// Resolves aliases and fallback value generation for convention-based mock data creation.
/// </summary>
public interface IMockDataConvention
{
    /// <summary>
    /// Resolves the alias to use for a target property.
    /// </summary>
    /// <param name="property">
    /// Target property metadata.
    /// </param>
    /// <returns>
    /// The resolved alias name when one applies; otherwise null.
    /// </returns>
    string? ResolveAlias(PropertyInfo property);

    /// <summary>
    /// Generates a fallback value when no alias or override is available.
    /// </summary>
    /// <param name="property">
    /// Target property metadata.
    /// </param>
    /// <param name="faker">
    /// Faker instance used to generate randomized values.
    /// </param>
    /// <param name="context">
    /// Framework generation context for nested object generation.
    /// </param>
    /// <returns>
    /// A generated fallback value.
    /// </returns>
    object? GenerateFallback(PropertyInfo property, Faker faker, MockDataGenerationContext context);
}
