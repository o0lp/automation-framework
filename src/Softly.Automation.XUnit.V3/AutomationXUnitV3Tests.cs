using Softly.Logging;
using Xunit;

namespace Softly.Automation.XUnit.V3;

/// <summary>Provides the Softly per-test lifecycle for xUnit v3 automation tests.</summary>
public abstract class AutomationXUnitV3Tests : Softly.XUnit.V3.SoftlyXUnitTest
{
    /// <summary>Creates a test with an xUnit output helper and optional assertion options.</summary>
    /// <param name="output">The output helper provided by xUnit.</param>
    /// <param name="assertionOptions">Optional Softly assertion options.</param>
    protected AutomationXUnitV3Tests(ITestOutputHelper output, AssertionOptions? assertionOptions = null)
        : base(output, assertionOptions)
    {
    }
}
