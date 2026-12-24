using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable InconsistentNaming
// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Base;

/// <summary>
/// Provides a base class for test classes, including setup, cleanup, and assertion helpers.
/// Handles logging, test outcome evaluation, and assertion verification for various types.
/// </summary>
[TestClass]
public class BaseTest
{
    /// <summary>
    /// The logging instance used for capturing test logs and events.
    /// </summary>
    public BaseLog Logging;

    /// <summary>
    /// Gets or sets the test context, which provides information and functionality for the current test run.
    /// </summary>
    public TestContext TestContext { get; set; }

    /// <summary>
    /// Cleans up the test environment after test execution.
    /// Evaluates the test outcome, processes log entries, and throws exceptions for failures.
    /// </summary>
    [TestCleanup]
    public void TestCleanupBaseTest()
    {
        RunTestCleanup();
    }

    /// <summary>
    /// Initializes the test environment before test execution.
    /// Sets up security protocols and disables SSL certificate validation.
    /// </summary>
    [TestInitialize]
    public void TestInitializeBaseTest()
    {
        Logging = new BaseLog([]);
        _ = new TestLogs(new BaseLog(Logging.GetLogEntries()));
    }

    /// <summary>
    /// Verifies a boolean value and returns an assertion result.
    /// </summary>
    /// <param name="value">The boolean value to verify.</param>
    /// <returns>An <see cref="IAssertionsBool"/> instance for further assertions.</returns>
    public IAssertionsBool Verify(bool value) => Assertions.Assertions.Verify(value, Logging);

    /// <summary>
    /// Verifies a single string by comparing it to an empty string.
    /// </summary>
    /// <param name="actual">The string value to verify.</param>
    /// <returns>An <see cref="IAssertionsStrings"/> instance for further assertions.</returns>
    public IAssertionsStrings Verify(string actual) => Assertions.Assertions.Verify(actual, Logging);

    /// <summary>
    /// Verifies a single integer by comparing it to zero.
    /// </summary>
    /// <param name="actual">The integer value to verify.</param>
    /// <returns>An <see cref="IAssertionsIntegers"/> instance for further assertions.</returns>
    public IAssertionsIntegers Verify(int actual) => Assertions.Assertions.Verify(actual, Logging);

    /// <summary>
    /// Verifies a collection of lists of strings by comparing it to an empty list.
    /// </summary>
    /// <param name="actual">The collection of lists of strings to verify.</param>
    /// <returns>An <see cref="IAssertionsCollections"/> instance for further assertions.</returns>
    public IAssertionsCollections Verify(List<List<string>> actual) => Assertions.Assertions.Verify(actual, Logging);

    /// <summary>
    /// Verifies a list of strings by comparing it to an empty list.
    /// </summary>
    /// <param name="actual">The list of strings to verify.</param>
    /// <returns>An <see cref="IAssertionsLists"/> instance for further assertions.</returns>
    public IAssertionsLists Verify(List<string> actual) => Assertions.Assertions.Verify(actual, Logging);

    /// <summary>
    /// Verifies a dynamic object by comparing it to an empty string.
    /// </summary>
    /// <param name="actual">The dynamic object to verify.</param>
    /// <returns>An <see cref="IAssertionsObjects"/> instance for further assertions.</returns>
    public IAssertionsObjects Verify(object actual) => Assertions.Assertions.Verify(actual, Logging);

    /// <summary>
    /// Verifies an HTTP status code and returns an assertion result.
    /// </summary>
    /// <param name="actual">The HTTP status code to verify.</param>
    /// <returns>An <see cref="IAssertionsStatusCodes"/> instance for further assertions.</returns>
    public IAssertionsStatusCodes Verify(HttpStatusCode actual) => Assertions.Assertions.Verify(actual, Logging);

