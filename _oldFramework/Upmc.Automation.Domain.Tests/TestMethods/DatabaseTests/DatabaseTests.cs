using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global
namespace Upmc.Automation.Domain.Tests.TestMethods.DatabaseTests;

[TestClass]
public sealed class DatabaseTests : BaseTest, IDisposable
{
    private string _username;
    private string _password;
    private SqlConnection _connection;
    private bool _disposed;

    [TestInitialize]
    public void Init()
    {
        _username = Encryption.TryDecrypt("qdaf+0topkN+rqHSEUoAgHccljlcMbxL8qwPx9vCbig=");
        _password = Encryption.TryDecrypt("WXDHR8WMv4yS8pK+QlYQfYbyWy/r8INN");
        _connection = new SqlConnection($"User Id={_username};Password={_password};Server=SWHTHPDB5020;Database=HealthPlaNET_WEB_Dev;MultipleActiveResultSets=True;TrustServerCertificate=true");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Database, TestTrait.Domain, TestTrait.PR, TestTrait.Query, TestTrait.Unit)]
    public void Should_Return_NonZero_EnrolleeKey_When_Selecting_From_bd_enrollee()
    {
        Logging.Info("Verifies that selecting from [bd_enrollee] returns a valid non-zero enrollee key.");
        const string query = "SELECT TOP 1 [c_enrollee_key] FROM [bd_enrollee] WITH (NOLOCK)";
        var selectQuery = new SelectQuery(query);
        var queryResult = selectQuery.RunQuery(_connection, false, true, false);
        var firstResult = queryResult.GetFirstValue<int>("c_enrollee_key");

        Verify(firstResult).DoesNotEqual(0, "Verifies that the query to [bd_enrollee] returns a valid non-zero enrollee key, ensuring the table contains at least one valid record.");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.Database, TestTrait.Domain, TestTrait.Fail, TestTrait.PR, TestTrait.Query, TestTrait.Unit)]
    public void Should_Throw_Exception_When_Querying_Invalid_Table_Or_Column()
    {
        Logging.Info("Verifies that querying an invalid table or column throws an exception.");
        FluentActions
            .Invoking(TestActions)
            .Should()
            .Throw<Exception>();
        return;
        void TestActions()
        {
            const string query = "SELECT TOP 1 [FAIL] FROM [FAIL] WITH (NOLOCK)";
            var selectQuery = new SelectQuery(query);
            selectQuery.RunQuery(_connection, false, true, false);
        }
    }

    public void Dispose()
    {
        Dispose(true);
    }

    private void Dispose(bool disposing)
    {
        if (_disposed)
        {
            return;
        }

        if (disposing)
        {
            _connection?.Dispose();
        }
        _disposed = true;
    }
}