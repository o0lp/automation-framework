namespace Upmc.Automation.Selenium.Tests.TestModels;

internal static class NavElementMenuPaths
{
    public static IMenuPath ClicksMenuPath => new MenuPath { RelativePath = "clicks", Segments = [Clicks] };
    public static IMenuPath FormsMenuPath => new MenuPath { RelativePath = "forms", Segments = [Forms] };
    public static IMenuPath FramesMenuPath => new MenuPath { RelativePath = "frames", Segments = [Frames] };
    public static IMenuPath ModalDialogsMenuPath => new MenuPath { RelativePath = "modals", Segments = [ModalDialogs] };
    public static IMenuPath MouseInteractionsMenuPath => new MenuPath { RelativePath = "mouse", Segments = [MouseInteractions] };
    public static IMenuPath TablesMenuPath => new MenuPath { RelativePath = "tables", Segments = [Tables] };
    public static IMenuPath XhtmlMenuPath => new MenuPath { RelativePath = "xhtml", Segments = [Xhtml] };

    public static IEnumerable<IMenuPath> GetAll() => typeof(NavElementMenuPaths)
        .GetProperties(BindingFlags.Public | BindingFlags.Static)
        .Where(p => p.PropertyType == typeof(IMenuPath))
        .Select(x => x.GetValue(null))
        .OfType<IMenuPath>();

    private const string Clicks = "Clicks";
    private const string Forms = "Forms";
    private const string Frames = "iFrames";
    private const string ModalDialogs = "Modal Dialogs";
    private const string MouseInteractions = "Mouse Interactions";
    private const string Tables = "Tables";
    private const string Xhtml = "XHTML";
}
