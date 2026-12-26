using Softly.Logging;
using Xunit.Abstractions;

namespace Softly.Automation.XUnit;

/// <summary>Provides the Softly per-test lifecycle for xUnit v2 automation tests. New code can use the shorter <see cref="SoftlyTest"/>.</summary>
public abstract class AutomationXUnitTests : SoftlyTest
{
    /// <summary>Creates a test with an xUnit output helper and optional assertion options.</summary>
    /// <param name="output">The output helper provided by xUnit.</param>
    /// <param name="assertionOptions">Optional Softly assertion options.</param>
    protected AutomationXUnitTests(ITestOutputHelper output, AssertionOptions? assertionOptions = null)
        : base(output, assertionOptions)
    {
    }
}
