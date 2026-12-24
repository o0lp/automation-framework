#nullable enable
namespace Upmc.Automation.Domain.MockData.Extensions;

using Configuration;
using Core;

/// <summary>
/// Public extension methods and entry points for framework-level mock data generation.
/// </summary>
public static class MockDataExtensions
{
    extension(MockDataRegistry registry)
    {
        /// <summary>
        /// Generates a model instance using this registry.
        /// </summary>
        /// <typeparam name="T">
        /// Target model type.
        /// </typeparam>
        /// <param name="configureOptions">
        /// Optional options callback.
        /// </param>
        /// <returns>
        /// A generated model instance.
        /// </returns>
        public T GenerateMock<T>(Action<MockDataOptions>? configureOptions = null)
            where T : new()
        {
            var generator = new MockDataGenerator(registry);
            return generator.Generate<T>(configureOptions);
        }

        /// <summary>
        /// Generates multiple model instances using this registry.
        /// </summary>
        /// <typeparam name="T">
        /// Target model type.
        /// </typeparam>
        /// <param name="count">
        /// Number of instances to generate.
        /// </param>
        /// <param name="configureOptions">
        /// Optional options callback.
        /// </param>
        /// <returns>
        /// A read-only list of generated model instances.
        /// </returns>
        public IReadOnlyList<T> GenerateMockMany<T>(
            int count,
            Action<MockDataOptions>? configureOptions = null)
            where T : new()
        {
            var generator = new MockDataGenerator(registry);
            return generator.GenerateMany<T>(count, configureOptions);
        }
    }

    /// <summary>
    /// Generates a model instance with a default registry.
    /// </summary>
    /// <typeparam name="T">
    /// Target model type.
    /// </typeparam>
    /// <param name="configureRegistry">
    /// Optional registry customization callback.
    /// </param>
    /// <param name="configureOptions">
    /// Optional options callback.
    /// </param>
    /// <returns>
    /// A generated model instance.
    /// </returns>
    public static T GenerateMock<T>(
        Action<MockDataRegistry>? configureRegistry = null,
        Action<MockDataOptions>? configureOptions = null)
        where T : new()
    {
        var registry = MockDataRegistry.CreateDefault();
        configureRegistry?.Invoke(registry);

        var generator = new MockDataGenerator(registry);
        return generator.Generate<T>(configureOptions);
    }

    /// <summary>
    /// Generates multiple model instances with a default registry.
    /// </summary>
    /// <typeparam name="T">
    /// Target model type.
    /// </typeparam>
    /// <param name="count">
    /// Number of instances to generate.
    /// </param>
    /// <param name="configureRegistry">
    /// Optional registry customization callback.
    /// </param>
    /// <param name="configureOptions">
    /// Optional options callback.
    /// </param>
    /// <returns>
    /// A read-only list of generated model instances.
    /// </returns>
    public static IReadOnlyList<T> GenerateMockMany<T>(
        int count,
        Action<MockDataRegistry>? configureRegistry = null,
        Action<MockDataOptions>? configureOptions = null)
        where T : new()
    {
        var registry = MockDataRegistry.CreateDefault();
        configureRegistry?.Invoke(registry);

        var generator = new MockDataGenerator(registry);
        return generator.GenerateMany<T>(count, configureOptions);
    }
}
