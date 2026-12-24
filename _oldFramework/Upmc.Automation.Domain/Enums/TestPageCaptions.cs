using System.ComponentModel;

namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Specifies the available test page captions for UI automation tests.
/// </summary>
public enum TestPageCaptions
{
    // [Description("A/B Test Control")] ABTestControl,
    /// <summary>Caption for the Add/Remove Elements page.</summary>
    [Description("Add/Remove Elements")] AddRemoveElements,
    /// <summary>Caption for the Available Examples page.</summary>
    [Description("Available Examples")] AvailableExamples,
    /// <summary>Caption for the Basic Auth page.</summary>
    [Description("Basic Auth")] BasicAuth,
    /// <summary>Caption for the Broken Images page.</summary>
    [Description("Broken Images")] BrokenImages,
    /// <summary>Caption for the Challenging DOM page.</summary>
    [Description("Challenging DOM")] ChallengingDom,
    /// <summary>Caption for the Checkboxes page.</summary>
    [Description("Checkboxes")] Checkboxes,
    /// <summary>Caption for the Context Menu page.</summary>
    [Description("Context Menu")] ContextMenu,
    /// <summary>Caption for the Digest Authentication page.</summary>
    [Description("Digest Auth")] DigestAuthentication,
    /// <summary>Caption for the Disappearing Elements page.</summary>
    [Description("Disappearing Elements")] DisappearingElements,
    /// <summary>Caption for the Drag and Drop page.</summary>
    [Description("Drag and Drop")] DragAndDrop,
    /// <summary>Caption for the Dropdown List page.</summary>
    [Description("Dropdown List")] DropdownList,
    /// <summary>Caption for the Dynamic Content page.</summary>
    [Description("DynamicHtml Content")] DynamicContent,
    /// <summary>Caption for the Dynamic Controls page.</summary>
    [Description("DynamicHtml Controls")] DynamicControls,
    /// <summary>Caption for the Dynamically Loaded Page Elements page.</summary>
    [Description("Dynamically Loaded Page Elements")] DynamicPageElements,
    /// <summary>Caption for the Entry Ad page.</summary>
    [Description("Entry Ad")] EntryAd,
    /// <summary>Caption for the Exit Intent page.</summary>
    [Description("Exit Intent")] ExitIntent,
    /// <summary>Caption for the File Downloader page.</summary>
    [Description("File Downloader")] FileDownloader,
    /// <summary>Caption for the File Uploader page.</summary>
    [Description("File Uploader")] FileUploader,
    /// <summary>Caption for the Floating Menu page.</summary>
    [Description("Floating Menu")] FloatingMenu,
    /// <summary>Caption for the Forgot Password page.</summary>
    [Description("Forgot Password")] ForgotPassword,
    /// <summary>Caption for the Frames page.</summary>
    [Description("Frames")] Frames,
    /// <summary>Caption for the Geolocation page.</summary>
    [Description("Geolocation")] Geolocation,
    /// <summary>Caption for the Horizontal Slider page.</summary>
    [Description("Horizontal Slider")] HorizontalSlider,
    /// <summary>Caption for the Hovers page.</summary>
    [Description("Hovers")] Hovers,
    /// <summary>Caption for the Inputs page.</summary>
    [Description("Inputs")] Inputs,
    /// <summary>Caption for the JavaScript Alerts page.</summary>
    [Description("JavaScript Alerts")] JavaScriptAlerts,
    /// <summary>Caption for the JavaScript onload event error page.</summary>
    [Description("JavaScript onload event error")] JavaScriptOnloadEventError,
    /// <summary>Caption for the JQuery UI Menus page.</summary>
    [Description("JQueryUI - Menu")] JQueryUiMenus,
    /// <summary>Caption for the Key Presses page.</summary>
    [Description("Key Presses")] KeyPresses,
    /// <summary>Caption for the Login Page (Form Authentication) page.</summary>
    [Description("Login Page")] FormAuthentication,
    /// <summary>Caption for the Infinite Scroll page.</summary>
    [Description("Infinite Scroll")] InfiniteScroll,
    /// <summary>Caption for the Large &amp; Deep DOM page.</summary>
    [Description("Large & Deep DOM")] LargeAndDeepDom,
    /// <summary>Caption for the Multiple Windows page.</summary>
    [Description("Opening a new window")] MultipleWindows,
    /// <summary>Caption for the Nested Frames page.</summary>
    [Description("Nested Frames")] NestedFrames,
    /// <summary>Caption for the Notification Message page.</summary>
    [Description("Notification Message")] NotificationMessage,
    /// <summary>Caption for the Redirection page.</summary>
    [Description("Redirection")] RedirectLink,
    /// <summary>Caption for the Secure Area page.</summary>
    [Description("Secure Area")] SecureArea,
    /// <summary>Caption for the Secure File Downloader page.</summary>
    [Description("Secure File Downloader")] SecureFileDownloader,
    /// <summary>Caption for the Shifting Content page.</summary>
    [Description("Shifting Content")] ShiftingContent,
    /// <summary>Caption for the Shifting Content: Image page.</summary>
    [Description("Shifting Content: Image")] ShiftingContentImage,
    /// <summary>Caption for the Shifting Content: List page.</summary>
    [Description("Shifting Content: List")] ShiftingContentList,
    /// <summary>Caption for the Shifting Content: Menu Element page.</summary>
    [Description("Shifting Content: Menu Element")] ShiftingContentMenuElement,
    /// <summary>Caption for the Shadow DOM page.</summary>
    [Description("Simple template")] ShadowDom,
    /// <summary>Caption for the Sortable Data Tables page.</summary>
    [Description("Data Tables")] SortableDataTables,
    /// <summary>Caption for the Status Codes page.</summary>
    [Description("Status Codes")] StatusCodes,
    /// <summary>Caption for the Typos page.</summary>
    [Description("Typos")] Typos,
    /// <summary>Caption for the Welcome to the-internet page.</summary>
    [Description("Welcome to the-internet")] WelcomeToTheInternet,
    /// <summary>Caption for the WYSIWYG Editor page.</summary>
    [Description("An iFrame containing the TinyMCE WYSIWYG Editor")] WysiwygEditor
}