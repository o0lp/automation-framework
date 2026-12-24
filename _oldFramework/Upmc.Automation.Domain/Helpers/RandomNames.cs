using Gender = Bogus.DataSets.Name.Gender;

namespace Upmc.Automation.Domain.Helpers;

/// <summary>
/// random name generator methods
/// </summary>
public class RandomNames
{
    /// <summary>
    /// Get a random list of names and surnames
    /// </summary>
    /// <param name="number"></param>
    /// <param name="gender"></param>
    /// <returns><see cref="IList"/> collection of string</returns>
    public IList<string> GenerateRandomListOfNames(int number = 10, Gender? gender = null)
    {
        var names = new List<string>();

        for (var i = 0; i < number; i++)
        {
            gender ??= EnumHelpers.RandomEnum<Gender>();
            names.Add(GetRandomFirstAndLastName(gender));
        }

        return names;
    }

    /// <summary>
    /// Gets a first name.
    /// </summary>
    /// <param name="gender"></param>
    /// <returns><see cref="string"/></returns>
    public string GetFirstName(Gender? gender = null) => GetFirst(gender);

    /// <summary>
    /// Get a last name
    /// </summary>
    /// <returns><see cref="string"/></returns>
    public string GetLastName(Gender? gender = null) => GetLast(gender);

    /// <summary>
    /// Use randomization to generate a random full name to include one or more
    /// middle name(s) or simply a middle initial
    /// </summary>
    /// <param name="gender"></param>
    /// <param name="middle"></param>
    /// <param name="isInitial"></param>
    /// <returns><see cref="string"/></returns>
    public string GetRandomFullName(
        Gender? gender = null,
        int? middle = null,
        bool isInitial = false) => GetFullName(gender, middle, isInitial);

    /// <summary>
    /// gets a random name with first and last name
    /// </summary>
    /// <param name="gender"></param>
    /// <returns></returns>
    public string GetRandomName(Gender? gender = null)
    {
        gender ??= EnumHelpers.RandomEnum<Gender>();
        return GetRandomFirstAndLastName(gender);
    }

    /// <summary>Generates a list of random names</summary>
    /// <param name="count">The count of names to be generated</param>
    /// <param name="maxMiddleNames">The maximum count of middle names</param>
    /// <param name="gender">The sex of the names, if null sex is randomized</param>
    /// <param name="useInitials">Should the middle names have initials, if null this will be randomized</param>
    /// <returns>List of strings of names</returns>
    public IList<string> RandomListOfFullNames(int count = 2, int maxMiddleNames = 1, Gender? gender = null, bool useInitials = false)
    {
        var names = new List<string>();

        for (var i = 0; i < count; i++)
        {
            names.Add(true switch
            {
                { } when gender is not null && useInitials => GetRandomFullName(gender, maxMiddleNames, true),
                { } when gender is not null => GetRandomFullName(gender, maxMiddleNames),
                _ => GetRandomFullName(EnumHelpers.RandomEnum<Gender>(), maxMiddleNames, useInitials)
            });
        }

        return names;
    }

    private static readonly Faker FakerLib = Randomization.GetFaker();
    private static readonly Random RandomInstance = ThreadLocalRandom.Instance;

    private static string GetFirst(Gender? gender = null) => FakerLib.Name.FirstName(gender);

    private static string GetFullName(Gender? gender = null, int? middle = null, bool isInitial = false)
    {
        // determines if we should select a name from male or female, and randomly picks
        gender ??= EnumHelpers.RandomEnum<Gender>();
        var first = GetFirst(gender);
        var last = GetLast(gender);
        var names = new StringBuilder().Append($"{first} "); // put a space after our names;
        var middles = new List<string>();

        for (var i = 0; i < middle; i++)
        {
            if (isInitial)
            {
                // randomly select an uppercase letter to use as the initial and appends a dot
                middles.Add("ABCDEFGHIJKLMNOPQRSTUVWXYZ"[RandomInstance.Next(0, 25)] + ".");
            } else
            {
                // randomly select middle names that fits with the sex of the person
                middles.Add(GetFirst(gender));
            }
        }

        middles.ForEach(m => names.Append($"{m} "));
        return names.Append(last).ToString();
    }

    private static string GetLast(Gender? gender = null) => FakerLib.Name.LastName(gender);

    private static string GetRandomFirstAndLastName(Gender? gender = null)
    {
        // determines if we should select a name from male or female, and randomly picks
        gender ??= EnumHelpers.RandomEnum<Gender>();
        var first = GetFirst(gender.Value);
        var last = GetLast(); // gets the last name

        return $"{first} {last}";
    }
}