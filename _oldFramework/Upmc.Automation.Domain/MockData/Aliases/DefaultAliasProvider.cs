#nullable enable
namespace Upmc.Automation.Domain.MockData.Aliases;

using Abstractions;

/// <summary>
/// Provides default framework aliases for common property names and data types.
/// </summary>
public sealed class DefaultAliasProvider : IAliasProvider
{
    /// <summary>
    /// Gets alias generator mappings.
    /// </summary>
    /// <returns>
    /// A read-only dictionary where each key is an alias and each value is a generator delegate.
    /// </returns>
    public IReadOnlyDictionary<string, Func<Faker, Type, object?>> GetAliases()
    {
        return new Dictionary<string, Func<Faker, Type, object?>>(StringComparer.OrdinalIgnoreCase)
        {
            { Alias.Address.BuildingNumber, (faker, _) => faker.Address.BuildingNumber() },
            { Alias.Address.City, (faker, _) => faker.Address.City() },
            { Alias.Address.Country, (faker, _) => faker.Address.Country() },
            { Alias.Address.State, (faker, _) => faker.Address.State() },
            { Alias.Address.StreetAddress, (faker, _) => faker.Address.StreetAddress() },
            { Alias.Address.ZipCode, (faker, _) => faker.Address.ZipCode() },

            { Alias.Contact.Email, (faker, _) => faker.Internet.Email() },
            { Alias.Contact.Website, (faker, _) => faker.Internet.Url() },
            { Alias.Contact.PhoneNumber, (faker, _) => faker.Phone.PhoneNumber() },

            { Alias.DateTime.CreatedDate, (faker, _) => faker.Date.Past() },
            { Alias.DateTime.ModifiedDate, (faker, _) => faker.Date.Recent() },
            { Alias.DateTime.BirthDate, (faker, _) => faker.Person.DateOfBirth },
            { Alias.DateTime.FutureDate, (faker, _) => faker.Date.Future() },
            { Alias.DateTime.PastDate, (faker, _) => faker.Date.Past() },

            { Alias.Company.CompanyName, (faker, _) => faker.Company.CompanyName() },
            { Alias.Company.JobTitle, (faker, _) => faker.Name.JobTitle() },

            { Alias.Person.FirstName, (faker, _) => faker.Person.FirstName },
            { Alias.Person.LastName, (faker, _) => faker.Person.LastName },
            { Alias.Person.FullName, (faker, _) => faker.Person.FullName },

            { Alias.Generic.Id, (faker, targetType) => GenerateId(faker, targetType) },
            { Alias.Generic.Name, (faker, _) => faker.Lorem.Word() },
            { Alias.Generic.Description, (faker, _) => faker.Lorem.Sentence() },
            { Alias.Generic.Url, (faker, _) => faker.Internet.Url() },
            { Alias.Generic.UserName, (faker, _) => faker.Internet.UserName() },
        };
    }

    /// <summary>
    /// Generates a numeric identifier compatible with the target property type.
    /// </summary>
    /// <param name="faker">
    /// Faker instance.
    /// </param>
    /// <param name="targetType">
    /// Property type being generated.
    /// </param>
    /// <returns>
    /// A generated identifier value.
    /// </returns>
    private static object GenerateId(Faker faker, Type targetType)
    {
        if (targetType == typeof(long) || targetType == typeof(long?))
        {
            return faker.Random.Long(1, int.MaxValue);
        }

        return faker.Random.Int(1, int.MaxValue);
    }
}
