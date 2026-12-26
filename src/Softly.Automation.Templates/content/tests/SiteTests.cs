#if (NUNIT)
using NUnit.Framework;
using Softly.Automation.NUnit;
#elif (MSTEST)
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
#else
using Softly.Automation.XUnit.V3;
using Xunit;
#endif

namespace Company.Tests;

/// <summary>The base class of every test in this project. Put shared setup here.</summary>
#if (XUNIT)
public abstract class SiteTests(ITestOutputHelper output) : SoftlyTest(output)
#else
public abstract class SiteTests : SoftlyTest
#endif
{
    /// <summary>The site under test. Set the BASE_URL environment variable to test your own site instead of the sample.</summary>
    protected static string BaseUrl { get; } =
        (Environment.GetEnvironmentVariable("BASE_URL") ?? SampleSite.Start()).TrimEnd('/');
}
