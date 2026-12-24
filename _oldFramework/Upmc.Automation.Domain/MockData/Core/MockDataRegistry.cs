#nullable enable
namespace Upmc.Automation.Domain.MockData.Core;

using Abstractions;
using Aliases;

/// <summary>
/// Stores and resolves registered mock data overrides, aliases, and conventions.
/// </summary>
public sealed class MockDataRegistry
{
    private readonly Dictionary<Type, IMockDataOverride> _overrides = new();
    private readonly Dictionary<string, Func<Faker, Type, object?>> _aliases = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Initializes a new instance of the <see cref="MockDataRegistry"/> class.
    /// </summary>
    /// <param name="convention">
    /// Optional custom convention implementation.
    /// </param>
    public MockDataRegistry(IMockDataConvention? convention = null)
    {
        Convention = convention ?? new DefaultMockDataConvention();
    }

    /// <summary>
    /// Gets the active convention implementation.
    /// </summary>
    public IMockDataConvention Convention { get; private set; }

    /// <summary>
    /// Registers a custom convention implementation.
    /// </summary>
    /// <param name="convention">
    /// Convention instance.
    /// </param>
    public void SetConvention(IMockDataConvention convention)
    {
        Convention = convention ?? throw new ArgumentNullException(nameof(convention));
    }

    /// <summary>
    /// Registers aliases from a provider. New entries override existing keys.
    /// </summary>
    /// <param name="provider">
    /// Alias provider instance.
    /// </param>
    public void RegisterAliasProvider(IAliasProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);

        foreach (var (key, value) in provider.GetAliases())
        {
            _aliases[key] = value;
        }
    }

    /// <summary>
    /// Registers a custom model override.
    /// </summary>
    /// <param name="mockOverride">
    /// Override instance.
    /// </param>
    public void RegisterOverride(IMockDataOverride mockOverride)
    {
        ArgumentNullException.ThrowIfNull(mockOverride);
        _overrides[mockOverride.TargetType] = mockOverride;
    }

    /// <summary>
    /// Registers all discoverable overrides from the supplied assembly.
    /// </summary>
    /// <param name="assembly">
    /// Assembly to scan.
    /// </param>
    public void RegisterOverridesFromAssembly(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        IEnumerable<Type> types;
        try
        {
            types = assembly.GetTypes();
        } catch (ReflectionTypeLoadException ex)
        {
            types = ex.Types.Where(x => x != null)!;
        }

        foreach (var type in types)
        {
            if (type is null || type.IsAbstract || !typeof(IMockDataOverride).IsAssignableFrom(type))
            {
                continue;
            }

            if (Activator.CreateInstance(type) is IMockDataOverride instance)
            {
                RegisterOverride(instance);
            }
        }
    }

    /// <summary>
    /// Tries to resolve a registered override for the requested type.
    /// </summary>
    /// <param name="type">
    /// Model type.
    /// </param>
    /// <param name="mockOverride">
    /// Resolved override when found.
    /// </param>
    /// <returns>
    /// True when a matching override is found.
    /// </returns>
    public bool TryGetOverride(Type type, out IMockDataOverride? mockOverride)
    {
        return _overrides.TryGetValue(type, out mockOverride);
    }

    /// <summary>
    /// Tries to resolve an alias generator by alias key.
    /// </summary>
    /// <param name="alias">
    /// Alias key.
    /// </param>
    /// <param name="generator">
    /// Resolved generator when found.
    /// </param>
    /// <returns>
    /// True when a generator is found.
    /// </returns>
    public bool TryGetAliasGenerator(string alias, out Func<Faker, Type, object?>? generator)
    {
        return _aliases.TryGetValue(alias, out generator);
    }

    /// <summary>
    /// Creates a registry initialized with default framework aliases and convention behavior.
    /// </summary>
    /// <returns>
    /// A configured registry instance.
    /// </returns>
    public static MockDataRegistry CreateDefault()
    {
        var registry = new MockDataRegistry();
        registry.RegisterAliasProvider(new DefaultAliasProvider());
        return registry;
    }
}
