using Upmc.Automation.Playwright.Enums;

namespace Upmc.Automation.Playwright.Tests.PageObjectsForTesting.PracticeSoftwareTesting;

internal class HeaderPage : PageBase
{
    public readonly ILocator ContactsNavigation;
    public readonly ILocator HomeNavigation;
    //Negative Testing
    public readonly ILocator ThisElementDoesntExist;
    public readonly string CustomIdAttribute = "data-test";

    public HeaderPage(IPage page, BaseLog logging) : base(page, logging)
    {
        _logging = logging;
        _page = page;
        _pageUrlRegex = "";

        HomeNavigation = page.GetBySel("nav-home", CustomIdAttribute);
        ContactsNavigation = page.GetBySel("nav-contact", CustomIdAttribute);

        //Negative Testing
        ThisElementDoesntExist = page.Locator("xpath=//ThisElementDoesntExist");
    }

    public async Task<HomePage> NavigateToHomePage(bool testWaiting)
    {
        const string url = "https://practicesoftwaretesting.com/";

        if (!testWaiting)
        {
            return await NavigateToPage(
                pageObject: new HomePage(_page, _logging),
                url: url,
                urlOrPredicate: "practicesoftwaretesting");
        }
        return await NavigateToPage(
            pageObject: new HomePage(_page, _logging),
            action: async () => await GotoAsync(url),
            logNetworkInformation: true,
            options: WaitingOptions.WaitForDomToLoad);
    }
}