    /// <summary>
    /// Sets the test case status based on errors in base logging and test context outcome.
    /// Handles expected failures, logs errors, and throws <see cref="TestException"/> for failed tests.
    /// </summary>
    /// <exception cref="TestException">Thrown when the test fails and errors are present in the log.</exception>
    public void RunTestCleanup()
    {
        UnitTestOutcome testResult;
        var outcomeWasRead = true;
        try
        {
            testResult = TestContext.CurrentTestOutcome;
        } catch (Exception e)
        {
            outcomeWasRead = false;
            testResult = UnitTestOutcome.Failed;
            var errorMessage = new ErrorMessage($"\r\nTest Context was not properly set {e}");
            Logging.Error(errorMessage);
        }

        TestOutcomes testOutcome;
        switch (testResult)
        {
            case UnitTestOutcome.Inconclusive:
                {
                    Logging.DisposeBaseLog();
                    Assert.Inconclusive();
                    return;
                }

            case UnitTestOutcome.InProgress:
            case UnitTestOutcome.Aborted:
                {
                    var errorMessage = new ErrorMessage("\r\nTest Aborted");
                    Logging.Error(errorMessage);
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
            case UnitTestOutcome.Passed:
                {
                    if (Logging.ErrorCount == 0 && Logging.FailCount == 0)
                    {
                        testOutcome = TestOutcomes.Pass;
                        break;
                    }
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
            case UnitTestOutcome.Unknown:
            case UnitTestOutcome.Timeout:
            case UnitTestOutcome.NotRunnable:
            case UnitTestOutcome.Failed:
            case UnitTestOutcome.Error:
            case UnitTestOutcome.NotFound:
                {
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
            default:
                {
                    try
                    {
                        var errorMessage = new ErrorMessage("\r\n Test Failed due to unexpected error. UnitTestOutcome was NOT set");
                        Logging.Error(errorMessage);
                    } catch (Exception e)
                    {
                        Logging.Error($"\r\n Test Failed due to unexpected error - \r\n {e}");
                    }
                    testOutcome = TestOutcomes.Fail;
                    break;
                }
        }

        if (testOutcome != TestOutcomes.Fail)
        {
            Logging.DisposeBaseLog();
            return;
        }

        var baseLogErrors = Logging.LogEntries.Where(x => x.LogLevel is LogLevel.Fail or LogLevel.Error).ToList();
        var errors = new StringBuilder();

        baseLogErrors
            .ForEach(logError =>
            {
                if (logError.Error is null)
                {
                    errors.AppendLine(logError.Message);
                } else if (logError.Message.IsNullOrEmpty() || logError.Message == logError.Error.FailureReason)
                {
                    errors.AppendLine(logError.Error.FailureReason);
                } else
                {
                    errors.AppendLine($"{logError.Error.FailureReason} for '{logError.Message}'");
                }
            });

        if (TestContext != null)
        {
            var testName = TestContext.TestName;
            var theClassName = TestContext.FullyQualifiedTestClassName;
            var currentlyRunningClassType = GetType().Assembly.GetTypes().FirstOrDefault(f => f.FullName == theClassName);

            if (currentlyRunningClassType != null)
            {
                var currentlyRunningMethod = currentlyRunningClassType.GetMethod(testName);

                if (currentlyRunningMethod != null)
                {
                    // Trying to find a custom Fail Tag as Text
                    var expectedFailTag = currentlyRunningMethod
                        .CustomAttributes
                        .Any(x => x.ConstructorArguments.Any(y => y.Value!.ToString()!.ToLower().Equals("fail")));

                    foreach (var customAttributeData in currentlyRunningMethod.CustomAttributes)
                    {
                        var customAttributeTypedArguments = customAttributeData
                            .ConstructorArguments
                            .Where(c => c.ArgumentType.Name.Equals("TestTrait[]"))
                            .ToList();

                        foreach (var customAttributeTypedArgument in customAttributeTypedArguments)
                        {
                            try
                            {
                                var values = (IList<CustomAttributeTypedArgument>)customAttributeTypedArgument.Value;

                                if (values is null)
                                {
                                    continue;
                                }

                                foreach (var value in values)
                                {
                                    if (value.Value is null)
                                    {
                                        continue;
                                    }
                                    if (value.Value.ToString()!.Equals("999"))
                                    {
                                        expectedFailTag = true;
                                    }
                                }
                            } catch (Exception)
                            {
                                // Unable to find tag
                            }
                        }
                    }

                    if (expectedFailTag)
                    {
                        Logging.WriteLine("TEST FAILED - but Expected To Fail via Test Case Fail Tag. So PASSING the test.");
                        Logging.DisposeBaseLog();
                        return;
                    }
                }
            }
        }

        Logging.DisposeBaseLog();
        if (outcomeWasRead && testResult is UnitTestOutcome.Failed or UnitTestOutcome.Error or UnitTestOutcome.Timeout or UnitTestOutcome.Aborted)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(errors.ToString()))
        {
            errors.Append($"Test ended with outcome '{testResult}'. No additional failure details were recorded in the framework log.");
        }
        throw new TestException(errors.ToString());
    }
}