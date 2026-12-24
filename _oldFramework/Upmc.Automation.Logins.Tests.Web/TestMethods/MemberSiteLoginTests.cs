using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Upmc.Automation.Logins.Web.Tests.TestMethods;

[TestClass]
[TestCategory<LoginTrait>(LoginTrait.MemberSite, LoginTrait.WebLogin)]
public sealed class MemberSiteLoginTests : SeleniumTestsBase
{
    [TestMethod, Description("B2C ► Edit profile for a MemberSite web application user")]
    [TestProperty(MemberSiteTestProperties.Workflow, WorkflowTestPropertiesValues.EditProfile)]
    [TestCategory<LoginTrait>(LoginTrait.EditProfile, LoginTrait.TwoFactorAuthentication)]
    public void Can_Edit_Profile()
    {
        WebStartup
            .OpenLoginPage()
            .EditProfile<EditYourProfileView>()
            .LoginMember(TestUser)
            .AuthenticateMember<MemberSiteHomeView>(TestUser.PhoneNumber)
            .VerifyMembersHomePage(Sa)
            .LogOffFromWebsite();
    }

    [TestMethod, Description("B2C ► Login/logout to/from  MemberSite web application")]
    [TestProperty(MemberSiteTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginTrait>(LoginTrait.Smoke)]
    public void Can_Login()
    {
        WebStartup
            .OpenLoginPage()
            .Login<MemberSiteHomeView>(TestUser.UserName, TestUser.Password, PageCaptions.MemberSite, ApplicationTimeouts.ExtraLong, ApplicationTimeouts.MediumFast)
            .LogOffFromWebsite();
    }

    [TestMethod, Description("B2C ► Use 2FA to login to the MemberSite web application with a user who has forgotten username")]
    [TestProperty(MemberSiteTestProperties.Workflow, WorkflowTestPropertiesValues.ForgotUsername)]
    [TestCategory<LoginTrait>(LoginTrait.ForgotUsername, LoginTrait.TwoFactorAuthentication)]
    public void Can_Lookup_Forgotten_Username()
    {
        WebStartup
            .OpenLoginPage()
            .ForgotUsername<AccountLookupView>()
            .LookupAccountByMemberId<MemberInformationView>(TestUser)
            .SubmitMemberInformation(TestUser)
            .AuthenticateMember<UsernameFoundView>()
            .LoginUser<MemberSiteHomeView>(TestUser)
            .LogOffFromWebsite();
    }

    [TestMethod, Description("B2C ► Use 2FA to reset password for a MemberSite web application user")]
    [TestProperty(MemberSiteTestProperties.Workflow, WorkflowTestPropertiesValues.ResetPassword)]
    [TestCategory<LoginTrait>(LoginTrait.ResetPassword, LoginTrait.TwoFactorAuthentication)]
    public void Can_Reset_Password()
    {
        WebStartup
            .OpenLoginPage()
            .ResetPassword<AccountLookupView>()
            .LookupAccountByUsername(TestUser)
            .AuthenticateMember<CreateNewPasswordView>()
            .UpdateAndSubmitMemberPassword<MemberSiteHomeView>(TestUser.Password)
            .LogOffFromWebsite()
            .ClickLogInAgainLink()
            .Login<MemberSiteHomeView>(TestUser.UserName, TestUser.Password, PageCaptions.MemberSite)
            .LogOffFromWebsite();
    }

    [TestMethod, Description("B2C ► Login/logout to/from the MemberSite web application")]
    [TestProperty(MemberSiteTestProperties.Workflow, WorkflowTestPropertiesValues.Login)]
    [TestCategory<LoginTrait>(LoginTrait.TwoFactorAuthentication)]
    public void Can_Use_Sequential_Login_Methods()
    {
        WebStartup
            .OpenLoginPage()
            .EnterUserNameValue(TestUser.UserName)
            .EnterPasswordValue(TestUser.Password)
            .SubmitLoginForm<MemberSiteHomeView>(PageCaptions.MemberSite)
            .LogOffFromWebsite();
    }
}