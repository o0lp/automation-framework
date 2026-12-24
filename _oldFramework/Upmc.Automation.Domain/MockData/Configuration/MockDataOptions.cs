namespace Upmc.Automation.Domain.MockData.Configuration;

/// <summary>
/// Configures framework-level behavior for mock data generation.
/// </summary>
public sealed class MockDataOptions
{
    /// <summary>
    /// Gets or sets a deterministic seed for generated values.
    /// </summary>
    public int? Seed { get; set; }

    /// <summary>
    /// Gets or sets the maximum recursive depth for nested object generation.
    /// </summary>
    public int MaxDepth { get; set; } = 3;

    /// <summary>
    /// Gets or sets the default probability that nullable properties resolve to null.
    /// </summary>
    public double NullableProbability { get; set; } = 0.2d;

    /// <summary>
    /// Gets or sets the minimum generated collection size.
    /// </summary>
    public int MinCollectionSize { get; set; } = 1;

    /// <summary>
    /// Gets or sets the maximum generated collection size.
    /// </summary>
    public int MaxCollectionSize { get; set; } = 3;

    /// <summary>
    /// Creates a shallow clone of this options instance.
    /// </summary>
    /// <returns>
    /// A new options instance containing the same values.
    /// </returns>
    public MockDataOptions Clone()
    {
        return new MockDataOptions
        {
            Seed = Seed,
            MaxDepth = MaxDepth,
            NullableProbability = NullableProbability,
            MinCollectionSize = MinCollectionSize,
            MaxCollectionSize = MaxCollectionSize,
        };
    }
}
