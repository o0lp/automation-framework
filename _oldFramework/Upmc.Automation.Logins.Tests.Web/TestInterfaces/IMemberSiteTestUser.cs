namespace Upmc.Automation.Logins.Web.Tests.TestInterfaces;

internal interface IMemberSiteTestUser
{
    RunTimeEnvironment RunTimeEnvironment { get; set; }
    DateTime DateOfBirth { get; set; }
    string FirstName { get; set; }
    string FullName { get; set; }
    string LastName { get; set; }
    string MemberId { get; set; }
    string Password { get; set; }
    string PhoneNumber { get; set; }
    string UserName { get; set; }
    string ZipCode { get; set; }
    LoginWorkflow LoginWorkflow { get; set; }
}