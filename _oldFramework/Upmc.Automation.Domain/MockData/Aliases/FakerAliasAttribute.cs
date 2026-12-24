namespace Upmc.Automation.Domain.MockData.Aliases;

/// <summary>
/// Specifies a mock-data alias to use for a property.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class FakerAliasAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="FakerAliasAttribute"/> class.
    /// </summary>
    /// <param name="alias">
    /// Alias name to resolve through registered alias providers.
    /// </param>
    public FakerAliasAttribute(string alias)
    {
        Alias = alias;
    }

    /// <summary>
    /// Gets the configured alias value.
    /// </summary>
    public string Alias { get; }
}
