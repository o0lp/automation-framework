using Softly.Logging;
using Xunit;

namespace Softly.Automation.XUnit.V3;

/// <summary>Provides the Softly per-test lifecycle for xUnit v3 automation tests. New code can use the shorter <see cref="SoftlyTest"/>.</summary>
public abstract class AutomationXUnitV3Tests : SoftlyTest
{
    /// <summary>Creates a test with an xUnit output helper and optional assertion options.</summary>
    /// <param name="output">The output helper provided by xUnit.</param>
    /// <param name="assertionOptions">Optional Softly assertion options.</param>
    protected AutomationXUnitV3Tests(ITestOutputHelper output, AssertionOptions? assertionOptions = null)
        : base(output, assertionOptions)
    {
    }
}
