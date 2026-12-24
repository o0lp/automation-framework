using Upmc.Automation.Logins.Web.Tests.TestInterfaces;

namespace Upmc.Automation.Logins.Web.Tests.TestData;

/// <summary>
/// 
/// </summary>
/// <param name="rte"></param>
/// <param name="dob"></param>
/// <param name="firstName"></param>
/// <param name="fullName"></param>
/// <param name="lastName"></param>
/// <param name="memberId"></param>
/// <param name="phone"></param>
/// <param name="userName"></param>
/// <param name="zip"></param>
/// <param name="loginWorkflow"></param>
/// <param name="password"></param>
internal class MemberSiteTestUser(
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
    string password = "Webteam21!") : IMemberSiteTestUser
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

    public static IEnumerable<MemberSiteTestUser> MemberSiteTestUsersList =>
    [
        ForgotUsername00006201201,
        EditProfile01774612701,
        Login00006201201,
        ResetPassword88800122801
    ];

    public static MemberSiteTestUser SetMemberByLoginWorkflow(
        SeleniumBase selenium,
        LoginWorkflow loginWorkflow) => MemberSiteTestUsersList.First(m => m.RunTimeEnvironment.Equals(selenium.TestEnvironment) && m.LoginWorkflow.Equals(loginWorkflow));

    private static MemberSiteTestUser ForgotUsername00006201201 => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("1/1/1973", CultureInfo.CurrentCulture),
        firstName: "01xxx",
        fullName: "01Xxx Xxx01201",
        lastName: "xxx01201",
        memberId: "00006201201",
        phone: "7244728231",
        userName: "Auto_MemberSignUpStg",
        loginWorkflow: LoginWorkflow.ForgotUsername,
        zip: "15235"
    );

    private static MemberSiteTestUser Login00006201201 => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("1/1/1973", CultureInfo.CurrentCulture),
        firstName: "01xxx",
        fullName: "01Xxx Xxx01201",
        lastName: "xxx01201",
        memberId: "00006201201",
        phone: "7244728231",
        userName: "Auto_MemberSignUpStg",
        loginWorkflow: LoginWorkflow.Login,
        zip: "15235"
    );

    private static MemberSiteTestUser EditProfile01774612701 => new(
        rte: RunTimeEnvironment.Test,
        dob: DateTime.Parse("01/01/1987", CultureInfo.CurrentCulture),
        firstName: "Ashley",
        fullName: "01Xxx Xxx12701",
        lastName: "Defato",
        memberId: "01774612701",
        phone: "6697056418",
        userName: "defaash",
        zip: "15207",
        loginWorkflow: LoginWorkflow.EditProfile
    );

    private static MemberSiteTestUser ResetPassword88800122801 => new(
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
}