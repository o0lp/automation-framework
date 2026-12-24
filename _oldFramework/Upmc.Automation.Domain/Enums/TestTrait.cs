// ReSharper disable InconsistentNaming
namespace Upmc.Automation.Domain.Enums;

/// <summary>
/// Defines traits or categories for test cases and automation.
/// </summary>
public enum TestTrait
{
    /// <summary>
    /// Accessibility testing trait.
    /// </summary>
    Accessibility,

    /// <summary>
    /// Actions trait for user or automation actions.
    /// </summary>
    Actions,

    /// <summary>
    /// Adhoc or unscheduled test trait.
    /// </summary>
    Adhoc,

    /// <summary>
    /// API-related test trait.
    /// </summary>
    Api,

    /// <summary>
    /// Assets testing trait
    /// </summary>
    Assets,

    /// <summary>
    /// Authorization testing trait.
    /// </summary>
    Authorization,

    /// <summary>
    /// Automation base functionality trait.
    /// </summary>
    AutomationBase,

    /// <summary>
    /// Axe accessibility testing trait.
    /// </summary>
    Axe,

    /// <summary>
    /// Azure DevOps testing trait.
    /// </summary>
    AzureDevops,

    /// <summary>
    /// Azure Pipelines integration trait.
    /// </summary>
    AzurePipelines,

    /// <summary>
    /// B2C trait
    /// </summary>
    B2C,

    /// <summary>
    /// Boolean value trait.
    /// </summary>
    Bool,

    /// <summary>
    /// Bug tracking trait.
    /// </summary>
    Bug,

    /// <summary>
    /// Build process trait.
    /// </summary>
    Build,

    /// <summary>
    /// Buttons UI element trait.
    /// </summary>
    Buttons,

    /// <summary>
    /// Checkbox UI element trait.
    /// </summary>
    Checkbox,

    /// <summary>
    /// Click actions trait.
    /// </summary>
    Clicks,

    /// <summary>
    /// Collections trait.
    /// </summary>
    Collections,

    /// <summary>
    /// Combined input trait for multiple input types.
    /// </summary>
    CombinedInput,

    /// <summary>
    /// Command interactions trait.
    /// </summary>
    CommandInteractions,

    /// <summary>
    /// Common functionality trait.
    /// </summary>
    Common,

    /// <summary>
    /// Component trait.
    /// </summary>
    Component,

    /// <summary>
    /// Data trait.
    /// </summary>
    Data,

    /// <summary>
    /// Data persistence trait.
    /// </summary>
    DataPersistence,

    /// <summary>
    /// Database trait.
    /// </summary>
    Database,

    /// <summary>
    /// DateTime extensions trait.
    /// </summary>
    DateTimeExtensions,

    /// <summary>
    /// Debugging trait.
    /// </summary>
    Debug,

    /// <summary>
    /// Delete operation trait.
    /// </summary>
    Delete,

    /// <summary>
    /// Delegated access token trait.
    /// </summary>
    DelegatedAccessToken,

    /// <summary>
    /// Divider UI element trait.
    /// </summary>
    Divider,

    /// <summary>
    /// Domain trait.
    /// </summary>
    Domain,

    /// <summary>
    /// Element base trait for base element functionality.
    /// </summary>
    ElementBase,

    /// <summary>
    /// Elements trait for UI elements.
    /// </summary>
    Elements,

    /// <summary>
    /// Enum helpers trait.
    /// </summary>
    EnumHelpers,

    /// <summary>
    /// Error trait.
    /// </summary>
    Error,

    /// <summary>
    /// Exception trait.
    /// </summary>
    Exception,

    /// <summary>
    /// Exception trait.
    /// </summary>
    Exceptions,

    /// <summary>
    /// Execution directory resolver trait.
    /// </summary>
    ExecutionDirectoryResolver,

    /// <summary>
    /// Expected conditions trait for wait/assert logic.
    /// </summary>
    ExpectedConditions,

    /// <summary>
    /// Extensions trait for extension methods.
    /// </summary>
    Extensions,

    /// <summary>
    /// Feature flags trait.
    /// </summary>
    FeatureFlags,

    /// <summary>
    /// File extensions trait.
    /// </summary>
    FileExtensions,

    /// <summary>
    /// FluentAssertions library trait.
    /// </summary>
    FluentAssertions,

    /// <summary>
    /// Fluent wait builder trait.
    /// </summary>
    FluentWaitBuilder,

    /// <summary>
    /// Frames or iframe trait.
    /// </summary>
    Frames,

    /// <summary>
    /// Framework trait for framework-level features.
    /// </summary>
    Framework,

    /// <summary>
    /// General extensions trait.
    /// </summary>
    GeneralExtensions,

    /// <summary>
    /// Get operation trait.
    /// </summary>
    Get,

    /// <summary>
    /// Helper trait.
    /// </summary>
    Helper,

    /// <summary>
    /// Helpers trait for utility/helper methods.
    /// </summary>
    Helpers,

    /// <summary>
    /// Hyperlinks UI element trait.
    /// </summary>
    Hyperlinks,

