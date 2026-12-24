using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies the available test page titles and their descriptions for UI automation tests.
/// </summary>
public enum TestPageTitles
{
    /// <summary>Title of the actual XHTML page.</summary>
    [Description("Title")] ActualXhtmlPage,
    /// <summary>Title for the Ajax page.</summary>
    [Description("selenium.dev/selenium/web/ajaxy_page.html")] AjaxPage,
    /// <summary>Title for the Alerts page.</summary>
    [Description("Testing Alerts")] Alerts,
    /// <summary>Title for the Attributes page.</summary>
    [Description("selenium.dev/selenium/web/attributes.html")] Attributes,
    /// <summary>Title for the Bidi Empty Page.</summary>
    [Description("selenium.dev/selenium/web/bidi/emptyPage.html")] BidiEmptyPage,
    /// <summary>Title for the Bidi Log Entry Added page.</summary>
    [Description("selenium.dev/selenium/web/bidi/logEntryAdded.html")] BidiLogentryAdded,
    /// <summary>Title for the Bidi Redirected page.</summary>
    [Description("selenium.dev/selenium/web/bidi/redirected.html")] BidiRedirected,
    /// <summary>Title for the Bidi Redirected HttpEquiv page.</summary>
    [Description("selenium.dev/selenium/web/bidi/redirected.html")] BidiRedirectedHttpEquiv,
    /// <summary>Title for the Bidi Release Action page.</summary>
    [Description("Test Actions")] BidiReleaseAction,
    /// <summary>Title for the Bidi Script Test Access Property page.</summary>
    [Description("selenium.dev/selenium/web/bidi/scriptTestAccessProperty.html")] BidiScriptTestAccessProperty,
    /// <summary>Title for the Bidi Script Test Remove Property page.</summary>
    [Description("selenium.dev/selenium/web/bidi/scriptTestRemoveProperty.html")] BidiScriptTestRemoveProperty,
    /// <summary>Title for the Blank page.</summary>
    [Description("blank")] Blank,
    /// <summary>Title for the Body Typing Test page.</summary>
    [Description("Testing Typing into body")] BodyTypingTest,
    /// <summary>Title for the Boolean Attributes page.</summary>
    [Description("Elements with boolean attributes")] BooleanAttributes,
    /// <summary>Title for the Child Child Page.</summary>
    [Description("Depth one child page")] ChildChildPage,
    /// <summary>Title for the Child Grandchild Grandchild Page.</summary>
    [Description("Depth two child page")] ChildGrandchildGrandchildPage,
    /// <summary>Title for the Click Event Page.</summary>
    [Description("Testing click events")] ClickEventPage,
    /// <summary>Title for the Click Frames page.</summary>
    [Description("click frames")] ClickFrames,
    /// <summary>Title for the Click Hijacking page.</summary>
    [Description("click-jacking")] ClickHijacking,
    /// <summary>Title for the Click Out Of Bounds page.</summary>
    [Description("selenium.dev/selenium/web/click_out_of_bounds.html")] ClickOutOfBounds,
    /// <summary>Title for the Click Out Of Bounds Overflow page.</summary>
    [Description("selenium.dev/selenium/web/click_out_of_bounds_overflow.html")] ClickOutOfBoundsOverflow,
    /// <summary>Title for the Click RTL page.</summary>
    [Description("RTL test")] ClickRtl,
    /// <summary>Title for the Click Source page.</summary>
    [Description("ClickActions Source")] ClickSource,
    /// <summary>Title for the Clicks Surrounding Strong Tag test.</summary>
    [Description("ClickTest_testClicksASurroundingStrongTag")] ClickTestsClicksSurroundingStrongTag,
    /// <summary>Title for the Click Iframe test.</summary>
    [Description("click iframe")] ClickTestsClickIframe,
    /// <summary>Title for the Click In Iframe test.</summary>
    [Description("click in iframe")] ClickTestsClickInIframe,
    /// <summary>Title for the Click Disabled Element test.</summary>
    [Description("Clicking on a disabled element")] ClickTestsDisabledElement,
    /// <summary>Title for the Click Disappearing Element test.</summary>
    [Description("An element that disappears on click")] ClickTestsDisappearingElement,
    /// <summary>Title for the Click Google Map test.</summary>
    [Description("Google Image Map")] ClickTestsGoogleMap,
    /// <summary>Title for the Click HTML5 Submit Buttons test.</summary>
    [Description("HTML5 Submit Buttons")] ClickTestsHtml5SubmitButtons,
    /// <summary>Title for the Click Issue 5237 test.</summary>
    [Description("Sample page for issue 5237")] ClickTestsIssue5237,
    /// <summary>Title for the Click Issue 5237 Frame test.</summary>
    [Description("selenium.dev/selenium/web/click_tests/issue5237_frame.html")] ClickTestsIssue5237Frame,
    /// <summary>Title for the Click Issue 5237 Target test.</summary>
    [Description("Target page for issue 5237")] ClickTestsIssue5237Target,
    /// <summary>Title for the Click Link That Wraps test.</summary>
    [Description("Link that continues on next line")] ClickTestsLinkThatWraps,
    /// <summary>Title for the Click Tests Mapped Page 1.</summary>
    [Description("Target Page 1")] ClickTestsMappedPage1,
    /// <summary>Title for the Click Tests Mapped Page 2.</summary>
    [Description("Target Page 2")] ClickTestsMappedPage2,
    /// <summary>Title for the Click Tests Mapped Page 3.</summary>
    [Description("Target Page 3")] ClickTestsMappedPage3,
    /// <summary>Title for the Click Tests Overlapping Elements test.</summary>
    [Description("An element that disappears on click")] ClickTestsOverlappingElements,
    /// <summary>Title for the Click Tests Partially Overlapping Elements test.</summary>
    [Description("An element that disappears on click")] ClickTestsPartiallyOverlappingElements,
    /// <summary>Title for the Click Tests Span That Wraps test.</summary>
    [Description("Link that continues on next line")] ClickTestsSpanThatWraps,
    /// <summary>Title for the Click Tests Submitted Page.</summary>
    [Description("Submitted Successfully!")] ClickTestsSubmittedPage,
    /// <summary>Title for the Click Tests Wrapped Overlapping Elements test.</summary>
    [Description("A wrapped element with overlapped first part")] ClickTestsWrappedOverlappingElements,
    /// <summary>Title for the Click Too Big test.</summary>
    [Description("selenium.dev/selenium/web/click_too_big.html")] ClickTooBig,
    /// <summary>Title for the Click Too Big In Frame test.</summary>
    [Description("This page has iframes")] ClickTooBigInFrame,
    /// <summary>Title for the Clicks page.</summary>
    [Description("clicks")] Clicks,
    /// <summary>Title for the Closeable Window page.</summary>
    [Description("closeable window")] CloseableWindow,
    /// <summary>Title for the CN Test page.</summary>
    [Description("selenium.dev/selenium/web/cn-test.html")] CnTest,
    /// <summary>Title for the Color Page.</summary>
    [Description("Color Page")] ColorPage,
    /// <summary>Title for the Const JS page.</summary>
    [Description("selenium.dev/selenium/web/const_js.html")] ConstJs,
    /// <summary>Title for the Content Editable page.</summary>
    [Description("Testing content editable")] ContentEditable,
    /// <summary>Title for the Cookies page.</summary>
    [Description("Testing cookies")] Cookies,
    /// <summary>Title for the Coordinates Tests Element In Frame page.</summary>
    [Description("Welcome Page")] CoordinatesTestsElementInFrame,
    /// <summary>Title for the Coordinates Tests Element In Nested Frame page.</summary>
    [Description("Welcome Page")] CoordinatesTestsElementInNestedFrame,
    /// <summary>Title for the Coordinates Tests Page With Element Out Of View.</summary>
    [Description("Page With Element Out Of View")] CoordinatesTestsPageWithElementOutOfView,
    /// <summary>Title for the Coordinates Tests Page With Empty Element.</summary>
    [Description("Page With Empty Element")] CoordinatesTestsPageWithEmptyElement,
    /// <summary>Title for the Coordinates Tests Page With Fixed Element.</summary>
    [Description("Page With Fixed Element")] CoordinatesTestsPageWithFixedElement,
    /// <summary>Title for the Coordinates Tests Page With Hidden Element.</summary>
    [Description("Page With Hidden Element")] CoordinatesTestsPageWithHiddenElement,
    /// <summary>Title for the Coordinates Tests Page With Invisible Element.</summary>
    [Description("Page With Invisible Element")] CoordinatesTestsPageWithInvisibleElement,
    /// <summary>Title for the Coordinates Tests Page With Transparent Element.</summary>
    [Description("Page With Transparent Element")] CoordinatesTestsPageWithTransparentElement,
    /// <summary>Title for the Coordinates Tests Simple Page.</summary>
    [Description("Simple Page")] CoordinatesTestsSimplePage,
    /// <summary>Title for the CSS Transform page.</summary>
    [Description("selenium.dev/selenium/web/cssTransform.html")] CssTransform,
    /// <summary>Title for the CSS Transform 2 page.</summary>
    [Description("selenium.dev/selenium/web/cssTransform2.html")] CssTransform2,
    /// <summary>Title for the DevTools Console Test page.</summary>
    [Description("selenium.dev/selenium/web/devToolsConsoleTest.html")] DevToolsConsoleTest,
    /// <summary>Title for the DevTools Profiler Test page.</summary>
    [Description("The HTML5 Herald")] DevToolsProfilerTest,
    /// <summary>Title for the DevTools Request Interception Test page.</summary>
    [Description("DevTools Request Interception Test")] DevToolsRequestInterceptionTest,
    /// <summary>Title for the Document Write In Onload page.</summary>
    [Description("selenium.dev/selenium/web/document_write_in_onload.html")] DocumentWriteInOnload,
    /// <summary>Title for the Downloads Download page.</summary>
    [Description("Downloads")] DownloadsDownload,
    /// <summary>Title for the Drag And Drop Inside Scrolled Div page.</summary>
    [Description("selenium.dev/selenium/web/dragAndDropInsideScrolledDiv.html")] DragAndDropInsideScrolledDiv,
    /// <summary>Title for the Drag And Drop Test page.</summary>
    [Description("selenium.dev/selenium/web/dragAndDropTest.html")] DragAndDropTest,
    /// <summary>Title for the Drag Drop Overflow page.</summary>
    [Description("selenium.dev/selenium/web/dragDropOverflow.html")] DragDropOverflow,
    /// <summary>Title for the Draggable Lists page.</summary>
    [Description("jQuery UI Sortable - Connect lists")] DraggableLists,
    /// <summary>Title for the Droppable Items page.</summary>
    [Description("jQuery UI Droppable - Default Demo")] DroppableItems,
    /// <summary>Title for the Dynamic page.</summary>
    [Description("selenium.dev/selenium/web/dynamic.html")] Dynamic,
    /// <summary>Title for the Dynamically Modified Page.</summary>
    [Description("Delayed remove of an element")] DynamicallyModifiedPage,
    /// <summary>Title for the Element Obscured By Invisible Element page.</summary>
    [Description("Selenium Test")] Elementobscuredbyinvisibleelement,
    /// <summary>Title for the Errors page.</summary>
    [Description("selenium.dev/selenium/web/errors.html")] Errors,
    /// <summary>Title for the Fedcm page.</summary>
    [Description("selenium.dev/selenium/web/fedcm/fedcm.html")] Fedcm,
    /// <summary>Title for the Fixed Footer No Scroll page.</summary>
    [Description("Fixed footer with no scrollbar")] FixedFooterNoScroll,
    /// <summary>Title for the Fixed Footer No Scroll Quirks Mode page.</summary>
    [Description("Fixed footer with no scrollbar")] FixedFooterNoScrollQuirksMode,
    /// <summary>Title for the Form Page.</summary>
    [Description("We Leave From Here")] FormPage,
    /// <summary>Title for the Form Selection Page.</summary>
    [Description("Testing Typing into body")] FormSelectionPage,
    /// <summary>Title for the Form Handling JS Submit page.</summary>
    [Description("Form with JS action")] FormHandlingJsSubmit,
    /// <summary>Title for the Frame Page 3.</summary>
    [Description("inner")] FramePage3,
    /// <summary>Title for the Frame Scroll Child page.</summary>
    [Description("Child frame")] FrameScrollChild,
    /// <summary>Title for the Frame Scroll Page.</summary>
    [Description("Welcome Page")] FrameScrollPage,
    /// <summary>Title for the Frame Scroll Parent page.</summary>
    [Description("Welcome Page")] FrameScrollParent,
    /// <summary>Title for the Frame With Animals page.</summary>
    [Description("This page has iframes")] FrameWithAnimals,
    /// <summary>Title for the Frame Switching Tests Bug 4876 page.</summary>
    [Description("Test issue 4876")] FrameSwitchingTestsBug4876,
    /// <summary>Title for the Frame Switching Tests Bug 4876 IFrame page.</summary>
    [Description("selenium.dev/selenium/web/frame_switching_tests/bug4876_iframe.html")] FrameSwitchingTestsBug4876IFrame,
    /// <summary>Title for the Frame Switching Tests Deleting Frame page.</summary>
    [Description("Deleting frame: main page")] FrameSwitchingTestsDeletingFrame,
    /// <summary>Title for the Frame Switching Tests Deleting Frame Iframe page.</summary>
    [Description("Deleting frame: iframe")] FrameSwitchingTestsDeletingFrameIframe,
    /// <summary>Title for the Frame Switching Tests Deleting Frame Iframe 2 page.</summary>
    [Description("Deleting frame: iframe 2")] FrameSwitchingTestsDeletingFrameIframe2,
    /// <summary>Title for the Frameset page.</summary>
    [Description("Unique title")] Frameset,
    /// <summary>Title for the Frameset Page 2.</summary>
    [Description("selenium.dev/selenium/web/framesetPage2.html")] FramesetPage2,
    /// <summary>Title for the Frameset Page 3.</summary>
    [Description("selenium.dev/selenium/web/framesetPage3.html")] FramesetPage3,
    /// <summary>Title for the Global Scope page.</summary>
    [Description("Global scope")] GlobalScope,
    /// <summary>Title for the Hidden page.</summary>
    [Description("selenium.dev/selenium/web/hidden.html")] Hidden,
    /// <summary>Title for the Hidden Partially page.</summary>
    [Description("selenium.dev/selenium/web/hidden_partially.html")] HiddenPartially,
    /// <summary>Title for the HTML5 Status page.</summary>
    [Description("Online")] Html5Status,
    /// <summary>Title for the HTML5 page.</summary>
    [Description("HTML5")] Html5Page,
    /// <summary>Title for the ID Elements page.</summary>
    [Description("selenium.dev/selenium/web/idElements.html")] IdElements,
    /// <summary>Title for the Iframe At Bottom page.</summary>
    [Description("This page has iframes")] IframeAtBottom,
    /// <summary>Title for the Iframe With Alert page.</summary>
    [Description("selenium.dev/selenium/web/iframeWithAlert.html")] IframeWithAlert,
    /// <summary>Title for the Iframe With Iframe page.</summary>
    [Description("selenium.dev/selenium/web/iframeWithIframe.html")] IframeWithIframe,
    /// <summary>Title for the Iframes page.</summary>
    [Description("This page has iframes")] Iframes,
    /// <summary>Title for the Index page.</summary>
    [Description("Index of Available Pages")] Index,
    /// <summary>Title for the Available Pages Index page.</summary>
    [Description("Available Pages Index")] AvailablePagesIndex,
    /// <summary>Title for the Available Pages Table page.</summary>
    [Description("Available Pages Table")] AvailablePagesTable,
    /// <summary>Title for the Injectable Content page.</summary>
    [Description("random numbers")] InjectableContent,
    /// <summary>Title for the Inputs page.</summary>
    [Description("inputs")] Inputs,
    /// <summary>Title for the JavaScript Enhanced Form page.</summary>
    [Description("Javascript Enhanced Page")] JavaScriptEnhancedForm,
    /// <summary>Title for the Javascript Page.</summary>
    [Description("Testing Javascript")] JavascriptPage,
    /// <summary>Title for the Key Logger page.</summary>
    [Description("Testing Key Events")] KeyLogger,
    /// <summary>Title for the Key Tests Remove On Keypress page.</summary>
    [Description("selenium.dev/selenium/web/key_tests/remove_on_keypress.html")] KeyTestsRemoveOnKeypress,
    /// <summary>Title for the Keyboard Shortcut page.</summary>
    [Description("selenium.dev/selenium/web/keyboard_shortcut.html")] KeyboardShortcut,
    /// <summary>Title for the Linked Image page.</summary>
    [Description("Linking with an image")] LinkedImage,
    /// <summary>Title for the Locators Tests Boolean Attribute Selected page.</summary>
    [Description("Boolean Attribute Selected")] LocatorsTestsBooleanAttributeSelected,
    /// <summary>Title for the Locators Tests Boolean Attribute Selected HTML4 page.</summary>
    [Description("Boolean Attribute Selected")] LocatorsTestsBooleanAttributeSelectedHtml4,
    /// <summary>Title for the Log Entry Added page.</summary>
    [Description("selenium.dev/selenium/web/bidi/logEntryAdded.html")] LogEntryAdded,
    /// <summary>Title for the Login page.</summary>
    [Description("LoginPage")] Login,
    /// <summary>Title for the Long Content Page.</summary>
    [Description("TouchLongContent")] LongContentPage,
    /// <summary>Title for the Macbeth page.</summary>
    [Description("Macbeth: Entire Play")] Macbeth,
    /// <summary>Title for the Map Visibility page.</summary>
    [Description("Map test page")] MapVisibility,
    /// <summary>Title for the Messages page.</summary>
    [Description("selenium.dev/selenium/web/messages.html")] Messages,
    /// <summary>Title for the Meta Redirect page.</summary>
    [Description("We Arrive Here")] MetaRedirect,
    /// <summary>Title for the Missed JS Reference page.</summary>
    [Description("Example page")] MissedJsReference,
    /// <summary>Title for the Modal Dialogs Modal 1 page.</summary>
    [Description("First Modal")] ModalDialogsModal1,
    /// <summary>Title for the Modal Dialogs Modal 2 page.</summary>
    [Description("Second Modal")] ModalDialogsModal2,
    /// <summary>Title for the Modal Dialogs Modal 3 page.</summary>
    [Description("Third Modal")] ModalDialogsModal3,
    /// <summary>Title for the Modal Dialogs Modal Index page.</summary>
    [Description("Main window")] ModalDialogsModalIndex,
    /// <summary>Title for the Mouseover page.</summary>
    [Description("selenium.dev/selenium/web/mouseOver.html")] Mouseover,
    /// <summary>Title for the Mouse Position Tracker page.</summary>
    [Description("selenium.dev/selenium/web/mousePositionTracker.html")] MousePositionTracker,
    /// <summary>Title for the Mouse Interaction page.</summary>
    [Description("BasicMouseInterfaceTest")] MouseInteraction,
    /// <summary>Title for the Nested Elements page.</summary>
    [Description("selenium.dev/selenium/web/nestedElements.html")] NestedElements,
    /// <summary>Title for the Overflow Body page.</summary>
    [Description("The Visibility of Everyday Things")] OverflowBody,
    /// <summary>Title for the Overflow X Auto Y Auto page.</summary>
    [Description("Page with overflow")] OverflowXAutoYAuto,
    /// <summary>Title for the Overflow X Auto Y Hidden page.</summary>
    [Description("Page with overflow")] OverflowXAutoYHidden,
    /// <summary>Title for the Overflow X Auto Y Scroll page.</summary>
    [Description("Page with overflow")] OverflowXAutoYScroll,
    /// <summary>Title for the Overflow X Hidden Y Auto page.</summary>
    [Description("Page with overflow")] OverflowXHiddenYAuto,
    /// <summary>Title for the Overflow X Hidden Y Hidden page.</summary>
    [Description("Page with overflow")] OverflowXHiddenYHidden,
    /// <summary>Title for the Overflow X Hidden Y Scroll page.</summary>
    [Description("Page with overflow")] OverflowXHiddenYScroll,
    /// <summary>Title for the Overflow X Scroll Y Auto page.</summary>
    [Description("Page with overflow")] OverflowXScrollYAuto,
    /// <summary>Title for the Overflow X Scroll Y Hidden page.</summary>
    [Description("Page with overflow")] OverflowXScrollYHidden,
    /// <summary>Title for the Overflow X Scroll Y Scroll page.</summary>
    [Description("Page with overflow")] OverflowXScrollYScroll,
    /// <summary>Title for the Page With OnBeforeUnload Message page.</summary>
    [Description("Page with OnBeforeUnload handler")] PageWithOnBeforeUnloadMessage,
    /// <summary>Title for the Page With Onload page.</summary>
    [Description("selenium.dev/selenium/web/pageWithOnLoad.html")] PageWithOnload,
    /// <summary>Title for the Page With OnUnload page.</summary>
    [Description("selenium.dev/selenium/web/pageWithOnUnload.html")] PageWithOnUnload,
    /// <summary>Title for the Page With Link To Slow Loading Page.</summary>
    [Description("selenium.dev/selenium/web/page_with_link_to_slow_loading_page.html")] PageWithLinkToSlowLoadingPage,
    /// <summary>Title for the Pointer Actions page.</summary>
    [Description("Test Actions")] PointerActionsPage,
    /// <summary>Title for the Post Form page.</summary>
    [Description("selenium.dev/selenium/web/postForm.html")] PostForm,
    /// <summary>Title for the Print Page.</summary>
    [Description("selenium.dev/selenium/web/printPage.html")] PrintPage,
    /// <summary>Title for Proxy Page 1.</summary>
    [Description("Page 1")] ProxyPage1,
    /// <summary>Title for Proxy Page 2.</summary>
    [Description("Page 2")] ProxyPage2,
    /// <summary>Title for Proxy Page 3.</summary>
    [Description("Page 3")] ProxyPage3,
    /// <summary>Title for the Readonly Page.</summary>
    [Description("selenium.dev/selenium/web/readOnlyPage.html")] ReadonlyPage,
    /// <summary>Title for the Rectangles page.</summary>
    [Description("Rectangles")] Rectangles,
    /// <summary>Title for the Redirected page.</summary>
    [Description("selenium.dev/selenium/web/bidi/redirected.html")] Redirected,
    /// <summary>Title for the Redirected HttpEquiv page.</summary>
    [Description("selenium.dev/selenium/web/bidi/redirected.html")] RedirectedHttpEquiv,
    /// <summary>Title for the Relative Locators page.</summary>
    [Description("Relative Locators")] RelativeLocators,
    /// <summary>Title for the Result Page.</summary>
    [Description("We Arrive Here")] ResultPage,
    /// <summary>Title for the Rich Text page.</summary>
    [Description("selenium.dev/selenium/web/rich_text.html")] RichText,
    /// <summary>Title for the Safari Frames Benchmark page.</summary>
    [Description("selenium.dev/selenium/web/safari/frames_benchmark.html")] SafariFramesBenchmark,
    /// <summary>Title for the Screen Screen page.</summary>
    [Description("screen test")] ScreenScreen,
    /// <summary>Title for the Screen Screen Frame 1 page.</summary>
    [Description("screen frame1")] ScreenScreenFrame1,
    /// <summary>Title for the Screen Screen Frame 2 page.</summary>
    [Description("screen frame2")] ScreenScreenFrame2,
    /// <summary>Title for the Screen Screen Frames page.</summary>
    [Description("screen test")] ScreenScreenFrames,
    /// <summary>Title for the Screen Screen Iframes page.</summary>
    [Description("Screen test")] ScreenScreenIframes,
    /// <summary>Title for the Screen Screen Too Long page.</summary>
    [Description("screen test")] ScreenScreenTooLong,
    /// <summary>Title for the Screen Screen X Long page.</summary>
    [Description("screen test")] ScreenScreenXLong,
    /// <summary>Title for the Screen Screen X Too Long page.</summary>
    [Description("screen test")] ScreenScreenXTooLong,
    /// <summary>Title for the Screen Screen Y Long page.</summary>
    [Description("screen test")] ScreenScreenYLong,
    /// <summary>Title for the Screen Screen Y Too Long page.</summary>
    [Description("screen test")] ScreenScreenYTooLong,
    /// <summary>Title for the Scroll page.</summary>
    [Description("Page with overflow")] Scroll,
    /// <summary>Title for the Scroll 2 page.</summary>
    [Description("selenium.dev/selenium/web/scroll2.html")] Scroll2,
    /// <summary>Title for the Scroll 3 page.</summary>
    [Description("selenium.dev/selenium/web/scroll3.html")] Scroll3,
    /// <summary>Title for the Scroll 4 page.</summary>
    [Description("selenium.dev/selenium/web/scroll4.html")] Scroll4,
    /// <summary>Title for the Scroll 5 page.</summary>
    [Description("selenium.dev/selenium/web/scroll5.html")] Scroll5,
    /// <summary>Title for the Scrolling Page.</summary>
    [Description("Test Actions")] ScrollingPage,
    /// <summary>Title for the Scrolling Tests Frame With Height Above 200 page.</summary>
    [Description("Child frame")] ScrollingTestsFrameWithHeightAbove200,
    /// <summary>Title for the Scrolling Tests Frame With Height Above 2000 page.</summary>
    [Description("Child frame")] ScrollingTestsFrameWithHeightAbove2000,
    /// <summary>Title for the Scrolling Tests Frame With Nested Scrolling Frame page.</summary>
    [Description("Welcome Page")] ScrollingTestsFrameWithNestedScrollingFrame,
    /// <summary>Title for the Scrolling Tests Frame With Nested Scrolling Frame Out Of View page.</summary>
    [Description("Welcome Page")] ScrollingTestsFrameWithNestedScrollingFrameOutOfView,
    /// <summary>Title for the Scrolling Tests Frame With Small Height page.</summary>
    [Description("Child frame")] ScrollingTestsFrameWithSmallHeight,
    /// <summary>Title for the Scrolling Tests Page With Double Overflow Auto page.</summary>
    [Description("Page with overflow: auto")] ScrollingTestsPageWithDoubleOverflowAuto,
    /// <summary>Title for the Scrolling Tests Page With Frame Out Of View page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithFrameOutOfView,
    /// <summary>Title for the Scrolling Tests Page With Nested Scrolling Frames page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithNestedScrollingFrames,
    /// <summary>Title for the Scrolling Tests Page With Nested Scrolling Frames Out Of View page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithNestedScrollingFramesOutOfView,
    /// <summary>Title for the Scrolling Tests Page With Non Scrolling Frame page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithNonScrollingFrame,
    /// <summary>Title for the Scrolling Tests Page With Partially Hidden Element page.</summary>
    [Description("Page with partially hidden element")] ScrollingTestsPageWithPartiallyHiddenElement,
    /// <summary>Title for the Scrolling Tests Page With Scrolling Frame page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithScrollingFrame,
    /// <summary>Title for the Scrolling Tests Page With Scrolling Frame Out Of View page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithScrollingFrameOutOfView,
    /// <summary>Title for the Scrolling Tests Page With Tall Frame page.</summary>
    [Description("Welcome Page")] ScrollingTestsPageWithTallFrame,
    /// <summary>Title for the Scrolling Tests Page With Y Overflow Auto page.</summary>
    [Description("Page with overflow: auto")] ScrollingTestsPageWithYOverflowAuto,
    /// <summary>Title for the Scrolling Tests Target Page.</summary>
    [Description("Clicked Successfully!")] ScrollingTestsTargetPage,
    /// <summary>Title for the Select Page.</summary>
    [Description("Multiple Selection test page")] SelectPage,
    /// <summary>Title for the Selectable Items page.</summary>
    [Description("jQuery UI Selectable - Default functionality")] SelectableItems,
    /// <summary>Title for the Session Cookie page.</summary>
    [Description("selenium.dev/selenium/web/sessionCookie.html")] SessionCookie,
    /// <summary>Title for the Session Cookie Dest page.</summary>
    [Description("Session cookie destination")] SessionCookieDest,
    /// <summary>Title for the Shadow Root Page.</summary>
    [Description("Shadow Root Page")] ShadowRootPage,
    /// <summary>Title for the Simple Test page.</summary>
    [Description("Hello WebDriver")] SimpleTest,
    /// <summary>Title for the Single Text Input page.</summary>
    [Description("BasicKeyboardInterfaceTest")] SingleTextInput,
    /// <summary>Title for the Slow Loading Alert page.</summary>
    [Description("slowLoadingAlert")] SlowLoadingAlert,
    /// <summary>Title for the Slow Loading Resource Page.</summary>
    [Description("This page loads something slowly")] SlowLoadingResourcePage,
    /// <summary>Title for the Slow Loading Iframes page.</summary>
    [Description("Page with slow loading iFrames")] SlowLoadingIframes,
    /// <summary>Title for the Styled Page.</summary>
    [Description("Styled Page")] StyledPage,
    /// <summary>Title for the Submitted Form page.</summary>
    [Description("Web form - target page")] SubmittedForm,
    /// <summary>Title for the SVG Pie Chart page.</summary>
    [Description("Pie Chart Test")] SvgPieChart,
    /// <summary>Title for the Tables page.</summary>
    [Description("Here be tables")] Tables,
    /// <summary>Title for The Internet page.</summary>
    [Description("The Internet")] TheInternet,
    /// <summary>Title for the TinyMCE page.</summary>
    [Description("TinyMCE")] Tinymce,
    /// <summary>Title for the Transparent Upload page.</summary>
    [Description("Upload Form")] TransparentUpload,
    /// <summary>Title for the Underscore page.</summary>
    [Description("selenium.dev/selenium/web/underscore.html")] Underscore,
    /// <summary>Title for the Unicode LTR page.</summary>
    [Description("selenium.dev/selenium/web/unicode_ltr.html")] UnicodeLtr,
    /// <summary>Title for the Upload page.</summary>
    [Description("Upload Form")] Upload,
    /// <summary>Title for the Upload Hidden page.</summary>
    [Description("Upload Form")] UploadHidden,
    /// <summary>Title for the Upload Invisible page.</summary>
    [Description("Upload Form")] UploadInvisible,
    /// <summary>Title for the Upload Multiple page.</summary>
    [Description("Multiple Upload Form")] UploadMultiple,
    /// <summary>Title for the User Defined Property page.</summary>
    [Description("selenium.dev/selenium/web/userDefinedProperty.html")] UserDefinedProperty,
    /// <summary>Title for the User Prompt page.</summary>
    [Description("Testing Alerts")] UserPrompt,
    /// <summary>Title for the Very Large Canvas page.</summary>
    [Description("Rectangles")] VeryLargeCanvas,
    /// <summary>Title for the Virtual Authenticator page.</summary>
    [Description("Virtual Authenticator")] VirtualAuthenticator,
    /// <summary>Title for the Visibility CSS page.</summary>
    [Description("Visibility test via CSS")] VisibilityCss,
    /// <summary>Title for the Web Form page.</summary>
    [Description("Web form")] WebForm,
    /// <summary>Title for the Web Components page.</summary>
    [Description("selenium.dev/selenium/web/webComponents.html")] WebComponents,
    /// <summary>Title for the Win32 FrameSet page.</summary>
    [Description("selenium.dev/selenium/web/win32frameset.html")] Win32FrameSet,
    /// <summary>Title for the Window Switching Tests Page With Frame.</summary>
    [Description("Test page for WindowSwitchingTest.testShouldFocusOnTheTopMostFrameAfterSwitchingToAWindow")] WindowSwitchingTestsPageWithFrame,
    /// <summary>Title for the Window Switching Tests Simple Page.</summary>
    [Description("Simple Page")] WindowSwitchingTestsSimplePage,
    /// <summary>Title for the XHTML Form Page.</summary>
    [Description("XHTML")] XhtmlFormPage,
    /// <summary>Title for the XHTML Test page.</summary>
    [Description("XHTML Test Page")] XhtmlTest,
}