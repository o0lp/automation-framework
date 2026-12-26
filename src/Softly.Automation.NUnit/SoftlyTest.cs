namespace Softly.Automation.NUnit;

/// <summary>
/// The base class for NUnit tests. It gives each test its own Softly log, and fails the test at the end when an assertion failed.
/// </summary>
/// <remarks>Inherit it in a test class, or in an abstract class of your own that adds shared setup for a team.</remarks>
public abstract class SoftlyTest : Softly.NUnit.SoftlyNUnitTest;