    /// <summary>
    /// Ignored test trait.
    /// </summary>
    Ignored,

    /// <summary>
    /// Indicates a test is expected to fail; used in base test finalize to pass the test if it fails assertions.
    /// </summary>
    Fail = 999,

    /// <summary>
    /// Integer value trait.
    /// </summary>
    Integers,

    /// <summary>
    /// Integration test trait.
    /// </summary>
    Integration,

    /// <summary>
    /// JavaScript engine trait.
    /// </summary>
    JavaScriptEngine,

    /// <summary>
    /// JavaScript heap trait.
    /// </summary>
    JsHeap,

    /// <summary>
    /// JSON Placeholder API trait.
    /// </summary>
    JsonPlaceholder,

    /// <summary>
    /// JSON service client trait.
    /// </summary>
    JsonServiceClient,

    /// <summary>
    /// Known issue trait.
    /// </summary>
    KnownIssue,

    /// <summary>
    /// Keyboard input trait.
    /// </summary>
    Keyboard,

    /// <summary>
    /// LaunchDarkly trait.
    /// </summary>
    LaunchDarkly,

    /// <summary>
    /// Lighthouse performance trait.
    /// </summary>
    Lighthouse,

    /// <summary>
    /// List item UI element trait.
    /// </summary>
    ListItem,

    /// <summary>
    /// Lists trait.
    /// </summary>
    Lists,

    /// <summary>
    /// Locators trait for element location strategies.
    /// </summary>
    Locators,

    /// <summary>
    /// Locators trait for logging in.
    /// </summary>
    Login,

    /// <summary>
    /// Mocks trait.
    /// </summary>
    Mocks,

    /// <summary>
    /// Mobile helper trait for mobile automation.
    /// </summary>
    MobileHelper,

    /// <summary>
    /// Models trait.
    /// </summary>
    Models,

    /// <summary>
    /// Mouse input trait.
    /// </summary>
    Mouse,

    /// <summary>
    /// MSMQ messaging trait.
    /// </summary>
    MSMQ,

    /// <summary>
    /// Multi-select UI element trait.
    /// </summary>
    MultiSelect,

    /// <summary>
    /// NServiceBus trait.
    /// </summary>
    Nsb,

    /// <summary>
    /// Numeric extensions trait.
    /// </summary>
    NumericExtensions,

    /// <summary>
    /// Null trait for null value handling.
    /// </summary>
    Null,

    /// <summary>
    /// OAuth trait.
    /// </summary>
    OAuth,

    /// <summary>
    /// Objects trait.
    /// </summary>
    Objects,

    /// <summary>
    /// Ordered list UI element trait.
    /// </summary>
    OrderedList,

    /// <summary>
    /// Page object trait.
    /// </summary>
    Page,

    /// <summary>
    /// Page objects trait for page object model.
    /// </summary>
    PageObjects,

    /// <summary>
    /// Parameter trait.
    /// </summary>
    Params,

    /// <summary>
    /// Password input UI element trait.
    /// </summary>
    PasswordInput,

    /// <summary>
    /// Patch operation trait.
    /// </summary>
    Patch,

    /// <summary>
    /// Performance trait.
    /// </summary>
    Performance,

    /// <summary>
    /// Placeholder UI element trait.
    /// </summary>
    PlaceHolder,

    /// <summary>
    /// Playwright automation trait.
    /// </summary>
    Playwright,

    /// <summary>
    /// Post operation trait.
    /// </summary>
    Post,

    /// <summary>
    /// Pull request trait.
    /// </summary>
    PR,

    /// <summary>
    /// Pretest setup trait.
    /// </summary>
    Pretest,

    /// <summary>
    /// Pseudo-elements trait for CSS pseudo-elements.
    /// </summary>
    PseudoElements,

    /// <summary>
    /// Put operation trait.
    /// </summary>
    Put,

    /// <summary>
    /// Query trait.
    /// </summary>
    Query,

    /// <summary>
    /// RabbitMQ messaging trait.
    /// </summary>
    RabbitMq,

    /// <summary>
    /// Radio button UI element trait.
    /// </summary>
    RadioButton,

    /// <summary>
    /// Radio group UI element trait.
    /// </summary>
    RadioGroup,

    /// <summary>
    /// RandomEx trait for extended randomization.
    /// </summary>
    RandomEx,

    /// <summary>
    /// Randomization trait for random data.
    /// </summary>
    Randomization,

    /// <summary>
    /// Random names trait for random name generation.
    /// </summary>
    RandomNames,

    /// <summary>
    /// Random phrases trait for random phrase generation.
    /// </summary>
    RandomPhrases,

    /// <summary>
    /// Regression test trait.
    /// </summary>
    Regression,

    /// <summary>
    /// Reporting testing trait.
    /// </summary>
    Reporting,

    /// <summary>
    /// Reporting engine trait.
    /// </summary>
    ReportingEngine,

    /// <summary>
    /// Retest trait for tests that should be rerun.
    /// </summary>
    Retest,

