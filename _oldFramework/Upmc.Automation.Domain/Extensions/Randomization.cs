#nullable enable
using System.Security.Cryptography;

namespace Upmc.Automation.Domain.Extensions;

using Gender = Name.Gender;

/// <summary>
/// Provides randomization utilities for generating random strings, numbers, names, and other values.
/// </summary>
public static class Randomization
{
    /// <param name="collection">The collection to pick from.</param>
    extension(IEnumerable<string> collection)
    {
        /// <summary>
        /// Picks a random string value from the specified collection.
        /// </summary>
        /// <returns>A random string value from the collection.</returns>
        public string PickRandomValue()
        {
            var list = collection.ToList();
            return list[RandomInstance.Next(list.Count)];
        }

        /// <summary>
        /// Picks a random collection of string values from the specified collection.
        /// </summary>
        /// <param name="takeThisMany">The number of items to take.</param>
        /// <returns>A list of random string values.</returns>
        public List<string> PickRandomValues(int takeThisMany) => [.. collection
            .OrderByDescending(_ => RandomInstance.Next())
            .Take(takeThisMany)];
    }

    /// <summary>
    /// Generates a string of random printable ASCII characters.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random ASCII character string.</returns>
    public static string GenerateRandomAsciiCharacterString(int length = 24)
    {
        const string chars = "!#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|";
        var list = Enumerable.Repeat(chars, length).Select(s => s[RandomInstance.Next(s.Length)]).ToArray();

        return new string(list);
    }

    /// <summary>
    /// Generates a string of random ASCII control characters between character 0 and 31.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random ASCII control character string.</returns>
    public static string GenerateRandomAsciiControlCharacterString(int length = 32)
    {
        const int characterStart = 0; // ascii character code from which generation should start
        const int characterEnd = 31; // ascii character code to which the generation should end
        var builder = new StringBuilder();

        // iterate, get random int between 'characterStart' and 'characterEnd', then
        // convert it to (char), append to StringBuilder
        for (var i = 0; i < length; i++)
        {
            builder.Append((char)(RandomInstance.Next(characterStart, characterEnd + 1) % 255));
        }

        return builder.ToString();
    }

    /// <summary>
    /// Generates a random email address.
    /// </summary>
    /// <param name="gender">Optional gender for name generation.</param>
    /// <param name="firstName">Optional first name.</param>
    /// <param name="lastName">Optional last name.</param>
    /// <param name="separator">Separator between names.</param>
    /// <param name="domain">Email domain.</param>
    /// <param name="lastNameFirst">Whether to use last name first.</param>
    /// <returns>A random email address.</returns>
    public static string GenerateRandomEmailAddress(
        Gender? gender = null,
        string? firstName = null,
        string? lastName = null,
        string? separator = null,
        string? domain = null,
        bool lastNameFirst = true)
    {
        var rndNames = new RandomNames();

        domain ??= RandomDomainName();
        gender ??= EnumHelpers.RandomEnum<Gender>();
        firstName ??= rndNames.GetFirstName(gender);
        lastName ??= rndNames.GetLastName(gender);
        separator ??= "_";
        return lastNameFirst
            ? $"{lastName}{separator}{firstName}@{domain}".Replace("'", "")
            : $"{firstName}{separator}{lastName}@{domain}".Replace("'", "");
    }

    /// <summary>
    /// Generates a random email address of the specified length.
    /// </summary>
    /// <param name="numChars">Number of characters in the local part.</param>
    /// <param name="domain">Email domain.</param>
    /// <returns>A random email address.</returns>
    public static string GenerateRandomEmailAddressOfLength(int numChars, string? domain = null)
    {
        var localPart = GetRandomAlphaNumericString(numChars);
        domain ??= RandomDomainName();

        return $"{localPart}@{domain}";
    }

    /// <summary>
    /// Generates a random first name based on gender.
    /// </summary>
    /// <param name="gender">Optional gender for name generation.</param>
    /// <returns>A random first name.</returns>
    public static string GenerateRandomFirstName(Gender? gender = null) => new RandomNames().GetFirstName(gender);

    /// <summary>
    /// Generates a random last name based on gender.
    /// </summary>
    /// <returns>A random last name.</returns>
    public static string GenerateRandomLastName() => new RandomNames().GetLastName();

    /// <summary>
    /// Generates a non-ASCII character string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random non-ASCII character string.</returns>
    public static string GenerateRandomNonAsciiCharacterString(int length = 24)
    {
        const string chars = "¡¢£¤¥¦§¨©ª«¬­®¯°±²³´µ¶·¸¹º»¼½¾¿ÀÁÂÃÄÅÆÇÈÉÊËÌÍÎÏÐÑÒÓÔÕÖ×ØÙÚÛÜÝÞßàáâãäåæçèéêëìíîïðñòóôõö÷øùúûüýþÿ";
        var list = Enumerable.Repeat(chars, length).Select(s => s[RandomInstance.Next(s.Length)]).ToArray();

        return new string(list);
    }

