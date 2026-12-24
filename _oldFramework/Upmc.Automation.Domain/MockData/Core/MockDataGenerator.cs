#nullable enable
namespace Upmc.Automation.Domain.MockData.Core;

using Configuration;

/// <summary>
/// Generates model instances using registered overrides, aliases, and conventions.
/// </summary>
public sealed class MockDataGenerator
{
    /// <summary>
    /// Initializes a new instance of the <see cref="MockDataGenerator"/> class.
    /// </summary>
    /// <param name="registry">
    /// Optional registry to use for generation.
    /// </param>
    public MockDataGenerator(MockDataRegistry? registry = null)
    {
        Registry = registry ?? MockDataRegistry.CreateDefault();
    }

    /// <summary>
    /// Gets the active registry.
    /// </summary>
    public MockDataRegistry Registry { get; }

    /// <summary>
    /// Generates a single model instance.
    /// </summary>
    /// <typeparam name="T">
    /// Model type.
    /// </typeparam>
    /// <param name="configureOptions">
    /// Optional options configuration callback.
    /// </param>
    /// <returns>
    /// A generated model instance.
    /// </returns>
    public T Generate<T>(Action<MockDataOptions>? configureOptions = null) where T : new()
    {
        var options = BuildOptions(configureOptions);
        var context = new MockDataGenerationContext(options, Registry);
        return (T)Generate(typeof(T), context);
    }

    /// <summary>
    /// Generates multiple model instances.
    /// </summary>
    /// <typeparam name="T">
    /// Model type.
    /// </typeparam>
    /// <param name="count">
    /// Number of items to generate.
    /// </param>
    /// <param name="configureOptions">
    /// Optional options configuration callback.
    /// </param>
    /// <returns>
    /// A read-only list of generated models.
    /// </returns>
    public IReadOnlyList<T> GenerateMany<T>(int count, Action<MockDataOptions>? configureOptions = null) where T : new()
    {
        if (count < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "Count must be greater than or equal to zero.");
        }

        var options = BuildOptions(configureOptions);
        var results = new List<T>(count);

        for (var index = 0; index < count; index++)
        {
            var runOptions = options.Clone();
            if (runOptions.Seed.HasValue)
            {
                runOptions.Seed += index;
            }

            var context = new MockDataGenerationContext(runOptions, Registry);
            results.Add((T)Generate(typeof(T), context));
        }

