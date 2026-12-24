namespace Upmc.Automation.Logins.Api.Tests.Interfaces;

internal interface ITestUser
{
    DateTime DateOfBirth { get; set; }
    RunTimeEnvironment RunTimeEnvironment { get; set; }
    LoginWorkflow LoginWorkflow { get; set; }
    string FirstName { get; set; }
    string FullName { get; set; }
    string LastName { get; set; }
    string MemberId { get; set; }
    string Password { get; set; }
    string PhoneNumber { get; set; }
    string UserName { get; set; }
    string ZipCode { get; set; }
}