    /// <summary>
    /// Generates a random numeric string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random numeric string.</returns>
    public static string GetRandomNumericString(int length)
    {
        const string allowedChars = "0123456789";
        return GetRandomString(allowedChars, length);
    }

    /// <summary>
    /// Generates a random password of the specified length.
    /// </summary>
    /// <param name="length">The length of the password.</param>
    /// <returns>A random password string.</returns>
    public static string GenerateRandomPassword(int length = 16)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()_+";
        return new string(Enumerable.Repeat(chars, length).Select(s => s[RandomInstance.Next(s.Length)]).ToArray());
    }

    /// <summary>
    /// Generates a random full name.
    /// </summary>
    /// <param name="gender">Optional gender for name generation.</param>
    /// <param name="middle">Optional middle name length.</param>
    /// <param name="isInitial">Whether to use initials for middle name.</param>
    /// <returns>A random full name.</returns>
    public static string GenerateRandomUserName(
        Gender? gender = null,
        int? middle = null,
        bool isInitial = false) => new RandomNames().GetRandomFullName(gender, middle, isInitial);

    /// <summary>
    /// Generates a string of unsafe characters of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A string of unsafe characters.</returns>
    public static string GenerateUnsafeCharacterString(int length = 24)
    {
        const string chars = "\"<>%{}|\\^`";
        var list = Enumerable.Repeat(chars, length).Select(s => s[RandomInstance.Next(s.Length)]).ToArray();

        return new string(list);
    }

    /// <summary>
    /// Gets a new instance of the Bogus Faker library.
    /// </summary>
    /// <returns>A Faker instance.</returns>
    public static Faker GetFaker() => FakerInstance;

    /// <summary>
    /// Gets a new instance of the Random class.
    /// </summary>
    /// <returns>A Random instance.</returns>
    public static Random GetRandom() => RandomInstance;

    /// <summary>
    /// Generates a random alphanumeric string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <returns>A random alphanumeric string.</returns>
    public static string GetRandomAlphaNumericString(int length)
    {
        const string allowedChars = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        return GetRandomString(allowedChars, length);
    }

    /// <summary>
    /// Generates a random boolean value.
    /// </summary>
    /// <returns>A random boolean value.</returns>
    public static bool GetRandomBool() => RandomInstance.Next(2).Equals(1);

    /// <summary>
    /// Generates a random decimal value.
    /// </summary>
    /// <returns>A random decimal value.</returns>
    public static decimal GetRandomDecimal()
    {
        var scale = (byte)RandomInstance.Next(29);
        var sign = RandomInstance.Next(2) == 1;
        return new decimal(RandomInstance.Next(), RandomInstance.Next(), RandomInstance.Next(), sign, scale);
    }

    /// <summary>
    /// Generates a random integer value between the specified bounds.
    /// </summary>
    /// <param name="minNumber">Minimum value.</param>
    /// <param name="maxNumber">Maximum value.</param>
    /// <returns>A random integer value.</returns>
    public static int GetRandomInt(int minNumber, int maxNumber) => RandomInstance.Next(minNumber, maxNumber);

    /// <summary>
    /// Generates a random integer value within the specified range using cryptography.
    /// </summary>
    /// <param name="lowerBound">Lower bound.</param>
    /// <param name="upperBound">Upper bound.</param>
    /// <returns>A random integer value.</returns>
    public static int GetRandomIntWithinRange(int lowerBound, int upperBound)
    {
        RandomNumberGenerator.Create();
        return RandomNumberGenerator.GetInt32(lowerBound, upperBound);
    }

    /// <summary>
    /// Generates a random string value of random length between the specified bounds.
    /// </summary>
    /// <param name="minLength">Minimum length.</param>
    /// <param name="maxLength">Maximum length.</param>
    /// <returns>A random string value.</returns>
    public static string GetRandomString(int minLength = 10, int maxLength = 30)
    {
        const string chars = "!\"#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[\\]^_`abcdefghijklmnopqrstuvwxyz{|";
        var length = RandomInstance.Next(minLength, maxLength);
        var list = Enumerable.Repeat(chars, length).Select(s => s[RandomInstance.Next(s.Length)]).ToArray();

        return new string(list);
    }

    /// <summary>
    /// Generates a random boolean value using RandomEx.
    /// </summary>
    /// <returns>A random boolean value.</returns>
    public static bool NextBool() => new RandomEx().NextBoolean();

    /// <summary>
    /// Generates a random double value between the specified bounds and rounds to the given precision.
    /// </summary>
    /// <param name="min">Minimum value.</param>
    /// <param name="max">Maximum value.</param>
    /// <param name="precision">Number of decimal places.</param>
    /// <returns>A random double value.</returns>
    public static double NextDouble(double min, double max, int precision = 1)
    {
        var value = RandomInstance.NextDouble() * (max - min) + min;
        return Math.Round(value, precision);
    }

    /// <summary>
    /// Generates a random float value between the specified bounds and rounds to the given precision.
    /// </summary>
    /// <param name="min">Minimum value.</param>
    /// <param name="max">Maximum value.</param>
    /// <param name="precision">Number of decimal places.</param>
    /// <returns>A random float value.</returns>
    public static float NextFloat(double min, double max, int precision = 1)
    {
        var value = RandomInstance.NextDouble() * (max - min) + min;
        return (float)Math.Round(value, precision);
    }

    /// <summary>
    /// Generates a random 32-bit integer value.
    /// </summary>
    /// <returns>A random 32-bit integer value.</returns>
    public static int NextInt32()
    {
        var firstBits = RandomInstance.Next(0, 1 << 4) << 28;
        var lastBits = RandomInstance.Next(0, 1 << 28);
        return firstBits | lastBits;
    }

    /// <summary>
    /// Picks a random item from the specified collection.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="collection">The collection to pick from.</param>
    /// <returns>A random item from the collection.</returns>
    public static T PickRandom<T>(this IEnumerable<T> collection) => TakeRandomItemFromList(collection);

    /// <summary>
    /// Picks a random item from the specified collection, excluding items in the excluded collection.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="collection">The collection to pick from.</param>
    /// <param name="exclude">The collection of items to exclude.</param>
    /// <returns>A random item from the collection.</returns>
    public static T PickRandom<T>(this IEnumerable<T> collection, IEnumerable<T> exclude)
    {
        return TakeRandomItemFromList(collection.Except(exclude));
    }

    /// <summary>
    /// Picks a random or default item from the specified collection.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="collection">The collection to pick from.</param>
    /// <returns>A random or default item from the collection.</returns>
    public static T PickRandomOrDefault<T>(this IEnumerable<T> collection) => TakeRandomOrDefaultItemFromList(collection);

    /// <summary>
    /// Generates a random double value between a lower and upper boundary.
    /// </summary>
    /// <param name="minValue">Minimum value.</param>
    /// <param name="maxValue">Maximum value.</param>
    /// <returns>A random double value.</returns>
    public static double RandomDoubleBetween(double minValue = .015, double maxValue = .180)
    {
        var next = RandomInstance.NextDouble();
        return next * Math.Abs(maxValue - minValue) + minValue;
    }

    /// <summary>
    /// Gets a random domain name using the Faker library.
    /// </summary>
    /// <returns>A random domain name.</returns>
    public static string RandomDomainName() => GetFaker().Internet.DomainName();

    /// <summary>
    /// Generates a random double value between a lower and upper boundary and rounds to the specified precision.
    /// </summary>
    /// <param name="minValue">Minimum value.</param>
    /// <param name="maxValue">Maximum value.</param>
    /// <param name="precision">Number of decimal places.</param>
    /// <returns>A random double value.</returns>
    public static double RandomDoubleToNthPlace(double minValue = .015, double maxValue = .180, int precision = 2)
    {
        var next = RandomInstance.NextDouble();
        var value = next * Math.Abs(maxValue - minValue) + minValue;
        return Math.Round(value, precision);
    }

    /// <summary>
    /// Generates a random string of the specified length.
    /// </summary>
    /// <param name="length">The length of the string to generate.</param>
    /// <param name="lowerCase">Whether to use lowercase characters.</param>
    /// <returns>A random string.</returns>
    public static string RandomString(int length, bool lowerCase)
    {
        var builder = new StringBuilder();

        for (var i = 1; i < length + 1; i++)
        {
            var ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * RandomInstance.NextDouble() + 65)));
            builder.Append(ch);
        }

        return lowerCase ? builder.ToString().ToLower() : builder.ToString();
    }

    /// <summary>
    /// Takes a random number of items from the specified collection.
    /// </summary>
    /// <typeparam name="T">The type of items in the collection.</typeparam>
    /// <param name="collection">The collection to take from.</param>
    /// <param name="takeThisMany">The number of items to take.</param>
    /// <returns>A collection of random items.</returns>
    public static IEnumerable<T> TakeRandomListItems<T>(this IEnumerable<T> collection, int takeThisMany)
    {
        return collection
            .OrderBy(_ => RandomInstance.Next())
            .Take(takeThisMany);
    }

    private static Faker FakerInstance => new();

    private static string GetRandomString(
        string allowedChars,
        int length)
    {
        var list = Enumerable.Repeat(allowedChars, length).Select(s => s[RandomInstance.Next(s.Length)]).ToArray();

        return new string(list);
    }

    private static readonly Random RandomInstance = ThreadLocalRandom.Instance;

    private static IEnumerable<T> ShuffleItems<T>(
        this IEnumerable<T> items) => items.OrderBy(_ => Guid.NewGuid());

    private static T TakeRandomItemFromList<T>(this IEnumerable<T> items) => items.ShuffleItems().First();

    private static T TakeRandomOrDefaultItemFromList<T>(this IEnumerable<T> items)
    {
        var list = items.ToList();
        return (list.IsNotEmpty() ? list.ShuffleItems().First() : list.FirstOrDefault())!;
    }
}