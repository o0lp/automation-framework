#nullable enable
namespace Upmc.Automation.Domain.MockData.Abstractions;

/// <summary>
/// Provides alias-to-generator mappings used by convention-based mock data generation.
/// </summary>
public interface IAliasProvider
{
    /// <summary>
    /// Gets alias generator mappings where key is an alias name and value is a generator delegate.
    /// </summary>
    /// <returns>
    /// A read-only dictionary of alias mappings.
    /// </returns>
    IReadOnlyDictionary<string, Func<Faker, Type, object?>> GetAliases();
}