        return results;
    }

    /// <summary>
    /// Generates an object by type using registered behavior.
    /// </summary>
    /// <param name="type">
    /// Target type to generate.
    /// </param>
    /// <param name="context">
    /// Current generation context.
    /// </param>
    /// <returns>
    /// A generated object instance.
    /// </returns>
    public object Generate(Type type, MockDataGenerationContext context)
    {
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(context);

        if (Registry.TryGetOverride(type, out var mockOverride) && mockOverride != null)
        {
            return mockOverride.Generate(CreateFaker(context), context);
        }

        var nonNullableType = Nullable.GetUnderlyingType(type) ?? type;

        if (TryGenerateSimpleType(nonNullableType, CreateFaker(context), out var simpleValue))
        {
            return simpleValue!;
        }

        if (typeof(IEnumerable).IsAssignableFrom(nonNullableType) && nonNullableType != typeof(string))
        {
            return GenerateCollection(nonNullableType, context);
        }

        if (nonNullableType.IsAbstract || nonNullableType.IsInterface)
        {
            throw new InvalidOperationException($"Cannot generate type '{nonNullableType.FullName}' without a registered override.");
        }

        if (Activator.CreateInstance(nonNullableType) is not { } instance)
        {
            throw new InvalidOperationException($"Unable to create an instance of type '{nonNullableType.FullName}'.");
        }

        PopulateProperties(instance, context);
        return instance;
    }

    private static MockDataOptions BuildOptions(Action<MockDataOptions>? configureOptions)
    {
        var options = new MockDataOptions();
        configureOptions?.Invoke(options);

        if (options.MaxDepth < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options.MaxDepth), "MaxDepth must be greater than or equal to zero.");
        }

        if (options.MinCollectionSize < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(options.MinCollectionSize), "MinCollectionSize must be greater than or equal to zero.");
        }

        if (options.MaxCollectionSize < options.MinCollectionSize)
        {
            throw new ArgumentOutOfRangeException(nameof(options.MaxCollectionSize), "MaxCollectionSize must be greater than or equal to MinCollectionSize.");
        }

        if (options.NullableProbability < 0 || options.NullableProbability > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(options.NullableProbability), "NullableProbability must be between 0 and 1.");
        }

        return options;
    }

    private static Faker CreateFaker(MockDataGenerationContext context)
    {
        var faker = new Faker();

        if (context.Options.Seed.HasValue)
        {
            faker.Random = new Randomizer(context.Options.Seed.Value + context.Depth);
        }

        return faker;
    }

    private void PopulateProperties(object instance, MockDataGenerationContext context)
    {
        var properties = instance.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(x => x.CanWrite && x.SetMethod?.IsPublic == true);

        var faker = CreateFaker(context);

        foreach (var property in properties)
        {
            if (IsNullableProperty(property) && faker.Random.Bool((float)context.Options.NullableProbability))
            {
                property.SetValue(instance, null);
                continue;
            }

            var value = GeneratePropertyValue(property, faker, context);
            if (value != null)
            {
                property.SetValue(instance, value);
            }
        }
    }

    private object? GeneratePropertyValue(PropertyInfo property, Faker faker, MockDataGenerationContext context)
    {
        var alias = Registry.Convention.ResolveAlias(property);
        var propertyType = property.PropertyType;

        if (!string.IsNullOrWhiteSpace(alias) &&
            Registry.TryGetAliasGenerator(alias, out var generator) &&
            generator != null)
        {
            return ConvertValue(generator(faker, propertyType), propertyType);
        }

        var fallback = Registry.Convention.GenerateFallback(property, faker, context);
        if (fallback != null)
        {
            return ConvertValue(fallback, propertyType);
        }

        var nonNullableType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        if (typeof(IEnumerable).IsAssignableFrom(nonNullableType) && nonNullableType != typeof(string))
        {
            return GenerateCollection(nonNullableType, context.CreateChild());
        }

        if (!context.CanRecurse || nonNullableType.IsAbstract || nonNullableType.IsInterface)
        {
            return null;
        }

        return Generate(nonNullableType, context.CreateChild());
    }

    private object GenerateCollection(Type collectionType, MockDataGenerationContext context)
    {
        var faker = CreateFaker(context);
        var count = faker.Random.Int(context.Options.MinCollectionSize, context.Options.MaxCollectionSize);

        if (collectionType.IsArray)
        {
            var elementType = collectionType.GetElementType() ?? typeof(object);
            var array = Array.CreateInstance(elementType, count);

            for (var index = 0; index < count; index++)
            {
                var value = GenerateCollectionItem(elementType, context.CreateChild());
                array.SetValue(value, index);
            }

            return array;
        }

        var genericArguments = collectionType.GetGenericArguments();
        var itemType = genericArguments.Length == 1 ? genericArguments[0] : typeof(object);
        var listType = typeof(List<>).MakeGenericType(itemType);
        var list = (IList)Activator.CreateInstance(listType)!;

        for (var index = 0; index < count; index++)
        {
            list.Add(GenerateCollectionItem(itemType, context.CreateChild()));
        }

        if (collectionType.IsAssignableFrom(listType) || collectionType.IsGenericType && collectionType.GetGenericTypeDefinition() == typeof(IReadOnlyList<>))
        {
            return list;
        }

        return list;
    }

    private object? GenerateCollectionItem(Type itemType, MockDataGenerationContext context)
    {
        var faker = CreateFaker(context);

        if (TryGenerateSimpleType(itemType, faker, out var simpleValue))
        {
            return simpleValue;
        }

        if (!context.CanRecurse)
        {
            return null;
        }

        return Generate(itemType, context.CreateChild());
    }

    private static bool TryGenerateSimpleType(Type type, Faker faker, out object? value)
    {
        if (type == typeof(string))
        {
            value = faker.Lorem.Word();
            return true;
        }

        if (type == typeof(int))
        {
            value = faker.Random.Int(1, 9999);
            return true;
        }

        if (type == typeof(long))
        {
            value = faker.Random.Long(1, int.MaxValue);
            return true;
        }

        if (type == typeof(short))
        {
            value = faker.Random.Short(1);
            return true;
        }

        if (type == typeof(decimal))
        {
            value = faker.Random.Decimal(0.01m, 10000m);
            return true;
        }

        if (type == typeof(double))
        {
            value = faker.Random.Double(0, 10000);
            return true;
        }

        if (type == typeof(float))
        {
            value = faker.Random.Float(0, 10000);
            return true;
        }

        if (type == typeof(bool))
        {
            value = faker.Random.Bool();
            return true;
        }

        if (type == typeof(DateTime))
        {
            value = faker.Date.Recent();
            return true;
        }

        if (type == typeof(DateOnly))
        {
            value = DateOnly.FromDateTime(faker.Date.Past());
            return true;
        }

        if (type == typeof(TimeOnly))
        {
            value = TimeOnly.FromDateTime(faker.Date.Recent());
            return true;
        }

        if (type == typeof(Guid))
        {
            value = Guid.NewGuid();
            return true;
        }

        if (type == typeof(Uri))
        {
            value = new Uri(faker.Internet.Url());
            return true;
        }

        if (type.IsEnum)
        {
            var values = Enum.GetValues(type);
            value = values.GetValue(faker.Random.Int(0, values.Length - 1));
            return true;
        }

        value = null;
        return false;
    }

    private static bool IsNullableProperty(PropertyInfo property)
    {
        return !property.PropertyType.IsValueType || Nullable.GetUnderlyingType(property.PropertyType) != null;
    }

    private static object? ConvertValue(object? value, Type propertyType)
    {
        if (value == null)
        {
            return null;
        }

        var targetType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

        if (targetType.IsInstanceOfType(value))
        {
            return value;
        }

        if (targetType.IsEnum)
        {
            return value is string stringValue
                ? Enum.Parse(targetType, stringValue)
                : Enum.ToObject(targetType, value);
        }

        if (targetType == typeof(Guid) && value is string guidString)
        {
            return Guid.Parse(guidString);
        }

        if (targetType == typeof(Uri) && value is string uriString)
        {
            return new Uri(uriString);
        }

        return Convert.ChangeType(value, targetType, CultureInfo.InvariantCulture);
    }
}
