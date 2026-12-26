using Softly.Logging;
using Xunit.Abstractions;

namespace Softly.Automation.XUnit;

/// <summary>
/// The base class for xUnit v2 tests. It gives each test its own Softly log, and fails the test at the end when an assertion failed.
/// </summary>
/// <remarks>Inherit it in a test class, or in an abstract class of your own that adds shared setup for a team.</remarks>
public abstract class SoftlyTest : Softly.XUnit.SoftlyXUnitTest
{
    /// <summary>Creates a test with an xUnit output helper and optional assertion options.</summary>
    /// <param name="output">The output helper provided by xUnit.</param>
    /// <param name="assertionOptions">Optional Softly assertion options.</param>
    protected SoftlyTest(ITestOutputHelper output, AssertionOptions? assertionOptions = null)
        : base(output, assertionOptions)
    {
    }
}
