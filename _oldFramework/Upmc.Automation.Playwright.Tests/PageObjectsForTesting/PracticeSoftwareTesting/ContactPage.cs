namespace Upmc.Automation.Playwright.Tests.PageObjectsForTesting.PracticeSoftwareTesting;

internal class ContactPage : HeaderPage
{
    public BaseLog BaseLogging;
    public readonly ILocator Heading;
    public readonly ILocator Form;
    public readonly ILocator FirstName;
    public readonly ILocator LastName;
    public readonly ILocator Email;

    public ContactPage(IPage page, BaseLog logging) : base(page, logging)
    {
        BaseLogging = logging;
        _page = page;
        _pageUrlRegex = ".*/contact";

        Heading = page.GetByRole(AriaRole.Heading, new() { Name = "Contact" });
        Form = page.Locator("form");
        FirstName = page.GetBySel("first-name", CustomIdAttribute);
        LastName = page.GetBySel("last-name", CustomIdAttribute);
        Email = page.GetBySel("email", CustomIdAttribute);
    }
}