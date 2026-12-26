using Softly.Logging;
using Xunit.Abstractions;

namespace Softly.Automation.XUnit;

/// <summary>Provides the Softly per-test lifecycle for xUnit v2 automation tests.</summary>
public abstract class AutomationXUnitTests : Softly.XUnit.SoftlyXUnitTest
{
    /// <summary>Creates a test with an xUnit output helper and optional assertion options.</summary>
    /// <param name="output">The output helper provided by xUnit.</param>
    /// <param name="assertionOptions">Optional Softly assertion options.</param>
    protected AutomationXUnitTests(ITestOutputHelper output, AssertionOptions? assertionOptions = null)
        : base(output, assertionOptions)
    {
    }
}