    /// <summary>
    /// Retry helper trait for retry logic.
    /// </summary>
    RetryHelper,

    /// <summary>
    /// SalesForce trait.
    /// </summary>
    SalesForce,

    /// <summary>
    /// SBTH trait.
    /// </summary>
    SBTH,

    /// <summary>
    /// Scrolling trait for scroll actions.
    /// </summary>
    Scrolling,

    /// <summary>
    /// Search context trait for search operations.
    /// </summary>
    SearchContext,

    /// <summary>
    /// Search trait.
    /// </summary>
    Search,

    /// <summary>
    /// Selenium trait.
    /// </summary>
    Selenium,

    /// <summary>
    /// Settings trait.
    /// </summary>
    Settings,

    /// <summary>
    /// Single select list UI element trait.
    /// </summary>
    SingleSelectList,

    /// <summary>
    /// Smoke test trait.
    /// </summary>
    Smoke,

    /// <summary>
    /// Soft assertions trait for non-fatal assertions.
    /// </summary>
    SoftAssertions,

    /// <summary>
    /// Spans test trait.
    /// </summary>
    Spans,

    /// <summary>
    /// Specs or specifications trait.
    /// </summary>
    Specs,

    /// <summary>
    /// Standard trait for standard features.
    /// </summary>
    Standard,

    /// <summary>
    /// String value trait.
    /// </summary>
    Strings,

    /// <summary>
    /// SVG icon UI element trait.
    /// </summary>
    SvgIcon,

    /// <summary>
    /// Switch windows trait for window switching.
    /// </summary>
    SwitchWindows,

    /// <summary>
    /// Tables UI element trait.
    /// </summary>
    Tables,

    /// <summary>
    /// TaskEx trait for extended task utilities.
    /// </summary>
    TaskEx,

    /// <summary>
    /// General test trait.
    /// </summary>
    Test,

    /// <summary>
    /// Test User Finder trait for Test User Finder API tests.
    /// </summary>
    TestUserFinder,

    /// <summary>
    /// Text area UI element trait.
    /// </summary>
    TextArea,

    /// <summary>
    /// Text box UI element trait.
    /// </summary>
    TextBox,

    /// <summary>
    /// Text elements trait for text-based UI elements.
    /// </summary>
    TextElements,

    /// <summary>
    /// Text extensions trait for string/text extensions.
    /// </summary>
    TextExtensions,

    /// <summary>
    /// Text input UI element trait.
    /// </summary>
    TextInput,

    /// <summary>
    /// Thread local random trait for thread-safe randomization.
    /// </summary>
    ThreadLocalRandom,

    /// <summary>
    /// ThrowIf extensions trait for guard clauses.
    /// </summary>
    ThrowIfExtensions,

    /// <summary>
    /// ToDo trait for work-in-progress or pending tests.
    /// </summary>
    ToDo,

    /// <summary>
    /// Top menu navigation trait.
    /// </summary>
    TopMenuNavigation,

    /// <summary>
    /// UI elements trait.
    /// </summary>
    UI,

    /// <summary>
    /// Unit test trait.
    /// </summary>
    Unit,

    /// <summary>
    /// Unordered list UI element trait.
    /// </summary>
    UnOrderedList,

    /// <summary>
    /// V1 trait.
    /// </summary>
    V1,

    /// <summary>
    /// V2 trait.
    /// </summary>
    V2,

    /// <summary>
    /// V3 trait.
    /// </summary>
    V3,

    /// <summary>
    /// V4 trait.
    /// </summary>
    V4,

    /// <summary>
    /// V5 trait.
    /// </summary>
    V5,

    /// <summary>
    /// V6 trait.
    /// </summary>
    V6,

    /// <summary>
    /// V7 trait.
    /// </summary>
    V7,

    /// <summary>
    /// V8 trait.
    /// </summary>
    V8,

    /// <summary>
    /// V9 trait.
    /// </summary>
    V9,

    /// <summary>
    /// Verification trait.
    /// </summary>
    Verify,

    /// <summary>
    /// Waiting trait for wait-related features.
    /// </summary>
    Waiting,

    /// <summary>
    /// Web trait for web-related features.
    /// </summary>
    Web,

    /// <summary>
    /// Web control actions trait for web control interactions.
    /// </summary>
    WebControlActions,

    /// <summary>
    /// Web control base trait for base web control functionality.
    /// </summary>
    WebControlBase,

    /// <summary>
    /// Web control extensions trait for web control extension methods.
    /// </summary>
    WebControlExtensions,

    /// <summary>
    /// Web controls trait for web UI controls.
    /// </summary>
    WebControls,

    /// <summary>
    /// WebDriver trait for Selenium or browser drivers.
    /// </summary>
    WebDriver,

    /// <summary>
    /// Web elements trait for web UI elements.
    /// </summary>
    WebElements,

    /// <summary>
    /// Web icon UI element trait.
    /// </summary>
    WebIcon,

    /// <summary>
    /// Win32 API trait for Windows native API usage.
    /// </summary>
    Win32Api
}