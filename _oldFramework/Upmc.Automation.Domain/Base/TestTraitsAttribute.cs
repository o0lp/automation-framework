using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Domain.Base;

/// <summary>
/// Custom TestCategory attribute for categorizing test cases based on traits or custom category names.
/// Supports both enum-based and string-based categories for flexibility and consistency.
/// </summary>
public class TestCategoryAttribute : TestCategoryBaseAttribute
{
    private readonly IList<string> _categories;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestCategoryAttribute"/> class using predefined <see cref="TestTrait"/> enum values.
    /// </summary>
    /// <param name="traits">An array of <see cref="TestTrait"/> values to use as test categories.</param>
    public TestCategoryAttribute(params TestTrait[] traits)
    {
        _categories = [.. traits.Select(c => Enum.GetName(typeof(TestTrait), c)!)];
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TestCategoryAttribute"/> class using custom category names.
    /// </summary>
    /// <param name="customCategories">An array of custom category names to use as test categories.</param>
    public TestCategoryAttribute(params string[] customCategories)
    {
        _categories = [.. customCategories];
    }

    /// <summary>
    /// Gets the list of test categories associated with this attribute instance.
    /// </summary>
    public override IList<string> TestCategories => _categories;
}

/// <summary>
/// Generic TestCategory attribute for categorizing test cases using any enum type.
/// Allows consumers to use their own custom test trait enums.
/// </summary>
/// <typeparam name="TEnum">The enum type to use for test categories. Must be an enum.</typeparam>
public class TestCategoryAttribute<TEnum>(params TEnum[] traits) : TestCategoryBaseAttribute where TEnum : struct, Enum
{
    /// <summary>
    /// Gets the list of test categories associated with this attribute instance.
    /// </summary>
    public override IList<string> TestCategories => [.. traits.Select(Enum.GetName)];
}