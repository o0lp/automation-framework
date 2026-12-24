namespace Upmc.Automation.Domain.MockData.Core;

using Configuration;

/// <summary>
/// Carries immutable generation state used across nested mock data generation calls.
/// </summary>
public sealed class MockDataGenerationContext
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MockDataGenerationContext"/> class.
    /// </summary>
    /// <param name="options">
    /// Active options for generation.
    /// </param>
    /// <param name="registry">
    /// Active registry with aliases, overrides, and conventions.
    /// </param>
    /// <param name="depth">
    /// Current recursive generation depth.
    /// </param>
    public MockDataGenerationContext(MockDataOptions options, MockDataRegistry registry, int depth = 0)
    {
        Options = options;
        Registry = registry;
        Depth = depth;
    }

    /// <summary>
    /// Gets the active generation options.
    /// </summary>
    public MockDataOptions Options { get; }

    /// <summary>
    /// Gets the active mock data registry.
    /// </summary>
    public MockDataRegistry Registry { get; }

    /// <summary>
    /// Gets the current recursion depth.
    /// </summary>
    public int Depth { get; }

    /// <summary>
    /// Gets a value indicating whether nested generation is still allowed.
    /// </summary>
    public bool CanRecurse => Depth < Options.MaxDepth;

    /// <summary>
    /// Creates a child generation context with an incremented depth.
    /// </summary>
    /// <returns>
    /// A child context instance.
    /// </returns>
    public MockDataGenerationContext CreateChild()
    {
        return new MockDataGenerationContext(Options, Registry, Depth + 1);
    }
}
