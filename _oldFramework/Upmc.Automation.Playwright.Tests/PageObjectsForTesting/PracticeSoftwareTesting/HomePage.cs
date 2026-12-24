using Upmc.Automation.Playwright.Enums;

namespace Upmc.Automation.Playwright.Tests.PageObjectsForTesting.PracticeSoftwareTesting;

internal class HomePage : HeaderPage
{
    public readonly ILocator Banner;

    public HomePage(IPage page, BaseLog logging) : base(page, logging)
    {
        _logging = logging;
        _page = page;
        _pageUrlRegex = "";

        Banner = page.GetByRole(AriaRole.Img, new PageGetByRoleOptions { Name = "Banner" });
    }

    public async Task<ContactPage> NavigateToContactsPage(bool testPageObject)
    {
        if (!testPageObject)
        {
            return await NavigateToPage(
                pageObject: new ContactPage(_page, _logging),
                locator: ContactsNavigation,
                urlOrPredicate: "/contact",
                options: WaitingOptions.WaitForUrl);
        }

        await ContactsNavigation.Click();
        return await NewPageObject(
            pageObject: new ContactPage(_page, _logging),
            action: () => { });
        // This is empty because the click action is already performed above
        // We just need to wait for the new page to load before returning the new page object.
        // We need to test the NewPageObject with synchronous action.
    }
}