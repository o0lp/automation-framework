using System.Globalization;

namespace Upmc.Automation.Logins.Api.Tests.TestData;

internal class TestUser(
    RunTimeEnvironment rte,
    DateTime dob,
    string firstName,
    string fullName,
    string lastName,
    string memberId,
    string phone,
    string userName,
    string zip,
    LoginWorkflow loginWorkflow,
    string password = "Webteam21!") : ITestUser
{
    public RunTimeEnvironment RunTimeEnvironment { get; set; } = rte;
    public DateTime DateOfBirth { get; set; } = dob;
    public string FirstName { get; set; } = firstName;
    public string FullName { get; set; } = fullName;
    public string LastName { get; set; } = lastName;
    public string MemberId { get; set; } = memberId;
    public string Password { get; set; } = password;
    public string PhoneNumber { get; set; } = phone;
    public string UserName { get; set; } = userName;
    public string ZipCode { get; set; } = zip;
    public LoginWorkflow LoginWorkflow { get; set; } = loginWorkflow;

    public static IEnumerable<TestUser> MemberSiteTestUsersList =>
    [
        Bernaciak,
        Defato,
        Molloy,
        Rutten,
        Smith,
        Vance
    ];

    public static TestUser SetMemberByLoginWorkflow(
        LoginWorkflow loginWorkflow) => loginWorkflow == LoginWorkflow.None
            ? null
            : MemberSiteTestUsersList.First(m => m.LoginWorkflow.Equals(loginWorkflow));

    private static TestUser Bernaciak => new(
        rte: RunTimeEnvironment.Staging,
        dob: DateTime.Parse("01/01/1963", CultureInfo.CurrentCulture),
        firstName: "Bernadette",
        fullName: "01Xxx Xxx86801",
        lastName: "Bernaciak",
        memberId: "00006886801",
        userName: "Bernbern",
        phone: "5675439876",
        zip: "15243",
        loginWorkflow: LoginWorkflow.Login
    );

    private static TestUser Defato => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("01/01/1987", CultureInfo.CurrentCulture),
        firstName: "Ashley",
        fullName: "01Xxx Xxx12701",
        lastName: "Defato",
        memberId: "01774612701",
        phone: "6697056418",
        userName: "defaash",
        zip: "15207",
        loginWorkflow: LoginWorkflow.Login
    );

    private static TestUser Molloy => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("7/14/1976", CultureInfo.CurrentCulture),
        firstName: "Amy",
        fullName: "Amy Molloy",
        lastName: "Molloy",
        memberId: "88800509901",
        phone: "7244728231",
        userName: "23septemberaMOLLOY",
        zip: "15857",
        loginWorkflow: LoginWorkflow.ForgotUsername
    );

    private static TestUser Rutten => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("01/01/1983", CultureInfo.CurrentCulture),
        firstName: "Jody",
        fullName: "01Xxx Xxx11801",
        lastName: "Rutten",
        memberId: "01811211801",
        phone: "2252542523",
        userName: "tenvel",
        zip: "15207",
        loginWorkflow: LoginWorkflow.Login
    );

    private static TestUser Smith => new(
        dob: DateTime.Parse("7/29/1956", CultureInfo.CurrentCulture),
        firstName: "LEAH",
        fullName: "LEAH SMITH",
        lastName: "SMITH",
        memberId: "88800122801",
        phone: "7244728231",
        userName: "14septemberssnreglsmith",
        rte: RunTimeEnvironment.Test,
        zip: "15218",
        loginWorkflow: LoginWorkflow.ResetPassword
    );

    private static TestUser Vance => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("7/14/1976", CultureInfo.CurrentCulture),
        firstName: "JODY",
        fullName: "01xxx xxx47401",
        lastName: "VANCE",
        memberId: "01815547401",
        phone: "7248250997",
        userName: "suchelle",
        zip: "15342",
        loginWorkflow: LoginWorkflow.Login
    );
}