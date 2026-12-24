using Upmc.Automation.Domain.Interfaces;

namespace Upmc.Automation.Selenium.WebControls.Standard;

// ReSharper disable once ClassNeverInstantiated.Global
/// <summary>
/// top menu navigation web control
/// </summary>
/// <param name="element"></param>
/// <param name="autoBase"></param>
public sealed class TopMenuNavigation(IWebElement element, SeleniumBase autoBase) : WebControlBase(element, autoBase)
{
    /// <summary>
    /// Returns an <see cref="IEnumerable{T}"/> collection of <see cref="Hyperlink"/> elements represented in the navigation menu
    /// </summary>
    /// <param name="locator"></param>
    /// <returns>An <see cref="IEnumerable{T}"/> collection of <see cref="Hyperlink"/> elements</returns>
    public IEnumerable<Hyperlink> GetMenuHyperLinks(string locator = null) => GetWebControls<Hyperlink>(By.CssSelector(locator ?? "a:not([href*='#'])"), this);

    /// <summary>
    /// Locates the <see cref="Hyperlink"/> underlying the specified navigation item
    /// </summary>
    /// <param name="menuPath"></param>
    /// <returns><see cref="Hyperlink"/></returns>
    /// <exception cref="NoSuchElementException"></exception>
    public Hyperlink GetNode(IMenuPath menuPath)
    {
        var context = WrappedElement;

        for (var index = 0; index < menuPath.Segments.Length; index++)
        {
            try
            {
                By selectorBy;
                var menuItem = menuPath.Segments[index];

                if (index.Equals(menuPath.Segments.Length - 1))
                {
                    selectorBy = By.XPath($"//a[text()='{menuItem}']");

                    var links = GetWebControls<Hyperlink>(selectorBy, this).ToList();
                    var relativePath = menuPath.RelativePath;
                    var link = links.First(lnk => lnk.Href.Contains(relativePath));
                    return link;
                }

                if (index.Equals(1))
                {
                    selectorBy = By.XPath($"//*[@class='list-group-item submenu-link' and text()='{menuItem}']/parent::*");
                    context = context.GetWebElementOnceVisible(SeleniumBaseInstance, selectorBy);
                    continue;
                }

                selectorBy = By.XPath($"//a[text()='{menuItem}']/parent::*");
                context = context.GetWebElementOnceVisible(SeleniumBaseInstance, selectorBy);
            } catch (Exception ex)
            {
                SeleniumBaseInstance.WriteEvent(LogEventType.Exception, $"{ex}");
                break;
            }
        }

        var msg = $"Either the parent element is not visible, or \"{menuPath.Segments.Aggregate((current, p) => current + "//" + p)}\" is not a valid menu path!";
        throw new NoSuchElementException(msg);
    }

    /// <summary>
    /// Sets the URL the browser will display and waits while the browser transitions to the new page
    /// </summary>
    /// <param name="menuPath"></param>
    public void Navigate(IMenuPath menuPath)
    {
        var navigateToUri = GetUri(out var msg, menuPath);

        SeleniumBaseInstance.WriteEvent(LogEventType.Debug, $"{msg}");
        SeleniumBaseInstance.DoPageTransition(ClickMenuItemAction);
        return;
        void ClickMenuItemAction() => SeleniumBaseInstance.NavigateToUri(navigateToUri);
    }

    private IWebElement GetNodeElement(IMenuPath menuPath)
    {
        var context = MappedElement;

        foreach (var (segment, index) in menuPath.Segments.WithIndex())
        {
            try
            {
                var selectorBy = By.XPath($"//a[contains(.,'{segment}')]");

                switch (index)
                {
                    case { } when index.Equals(menuPath.Segments.Length - 1):
                        return context.GetWebElementOnceVisible(SeleniumBaseInstance, selectorBy);
                    case 1:
                        selectorBy = By.XPath($"//*[@class='list-group-item submenu-link' and text()='{segment}']/parent::*");
                        context = context.GetWebElementOnceVisible(SeleniumBaseInstance, selectorBy);
                        continue;
                }

                selectorBy = By.XPath($"//a[contains(.,'{segment}')]/parent::*");
                context = context.GetWebElementOnceVisible(SeleniumBaseInstance, selectorBy);
            } catch
            {
                break;
            }
        }

        var msg = $"Either the parent element is not visible, or '{menuPath.Segments.Aggregate((current, p) => current + "//" + p)}' is not a valid menu path!";
        throw new NoSuchElementException(msg);
    }

    /// <summary>
    /// Locates the uri by using the <see cref="IMenuPath"/> <param name="menuPath"/> to locate the hyperlink of the specified navigation item
    /// </summary>
    /// <param name="msg"></param>
    /// <param name="menuPath"></param>
    /// <returns><see cref="Uri"/></returns>
    /// <exception cref="Exception"></exception>
    private Uri GetUri(out string msg, IMenuPath menuPath)
    {
        Uri uri;
        var doesUseSegments = menuPath.Segments != null;

        if (menuPath.Segments is null && menuPath.RelativePath is null)
        {
            throw new Exception("The IMenuPath supplied contains no segments nor a relative Uri!");
        }

        if (!doesUseSegments)
        {
            var baseUri = SeleniumBaseInstance.ApplicationBaseUri;
            var relativeUri = new Uri(menuPath.RelativePath, UriKind.Relative);

            if (!Uri.TryCreate(baseUri, relativeUri, out uri))
            {
                throw new Exception($"Could not create a valid Url for base uri \"{baseUri}\" [relative uri: \"{relativeUri}\"]");
            }

            msg = $"Navigating to url \"{uri}\")";
        } else
        {
            var href = GetNodeElement(menuPath).GetDomAttribute("href");

            if (href.IsNullOrEmpty())
            {
                throw new Exception($"No href attribute was found for the menu item \"{menuPath}\"");
            }

            if (!Uri.TryCreate(href, UriKind.Absolute, out uri))
            {
                throw new Exception($"Could not create a valid Url for string uri \"{href}\"");
            }

            msg = $"Navigating to menu path via \"{menuPath.Segments!.Aggregate((current, p) => current + "//" + p)}\" ({uri})";
        }

        return uri;
    }
}