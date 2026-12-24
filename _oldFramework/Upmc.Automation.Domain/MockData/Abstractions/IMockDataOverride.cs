namespace Upmc.Automation.Domain.MockData.Abstractions;

using Core;

/// <summary>
/// Defines a custom generator for a specific model type in the mock data framework.
/// </summary>
public interface IMockDataOverride
{
    /// <summary>
    /// Gets the target model type handled by this override.
    /// </summary>
    Type TargetType { get; }

    /// <summary>
    /// Generates a new model instance using framework context and faker services.
    /// </summary>
    /// <param name="faker">
    /// Faker instance used to generate randomized values.
    /// </param>
    /// <param name="context">
    /// Framework generation context for deterministic behavior and nested generation.
    /// </param>
    /// <returns>
    /// A generated model instance.
    /// </returns>
    object Generate(Faker faker, MockDataGenerationContext context);
}
