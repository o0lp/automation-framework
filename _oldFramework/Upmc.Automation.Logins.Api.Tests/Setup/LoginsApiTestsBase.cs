using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text;

namespace Upmc.Automation.Logins.Api.Tests.Setup;
/// <summary>
/// Serves as the base class for login API test cases, providing common setup, cleanup, 
/// and utility methods for managing test data, workflows, and configurations specific 
/// to login-related tests.
/// </summary>
[TestClass]
public class LoginsApiTestsBase : ApiBase
{
    /// <summary>
    /// Initializes test settings and the test assembly before any tests in the assembly run.
    /// </summary>
    /// <param name="context">The test context for the assembly.</param>
    [AssemblyInitialize]
    public static void AssemblyInitialize(TestContext context)
    {
        // Default - runs all settings
        SetRunsettings(context);
    }

    /// <summary>
    /// Cleans up resources and logs test execution details after each test method completes.
    /// </summary>
    /// <remarks>
    /// This method ensures that any logs generated during the test execution are written 
    /// to the appropriate output, providing traceability and aiding in debugging.
    /// </remarks>
    [TestCleanup]
    public void TestCleanup()
    {
        Logging.Write(LogBuilder.ToString());
    }

    /// <summary>
    /// Initializes test settings and assertions before each test.
    /// </summary>
    [TestInitialize]
    public void TestInitialize()
    {
        InitializeTestData(TestContext);
        WriteScenarioDataToLog(TestContext);
    }

    internal StringBuilder LogBuilder { get; set; }
    internal TestUser LoginTestUser { get; set; }
    internal LoginWorkflow LoginWorkflow { get; private set; }
    internal const string Line = "─────────────────────────────────────────────────";
    internal string TestDescription { get; private set; }

    private void InitializeTestData(TestContext context)
    {
        var properties = context.Properties;

        LogBuilder = new StringBuilder();
        LoginTestUser = TestUser.SetMemberByLoginWorkflow(LoginWorkflow);
        EnumHelpers
            .ToListOf<TestSettingsAttributes>()
            .ForEach(attribute =>
            {
                var contextValue = properties.TryGetValue(attribute.Description(), out var pValue) ? pValue?.ToString() : null;

                switch (attribute)
                {
                    case TestSettingsAttributes.Environment:
                        var baseUrl = LoginUrl.MemberSite.Description().FormatWith(RunTimeEnvironment.Test.Description());

                        ApiBaseUri = new Uri(baseUrl);
                        DefaultUri = new Uri(baseUrl);
                        return;
                    case TestSettingsAttributes.Workflow:
                        LoginWorkflow = contextValue.IsNullOrEmpty()
                            ? LoginWorkflow.None
                            : EnumHelpers.EnumToList<LoginWorkflow>().First(x => x.Description().HasValue(contextValue!));
                        return;
                }
            });
    }

    private void WriteScenarioDataToLog(TestContext context)
    {
        var methodInfo = GetType().GetMethod(context.TestName);
        var descriptionAttribute = (DescriptionAttribute)Attribute.GetCustomAttribute(methodInfo!, typeof(DescriptionAttribute));
        var description = descriptionAttribute?.Description;

        TestDescription = description.IsNullOrEmpty()
            ? "Placeholder: The description attribute for this test is not set. Please update the test method with a meaningful description of the test scenario."
            : char.ToLower(description![0]) + description[1..];
        LogBuilder = new StringBuilder();
        LogBuilder
            .FormatLogEventMessage(Line)
            .FormatLogEventMessage("Scenario Data:")
            .FormatLogEventMessage($"FullyQualifiedTestClassName: {context.FullyQualifiedTestClassName}")
            .FormatLogEventMessage($"TestRunResultsDirectory: {context.TestResultsDirectory}")
            .FormatLogEventMessage($"Workflows: {LoginWorkflow.Description()}")
            .FormatLogEventMessage($"Full Name: {LoginTestUser.FirstName} {LoginTestUser.LastName}")
            .FormatLogEventMessage($"UserName: {LoginTestUser.UserName}")
            .FormatLogEventMessage($"Password: {LoginTestUser.Password}")
            .FormatLogEventMessage($"MemberId: {LoginTestUser.MemberId}")
            .FormatLogEventMessage($"PhoneNumber: {LoginTestUser.PhoneNumber}")
            .FormatLogEventMessage($"DOB: {LoginTestUser.DateOfBirth.ConvertToFormattedDate("mm/dd/yyyy")}")
            .FormatLogEventMessage($"ZipCode: {LoginTestUser.ZipCode}")
            .FormatLogEventMessage(Line);

        if (TestDescription.IsNullOrEmpty())
        {
            return;
        }

        LogBuilder.FormatLogEventMessage($"Verify the consumer can {TestDescription}", LogEventType.TestStep);
    }
}
