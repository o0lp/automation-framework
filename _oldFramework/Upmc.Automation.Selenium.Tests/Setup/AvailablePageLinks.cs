namespace Upmc.Automation.Selenium.Tests.Setup;

/// <summary>
/// Represents a collection of available page links and their associated locators and paths for UI automation.
/// </summary>
public class AvailablePageLinks
{
    /// <summary>
    /// Gets the index of the page link.
    /// </summary>
    public int Index;
    /// <summary>
    /// Gets the Selenium locator for the page link.
    /// </summary>
    public By Locator;
    /// <summary>
    /// Gets the relative path to the page.
    /// </summary>
    public string RelativePath;

    /// <summary>
    /// Represents the actual XHTML page link.
    /// </summary>
    public static AvailablePageLinks ActualXhtmlPage => new(++_index, By.CssSelector("p > a[href*='xhtmlTest.html']"), "xhtml/actualXhtmlPage.xhtml");
    /// <summary>
    /// Represents the Ajaxy page link.
    /// </summary>
    public static AvailablePageLinks AjaxyPage => new(++_index, By.CssSelector("input[name='typer']"), "ajaxyPage.html");
    /// <summary>
    /// Represents the Alert HTML page link.
    /// </summary>
    public static AvailablePageLinks AlertHtml => new(++_index, By.CssSelector("body > h1"), "alerts/alert.html");
    /// <summary>
    /// Represents the Alerts HTML page link.
    /// </summary>
    public static AvailablePageLinks AlertsHtml => new(++_index, By.CssSelector("body > h1"), "alerts/alerts.html");
    /// <summary>
    /// Represents the Autocomplete Attribute page link.
    /// </summary>
    public static AvailablePageLinks AutocompleteAttribute => new(++_index, By.Id("input_1"), "autocompleteAttribute.html");
    /// <summary>
    /// Represents the Available Pages Index link.
    /// </summary>
    public static AvailablePageLinks AvailablePagesIndex => new(++_index, By.CssSelector("a[href*='availablePagesIndex.html']"), "availablePagesIndex.html");
    /// <summary>
    /// Represents the Available Pages Table link.
    /// </summary>
    public static AvailablePageLinks AvailablePagesTable => new(++_index, By.CssSelector("a[href*='availablePagesTable.html']"), "availablePagesTable.html");
    /// <summary>
    /// Represents the Body Typing Test page link.
    /// </summary>
    public static AvailablePageLinks BodyTypingTest => new(++_index, By.CssSelector("body > div#result"), "bodyTypingTest.html");
    /// <summary>
    /// Represents the Challenging DOM page link.
    /// </summary>
    public static AvailablePageLinks ChallengingDom => new(++_index, By.CssSelector("div.large-10.columns > table"), "challengingDom.html");
    /// <summary>
    /// Represents the Checkbox With Labels page link.
    /// </summary>
    public static AvailablePageLinks CheckboxWithLabels => new(++_index, By.CssSelector("form > fieldset > legend"), "checkboxWithLabels.html");
    /// <summary>
    /// Represents the Click Disabled Button page link.
    /// </summary>
    public static AvailablePageLinks ClickDisabledButton => new(++_index, By.TagName("form"), "clicks/disabledButton.html");
    /// <summary>
    /// Represents the Click Disables Elements page link.
    /// </summary>
    public static AvailablePageLinks ClickDisablesElements => new(++_index, By.TagName("form"), "clicks/disableElements.html");
    /// <summary>
    /// Represents the Click Disappearing Element page link.
    /// </summary>
    public static AvailablePageLinks ClickDisappearingElement => new(++_index, By.CssSelector("body#body"), "clicks/disappearingElement.html");
    /// <summary>
    /// Represents the Click Event Page link.
    /// </summary>
    public static AvailablePageLinks ClickEventPage => new(++_index, By.Id("eventish"), "clicks/clickEventPage.html");
    /// <summary>
    /// Represents the Click Google Map link.
    /// </summary>
    public static AvailablePageLinks ClickGoogleMap => new(++_index, By.Id("google_logo"), "clicks/googleMap.html");
    /// <summary>
    /// Represents the Click HTML5 Submit Buttons page link.
    /// </summary>
    public static AvailablePageLinks ClickHtml5SubmitButtons => new(++_index, By.CssSelector("form#form1"), "clicks/clickHtml5SubmitButtons.html");
    /// <summary>
    /// Represents the Click In Iframe page link.
    /// </summary>
    public static AvailablePageLinks ClickInIframe => new(++_index, By.Id("ifr"), "clicks/clickInIframe.html");
    /// <summary>
    /// Represents the Click Link That Wraps page link.
    /// </summary>
    public static AvailablePageLinks ClickLinkThatWraps => new(++_index, By.Id("link"), "clicks/clickLinkThatWraps.html");
    /// <summary>
    /// Represents the Click RTL page link.
    /// </summary>
    public static AvailablePageLinks ClickRtl => new(++_index, By.Id("hb_link"), "clicks/clickRtl.html");
    /// <summary>
    /// Represents the Clicks page link.
    /// </summary>
    public static AvailablePageLinks Clicks => new(++_index, By.Id("source"), "clicks/clicks.html");
    /// <summary>
    /// Represents the Click Span That Wraps page link.
    /// </summary>
    public static AvailablePageLinks ClickSpanThatWraps => new(++_index, By.Id("span"), "clicks/clickSpanThatWraps.html");
    /// <summary>
    /// Represents the Click Strong Tag page link.
    /// </summary>
    public static AvailablePageLinks ClickStrongTag => new(++_index, By.CssSelector("div > a > strong"), "clicks/clickStrongTag.html");
    /// <summary>
    /// Represents the Click Too Big page link.
    /// </summary>
    public static AvailablePageLinks ClickTooBig => new(++_index, By.Id("click"), "clicks/clickTooBig.html");
    /// <summary>
    /// Represents the Click Too Big In Frame page link.
    /// </summary>
    public static AvailablePageLinks ClickTooBigInFrame => new(++_index, By.Id("iframe_page_heading"), "clicks/clickTooBigInFrame.html");
    /// <summary>
    /// Represents the Closeable Window page link.
    /// </summary>
    public static AvailablePageLinks CloseableWindow => new(++_index, By.Id("close"), "closeableWindow.html");
    /// <summary>
    /// Represents the Contact Form page link.
    /// </summary>
    public static AvailablePageLinks ContactForm => new(++_index, By.Id("fname"), "forms/contactForm.html");
    /// <summary>
    /// Represents the CSS Display Property page link.
    /// </summary>
    public static AvailablePageLinks CssDisplayProperty => new(++_index, By.CssSelector("div > p.ex1"), "css/cssDisplayProperty.html");
    /// <summary>
    /// Represents the CSS Modal Dialog page link.
    /// </summary>
    public static AvailablePageLinks CssModalDialog => new(++_index, By.CssSelector("body > div > button"), "modals/cssModalDialog.html");
    /// <summary>
    /// Represents the CSS Visibility Property page link.
    /// </summary>
    public static AvailablePageLinks CssVisibilityProperty => new(++_index, By.Id("div_1"), "css/cssVisibilityProperty.html");
    /// <summary>
    /// Represents the Demo Page link.
    /// </summary>
    public static AvailablePageLinks DemoPage => new(++_index, By.Id("myForm"), "forms/demoPage.html");
    /// <summary>
    /// Represents the Draggable Lists page link.
    /// </summary>
    public static AvailablePageLinks DraggableLists => new(++_index, By.CssSelector("body > div.demo"), "draggableLists.html");
    /// <summary>
    /// Represents the Droppable Items page link.
    /// </summary>
    public static AvailablePageLinks DroppableItems => new(++_index, By.Id("draggable"), "droppableItems.html");
    /// <summary>
    /// Represents the Dynamic HTML page link.
    /// </summary>
    public static AvailablePageLinks DynamicHtml => new(++_index, By.CssSelector("input#adder"), "dynamic.html");
    /// <summary>
    /// Represents the Element In Nested Frame page link.
    /// </summary>
    public static AvailablePageLinks ElementInNestedFrame => new(++_index, By.CssSelector("iframe[name='element_in_frame']"), "frames/elementInNestedFrame.html");
    /// <summary>
    /// Represents the Element Obscured By Invisible Element page link.
    /// </summary>
    public static AvailablePageLinks ElementObscuredByInvisibleElement => new(++_index, By.Id("gLink"), "elementObscuredByInvisibleElement.html");
    /// <summary>
    /// Represents the Exit Intent page link.
    /// </summary>
    public static AvailablePageLinks ExitIntent => new(++_index, By.Id("content"), "mouse/exitIntent.html");
    /// <summary>
    /// Represents the File Upload page link.
    /// </summary>
    public static AvailablePageLinks FileUpload => new(++_index, By.CssSelector("form[name='upload_form']"), "upload.html");
    /// <summary>
    /// Represents the Fixed Footer No Scroll page link.
    /// </summary>
    public static AvailablePageLinks FixedFooterNoScroll => new(++_index, By.Id("link"), "fixedFooterNoScroll.html");
    /// <summary>
    /// Represents the Fixed Footer No Scroll Quirks Mode page link.
    /// </summary>
    public static AvailablePageLinks FixedFooterNoScrollQuirksMode => new(++_index, By.Id("link"), "fixedFooterNoScrollQuirksMode.html");
    /// <summary>
    /// Represents the Form Page link.
    /// </summary>
    public static AvailablePageLinks FormPage => new(++_index, By.CssSelector("form[name='login']"), "forms/formPage.html");
    /// <summary>
    /// Represents the Form Selection Page link.
    /// </summary>
    public static AvailablePageLinks FormSelectionPage => new(++_index, By.XPath("//h1[contains(.,'Type Stuff')]"), "forms/formSelectionPage.html");
    /// <summary>
    /// Represents the Frame Set page link.
    /// </summary>
    public static AvailablePageLinks FrameSet => new(++_index, By.CssSelector("frameset > frame[name='first']"), "frames/frameSet.html");
    /// <summary>
    /// Represents the Header Accessibility page link.
    /// </summary>
    public static AvailablePageLinks HeaderAccessibility => new(++_index, By.TagName("h1"), "accessibility/headers.html");
    /// <summary>
    /// Represents the Hidden page link.
    /// </summary>
    public static AvailablePageLinks Hidden => new(++_index, By.CssSelector("body"), "hidden.html");
    /// <summary>
    /// Represents the Hidden Table page link.
    /// </summary>
    public static AvailablePageLinks HiddenTable => new(++_index, By.TagName("p"), "hiddenTable.html");
    /// <summary>
    /// Represents the Horizontal Slider page link.
    /// </summary>
    public static AvailablePageLinks HorizontalSlider => new(++_index, By.CssSelector("#content > div > h3"), "horizontalSlider.html");
    /// <summary>
    /// Represents the Horizontal Scrollable Menu page link.
    /// </summary>
    public static AvailablePageLinks HorizontalScrollableMenu => new(++_index, By.CssSelector("div.scrollmenu"), "menus/horizontalScrollableMenu.html");
    /// <summary>
    /// Represents the Icon Buttons page link.
    /// </summary>
    public static AvailablePageLinks IconButtons => new(++_index, By.TagName("h2"), "clicks/iconButtons.html");
    /// <summary>
    /// Represents the Iframes page link.
    /// </summary>
    public static AvailablePageLinks Iframes => new(++_index, By.Id("iframe1"), "frames/iframes.html");
    /// <summary>
    /// Represents the Inputs page link.
    /// </summary>
    public static AvailablePageLinks Inputs => new(++_index, By.CssSelector("body > h1"), "inputs.html");
    /// <summary>
    /// Represents the Javascript Page link.
    /// </summary>
    public static AvailablePageLinks JavascriptPage => new(++_index, By.Id("resultContainer"), "javascriptPage.html");
    /// <summary>
    /// Represents the Keyboard Shortcut page link.
    /// </summary>
    public static AvailablePageLinks KeyboardShortcut => new(++_index, By.CssSelector("body > div"), "keyboard_shortcut.html");
    /// <summary>
    /// Represents the Large And Deep DOM page link.
    /// </summary>
    public static AvailablePageLinks LargeAndDeepDom => new(++_index, By.TagName("h3"), "largeAndDeepDom.html");
    /// <summary>
    /// Represents the Linked Image page link.
    /// </summary>
    public static AvailablePageLinks LinkedImage => new(++_index, By.CssSelector("body"), "linked_image.html");
    /// <summary>
    /// Represents the Log Entry Added page link.
    /// </summary>
    public static AvailablePageLinks LogEntryAdded => new(++_index, By.CssSelector("body > h1"), "bidi/logEntryAdded.html");
    /// <summary>
    /// Represents the Login Form page link.
    /// </summary>
    public static AvailablePageLinks LoginForm => new(++_index, By.Id("username"), "forms/loginForm.html");
    /// <summary>
    /// Represents the Login Page link.
    /// </summary>
    public static AvailablePageLinks LoginPage => new(++_index, By.Id("username"), "forms/loginPage.html");
    /// <summary>
    /// Represents the Long Content Page link.
    /// </summary>
    public static AvailablePageLinks LongContentPage => new(++_index, By.Id("imageStart"), "longContentPage.html");
    /// <summary>
    /// Represents the Macbeth page link.
    /// </summary>
    public static AvailablePageLinks Macbeth => new(++_index, By.CssSelector("h3:nth-child(2)"), "macbeth.html");
    /// <summary>
    /// Represents the Modal Options page link.
    /// </summary>
    public static AvailablePageLinks ModalOptions => new(++_index, By.Id("myBtn"), "modals/modalOptions.html");
    /// <summary>
    /// Represents the Mouseover page link.
    /// </summary>
    public static AvailablePageLinks Mouseover => new(++_index, By.Id("greenbox"), "mouse/mouseOver.html");
    /// <summary>
    /// Represents the Mouse Position Tracker page link.
    /// </summary>
    public static AvailablePageLinks MousePositionTracker => new(++_index, By.CssSelector("body > b"), "mouse/mousePositionTracker.html");
    /// <summary>
    /// Represents the Mouse Interaction page link.
    /// </summary>
    public static AvailablePageLinks MouseInteraction => new(++_index, By.CssSelector("h2"), "mouse/mouseInteraction.html");
    /// <summary>
    /// Represents the Multi-Select List page link.
    /// </summary>
    public static AvailablePageLinks MultiSelectList => new(++_index, By.Id("cars"), "multiSelect.html");
    /// <summary>
    /// Represents the Multiple Tbody Tags page link.
    /// </summary>
    public static AvailablePageLinks MultipleTbodyTags => new(++_index, By.TagName("table"), "tables/multipleTbodyTags.html");
    /// <summary>
    /// Represents the Navigation Element page link.
    /// </summary>
    public static AvailablePageLinks NavElement => new(++_index, By.TagName("nav"), "menus/navElement.html");
    /// <summary>
    /// Represents the Navigation Menu page link.
    /// </summary>
    public static AvailablePageLinks NavigationMenu => new(++_index, By.TagName("h2"), "menus/navigationMenu.html");
    /// <summary>
    /// Represents the Navigation Menu With Submenus page link.
    /// </summary>
    public static AvailablePageLinks NavigationMenuWithSubmenus => new(++_index, By.TagName("nav"), "menus/navigationMenuWithSubmenus.html");
    /// <summary>
    /// Represents the OnClick Event page link.
    /// </summary>
    public static AvailablePageLinks OnClickEvent => new(++_index, By.TagName("button"), "clicks/onclickEvent.html");
    /// <summary>
    /// Represents the Ordered Lists page link.
    /// </summary>
    public static AvailablePageLinks OrderedLists => new(++_index, By.TagName("ol"), "orderedLists.html");
    /// <summary>
    /// Represents the Page With Double Overflow Auto page link.
    /// </summary>
    public static AvailablePageLinks PageWithDoubleOverflowAuto => new(++_index, By.CssSelector("body > div:nth-child(1)"), "scrolling/pageWithDoubleOverflowAuto.html");
    /// <summary>
    /// Represents the Page With Frame Out Of View page link.
    /// </summary>
    public static AvailablePageLinks PageWithFrameOutOfView => new(++_index, By.CssSelector("iframe[name='frame']"), "scrolling/pageWithFrameOutOfView.html");
    /// <summary>
    /// Represents the Page With Hidden Element page link.
    /// </summary>
    public static AvailablePageLinks PageWithHiddenElement => new(++_index, By.CssSelector("div:last-child"), "coordinates/pageWithHiddenElement.html");
    /// <summary>
    /// Represents the Page With Invisible Element page link.
    /// </summary>
    public static AvailablePageLinks PageWithInvisibleElement => new(++_index, By.CssSelector("div:last-child"), "coordinates/pageWithInvisibleElement.html");
    /// <summary>
    /// Represents the Page With Nested Scrolling Frames page link.
    /// </summary>
    public static AvailablePageLinks PageWithNestedScrollingFrames => new(++_index, By.CssSelector("iframe[name='scrolling_frame']"), "scrolling/pageWithNestedScrollingFrames.html");
    /// <summary>
    /// Represents the Page With Nested Scrolling Frames Out Of View page link.
    /// </summary>
    public static AvailablePageLinks PageWithNestedScrollingFramesOutOfView => new(++_index, By.CssSelector("iframe[name='scrolling_frame']"), "scrolling/pageWithNestedScrollingFramesOutOfView.html");
    /// <summary>
    /// Represents the Page With OnBeforeUnload Event page link.
    /// </summary>
    public static AvailablePageLinks PageWithOnBeforeUnloadEvent => new(++_index, By.Id("link_1"), "pageWithOnBeforeUnload.html");
    /// <summary>
    /// Represents the Page With OnLoad Event page link.
    /// </summary>
    public static AvailablePageLinks PageWithOnLoadEvent => new(++_index, By.CssSelector("body > p"), "pageWithOnLoad.html");
    /// <summary>
    /// Represents the Page With Partially Hidden Element page link.
    /// </summary>
    public static AvailablePageLinks PageWithPartiallyHiddenElement => new(++_index, By.XPath("//div/div[contains(.,'Placeholder')]"), "scrolling/pageWithPartiallyHiddenElement.html");
    /// <summary>
    /// Represents the Page With Scrolling Frame page link.
    /// </summary>
    public static AvailablePageLinks PageWithScrollingFrame => new(++_index, By.CssSelector("iframe[name='scrolling_frame']"), "scrolling/pageWithScrollingFrame.html");
    /// <summary>
    /// Represents the Page With Scrolling Frame Out Of View page link.
    /// </summary>
    public static AvailablePageLinks PageWithScrollingFrameOutOfView => new(++_index, By.CssSelector("iframe[name='scrolling_frame']"), "scrolling/pageWithScrollingFrameOutOfView.html");
    /// <summary>
    /// Represents the Page With Tall Frame page link.
    /// </summary>
    public static AvailablePageLinks PageWithTallFrame => new(++_index, By.CssSelector("iframe[name='tall_frame']"), "scrolling/pageWithTallFrame.html");
    /// <summary>
    /// Represents the Page With Y Overflow Auto page link.
    /// </summary>
    public static AvailablePageLinks PageWithYOverflowAuto => new(++_index, By.CssSelector("div > div > a#link"), "scrolling/pageWithYOverflowAuto.html");
    /// <summary>
    /// Represents the Pseudo Elements page link.
    /// </summary>
    public static AvailablePageLinks PseudoElements => new(++_index, By.CssSelector("body > p"), "pseudo/pseudoElements.html");
    /// <summary>
    /// Represents the Radio Buttons page link.
    /// </summary>
    public static AvailablePageLinks RadioButtons => new(++_index, By.Id("radio_1"), "radioButtons.html");
    /// <summary>
    /// Represents the Relative Locators page link.
    /// </summary>
    public static AvailablePageLinks RelativeLocators => new(++_index, By.Id("above"), "locators/relativeLocators.html");
    /// <summary>
    /// Represents the Sample PDF Download page link.
    /// </summary>
    public static AvailablePageLinks SamplePdfDownload => new(++_index, By.CssSelector("a[href$='150kB.pdf']"), "downloads/samplePdfDownloadExamples.html");
    /// <summary>
    /// Represents the Scalable Vector Graphics page link.
    /// </summary>
    public static AvailablePageLinks ScalableVectorGraphics => new(++_index, By.ClassName("layout-toggle"), "scalableVectorGraphics.html");
    /// <summary>
    /// Represents the Scroll page link.
    /// </summary>
    public static AvailablePageLinks Scroll => new(++_index, By.TagName("ul"), "scrolling/scroll.html");
    /// <summary>
    /// Represents the Scroll 2 page link.
    /// </summary>
    public static AvailablePageLinks Scroll2 => new(++_index, By.TagName("ul"), "scrolling/scroll2.html");
    /// <summary>
    /// Represents the Scroll 3 page link.
    /// </summary>
    public static AvailablePageLinks Scroll3 => new(++_index, By.CssSelector("body"), "scrolling/scroll3.html");
    /// <summary>
    /// Represents the Scroll 4 page link.
    /// </summary>
    public static AvailablePageLinks Scroll4 => new(++_index, By.CssSelector("body"), "scrolling/scroll4.html");
    /// <summary>
    /// Represents the Scroll 5 page link.
    /// </summary>
    public static AvailablePageLinks Scroll5 => new(++_index, By.CssSelector("body > div"), "scrolling/scroll5.html");
    /// <summary>
    /// Represents the Scroll To Out Of Bounds Overflow page link.
    /// </summary>
    public static AvailablePageLinks ScrollToOutOfBoundsOverflow => new(++_index, By.TagName("table"), "scrolling/scrollToOutOfBoundsOverflow.html");
    /// <summary>
    /// Represents the Select Page page link.
    /// </summary>
    public static AvailablePageLinks SelectPage => new(++_index, By.CssSelector("select#selectWithoutMultiple"), "selectPage.html");
    /// <summary>
    /// Represents the Selectable Items Page link.
    /// </summary>
    public static AvailablePageLinks SelectableItemsPage => new(++_index, By.CssSelector("div.demo"), "selectableItems.html");
    /// <summary>
    /// Represents the Shadow Root Page Link page link.
    /// </summary>
    public static AvailablePageLinks ShadowRootPageLink => new(++_index, By.CssSelector("custom-checkbox-element"), "shadowRootPage.html");
    /// <summary>
    /// Represents the Show Hide Radio Buttons page link.
    /// </summary>
    public static AvailablePageLinks ShowHideRadioButtons => new(++_index, By.CssSelector("div.container"), "showHideRadioButtons.html");
    /// <summary>
    /// Represents the Simple page link.
    /// </summary>
    public static AvailablePageLinks Simple => new(++_index, By.TagName("ul"), "accessibility/simple.html");
    /// <summary>
    /// Represents the Simple Test page link.
    /// </summary>
    public static AvailablePageLinks SimpleTest => new(++_index, By.CssSelector("h1"), "simpleTest.html");
    /// <summary>
    /// Represents the Simple Test Page page link.
    /// </summary>
    public static AvailablePageLinks SimpleTestPage => new(++_index, By.Id("div_1"), "simpleTestPage.html");
    /// <summary>
    /// Represents the Single Select Element page link.
    /// </summary>
    public static AvailablePageLinks SingleSelectElement => new(++_index, By.Id("cars"), "singleSelect.html");
    /// <summary>
    /// Represents the Slow Loading Alert page link.
    /// </summary>
    public static AvailablePageLinks SlowLoadingAlert => new(++_index, By.TagName("button"), "alerts/slowLoadingAlert.html");
    /// <summary>
    /// Represents the Slow Loading Iframes page link.
    /// </summary>
    public static AvailablePageLinks SlowLoadingIframes => new(++_index, By.CssSelector("body"), "frames/slowLoadingIframes.html");
    /// <summary>
    /// Represents the Span Elements page link.
    /// </summary>
    public static AvailablePageLinks SpanElements => new(++_index, By.CssSelector("p > span:first-child"), "spanElements.html");
    /// <summary>
    /// Represents the Sortable Table page link.
    /// </summary>
    public static AvailablePageLinks SortableTable => new(++_index, By.TagName("table"), "tables/sortableTable.html");
    /// <summary>
    /// Represents the Styled Page page link.
    /// </summary>
    public static AvailablePageLinks StyledPage => new(++_index, By.CssSelector("form > input[name='searchBox']"), "styledPage.html");
    /// <summary>
    /// Represents the Tables page link.
    /// </summary>
    public static AvailablePageLinks Tables => new(++_index, By.Id("table_1"), "tables/tables.html");
    /// <summary>
    /// Represents the Table With Fixed Header page link.
    /// </summary>
    public static AvailablePageLinks TableWithFixedHeader => new(++_index, By.Id("table_1"), "tables/tableWithFixedHeader.html");
    /// <summary>
    /// Represents the Text Area page link.
    /// </summary>
    public static AvailablePageLinks TextArea => new(++_index, By.TagName("h1"), "textArea.html");
    /// <summary>
    /// Represents the Text Input page link.
    /// </summary>
    public static AvailablePageLinks TextInput => new(++_index, By.Id("textInput"), "textInput.html");
    /// <summary>
    /// Represents the UnOrdered List page link.
    /// </summary>
    public static AvailablePageLinks UnOrderedList => new(++_index, By.TagName("ul"), "unorderedList.html");
    /// <summary>
    /// Represents the UnOrdered List With Checkboxes page link.
    /// </summary>
    public static AvailablePageLinks UnOrderedListWithCheckboxes => new(++_index, By.TagName("ul"), "unorderedListWithCheckboxes.html");
    /// <summary>
    /// Represents the Very Large Canvas page link.
    /// </summary>
    public static AvailablePageLinks VeryLargeCanvas => new(++_index, By.CssSelector("body > div#result"), "veryLargeCanvas.html");
    /// <summary>
    /// Represents the Web Accessibility page link.
    /// </summary>
    public static AvailablePageLinks WebAccessibility => new(++_index, By.CssSelector("form > fieldset > legend"), "accessibility/webAccessibility.html");
    /// <summary>
    /// Represents the Xhtml Test page link.
    /// </summary>
    public static AvailablePageLinks XhtmlTest => new(++_index, By.CssSelector("body > div"), "xhtml/xhtmlTest.html");

    /// <summary>
    /// Gets a collection of all available page links, ordered by relative path.
    /// </summary>
    public static IEnumerable<AvailablePageLinks> GetAvailablePageLinks => typeof(AvailablePageLinks).GetProperties(BindingFlags.Public | BindingFlags.Static)
        .Where(p => p.PropertyType == typeof(AvailablePageLinks))
        .Select(x => x.GetValue(null))
        .OfType<AvailablePageLinks>()
        .OrderBy(apl => apl.RelativePath)?
        .ToList();

    /// <summary>
    /// Initializes a new instance of the <see cref="AvailablePageLinks"/> class with the specified index, locator, and relative path.
    /// </summary>
    /// <param name="index">The index of the page link.</param>
    /// <param name="by">The Selenium locator for the page link.</param>
    /// <param name="relativePath">The relative path to the page.</param>
    private AvailablePageLinks(int index, By by, string relativePath)
    {
        Index = index;
        Locator = by;
        RelativePath = relativePath;
    }

    private static int _index;
}