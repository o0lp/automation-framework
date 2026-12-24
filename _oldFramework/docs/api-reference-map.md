# API reference map

A source-linked index of every public type in the production projects. Links are relative to this file, so they resolve in the repository browser and on any branch. Use it to jump from a type name to its implementation. Member signatures are in the per-package files under [reference/](reference/); behavior detail lives in the XML doc comments in the linked source files.

Scope: production projects only (test projects are excluded). Types are listed by folder; summaries are the first `<summary>` of each type where one exists, and types without one have no XML documentation yet.

> **Generated file.** Do not edit by hand. After adding, renaming, moving, or removing a public type or member, run `pwsh ./scripts/check-docs.ps1 -Update` and commit the result. See [Maintaining the docs](maintaining-docs.md).

## Packages

- [Upmc.Automation.Domain](#upmcautomationdomain) - Shared core: assertions, logging, retry, settings, extensions, mock data, Axe accessibility models. (143 public types)
- [Upmc.Automation.Playwright](#upmcautomationplaywright) - Playwright adapter: base test class, page base, auth-state cache, locator/page extensions. (31 public types)
- [Upmc.Automation.Selenium](#upmcautomationselenium) - Selenium adapter: base test classes, driver factory, element and web control wrappers. (138 public types)
- [Upmc.Automation.Logins](#upmcautomationlogins) - Reusable Selenium page objects for sign-in and Salesforce flows. (16 public types)
- [Upmc.Automation.Api](#upmcautomationapi) - HTTP API clients: authentication, Azure DevOps REST areas, and supporting models. (574 public types)
- [Upmc.Automation.Framework.Settings](#upmcautomationframeworksettings) - Settings used for the framework's own tests (internal, not a published NuGet package). (4 public types)

## Upmc.Automation.Domain

Shared core: assertions, logging, retry, settings, extensions, mock data, Axe accessibility models.

Every public and protected member of this package is listed in [reference/domain.md](reference/domain.md).

### [Assertions](../Upmc.Automation.Domain/Assertions)

| Type | Kind | Summary |
|---|---|---|
| [`Assertions`](../Upmc.Automation.Domain/Assertions/Assertions.cs) | class | Provides static assertion methods for verifying different data types. |
| [`AssertionsBool`](../Upmc.Automation.Domain/Assertions/AssertionsBool.cs) | class | Provides assertion methods for boolean values and logs assertion results. |
| [`AssertionsCollections`](../Upmc.Automation.Domain/Assertions/AssertionsCollections.cs) | class | Provides assertion methods for comparing collections of string lists and logs assertion results. |
| [`AssertionsIntegers`](../Upmc.Automation.Domain/Assertions/AssertionsIntegers.cs) | class | Provides assertion methods for integer values and logs assertion results. |
| [`AssertionsLists`](../Upmc.Automation.Domain/Assertions/AssertionsLists.cs) | class | Class for handling assertion logic between two lists of strings. |
| [`AssertionsObjects`](../Upmc.Automation.Domain/Assertions/AssertionsObjects.cs) | class | Class for handling assertions between dynamic objects |
| [`AssertionsStatusCodes`](../Upmc.Automation.Domain/Assertions/AssertionsStatusCodes.cs) | class | Class for asserting HTTP status codes. Provides methods to verify expected and actual HTTP status codes with detailed logging functionality. |
| [`AssertionsStrings`](../Upmc.Automation.Domain/Assertions/AssertionsStrings.cs) | class | Provides assertion methods for string values, including equality, containment, and null/empty checks. Logs assertion results using the pr... |

### [Assertions/Interfaces](../Upmc.Automation.Domain/Assertions/Interfaces)

| Type | Kind | Summary |
|---|---|---|
| [`IAssertionsBool`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsBool.cs) | interface | Interface for performing boolean assertions to verify expected outcomes. |
| [`IAssertionsCollections`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsCollections.cs) | interface | Interface for performing assertions on collections of lists to verify equality. |
| [`IAssertionsIntegers`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsIntegers.cs) | interface | Interface for performing integer-based assertions to verify equality or inequality. |
| [`IAssertionsLists`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsLists.cs) | interface | Interface for performing assertions on lists to verify equality. |
| [`IAssertionsObjects`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsObjects.cs) | interface | Defines an interface for assertion objects used for comparing expected and actual values. |
| [`IAssertionsStatusCodes`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsStatusCodes.cs) | interface | Interface for verifying HTTP status code assertions. Provides properties to retrieve the expected and actual status codes and a method to... |
| [`IAssertionsStrings`](../Upmc.Automation.Domain/Assertions/Interfaces/IAssertionsStrings.cs) | interface | Interface for performing assertions on string values to verify expected outcomes. |

### [Axe](../Upmc.Automation.Domain/Axe)

| Type | Kind | Summary |
|---|---|---|
| [`AxeHtmlReportWriter`](../Upmc.Automation.Domain/Axe/AxeHtmlReportWriter.cs) | class | Writes HTML accessibility reports for axe results. |
| [`AxeIgnoredRuleTarget`](../Upmc.Automation.Domain/Axe/AxeIgnoredRuleTarget.cs) | class | Represents a rule and target selector combination to suppress for Axe violations. |
| [`AxeLogMessageBuilder`](../Upmc.Automation.Domain/Axe/AxeLogMessageBuilder.cs) | class | Builds standardized Axe accessibility log and exception messages that can be shared across UI frameworks. |
| [`AxeResultItem`](../Upmc.Automation.Domain/Axe/AxeResultItem.cs) | class | Represents an individual axe rule result. |
| [`AxeResultNode`](../Upmc.Automation.Domain/Axe/AxeResultNode.cs) | class | Represents a single DOM node result returned by axe. |
| [`AxeResults`](../Upmc.Automation.Domain/Axe/AxeResults.cs) | class | Represents the output returned by an axe.run() accessibility scan. |
| [`AxeScripts`](../Upmc.Automation.Domain/Axe/AxeScripts.cs) | class | Provides shared JavaScript snippets for executing axe-core in browser automation frameworks. |
| [`AxeSuppressionProcessor`](../Upmc.Automation.Domain/Axe/AxeSuppressionProcessor.cs) | class | Applies rule and rule-target suppressions to Axe violation results. |
| [`AxeSuppressionResult`](../Upmc.Automation.Domain/Axe/AxeSuppressionResult.cs) | class | Represents filtered Axe results and suppression match details. |
| [`AxeTargetListJsonConverter`](../Upmc.Automation.Domain/Axe/AxeTargetListJsonConverter.cs) | class | Handles axe target arrays that can contain either selector strings or nested selector arrays. |
| [`FocusNavigationDirection`](../Upmc.Automation.Domain/Axe/FocusNavigationDirection.cs) | enum | Direction used when exercising sequential keyboard focus navigation. |
| [`FocusTransition`](../Upmc.Automation.Domain/Axe/FocusTransition.cs) | record | Describes one observed keyboard-focus transition. |
| [`TabOrderResult`](../Upmc.Automation.Domain/Axe/TabOrderResult.cs) | class | Framework-neutral keyboard focus traversal result. NUnit, xUnit, MSTest, or application-specific assertions can consume this result. |

### [Base](../Upmc.Automation.Domain/Base)

| Type | Kind | Summary |
|---|---|---|
| [`BaseTest`](../Upmc.Automation.Domain/Base/BaseTest.cs) | class | Provides a base class for test classes, including setup, cleanup, and assertion helpers. Handles logging, test outcome evaluation, and as... |
| [`ContainerFactory`](../Upmc.Automation.Domain/Base/ContainerFactory.cs) | class | Contain methods to manage the StructureMap IoC container. |
| [`Credentials`](../Upmc.Automation.Domain/Base/Credentials.cs) | class | Represents user credentials with a username and password for authentication. |
| [`TestCategoryAttribute`](../Upmc.Automation.Domain/Base/TestTraitsAttribute.cs) | class | Custom TestCategory attribute for categorizing test cases based on traits or custom category names. Supports both enum-based and string-b... |
| [`TestCategoryAttribute`](../Upmc.Automation.Domain/Base/TestTraitsAttribute.cs) | class | Generic TestCategory attribute for categorizing test cases using any enum type. Allows consumers to use their own custom test trait enums. |
| [`TestProperties`](../Upmc.Automation.Domain/Base/TestProperties.cs) | class | Provides constant property names for test configuration and behavior in automation tests. |
| [`TestPropertiesValues`](../Upmc.Automation.Domain/Base/TestPropertiesValues.cs) | class | Provides constant string values for boolean test property values used in automation tests. |

### [Common](../Upmc.Automation.Domain/Common)

| Type | Kind | Summary |
|---|---|---|
| [`LinkPath`](../Upmc.Automation.Domain/Common/LinkPath.cs) | class | link path implementation |
| [`Logger`](../Upmc.Automation.Domain/Common/Logger.cs) | class | logger class |
| [`MenuPath`](../Upmc.Automation.Domain/Common/MenuPath.cs) | class | menu path implementation |

### [Data](../Upmc.Automation.Domain/Data)

| Type | Kind | Summary |
|---|---|---|
| [`ClientSideScripts`](../Upmc.Automation.Domain/Data/ClientSideScripts.cs) | class | Provides reusable JavaScript code snippets for client-side operations and checks, such as Angular readiness, element interactivity, and v... |
| [`CollectionsData`](../Upmc.Automation.Domain/Data/CollectionsData.cs) | class | collections data |
| [`ExcelReader`](../Upmc.Automation.Domain/Data/ExcelReader.cs) | class | https://github.com/ExcelDataReader/ExcelDataReader |
| [`HtmlColorNames`](../Upmc.Automation.Domain/Data/HtmlColorNames.cs) | class | html color names with hex and rgb values |
| [`TestTimeouts`](../Upmc.Automation.Domain/Data/TestTimeouts.cs) | class | test timeouts in milliseconds |

### [DataModels](../Upmc.Automation.Domain/DataModels)

| Type | Kind | Summary |
|---|---|---|
| [`AliasAttribute`](../Upmc.Automation.Domain/DataModels/AliasAttribute.cs) | class | alias attribute to define multiple names for a class |
| [`RetryResult`](../Upmc.Automation.Domain/DataModels/RetryResult.cs) | class | retry result data model |

### [DB](../Upmc.Automation.Domain/DB)

| Type | Kind | Summary |
|---|---|---|
| [`DatabaseConnections`](../Upmc.Automation.Domain/DB/DatabaseConnections.cs) | class | Represents database connection information including server and database name. |
| [`QueryModel`](../Upmc.Automation.Domain/DB/QueryModel.cs) | class | Represents a base model for database queries. It provides common properties and behaviors for query classes (e.g., SelectQuery, NonSelect... |
| [`QueryResult`](../Upmc.Automation.Domain/DB/QueryResult.cs) | class | Represents the result of a database query, providing utility methods for accessing and manipulating query data. |
| [`SelectQuery`](../Upmc.Automation.Domain/DB/SelectQuery.cs) | class | Represents a SELECT query, derived from the base QueryModel class. This class is intended to provide specific configurations for SELECT q... |

### [Enums](../Upmc.Automation.Domain/Enums)

| Type | Kind | Summary |
|---|---|---|
| [`ApplicationTimeouts`](../Upmc.Automation.Domain/Enums/ApplicationTimeouts.cs) | enum | Defines timeout values for application operations in milliseconds. |
| [`AutomationProcesses`](../Upmc.Automation.Domain/Enums/AutomationProcesses.cs) | enum | Specifies automation processes supported by the framework. |
| [`AutomationTestTypes`](../Upmc.Automation.Domain/Enums/AutomationTestTypes.cs) | enum | Defines types of automation tests supported by the framework. |
| [`BackOffStrategy`](../Upmc.Automation.Domain/Enums/BackOffStrategy.cs) | enum | Specifies back-off strategies for retry logic. |
| [`BrowserLogTypes`](../Upmc.Automation.Domain/Enums/LogTypes.cs) | enum | Specifies browser log types for automation logging. |
| [`BrowserType`](../Upmc.Automation.Domain/Enums/BrowserType.cs) | enum | Specifies supported browser types for automation. |
| [`DateTimeOffsetTypes`](../Upmc.Automation.Domain/Enums/DateTimeOffsetTypes.cs) | enum | Specifies time offset types for date and time calculations. |
| [`FileExtensionTypes`](../Upmc.Automation.Domain/Enums/FileExtensionTypes.cs) | class | Provides file extension constants for supported file types. |
| [`FileSize`](../Upmc.Automation.Domain/Enums/FileSize.cs) | enum | Specifies file size values in kilobytes (KB) and megabytes (MB). |
| [`JsonFiles`](../Upmc.Automation.Domain/Enums/JsonFiles.cs) | enum | Specifies supported JSON configuration files. |
| [`LogEventType`](../Upmc.Automation.Domain/Enums/LogEventType.cs) | enum | Defines event types for logging in the automation framework. |
| [`LogLevel`](../Upmc.Automation.Domain/Enums/LogLevel.cs) | enum | Defines log levels for automation logging. |
| [`MobileOsVersions`](../Upmc.Automation.Domain/Enums/MobileOsVersions.cs) | enum | Specifies supported mobile OS versions for automation. |
| [`OsPlatforms`](../Upmc.Automation.Domain/Enums/OsPlatforms.cs) | enum |  |
| [`Platforms`](../Upmc.Automation.Domain/Enums/Platforms.cs) | enum |  |
| [`PlaywrightChannels`](../Upmc.Automation.Domain/Enums/PlaywrightChannels.cs) | enum | Specifies supported Playwright browser channels. |
| [`ReportLogLevel`](../Upmc.Automation.Domain/Enums/ReportLogLevel.cs) | enum | Specifies log levels for reporting in the automation framework. |
| [`RunSettingsAttributes`](../Upmc.Automation.Domain/Enums/RunSettingsAttributes.cs) | enum | Specifies supported run settings attributes for automation configuration. |
| [`RunTimeEnvironment`](../Upmc.Automation.Domain/Enums/RunTimeEnvironment.cs) | enum | Specifies supported runtime environments for automation. |
| [`SearchApproachType`](../Upmc.Automation.Domain/Enums/SearchApproachType.cs) | enum | Specifies search approach types for locating elements. |
| [`SmartEnum`](../Upmc.Automation.Domain/Enums/SmartEnum.cs) | class | Provides base functionality for smart enums. |
| [`SortDirection`](../Upmc.Automation.Domain/Enums/SortDirection.cs) | enum | Specifies sort directions for ordering operations. |
| [`SortOrder`](../Upmc.Automation.Domain/Enums/SortOrder.cs) | enum | Specifies sort order types for ordering operations. |
| [`TestOutcomes`](../Upmc.Automation.Domain/Enums/TestOutcomes.cs) | enum | Represents possible outcomes for a test case. |
| [`TestPageCaptions`](../Upmc.Automation.Domain/Enums/TestPageCaptions.cs) | enum | Specifies the available test page captions for UI automation tests. |
| [`TestPageTitles`](../Upmc.Automation.Domain/Enums/TestPageTitles.cs) | enum | Specifies the available test page titles and their descriptions for UI automation tests. |
| [`TestTrait`](../Upmc.Automation.Domain/Enums/TestTrait.cs) | enum | Defines traits or categories for test cases and automation. |
| [`TimeZones`](../Upmc.Automation.Domain/Enums/TimeZones.cs) | enum | Specifies supported time zones for automation. |

### [Exceptions](../Upmc.Automation.Domain/Exceptions)

| Type | Kind | Summary |
|---|---|---|
| [`ErrorMessage`](../Upmc.Automation.Domain/Exceptions/ErrorMessage.cs) | class | Represents an error message containing failure reason and stack trace details. |
| [`InvalidEnumException`](../Upmc.Automation.Domain/Exceptions/InvalidEnumException.cs) | class | Exception thrown when an invalid value is used for an enumeration type. |
| [`RetryLimitExceededException`](../Upmc.Automation.Domain/Exceptions/RetryLimitExceededException.cs) | class | represents errors that occur when an action exceeds its defined retry limit |
| [`TestException`](../Upmc.Automation.Domain/Exceptions/TestException.cs) | class | Custom exception class for test-related errors with enhanced formatting and context. Provides formatted error messages with visual separa... |

### [Extensions](../Upmc.Automation.Domain/Extensions)

| Type | Kind | Summary |
|---|---|---|
| [`Argument`](../Upmc.Automation.Domain/Extensions/ThrowIf.cs) | class | argument validation helpers |
| [`CollectionExtensions`](../Upmc.Automation.Domain/Extensions/CollectionExtensions.cs) | class | Provides extension methods for working with collections in the Upmc.Automation.Domain.Extensions namespace. |
| [`DateTimeExtensions`](../Upmc.Automation.Domain/Extensions/DateTimeExtensions.cs) | class | Provides extension methods for and to support formatting and epoch conversions. |
| [`EnumExtensions`](../Upmc.Automation.Domain/Extensions/EnumExtensions.cs) | class | Provides extension methods for types to retrieve description attributes and descriptions. |
| [`ExecutionDirectoryResolver`](../Upmc.Automation.Domain/Extensions/ExecutionDirectoryResolver.cs) | class | Provides methods for resolving execution and driver directories. |
| [`FileExtensions`](../Upmc.Automation.Domain/Extensions/FileExtensions.cs) | class | Provides extension methods for file-related operations, such as creating files with specified sizes and types. |
| [`GeneralExtensions`](../Upmc.Automation.Domain/Extensions/GeneralExtensions.cs) | class | general extension methods |
| [`ListExtensions`](../Upmc.Automation.Domain/Extensions/ListExtensions.cs) | class | Provides extension methods for performing asynchronous operations on lists. |
| [`NumberExtensions`](../Upmc.Automation.Domain/Extensions/NumberExtensions.cs) | class | Provides extension methods for numeric types to support file size formatting and time conversions. |
| [`NumericExtensions`](../Upmc.Automation.Domain/Extensions/NumericExtensions.cs) | class | numeric extension methods |
| [`ObjectExtensions`](../Upmc.Automation.Domain/Extensions/ObjectExtensions.cs) | class | Provides extension methods for object serialization to JSON strings with configurable formatting and null value handling. |
| [`Randomization`](../Upmc.Automation.Domain/Extensions/Randomization.cs) | class | Provides randomization utilities for generating random strings, numbers, names, and other values. |
| [`RandomPhrases`](../Upmc.Automation.Domain/Extensions/RandomPhrases.cs) | class | random phrase generation methods |
| [`StringExtensions`](../Upmc.Automation.Domain/Extensions/StringExtensions.cs) | class | Provides extension methods for to support JSON validation, deserialization, formatting, encoding, and utility operations. |
| [`TaskEx`](../Upmc.Automation.Domain/Extensions/TaskEx.cs) | class | Provides a set of static methods for Task |
| [`ThrowIf`](../Upmc.Automation.Domain/Extensions/ThrowIf.cs) | class | throw exception helpers |

### [Extensions/DB](../Upmc.Automation.Domain/Extensions/DB)

| Type | Kind | Summary |
|---|---|---|
| [`DataRowExtensions`](../Upmc.Automation.Domain/Extensions/DB/DataRowExtensions.cs) | class | Provides extension methods for the class to retrieve values by column name or column index, with robust type handling and conversion. |
| [`SelectQueryExtensions`](../Upmc.Automation.Domain/Extensions/DB/SelectQueryExtensions.cs) | class | Provides extension methods for executing select and non-select queries using a and an active . These methods facilitate query execution,... |

### [Helpers](../Upmc.Automation.Domain/Helpers)

| Type | Kind | Summary |
|---|---|---|
| [`EnumHelpers`](../Upmc.Automation.Domain/Helpers/EnumHelpers.cs) | class | enumeration helper methods |
| [`RandomEx`](../Upmc.Automation.Domain/Helpers/RandomEx.cs) | class | random extensions |
| [`RandomNames`](../Upmc.Automation.Domain/Helpers/RandomNames.cs) | class | random name generator methods |
| [`RetryHelper`](../Upmc.Automation.Domain/Helpers/RetryHelper.cs) | class | retry helper methods |
| [`ThreadLocalRandom`](../Upmc.Automation.Domain/Helpers/ThreadLocalRandom.cs) | class | thread local random generator |

### [Interfaces](../Upmc.Automation.Domain/Interfaces)

| Type | Kind | Summary |
|---|---|---|
| [`ILinkPath`](../Upmc.Automation.Domain/Interfaces/ILinkPath.cs) | interface | Represents a link path with a relative path and its segments. |
| [`IMenuPath`](../Upmc.Automation.Domain/Interfaces/IMenuPath.cs) | interface | Represents a menu path with a relative path and its segments. |
| [`ITransientErrorDetectionStrategy`](../Upmc.Automation.Domain/Interfaces/ITransientErrorDetectionStrategy.cs) | interface | Provides a strategy for detecting transient errors. |

### [Logging](../Upmc.Automation.Domain/Logging)

| Type | Kind | Summary |
|---|---|---|
| [`BaseConsoleLog`](../Upmc.Automation.Domain/Logging/BaseConsoleLog.cs) | class | Represents a console log entry that captures messages, log levels, additional information, error details, assertion status, and timestamps. |
| [`BaseLog`](../Upmc.Automation.Domain/Logging/BaseLog.cs) | class | Provides base logging functionality for automation, including log entry management, output, and reporting. |
| [`TestLogs`](../Upmc.Automation.Domain/Logging/TestLogs.cs) | class | Provides a base logging mechanism with a shared static instance. |

### [MockData/Abstractions](../Upmc.Automation.Domain/MockData/Abstractions)

| Type | Kind | Summary |
|---|---|---|
| [`IAliasProvider`](../Upmc.Automation.Domain/MockData/Abstractions/IAliasProvider.cs) | interface | Provides alias-to-generator mappings used by convention-based mock data generation. |
| [`IMockDataConvention`](../Upmc.Automation.Domain/MockData/Abstractions/IMockDataConvention.cs) | interface | Resolves aliases and fallback value generation for convention-based mock data creation. |
| [`IMockDataOverride`](../Upmc.Automation.Domain/MockData/Abstractions/IMockDataOverride.cs) | interface | Defines a custom generator for a specific model type in the mock data framework. |

### [MockData/Aliases](../Upmc.Automation.Domain/MockData/Aliases)

| Type | Kind | Summary |
|---|---|---|
| [`Address`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Address aliases. |
| [`Alias`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Contains framework-level alias names for convention-based generation. |
| [`Company`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Company aliases. |
| [`Contact`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Contact aliases. |
| [`DateTime`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Date and time aliases. |
| [`DefaultAliasProvider`](../Upmc.Automation.Domain/MockData/Aliases/DefaultAliasProvider.cs) | class | Provides default framework aliases for common property names and data types. |
| [`FakerAliasAttribute`](../Upmc.Automation.Domain/MockData/Aliases/FakerAliasAttribute.cs) | class | Specifies a mock-data alias to use for a property. |
| [`Generic`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Generic aliases. |
| [`Person`](../Upmc.Automation.Domain/MockData/Aliases/Alias.cs) | class | Person aliases. |

### [MockData/Configuration](../Upmc.Automation.Domain/MockData/Configuration)

| Type | Kind | Summary |
|---|---|---|
| [`MockDataOptions`](../Upmc.Automation.Domain/MockData/Configuration/MockDataOptions.cs) | class | Configures framework-level behavior for mock data generation. |

### [MockData/Core](../Upmc.Automation.Domain/MockData/Core)

| Type | Kind | Summary |
|---|---|---|
| [`DefaultMockDataConvention`](../Upmc.Automation.Domain/MockData/Core/DefaultMockDataConvention.cs) | class | Implements default alias resolution and primitive fallback generation rules. |
| [`MockDataGenerationContext`](../Upmc.Automation.Domain/MockData/Core/MockDataGenerationContext.cs) | class | Carries immutable generation state used across nested mock data generation calls. |
| [`MockDataGenerator`](../Upmc.Automation.Domain/MockData/Core/MockDataGenerator.cs) | class | Generates model instances using registered overrides, aliases, and conventions. |
| [`MockDataRegistry`](../Upmc.Automation.Domain/MockData/Core/MockDataRegistry.cs) | class | Stores and resolves registered mock data overrides, aliases, and conventions. |

### [MockData/Extensions](../Upmc.Automation.Domain/MockData/Extensions)

| Type | Kind | Summary |
|---|---|---|
| [`MockDataExtensions`](../Upmc.Automation.Domain/MockData/Extensions/MockDataExtensions.cs) | class | Public extension methods and entry points for framework-level mock data generation. |

### [Settings](../Upmc.Automation.Domain/Settings)

| Type | Kind | Summary |
|---|---|---|
| [`DomainSettings`](../Upmc.Automation.Domain/Settings/DomainSettings.cs) | class | Provides static properties for domain settings. |

### [Totp](../Upmc.Automation.Domain/Totp)

| Type | Kind | Summary |
|---|---|---|
| [`TotpCodeGenerator`](../Upmc.Automation.Domain/Totp/TotpCodeGenerator.cs) | class | Generates time-based one-time passwords for MFA using a Base32-encoded shared secret. |

### [TransientFaultHandling](../Upmc.Automation.Domain/TransientFaultHandling)

| Type | Kind | Summary |
|---|---|---|
| [`ExponentialBackOff`](../Upmc.Automation.Domain/TransientFaultHandling/ExponentialBackOff.cs) | class | exponential backoff retry strategy |
| [`FixedInterval`](../Upmc.Automation.Domain/TransientFaultHandling/FixedInterval.cs) | class | fixed interval retry strategy |
| [`Incremental`](../Upmc.Automation.Domain/TransientFaultHandling/Incremental.cs) | class | incremental retry strategy |
| [`RetryingEventArgs`](../Upmc.Automation.Domain/TransientFaultHandling/RetryingEventArgs.cs) | class | retrying event arguments |
| [`RetryManager`](../Upmc.Automation.Domain/TransientFaultHandling/RetryManager.cs) | class | represents the retry manager for handling transient faults |
| [`RetryPolicy`](../Upmc.Automation.Domain/TransientFaultHandling/RetryPolicy.cs) | class | represents the retry policy used to determine whether an operation should be retried after a failure, and the interval between retries. |
| [`RetryPolicy`](../Upmc.Automation.Domain/TransientFaultHandling/RetryPolicy.Generic.cs) | class | Provides a generic version of the class. |
| [`RetryStrategy`](../Upmc.Automation.Domain/TransientFaultHandling/RetryStrategy.cs) | class | represents the base class for all retry strategies. |
| [`ShouldRetry`](../Upmc.Automation.Domain/TransientFaultHandling/RetryStrategy.cs) | delegate | Defines a callback delegate that will be invoked whenever a retry condition is encountered. |

### [Utilities](../Upmc.Automation.Domain/Utilities)

| Type | Kind | Summary |
|---|---|---|
| [`Encryption`](../Upmc.Automation.Domain/Utilities/Encryption.cs) | class | Provides methods for encrypting, decrypting, hashing, and generating salts using cryptographic algorithms. |
| [`Helper`](../Upmc.Automation.Domain/Utilities/Helper.cs) | class | Provides utility helper methods for file paths, JSON validation, string manipulation, random generation, and more. |
| [`NetworkMachineInfo`](../Upmc.Automation.Domain/Utilities/NetworkMachineInfo.cs) | class | Provides shared machine and network identity helpers for diagnostics. |
| [`Utf8StringWriter`](../Upmc.Automation.Domain/Utilities/Helper.cs) | class | A custom StringWriter that overrides the default encoding to UTF-8. |

## Upmc.Automation.Playwright

Playwright adapter: base test class, page base, auth-state cache, locator/page extensions.

Every public and protected member of this package is listed in [reference/playwright.md](reference/playwright.md).

### [Auth](../Upmc.Automation.Playwright/Auth)

| Type | Kind | Summary |
|---|---|---|
| [`AuthState`](../Upmc.Automation.Playwright/Auth/AuthStateCache.cs) | record | A captured authentication state: Playwright storage-state JSON plus optional sessionStorage JSON. Both values can contain credentials or... |
| [`AuthStateCache`](../Upmc.Automation.Playwright/Auth/AuthStateCache.cs) | class | Framework-owned, thread-safe cache of authenticated browser state keyed by a caller supplied string (for example user&#124;app&#124;environment). P... |
| [`AuthStateResult`](../Upmc.Automation.Playwright/Auth/AuthStateCache.cs) | record | Result of . |

### [Base](../Upmc.Automation.Playwright/Base)

| Type | Kind | Summary |
|---|---|---|
| [`Constants`](../Upmc.Automation.Playwright/Base/Constants.cs) | class | Provides constant values used throughout Playwright automation. |
| [`PageBase`](../Upmc.Automation.Playwright/Base/PageBase.cs) | class | Provides base functionality for page objects, including navigation, logging, network tracing, and utility methods for Playwright automation. |
| [`PlaywrightBase`](../Upmc.Automation.Playwright/Base/PlaywrightBase.cs) | class | Provides base test functionality for Playwright page objects, including setup, cleanup, tracing, and assertion helpers. Inheriting from t... |

### [Enums](../Upmc.Automation.Playwright/Enums)

| Type | Kind | Summary |
|---|---|---|
| [`WaitingOptions`](../Upmc.Automation.Playwright/Enums/WaitingOptions.cs) | enum | Specifies which Playwright wait strategy to apply after an action or navigation. Used as a enum so multiple strategies can be combined wi... |

### [Extensions](../Upmc.Automation.Playwright/Extensions)

| Type | Kind | Summary |
|---|---|---|
| [`ILocatorExtensions`](../Upmc.Automation.Playwright/Extensions/ILocatorExtensions.cs) | class | Provides extension methods for Playwright objects to simplify and standardize element selection, interaction, and value retrieval for aut... |
| [`ILocatorSmallTableExtensions`](../Upmc.Automation.Playwright/Extensions/ILocatorSmallTableExtensions.cs) | class | Provides extension methods for extracting and interacting with small table elements using Playwright locators. |
| [`ILocatorTableExtensions`](../Upmc.Automation.Playwright/Extensions/ILocatorTableExtensions.cs) | class | Extension methods for Playwright's ILocator interface providing ag-Grid table reading utilities. Architecture Pattern: Test/PageObject →... |
| [`IPageActionExtensions`](../Upmc.Automation.Playwright/Extensions/IPageActionExtensions.cs) | class | Extension methods for Playwright that provide a single unified entry point — RunAndWait — for executing an action and immediately waiting... |
| [`IPageAxeExtensions`](../Upmc.Automation.Playwright/Extensions/IPageAxeExtensions.cs) | class | Provides Playwright extension methods for running axe-core accessibility checks without relying on third-party .NET wrappers, and for exe... |
| [`IPageExtensions`](../Upmc.Automation.Playwright/Extensions/IPageExtensions.cs) | class | Provides extension methods for Playwright objects to simplify and standardize element selection by test id, role, node type, and attribut... |
| [`IPageLocalStorageExtensions`](../Upmc.Automation.Playwright/Extensions/IPageLocalStorageExtensions.cs) | class | Provides extension methods for Playwright to read, write, and clear browser localStorage, including helpers for LaunchDarkly feature-flag... |
| [`IPageMockDataExtensions`](../Upmc.Automation.Playwright/Extensions/IPageMockDataExtensions.cs) | class | Provides extension methods for generating mock payloads and fulfilling Playwright routes. |
| [`IPageWaitingExtensions`](../Upmc.Automation.Playwright/Extensions/IPageWaitingExtensions.cs) | class | Extension methods for Playwright that standardize how tests wait for page load states, locator states, navigation, network responses, and... |
| [`IResponseExtensions`](../Upmc.Automation.Playwright/Extensions/IResponseExtensions.cs) | class | Provides extension methods for Playwright objects to simplify and standardize element selection by test id, role, node type, and attribut... |

### [Models](../Upmc.Automation.Playwright/Models)

| Type | Kind | Summary |
|---|---|---|
| [`ClickOptions`](../Upmc.Automation.Playwright/Models/ClickOptions.cs) | class | Represents options for performing a click action on a web element in Playwright automation. |
| [`ElementValues`](../Upmc.Automation.Playwright/Models/ElementValues.cs) | class | Represents a model to hold values and details of HTML elements for web automation purposes. |
| [`FillOptions`](../Upmc.Automation.Playwright/Models/FillOptions.cs) | class | Represents options for filling input fields during Playwright automation. |
| [`FocusTarget`](../Upmc.Automation.Playwright/Models/FocusTarget.cs) | record | Describes one application-defined target in an expected keyboard focus sequence. |
| [`MockRouteResponseOptions`](../Upmc.Automation.Playwright/Models/MockRouteResponseOptions.cs) | class | Defines options for generating and fulfilling mocked Playwright route responses. |
| [`MockRouteResult`](../Upmc.Automation.Playwright/Models/MockRouteResult.cs) | class | Represents generated route-mock output including raw and response payloads. |
| [`NavigateToPageOptions`](../Upmc.Automation.Playwright/Models/NavigateToPageOptions.cs) | class | Represents configurable options for navigation flows that execute an action and wait for a URL or predicate transition. |
| [`SmallTableDetails`](../Upmc.Automation.Playwright/Models/SmallTableDetails.cs) | class | Represents details of a small table, including headers and rows. |
| [`TableColumn`](../Upmc.Automation.Playwright/Models/TableColumn.cs) | class | Represents a table column, including its locator, header, value, and column identifier. |
| [`TableDetails`](../Upmc.Automation.Playwright/Models/TableDetails.cs) | class | Represents details of a table, including pinned left headers and rows. |
| [`TableHeader`](../Upmc.Automation.Playwright/Models/TableHeader.cs) | class | Represents a table header, including its locator and header values. |
| [`TableRow`](../Upmc.Automation.Playwright/Models/TableRow.cs) | class | Represents a table row, including its row number and associated columns. |
| [`TabOrderOptions`](../Upmc.Automation.Playwright/Models/TabOrderOptions.cs) | class | Configures browser traversal and application-specific behavior for keyboard focus testing. |

### [Settings](../Upmc.Automation.Playwright/Settings)

| Type | Kind | Summary |
|---|---|---|
| [`PlaywrightSettings`](../Upmc.Automation.Playwright/Settings/PlaywrightSettings.cs) | class | Provides static Playwright framework settings, including accessibility script configuration. Uses safe defaults for local and CI runs whi... |

## Upmc.Automation.Selenium

Selenium adapter: base test classes, driver factory, element and web control wrappers.

Every public and protected member of this package is listed in [reference/selenium.md](reference/selenium.md).

### [Base](../Upmc.Automation.Selenium/Base)

| Type | Kind | Summary |
|---|---|---|
| [`MobileBaseTest`](../Upmc.Automation.Selenium/Base/MobileBaseTest.cs) | class | Provides a base class for mobile test cases, supplying common setup and functionality for mobile test scenarios. |
| [`PageObjectsBase`](../Upmc.Automation.Selenium/Base/PageObjectsBase.cs) | class | Provides a base class for all page objects, including common browser and element operations for UI automation. |
| [`SeleniumBase`](../Upmc.Automation.Selenium/Base/SeleniumBase.cs) | class | automation base class |
| [`SoftAssertions`](../Upmc.Automation.Selenium/Base/SoftAssertions.cs) | class | Soft assertions based on Awesome assertions and customized for Upmc.QA.Automation framework |
| [`TestAssemblyBase`](../Upmc.Automation.Selenium/Base/TestAssemblyBase.cs) | class | test assembly base class |

### [Elements](../Upmc.Automation.Selenium/Elements)

| Type | Kind | Summary |
|---|---|---|
| [`DataTableBody`](../Upmc.Automation.Selenium/Elements/DataTableBody.cs) | class | Represents the body section of a data table, providing access to its rows and row count. |
| [`DataTableGrid`](../Upmc.Automation.Selenium/Elements/DataTableGrid.cs) | class | Represents a data table grid element, providing access to its headers, rows, and sorting functionality. |
| [`DataTableHeader`](../Upmc.Automation.Selenium/Elements/DataTableHeader.cs) | class | Represents the header section of a data table, providing access to header cells and column headers. |

### [Enumerations](../Upmc.Automation.Selenium/Enumerations)

| Type | Kind | Summary |
|---|---|---|
| [`DriverTypes`](../Upmc.Automation.Selenium/Enumerations/DriverTypes.cs) | enum | Specifies supported driver types for automation. |

### [Exceptions](../Upmc.Automation.Selenium/Exceptions)

| Type | Kind | Summary |
|---|---|---|
| [`CannotFindAccessibleElementByException`](../Upmc.Automation.Selenium/Exceptions/CannotFindAccessibleElementByException.cs) | class | cannot find accessible element by exception |
| [`CannotFindElementByLocatorException`](../Upmc.Automation.Selenium/Exceptions/CannotFindElementByLocatorException.cs) | class | cannot find element by locator exception |
| [`WebApplicationError`](../Upmc.Automation.Selenium/Exceptions/WebApplicationError.cs) | class | web application error exception |
| [`WebControlInvalidControlTypeDeclaration`](../Upmc.Automation.Selenium/Exceptions/WebControlInvalidControlTypeDeclaration.cs) | class | Exception to indicate cannot wrap current object as the requested type of element. |
| [`WebControlNoAvailableValuesException`](../Upmc.Automation.Selenium/Exceptions/WebControlNoAvailableValuesException.cs) | class | web control has no available values exception |
| [`WebControlNotCollapsedException`](../Upmc.Automation.Selenium/Exceptions/WebControlNotCollapsedException.cs) | class | web control not collapsed exception |
| [`WebControlNotEnabledException`](../Upmc.Automation.Selenium/Exceptions/WebControlNotEnabledException.cs) | class | web control not enabled exception |
| [`WebControlNotExpandedException`](../Upmc.Automation.Selenium/Exceptions/WebControlNotExpandedException.cs) | class | web control not expanded exception |
| [`WebControlValueNotFoundException`](../Upmc.Automation.Selenium/Exceptions/WebControlValueNotFoundException.cs) | class | web control value not found exception |
| [`WebControlValueNotSetException`](../Upmc.Automation.Selenium/Exceptions/WebControlValueNotSetException.cs) | class | web control value not set exception |
| [`WebPageNotLoadedException`](../Upmc.Automation.Selenium/Exceptions/WebPageNotLoadedException.cs) | class | web page not loaded exception |

### [Extensions](../Upmc.Automation.Selenium/Extensions)

| Type | Kind | Summary |
|---|---|---|
| [`AndroidSdkExtensions`](../Upmc.Automation.Selenium/Extensions/AndroidSdkExtensions.cs) | class | Provides extension methods for working with Android SDK-related functionalities, such as verifying installed packages and configuring emu... |
| [`AppiumServiceBuilderExtensions`](../Upmc.Automation.Selenium/Extensions/AppiumServiceBuilderExtensions.cs) | class | Provides extension methods for building and configuring Appium services and options. |
| [`ExpectedConditions`](../Upmc.Automation.Selenium/Extensions/ExpectedConditions.cs) | class | Provides expected condition delegates for use with Selenium WebDriver waits. |
| [`FileExtensions`](../Upmc.Automation.Selenium/Extensions/FileExtensions.cs) | class | file extension methods |
| [`FluentWaitExtensions`](../Upmc.Automation.Selenium/Extensions/FluentWaitExtensions.cs) | class | fluent wait extension methods |
| [`GeneralSeleniumExtensions`](../Upmc.Automation.Selenium/Extensions/GeneralSeleniumExtensions.cs) | class | general extension methods |
| [`IWebDriverAxeExtensions`](../Upmc.Automation.Selenium/Extensions/IWebDriverAxeExtensions.cs) | class | Provides Selenium extension methods for running axe-core accessibility checks. |
| [`ReportingEngineExtensions`](../Upmc.Automation.Selenium/Extensions/ReportingEngineExtensions.cs) | class | Provides extension methods for reporting engine functionality, including screenshot capture and test step logging. |
| [`SearchContextExtensions`](../Upmc.Automation.Selenium/Extensions/SearchContextExtensions.cs) | class | search context extension methods |
| [`SeleniumBaseExtensions`](../Upmc.Automation.Selenium/Extensions/SeleniumBaseExtensions.cs) | class | automation base extension methods |
| [`SwitchWindowExtensions`](../Upmc.Automation.Selenium/Extensions/SwitchWindowExtensions.cs) | class | switch window extension methods |
| [`TextExtensions`](../Upmc.Automation.Selenium/Extensions/TextExtensions.cs) | class | text extension methods |
| [`WebControlExtensions`](../Upmc.Automation.Selenium/Extensions/WebControlExtensions.cs) | class | web control extension methods |
| [`WebDriverExtensions`](../Upmc.Automation.Selenium/Extensions/WebDriverExtensions.cs) | class | web driver extension methods |
| [`WebExtensions`](../Upmc.Automation.Selenium/Extensions/WebExtensions.cs) | class | web extension methods |
| [`WebLocatorExtensions`](../Upmc.Automation.Selenium/Extensions/WebLocatorExtensions.cs) | class | web locator extension methods |

### [Helpers](../Upmc.Automation.Selenium/Helpers)

| Type | Kind | Summary |
|---|---|---|
| [`AdditionalMobileCapabilityType`](../Upmc.Automation.Selenium/Helpers/AdditionalMobileCapabilityType.cs) | class | Represents additional mobile capability types that can be used to configure mobile automation sessions. |
| [`AvdHomeScope`](../Upmc.Automation.Selenium/Helpers/AvdHomeScope.cs) | class | Represents a scope for managing the Android Virtual Device (AVD) home directory during test execution. |
| [`MobileHelper`](../Upmc.Automation.Selenium/Helpers/MobileHelper.cs) | class | mobile helper methods |
| [`WebControlSetOrSelectRetryPolicy`](../Upmc.Automation.Selenium/Helpers/WebControlSetOrSelectRetryPolicy.cs) | class | web control set or select retry policy |

### [InputSim](../Upmc.Automation.Selenium/InputSim)

| Type | Kind | Summary |
|---|---|---|
| [`GuiThreadInfo`](../Upmc.Automation.Selenium/InputSim/GuiThreadInfo.cs) | struct | gui thread info structure |
| [`InputSim32`](../Upmc.Automation.Selenium/InputSim/InputSim32.cs) | class | The class that holds references to features |
| [`Win32Api`](../Upmc.Automation.Selenium/InputSim/Win32Api.cs) | class | win32 api helper methods |

### [InputSim/Resources](../Upmc.Automation.Selenium/InputSim/Resources)

| Type | Kind | Summary |
|---|---|---|
| [`Debugger`](../Upmc.Automation.Selenium/InputSim/Resources/Debugger.cs) | class | the class that holds info and options for debugging |
| [`IDebugger`](../Upmc.Automation.Selenium/InputSim/Resources/IDebugger.cs) | interface | idebugger interface for InputSim32 |
| [`IKeyboard32`](../Upmc.Automation.Selenium/InputSim/Resources/IKeyboard32.cs) | interface | The contract for . Used for simulating keyboard-related inputs. |
| [`IKeyStateGrabber`](../Upmc.Automation.Selenium/InputSim/Resources/IKeyStateGrabber.cs) | interface | The contract for . Used to get key states. |
| [`IMouse32`](../Upmc.Automation.Selenium/InputSim/Resources/IMouse32.cs) | interface | The contract for . Used for simulating mouse-related inputs. |
| [`Keyboard32`](../Upmc.Automation.Selenium/InputSim/Resources/Keyboard32.cs) | class | keyboard input simulator for 32-bit systems |

### [InputSim/Resources/Natives](../Upmc.Automation.Selenium/InputSim/Resources/Natives)

| Type | Kind | Summary |
|---|---|---|
| [`DeviceCap`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/DeviceCap.cs) | enum | device capabilities |
| [`EnumWindowsProc`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/NativeMethods.cs) | delegate | Delegate to filter which windows to include |
| [`HARDWAREINPUT`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/HardwareInput.cs) | struct | hardware input structure |
| [`INPUT`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/Input.cs) | struct | The structure used for simulating inputs. |
| [`InputGroup`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/InputGroup.cs) | struct | The . |
| [`InputType`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/InputType.cs) | enum | indicates the type of input event in an structure. |
| [`KEYBDINPUT`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/KeyboardInput.cs) | struct | The of an instance. |
| [`KeyboardFlags32`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/KeyboardFlags32.cs) | enum | The of an instance. Defines the input action that should be simulated. |
| [`MouseButton32`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/MouseButton32.cs) | enum | mouse buttons for 32-bit systems |
| [`MouseData`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/MouseData.cs) | enum | The for this input. Defines extra data, like what side button should be used for simulating in this input, if is set to or , or how much... |
| [`MouseFlags`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/MouseFlags.cs) | enum | The for an instance. |
| [`MOUSEINPUT`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/MouseInput.cs) | struct | The for an instance. |
| [`NativeMethods`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/NativeMethods.cs) | class | Platform Invocation methods, such as those that are marked by using the System.Runtime.InteropServices.DllImportAttribute attribute acces... |
| [`POINT`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/POINT.cs) | struct | point struct |
| [`VirtualKeyShort`](../Upmc.Automation.Selenium/InputSim/Resources/Natives/VirtualKeyShort.cs) | enum | virtual key codes |

### [Interfaces](../Upmc.Automation.Selenium/Interfaces)

| Type | Kind | Summary |
|---|---|---|
| [`IApplicationUser`](../Upmc.Automation.Selenium/Interfaces/IApplicationUser.cs) | interface | Represents an application user with authentication and profile information. |
| [`IBinaryService`](../Upmc.Automation.Selenium/Interfaces/IBinaryService.cs) | interface | Provides binary setup services for downloading and extracting binaries. |
| [`ICanBeDisabled`](../Upmc.Automation.Selenium/Interfaces/ICanBeDisabled.cs) | interface | Represents an object that can be disabled. |
| [`ICanHideWhenEmpty`](../Upmc.Automation.Selenium/Interfaces/ICanHideWhenEmpty.cs) | interface | Represents an object that can be hidden when empty. |
| [`IDriverConfig`](../Upmc.Automation.Selenium/Interfaces/IDriverConfig.cs) | interface | Provides configuration methods for WebDriver binaries and browser versions. |
| [`IMobileDriver`](../Upmc.Automation.Selenium/Interfaces/IMobileDriver.cs) | interface | Represents a mobile WebDriver with navigation, window, and management capabilities. |
| [`IPageObjects`](../Upmc.Automation.Selenium/Interfaces/IPageObjects.cs) | interface | Provides static properties for page object timeouts and WebDriver configuration. |
| [`IVariableService`](../Upmc.Automation.Selenium/Interfaces/IVariableService.cs) | interface | Provides a service for setting up variables from a specified path. |
| [`IWebControl`](../Upmc.Automation.Selenium/Interfaces/IWebControl.cs) | interface | Represents a web control abstraction for interacting with web elements and drivers. |

### [Reporting](../Upmc.Automation.Selenium/Reporting)

| Type | Kind | Summary |
|---|---|---|
| [`Feature`](../Upmc.Automation.Selenium/Reporting/Feature.cs) | class | feature report class |
| [`ReportingEngine`](../Upmc.Automation.Selenium/Reporting/ReportingEngine.cs) | class | reporting engine |
| [`Scenario`](../Upmc.Automation.Selenium/Reporting/Scenario.cs) | class | scenario details for reporting |
| [`StepAction`](../Upmc.Automation.Selenium/Reporting/StepAction.cs) | class | step action class |
| [`TestStep`](../Upmc.Automation.Selenium/Reporting/TestStep.cs) | class | test step class |

### [Settings](../Upmc.Automation.Selenium/Settings)

| Type | Kind | Summary |
|---|---|---|
| [`SeleniumSettings`](../Upmc.Automation.Selenium/Settings/SeleniumSettings.cs) | class | Provides static properties for OAuth and APIM authorization settings. |

### [WebControls](../Upmc.Automation.Selenium/WebControls)

| Type | Kind | Summary |
|---|---|---|
| [`ElementBase`](../Upmc.Automation.Selenium/WebControls/ElementBase.cs) | class | element base class |
| [`FocusTarget`](../Upmc.Automation.Selenium/WebControls/FocusTarget.cs) | record | Describes one application-defined target in an expected keyboard focus sequence. |
| [`ScreenPosition`](../Upmc.Automation.Selenium/WebControls/ScreenPosition.cs) | class | screen position helper |
| [`TabOrderOptions`](../Upmc.Automation.Selenium/WebControls/TabOrderOptions.cs) | class | Configures browser traversal and application-specific behavior. |
| [`TabOrderTester`](../Upmc.Automation.Selenium/WebControls/TabOrderTester.cs) | class | Exercises the browser's actual Tab or Shift+Tab traversal and compares the observed focus targets with an application-defined expected se... |
| [`WebControlAccessibility`](../Upmc.Automation.Selenium/WebControls/WebControlAccessibility.cs) | class | web control accessibility methods |
| [`WebControlActions`](../Upmc.Automation.Selenium/WebControls/WebControlActions.cs) | class | web control actions |
| [`WebControlBase`](../Upmc.Automation.Selenium/WebControls/WebControlBase.cs) | class | web control base class |

### [WebControls/Angular](../Upmc.Automation.Selenium/WebControls/Angular)

| Type | Kind | Summary |
|---|---|---|
| [`NgContainer`](../Upmc.Automation.Selenium/WebControls/Angular/NgContainer.cs) | class | ng-container web control |
| [`NgContent`](../Upmc.Automation.Selenium/WebControls/Angular/NgContent.cs) | class | ng-content web control |
| [`NgDatePicker`](../Upmc.Automation.Selenium/WebControls/Angular/NgDatePicker.cs) | class | ng date picker control |
| [`NgElementBase`](../Upmc.Automation.Selenium/WebControls/Angular/NgElementBase.cs) | class | ng element base class |
| [`NgTextArea`](../Upmc.Automation.Selenium/WebControls/Angular/NgTextArea.cs) | class | ng text area control |

### [WebControls/Angular/ListBox](../Upmc.Automation.Selenium/WebControls/Angular/ListBox)

| Type | Kind | Summary |
|---|---|---|
| [`NgListBox`](../Upmc.Automation.Selenium/WebControls/Angular/ListBox/NgListBox.cs) | class | ng list box control |
| [`NgOption`](../Upmc.Automation.Selenium/WebControls/Angular/ListBox/NgOption.cs) | class | ng-option web control |

### [WebControls/Angular/Table](../Upmc.Automation.Selenium/WebControls/Angular/Table)

| Type | Kind | Summary |
|---|---|---|
| [`NgCell`](../Upmc.Automation.Selenium/WebControls/Angular/Table/NgCell.cs) | class | ng-cell web control |
| [`NgColumn`](../Upmc.Automation.Selenium/WebControls/Angular/Table/NgColumn.cs) | class | ng table column web control |
| [`NgHeader`](../Upmc.Automation.Selenium/WebControls/Angular/Table/NgHeader.cs) | class | ng table header |
| [`NgRow`](../Upmc.Automation.Selenium/WebControls/Angular/Table/NgRow.cs) | class | ng row web control |
| [`NgTable`](../Upmc.Automation.Selenium/WebControls/Angular/Table/NgTable.cs) | class | ng table web control |

### [WebControls/Orchid](../Upmc.Automation.Selenium/WebControls/Orchid)

| Type | Kind | Summary |
|---|---|---|
| [`OrchidButton`](../Upmc.Automation.Selenium/WebControls/Orchid/OrchidButton.cs) | class | orchid button control |
| [`OrchidRadioButton`](../Upmc.Automation.Selenium/WebControls/Orchid/OrchidRadioButton.cs) | class | orchid radio button control |
| [`OrchidSelectBox`](../Upmc.Automation.Selenium/WebControls/Orchid/OrchidSelectBox.cs) | class | orchid select box control |
| [`OrchidTextInput`](../Upmc.Automation.Selenium/WebControls/Orchid/OrchidTextInput.cs) | class | orchid text input control |
| [`TypeAheadDropdown`](../Upmc.Automation.Selenium/WebControls/Orchid/TypeAheadDropdown.cs) | class | type ahead dropdown web control |

### [WebControls/Standard](../Upmc.Automation.Selenium/WebControls/Standard)

| Type | Kind | Summary |
|---|---|---|
| [`Button`](../Upmc.Automation.Selenium/WebControls/Standard/Button.cs) | class | button web control |
| [`Checkbox`](../Upmc.Automation.Selenium/WebControls/Standard/Checkbox.cs) | class | checkbox web control |
| [`Divider`](../Upmc.Automation.Selenium/WebControls/Standard/Divider.cs) | class | divider web control |
| [`Hyperlink`](../Upmc.Automation.Selenium/WebControls/Standard/Hyperlink.cs) | class | hyperlink web control |
| [`ListItem`](../Upmc.Automation.Selenium/WebControls/Standard/ListItem.cs) | class | list item web control |
| [`MultiSelect`](../Upmc.Automation.Selenium/WebControls/Standard/MultiSelect.cs) | class | multi-select web control class |
| [`OrderedList`](../Upmc.Automation.Selenium/WebControls/Standard/OrderedList.cs) | class | ordered list web control |
| [`PasswordInput`](../Upmc.Automation.Selenium/WebControls/Standard/PasswordInput.cs) | class | password input web control |
| [`RadioButton`](../Upmc.Automation.Selenium/WebControls/Standard/RadioButton.cs) | class | radio button web control |
| [`RadioGroup`](../Upmc.Automation.Selenium/WebControls/Standard/RadioGroup.cs) | class | radio group web control |
| [`SelectOption`](../Upmc.Automation.Selenium/WebControls/Standard/SelectOption.cs) | class | select option class |
| [`SingleSelectList`](../Upmc.Automation.Selenium/WebControls/Standard/SingleSelectList.cs) | class | single select list web control |
| [`Span`](../Upmc.Automation.Selenium/WebControls/Standard/Span.cs) | class | span web control |
| [`SvgIcon`](../Upmc.Automation.Selenium/WebControls/Standard/SvgIcon.cs) | class | svg icon web control |
| [`TextArea`](../Upmc.Automation.Selenium/WebControls/Standard/TextArea.cs) | class | TextArea web control class |
| [`TextBox`](../Upmc.Automation.Selenium/WebControls/Standard/TextBox.cs) | class | text box web control |
| [`TextInput`](../Upmc.Automation.Selenium/WebControls/Standard/TextInput.cs) | class | text input control |
| [`TopMenuNavigation`](../Upmc.Automation.Selenium/WebControls/Standard/TopMenuNavigation.cs) | class | top menu navigation web control |
| [`UnOrderedList`](../Upmc.Automation.Selenium/WebControls/Standard/UnOrderedList.cs) | class | unordered list web control |
| [`WebIcon`](../Upmc.Automation.Selenium/WebControls/Standard/WebIcon.cs) | class | web icon control |

### [WebControls/Standard/Table](../Upmc.Automation.Selenium/WebControls/Standard/Table)

| Type | Kind | Summary |
|---|---|---|
| [`Table`](../Upmc.Automation.Selenium/WebControls/Standard/Table/Table.cs) | class | table web control |
| [`TableCell`](../Upmc.Automation.Selenium/WebControls/Standard/Table/TableCell.cs) | class | table cell web control |
| [`TableColumn`](../Upmc.Automation.Selenium/WebControls/Standard/Table/TableColumn.cs) | class | table column web control |
| [`TableRow`](../Upmc.Automation.Selenium/WebControls/Standard/Table/TableRow.cs) | class | table row web control |
| [`Tbody`](../Upmc.Automation.Selenium/WebControls/Standard/Table/Tbody.cs) | class | class Tbody |

### [WebDriver](../Upmc.Automation.Selenium/WebDriver)

| Type | Kind | Summary |
|---|---|---|
| [`AndroidDriverTypeInstance`](../Upmc.Automation.Selenium/WebDriver/AndroidDriverTypeInstance.cs) | class | Provides methods to create and manage Android WebDriver/Appium driver instances and emulators. |
| [`AppiumDriverType`](../Upmc.Automation.Selenium/WebDriver/AppiumDriverType.cs) | class | Represents an Appium driver instance and its associated process ID. |
| [`DefaultWebDriverEventListener`](../Upmc.Automation.Selenium/WebDriver/DefaultWebDriverEventListener.cs) | class |  |
| [`FluentWait`](../Upmc.Automation.Selenium/WebDriver/FluentWait.cs) | class | Provides a fluent wait implementation for WebDriver with configurable timeout and polling intervals. |
| [`ImplicitWaitManager`](../Upmc.Automation.Selenium/WebDriver/ImplicitWaitManager.cs) | class | Manages the implicit wait timeout for a WebDriver instance, restoring the original value on disposal. |
| [`IosDriverTypeInstance`](../Upmc.Automation.Selenium/WebDriver/IosDriverTypeInstance.cs) | class | Provides methods to create and manage iOS WebDriver/Appium driver instances. |
| [`PlatformVersions`](../Upmc.Automation.Selenium/WebDriver/PlatformVersions.cs) | class | Apple skipped v19-25 to align operating system naming with the release year |
| [`WebDriverFactory`](../Upmc.Automation.Selenium/WebDriver/WebDriverFactory.cs) | class | Factory for creating and managing WebDriver instances and related processes. |
| [`WebDriverType`](../Upmc.Automation.Selenium/WebDriver/WebDriverType.cs) | class | Represents a WebDriver instance and its associated process ID. |

## Upmc.Automation.Logins

Reusable Selenium page objects for sign-in and Salesforce flows.

Every public and protected member of this package is listed in [reference/logins.md](reference/logins.md).

### [Views](../Upmc.Automation.Logins/Views)

| Type | Kind | Summary |
|---|---|---|
| [`B2CLoginView`](../Upmc.Automation.Logins/Views/B2CLoginView.cs) | class |  |
| [`CCBHPortalLoginView`](../Upmc.Automation.Logins/Views/CCBHPortalLoginView.cs) | class |  |
| [`ChallengeQuestionsSettings`](../Upmc.Automation.Logins/Views/ChallengeQuestionsSettings.cs) | class |  |
| [`ChallengeQuestionsView`](../Upmc.Automation.Logins/Views/ChallengeQuestionsView.cs) | class |  |
| [`EntrustLoginView`](../Upmc.Automation.Logins/Views/EntrustLoginView.cs) | class |  |
| [`LocalSigninView`](../Upmc.Automation.Logins/Views/LocalSigninView.cs) | class |  |
| [`LoginsPageObjectsBase`](../Upmc.Automation.Logins/Views/LoginsPageObjectsBase.cs) | class |  |
| [`PasswordView`](../Upmc.Automation.Logins/Views/PasswordView.cs) | class |  |
| [`SiteCoreLoginView`](../Upmc.Automation.Logins/Views/SiteCoreLoginView.cs) | class |  |

### [Views/Salesforce](../Upmc.Automation.Logins/Views/Salesforce)

| Type | Kind | Summary |
|---|---|---|
| [`SalesForceAccountsView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceAccountsView.cs) | class |  |
| [`SalesForceHeaderView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceHeaderView.cs) | class |  |
| [`SalesForceHomeView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceHomeView.cs) | class |  |
| [`SalesForceLeadsView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceLeadsView.cs) | class |  |
| [`SalesForceLoginView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceLoginView.cs) | class |  |
| [`SalesForceSamlView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceSAMLView.cs) | class |  |
| [`SalesForceSearchResultsView`](../Upmc.Automation.Logins/Views/Salesforce/SalesForceSearchResultsView.cs) | class |  |

## Upmc.Automation.Api

HTTP API clients: authentication, Azure DevOps REST areas, and supporting models.

Every public and protected member of this package is listed in [reference/api.md](reference/api.md).

### [Authentication/Authorization](../Upmc.Automation.Api/Authentication/Authorization)

[`AuthorizationToken`](../Upmc.Automation.Api/Authentication/Authorization/AuthorizationToken.cs)

### [Authentication/Authorization/DelegatedAccessTokens/V1/Library](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Library)

[`DelegatedAccessTokensLibrary`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Library/DelegatedAccessTokensLibrary.cs)

### [Authentication/Authorization/DelegatedAccessTokens/V1/Models](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models)

[`GenerateDATForAssociatedMedicaidChipMemberRequest`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDATForAssociatedMedicaidChipMemberRequest.cs), [`GenerateDATForAssociatedMedicaidChipMemberResponse`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDATForAssociatedMedicaidChipMemberResponse.cs), [`GenerateDATForAssociatedMemberRequest`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDATForAssociatedMemberRequest.cs), [`GenerateDATForAssociatedMemberResponse`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDATForAssociatedMemberResponse.cs), [`GenerateDelegatedAccessTokenForEmployerRequest`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDelegatedAccessTokenForEmployerRequest.cs), [`GenerateDelegatedAccessTokenForEmployerResponse`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDelegatedAccessTokenForEmployerResponse.cs), [`GenerateDelegatedAccessTokenRequest`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDelegatedAccessTokenRequest.cs), [`GenerateDelegatedAccessTokenResponse`](../Upmc.Automation.Api/Authentication/Authorization/DelegatedAccessTokens/V1/Models/GenerateDelegatedAccessTokenResponse.cs)

### [Authentication/OAuth](../Upmc.Automation.Api/Authentication/OAuth)

[`OAuthB2C`](../Upmc.Automation.Api/Authentication/OAuth/OAuthB2C.cs), [`OAuthClientCredentials`](../Upmc.Automation.Api/Authentication/OAuth/OAuthClientCredentials.cs), [`OAuthROPC`](../Upmc.Automation.Api/Authentication/OAuth/OAuthROPC.cs), [`OAuthToken`](../Upmc.Automation.Api/Authentication/OAuth/OAuthToken.cs), [`OAuthTokenDetails`](../Upmc.Automation.Api/Authentication/OAuth/OAuthTokenDetails.cs)

### [Authentication/SalesForce](../Upmc.Automation.Api/Authentication/SalesForce)

[`SalesForceToken`](../Upmc.Automation.Api/Authentication/SalesForce/SalesForceToken.cs)

### [Authentication/UserSessions](../Upmc.Automation.Api/Authentication/UserSessions)

[`ActiveClient`](../Upmc.Automation.Api/Authentication/UserSessions/ActiveClient.cs), [`SecuredObject`](../Upmc.Automation.Api/Authentication/UserSessions/SecuredObject.cs), [`UserRole`](../Upmc.Automation.Api/Authentication/UserSessions/UserRole.cs), [`UserSessions`](../Upmc.Automation.Api/Authentication/UserSessions/UserSessions.cs), [`UserSessionsClient`](../Upmc.Automation.Api/Authentication/UserSessions/UserSessionsClient.cs), [`UserSessionsData`](../Upmc.Automation.Api/Authentication/UserSessions/UserSessionsData.cs), [`UserSessionsPermission`](../Upmc.Automation.Api/Authentication/UserSessions/UserSessionsPermission.cs)

### [AzureDevops](../Upmc.Automation.Api/AzureDevops)

[`EnvironmentServerInformation`](../Upmc.Automation.Api/AzureDevops/EnvironmentServerInformation.cs), [`EnvironmentServers`](../Upmc.Automation.Api/AzureDevops/EnvironmentServers.cs)

### [AzureDevops/Areas/Build/Library](../Upmc.Automation.Api/AzureDevops/Areas/Build/Library)

[`BuildLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Library/BuildLibrary.cs)

### [AzureDevops/Areas/Build/Models](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models)

[`Build`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/Build.cs), [`Build_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/Build_Links.cs), [`Build_Links1`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/Build_Links1.cs), [`Build_Links2`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/Build_Links2.cs), [`Build_Links3`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/Build_Links3.cs), [`BuildAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildAvatar.cs), [`BuildAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildAvatar1.cs), [`BuildAvatar2`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildAvatar2.cs), [`BuildBadge`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildBadge.cs), [`BuildDefinition`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildDefinition.cs), [`BuildLastchangedby`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildLastchangedby.cs), [`BuildLogs`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildLogs.cs), [`BuildOrchestrationplan`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildOrchestrationplan.cs), [`BuildPlan`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildPlan.cs), [`BuildPool`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildPool.cs), [`BuildProject`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildProject.cs), [`BuildProject1`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildProject1.cs), [`BuildProperties`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildProperties.cs), [`BuildQueue`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildQueue.cs), [`BuildRepository`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildRepository.cs), [`BuildRequestedby`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildRequestedby.cs), [`BuildRequestedfor`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildRequestedfor.cs), [`BuildSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildSelf.cs), [`BuildSourceversiondisplayuri`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildSourceversiondisplayuri.cs), [`BuildTemplateparameters`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildTemplateparameters.cs), [`BuildTimeline`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildTimeline.cs), [`BuildTriggerinfo`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildTriggerinfo.cs), [`BuildWeb`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildWeb.cs), [`BuildWorkItems`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildWorkItems.cs), [`BuildWorkItemsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Build/Models/BuildWorkItemsValue.cs)

### [AzureDevops/Areas/Dashboard/Library](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Library)

[`DashboardLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Library/DashboardLibrary.cs)

### [AzureDevops/Areas/Dashboard/Models](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models)

[`Dashboards`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/Dashboards.cs), [`Dashboards_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/Dashboards_Links.cs), [`DashboardsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/DashboardsCompareModel.cs), [`DashboardsGroup`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/DashboardsGroup.cs), [`DashboardsSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/DashboardsSelf.cs), [`DashboardsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/DashboardsValue.cs), [`Widgets`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/Widgets.cs), [`WidgetsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/WidgetsCompareModel.cs), [`WidgetsLightboxoptions`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/WidgetsLightboxoptions.cs), [`WidgetsPosition`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/WidgetsPosition.cs), [`WidgetsSettingsversion`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/WidgetsSettingsversion.cs), [`WidgetsSize`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/WidgetsSize.cs), [`WidgetsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Dashboard/Models/WidgetsValue.cs)

### [AzureDevops/Areas/DistributedTask/Library](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Library)

[`DistributedTaskLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Library/DistributedTaskLibrary.cs)

### [AzureDevops/Areas/DistributedTask/Models](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models)

[`Createdby`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/Createdby.cs), [`Modifiedby`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/Modifiedby.cs), [`Pools`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/Pools.cs), [`Pools_Links`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/Pools_Links.cs), [`Pools_Links1`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/Pools_Links1.cs), [`PoolsAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/PoolsAvatar.cs), [`PoolsAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/PoolsAvatar1.cs), [`PoolsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/PoolsCompareModel.cs), [`PoolsCreatedby`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/PoolsCreatedby.cs), [`PoolsOwner`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/PoolsOwner.cs), [`PoolsValue`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/PoolsValue.cs), [`TaskGroup_Buildconfigmapping`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroup_Buildconfigmapping.cs), [`TaskGroupCreatedby`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupCreatedby.cs), [`TaskGroupEnvironment`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupEnvironment.cs), [`TaskGroupExecution`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupExecution.cs), [`TaskGroupInput`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupInput.cs), [`TaskGroupInputs`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupInputs.cs), [`TaskGroupModifiedby`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupModifiedby.cs), [`TaskGroupOptions`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupOptions.cs), [`TaskGroupPostjobexecution`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupPostjobexecution.cs), [`TaskGroupPrejobexecution`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupPrejobexecution.cs), [`TaskGroupProperties`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupProperties.cs), [`TaskGroups`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroups.cs), [`TaskGroupsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupsCompareModel.cs), [`TaskGroupsValue`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupsValue.cs), [`TaskGroupTask`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupTask.cs), [`TaskGroupTask1`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupTask1.cs), [`TaskGroupVersion`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/TaskGroupVersion.cs), [`ValueTokenDefaults`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/ValueTokenDefaults.cs), [`VariableGroups`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/VariableGroups.cs), [`VariableGroupsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/DistributedTask/Models/VariableGroupsCompareModel.cs)

### [AzureDevops/Areas/Git/Library](../Upmc.Automation.Api/AzureDevops/Areas/Git/Library)

[`GitLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Library/GitLibrary.cs)

### [AzureDevops/Areas/Git/Models](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models)

[`Commits`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/Commits.cs), [`CommitsAuthor`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/CommitsAuthor.cs), [`CommitsChangecounts`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/CommitsChangecounts.cs), [`CommitsCommitter`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/CommitsCommitter.cs), [`CommitsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/CommitsCompareModel.cs), [`CommitsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/CommitsValue.cs), [`Refs`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/Refs.cs), [`Refs_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/Refs_Links.cs), [`Refs_Links1`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/Refs_Links1.cs), [`RefsAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsAvatar.cs), [`RefsAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsAvatar1.cs), [`RefsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsCompareModel.cs), [`RefsContext`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsContext.cs), [`RefsCreatedby`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsCreatedby.cs), [`RefsCreator`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsCreator.cs), [`RefsStatus`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsStatus.cs), [`RefsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RefsValue.cs), [`Repository`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/Repository.cs), [`RepositoryBranchPoliciesFlatCompare`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RepositoryBranchPoliciesFlatCompare.cs), [`RepositoryCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RepositoryCompareModel.cs), [`RepositoryList`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RepositoryList.cs), [`RepositoryProject`](../Upmc.Automation.Api/AzureDevops/Areas/Git/Models/RepositoryProject.cs)

### [AzureDevops/Areas/Graph/Library](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Library)

[`GraphLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Library/GraphLibrary.cs)

### [AzureDevops/Areas/Graph/Models](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models)

[`Descriptor`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/Descriptor.cs), [`Descriptor_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/Descriptor_Links.cs), [`DescriptorSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/DescriptorSelf.cs), [`DescriptorStoragekey`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/DescriptorStoragekey.cs), [`DescriptorSubject`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/DescriptorSubject.cs), [`Groups`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/Groups.cs), [`Groups_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/Groups_Links.cs), [`GroupsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsCompareModel.cs), [`GroupsMemberCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsMemberCompareModel.cs), [`GroupsMemberships`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsMemberships.cs), [`GroupsMembershipstate`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsMembershipstate.cs), [`GroupsSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsSelf.cs), [`GroupsStoragekey`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsStoragekey.cs), [`GroupsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/GroupsValue.cs), [`Users`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/Users.cs), [`Users_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/Users_Links.cs), [`UsersAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersAvatar.cs), [`UsersCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersCompareModel.cs), [`UsersMemberships`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersMemberships.cs), [`UsersMembershipstate`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersMembershipstate.cs), [`UsersSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersSelf.cs), [`UsersStoragekey`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersStoragekey.cs), [`UsersValue`](../Upmc.Automation.Api/AzureDevops/Areas/Graph/Models/UsersValue.cs)

### [AzureDevops/Areas/GroupEntitlements/Library](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Library)

[`GroupEntitlementsLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Library/GroupEntitlementsLibrary.cs)

### [AzureDevops/Areas/GroupEntitlements/Models](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models)

[`GroupMembers`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembers.cs), [`GroupMembers_Links`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembers_Links.cs), [`GroupMembers_Links1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembers_Links1.cs), [`GroupMembersAccesslevel`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersAccesslevel.cs), [`GroupMembersAccesslevel1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersAccesslevel1.cs), [`GroupMembersAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersAvatar.cs), [`GroupMembersAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersAvatar1.cs), [`GroupMembersItem`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersItem.cs), [`GroupMembersMember`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersMember.cs), [`GroupMembersMemberships`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersMemberships.cs), [`GroupMembersMemberships1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersMemberships1.cs), [`GroupMembersMembershipstate`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersMembershipstate.cs), [`GroupMembersMembershipstate1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersMembershipstate1.cs), [`GroupMembersSelf`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersSelf.cs), [`GroupMembersSelf1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersSelf1.cs), [`GroupMembersStoragekey`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersStoragekey.cs), [`GroupMembersStoragekey1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersStoragekey1.cs), [`GroupMembersUser`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersUser.cs), [`GroupMembersUser1`](../Upmc.Automation.Api/AzureDevops/Areas/GroupEntitlements/Models/GroupMembersUser1.cs)

### [AzureDevops/Areas/Items/Library](../Upmc.Automation.Api/AzureDevops/Areas/Items/Library)

[`ItemsLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Items/Library/ItemsLibrary.cs)

### [AzureDevops/Areas/Items/Models](../Upmc.Automation.Api/AzureDevops/Areas/Items/Models)

[`RepoItemList`](../Upmc.Automation.Api/AzureDevops/Areas/Items/Models/RepoItemList.cs), [`RepoItemModel`](../Upmc.Automation.Api/AzureDevops/Areas/Items/Models/RepoItemModel.cs)

### [AzureDevops/Areas/Items/Service](../Upmc.Automation.Api/AzureDevops/Areas/Items/Service)

[`ItemsService`](../Upmc.Automation.Api/AzureDevops/Areas/Items/Service/ItemsService.cs)

### [AzureDevops/Areas/Packaging/Library](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Library)

[`PackagingLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Library/PackagingLibrary.cs)

### [AzureDevops/Areas/Packaging/Models](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models)

[`Feeds`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/Feeds.cs), [`Feeds_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/Feeds_Links.cs), [`FeedsPackages`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/FeedsPackages.cs), [`FeedsPermissions`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/FeedsPermissions.cs), [`FeedsProject`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/FeedsProject.cs), [`FeedsSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/FeedsSelf.cs), [`FeedsUpstreamsource`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/FeedsUpstreamsource.cs), [`FeedsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/FeedsValue.cs), [`PackageList`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackageList.cs), [`Packages`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/Packages.cs), [`Packages_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/Packages_Links.cs), [`PackagesCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesCompareModel.cs), [`PackagesFeed`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesFeed.cs), [`PackagesSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesSelf.cs), [`PackagesValue`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesValue.cs), [`PackagesVersion`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesVersion.cs), [`PackagesVersionCompare`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesVersionCompare.cs), [`PackagesVersions`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesVersions.cs), [`PackagesView`](../Upmc.Automation.Api/AzureDevops/Areas/Packaging/Models/PackagesView.cs)

### [AzureDevops/Areas/Pipelines/Library](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Library)

[`PipelinesLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Library/PipelinesLibrary.cs)

### [AzureDevops/Areas/Pipelines/Models](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models)

[`BuildPipelines`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelines.cs), [`BuildPipelines_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelines_Links.cs), [`BuildPipelinesCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelinesCompareModel.cs), [`BuildPipelinesRepoCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelinesRepoCompareModel.cs), [`BuildPipelinesSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelinesSelf.cs), [`BuildPipelinesValue`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelinesValue.cs), [`BuildPipelinesWeb`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/BuildPipelinesWeb.cs), [`Environment_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/Environment_Links.cs), [`Environment_Links1`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/Environment_Links1.cs), [`EnvironmentAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentAvatar.cs), [`EnvironmentAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentAvatar1.cs), [`EnvironmentCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentCompareModel.cs), [`EnvironmentCreatedby`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentCreatedby.cs), [`EnvironmentLastmodifiedby`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentLastmodifiedby.cs), [`EnvironmentProject`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentProject.cs), [`EnvironmentValue`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/EnvironmentValue.cs), [`GetAllEnvironments`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/GetAllEnvironments.cs), [`Resource`](../Upmc.Automation.Api/AzureDevops/Areas/Pipelines/Models/Resource.cs)

### [AzureDevops/Areas/Policy/Library](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Library)

[`PolicyLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Library/PolicyLibrary.cs)

### [AzureDevops/Areas/Policy/Models](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models)

[`PolicyConfigurations`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyConfigurations.cs), [`PolicyConfigurationsScope`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyConfigurationsScope.cs), [`PolicyConfigurationsSettings`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyConfigurationsSettings.cs), [`PolicyConfigurationsType`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyConfigurationsType.cs), [`PolicyConfigurationsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyConfigurationsValue.cs), [`PolicyTypes`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyTypes.cs), [`PolicyTypes_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyTypes_Links.cs), [`PolicyTypesSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyTypesSelf.cs), [`PolicyTypesValue`](../Upmc.Automation.Api/AzureDevops/Areas/Policy/Models/PolicyTypesValue.cs)

### [AzureDevops/Areas/Projects/Library](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Library)

[`ProjectsLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Library/ProjectsLibrary.cs)

### [AzureDevops/Areas/Projects/Models](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models)

[`Projects`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/Projects.cs), [`ProjectsCollection`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/ProjectsCollection.cs), [`ProjectsDefaultteam`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/ProjectsDefaultteam.cs), [`ProjectsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/ProjectsValue.cs), [`Teams`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/Teams.cs), [`TeamsDashboardsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/TeamsDashboardsCompareModel.cs), [`TeamsDashboardsFlatCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/TeamsDashboardsFlatCompareModel.cs), [`TeamsDashboardsWidgetsFlatCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/TeamsDashboardsWidgetsFlatCompareModel.cs), [`TeamsValue`](../Upmc.Automation.Api/AzureDevops/Areas/Projects/Models/TeamsValue.cs)

### [AzureDevops/Areas/ReleasePipelines/Library](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Library)

[`ReleaseLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Library/ReleaseLibrary.cs)

### [AzureDevops/Areas/ReleasePipelines/Models](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models)

[`ReleaseDefinitions`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitions.cs), [`ReleaseDefinitions_Links`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitions_Links.cs), [`ReleaseDefinitions_Links1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitions_Links1.cs), [`ReleaseDefinitions_Links2`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitions_Links2.cs), [`ReleaseDefinitionsAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsAvatar.cs), [`ReleaseDefinitionsAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsAvatar1.cs), [`ReleaseDefinitionsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsCompareModel.cs), [`ReleaseDefinitionsCreatedby`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsCreatedby.cs), [`ReleaseDefinitionsModifiedby`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsModifiedby.cs), [`ReleaseDefinitionsProperties`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsProperties.cs), [`ReleaseDefinitionsSelf`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsSelf.cs), [`ReleaseDefinitionsValue`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsValue.cs), [`ReleaseDefinitionsWeb`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDefinitionsWeb.cs), [`ReleaseDeployments`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeployments.cs), [`ReleaseDeploymentsArtifact`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsArtifact.cs), [`ReleaseDeploymentsArtifactSourceDefinitionUrl`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsArtifactSourceDefinitionUrl.cs), [`ReleaseDeploymentsArtifactSourceVersionUrl`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsArtifactSourceVersionUrl.cs), [`ReleaseDeploymentsAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsAvatar.cs), [`ReleaseDeploymentsBranch`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsBranch.cs), [`ReleaseDeploymentsBranches`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsBranches.cs), [`ReleaseDeploymentsBuildUri`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsBuildUri.cs), [`ReleaseDeploymentsCondition`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsCondition.cs), [`ReleaseDeploymentsDefinition`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsDefinition.cs), [`ReleaseDeploymentsDefinitionReference`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsDefinitionReference.cs), [`ReleaseDeploymentsIsMultiDefinitionType`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsIsMultiDefinitionType.cs), [`ReleaseDeploymentsIsXamlBuildArtifactType`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsIsXamlBuildArtifactType.cs), [`ReleaseDeploymentsLastModifiedBy`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLastModifiedBy.cs), [`ReleaseDeploymentsLinks`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks.cs), [`ReleaseDeploymentsLinks1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks1.cs), [`ReleaseDeploymentsLinks10`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks10.cs), [`ReleaseDeploymentsLinks3`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks3.cs), [`ReleaseDeploymentsLinks4`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks4.cs), [`ReleaseDeploymentsLinks5`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks5.cs), [`ReleaseDeploymentsLinks6`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks6.cs), [`ReleaseDeploymentsLinks7`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks7.cs), [`ReleaseDeploymentsLinks8`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks8.cs), [`ReleaseDeploymentsLinks9`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsLinks9.cs), [`ReleaseDeploymentsPostDeployApproval`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsPostDeployApproval.cs), [`ReleaseDeploymentsPreDeployApproval`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsPreDeployApproval.cs), [`ReleaseDeploymentsProject`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsProject.cs), [`ReleaseDeploymentsProjectReference`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsProjectReference.cs), [`ReleaseDeploymentsRelease`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRelease.cs), [`ReleaseDeploymentsRelease1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRelease1.cs), [`ReleaseDeploymentsRelease2`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRelease2.cs), [`ReleaseDeploymentsReleaseDefinition`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsReleaseDefinition.cs), [`ReleaseDeploymentsReleaseDefinition1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsReleaseDefinition1.cs), [`ReleaseDeploymentsReleaseDefinition2`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsReleaseDefinition2.cs), [`ReleaseDeploymentsReleaseEnvironment`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsReleaseEnvironment.cs), [`ReleaseDeploymentsReleaseEnvironment1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsReleaseEnvironment1.cs), [`ReleaseDeploymentsReleaseEnvironment2`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsReleaseEnvironment2.cs), [`ReleaseDeploymentsRepository`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRepository.cs), [`ReleaseDeploymentsRepositoryProvider`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRepositoryProvider.cs), [`ReleaseDeploymentsRequestedBy`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRequestedBy.cs), [`ReleaseDeploymentsRequestedFor`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRequestedFor.cs), [`ReleaseDeploymentsRequestedFor1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRequestedFor1.cs), [`ReleaseDeploymentsRequestedForId`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsRequestedForId.cs), [`ReleaseDeploymentsSelf`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf.cs), [`ReleaseDeploymentsSelf1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf1.cs), [`ReleaseDeploymentsSelf3`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf3.cs), [`ReleaseDeploymentsSelf4`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf4.cs), [`ReleaseDeploymentsSelf5`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf5.cs), [`ReleaseDeploymentsSelf6`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf6.cs), [`ReleaseDeploymentsSelf7`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf7.cs), [`ReleaseDeploymentsSelf8`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSelf8.cs), [`ReleaseDeploymentsSourceVersion`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsSourceVersion.cs), [`ReleaseDeploymentsValue`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsValue.cs), [`ReleaseDeploymentsVersion`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsVersion.cs), [`ReleaseDeploymentsWeb`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsWeb.cs), [`ReleaseDeploymentsWeb1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsWeb1.cs), [`ReleaseDeploymentsWeb3`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsWeb3.cs), [`ReleaseDeploymentsWeb4`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsWeb4.cs), [`ReleaseDeploymentsWeb5`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsWeb5.cs), [`ReleaseDeploymentsWeb6`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleaseDeploymentsWeb6.cs), [`Releases`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/Releases.cs), [`ReleasesAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesLinks.cs), [`ReleasesAvatar1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesCreatedBy.cs), [`ReleasesAvatar2`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesCreatedFor.cs), [`ReleasesCreatedBy`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesCreatedBy.cs), [`ReleasesCreatedFor`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesCreatedFor.cs), [`ReleasesLinks`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesLinks.cs), [`ReleasesLinks1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesCreatedBy.cs), [`ReleasesLinks2`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesCreatedFor.cs), [`ReleasesLinks3`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesReleaseDefinition.cs), [`ReleasesLinks4`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesLinks4.cs), [`ReleasesModifiedBy`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesModifiedBy.cs), [`ReleasesProjectReference`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesProjectReference.cs), [`ReleasesProperties`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesProperties.cs), [`ReleasesReleaseDefinition`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesReleaseDefinition.cs), [`ReleasesSelf`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesReleaseDefinition.cs), [`ReleasesSelf1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesLinks4.cs), [`ReleasesValue`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesValue.cs), [`ReleasesVariables`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesVariables.cs), [`ReleasesWeb`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesReleaseDefinition.cs), [`ReleasesWeb1`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesLinks4.cs), [`ReleasesWorkItems`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesWorkItems.cs), [`ReleasesWorkItemsValue`](../Upmc.Automation.Api/AzureDevops/Areas/ReleasePipelines/Models/ReleasesWorkItemsValue.cs)

### [AzureDevops/Areas/Search/Library](../Upmc.Automation.Api/AzureDevops/Areas/Search/Library)

[`SearchLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Library/SearchLibrary.cs)

### [AzureDevops/Areas/Search/Models](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models)

[`Collection`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Collection.cs), [`Content`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Content.cs), [`Facets`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Facets.cs), [`Filename`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Filename.cs), [`Filter`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Filter.cs), [`Matches`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Matches.cs), [`Project`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Project.cs), [`Repository`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Repository.cs), [`Result`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Result.cs), [`Searchfilters`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Searchfilters.cs), [`SearchModel`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/SearchModel.cs), [`SearchResponseModel`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/SearchResponseModel.cs), [`Version`](../Upmc.Automation.Api/AzureDevops/Areas/Search/Models/Version.cs)

### [AzureDevops/Areas/Wit/Library](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Library)

[`WitLibrary`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Library/WitLibrary.cs)

### [AzureDevops/Areas/Wit/Models](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models)

[`AreasIterationsCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/AreasIterationsCompareModel.cs), [`AreasIterationsFlatCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/AreasIterationsFlatCompareModel.cs), [`ClassificationNodes`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/ClassificationNodes.cs), [`ClassificationNodes_Links`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/ClassificationNodes_Links.cs), [`ClassificationNodesChild`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/ClassificationNodesChild.cs), [`ClassificationNodesSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/ClassificationNodesSelf.cs), [`MicrosoftVSTSCommonClosedby`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/MicrosoftVSTSCommonClosedby.cs), [`QueriesChild`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/QueriesChild.cs), [`QueriesValue`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/QueriesValue.cs), [`SharedQueries`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/SharedQueries.cs), [`SharedQueriesCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/SharedQueriesCompareModel.cs), [`SharedQueriesFlatCompareModel`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/SharedQueriesFlatCompareModel.cs), [`Wiql`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/Wiql.cs), [`WiqlColumn`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WiqlColumn.cs), [`WiqlField`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WiqlField.cs), [`WiqlSortColumn`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WiqlSortColumn.cs), [`WiqlWorkItemRelations`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WiqlWorkItemRelations.cs), [`WiqlWorkItems`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WiqlWorkItems.cs), [`WorkItemDetail`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetail.cs), [`WorkItemDetailAvatar`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailAvatar.cs), [`WorkItemDetailFields`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailFields.cs), [`WorkItemDetailFields1`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailFields1.cs), [`WorkItemDetailHtml`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailHtml.cs), [`WorkItemDetailLinks`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailLinks.cs), [`WorkItemDetailLinks4`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailLinks4.cs), [`WorkItemDetailSelf`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailSelf.cs), [`WorkItemDetailSystemAssignedTo`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailSystemAssignedTo.cs), [`WorkItemDetailSystemChangedBy`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailSystemChangedBy.cs), [`WorkItemDetailSystemCreatedBy`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailSystemCreatedBy.cs), [`WorkItemDetailWorkItemComments`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailWorkItemComments.cs), [`WorkItemDetailWorkItemRevisions`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailWorkItemRevisions.cs), [`WorkItemDetailWorkItemType`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailWorkItemType.cs), [`WorkItemDetailWorkItemUpdates`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/Models/WorkItemDetailWorkItemUpdates.cs)

### [AzureDevops/Areas/Wit/SharedSteps](../Upmc.Automation.Api/AzureDevops/Areas/Wit/SharedSteps)

[`WitSharedSteps`](../Upmc.Automation.Api/AzureDevops/Areas/Wit/SharedSteps/WitSharedSteps.cs)

### [AzureDevops/Extensions](../Upmc.Automation.Api/AzureDevops/Extensions)

[`ServiceRequestExtensions`](../Upmc.Automation.Api/AzureDevops/Extensions/ServiceRequestExtensions.cs)

### [Base](../Upmc.Automation.Api/Base)

[`ApiBase`](../Upmc.Automation.Api/Base/ApiBase.cs), [`HttpSemanticsContent`](../Upmc.Automation.Api/Base/HttpSemanticsContent.cs), [`Result`](../Upmc.Automation.Api/Base/Result.cs), [`Result`](../Upmc.Automation.Api/Base/Result.cs), [`TokenValidation`](../Upmc.Automation.Api/Base/TokenValidation.cs)

### [Enums](../Upmc.Automation.Api/Enums)

[`ApiSettingsToApply`](../Upmc.Automation.Api/Enums/ApiSettingsToApply.cs), [`DevOpsOrganization`](../Upmc.Automation.Api/Enums/DevOpsOrganization.cs), [`DevOpsProject`](../Upmc.Automation.Api/Enums/DevOpsProject.cs), [`EmployerPlaceType`](../Upmc.Automation.Api/Enums/EmployerPlaceType.cs), [`GitVersionType`](../Upmc.Automation.Api/Enums/GitVersionType.cs), [`Method`](../Upmc.Automation.Api/Enums/Method.cs), [`OAuthQueryParamsType`](../Upmc.Automation.Api/Enums/OAuthQueryParamsType.cs), [`ParameterType`](../Upmc.Automation.Api/Enums/ParameterType.cs), [`ResponseStatus`](../Upmc.Automation.Api/Enums/ResponseStatus.cs), [`VersionControlRecursionType`](../Upmc.Automation.Api/Enums/VersionControlRecursionType.cs)

### [Extensions](../Upmc.Automation.Api/Extensions)

[`JsonServiceClientExtensions`](../Upmc.Automation.Api/Extensions/JsonServiceClientExtensions.cs), [`RequestHandlerExtensions`](../Upmc.Automation.Api/Extensions/RequestHandlerExtensions.cs), [`ServiceRequestExtensions`](../Upmc.Automation.Api/Extensions/ServiceRequestExtensions.cs)

### [LaunchDarkly](../Upmc.Automation.Api/LaunchDarkly)

[`FeatureFlag`](../Upmc.Automation.Api/LaunchDarkly/FeatureFlag.cs)

### [LaunchDarkly/Extensions](../Upmc.Automation.Api/LaunchDarkly/Extensions)

[`FeatureFlagExtensions`](../Upmc.Automation.Api/LaunchDarkly/Extensions/FeatureFlagExtensions.cs)

### [LaunchDarkly/Models](../Upmc.Automation.Api/LaunchDarkly/Models)

[`FeatureFlagDefaults`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagDefaults.cs), [`FeatureFlagEnvironment`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagEnvironment.cs), [`FeatureFlagExperimentItem`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagExperimentItem.cs), [`FeatureFlagExperiments`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagExperiments.cs), [`FeatureFlagFallthrough`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagFallthrough.cs), [`FeatureFlagLink`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagLink.cs), [`FeatureFlagLinks`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagLinks.cs), [`FeatureFlagMaintainer`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagMaintainer.cs), [`FeatureFlagMaintainerTeam`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagMaintainerTeam.cs), [`FeatureFlagMaintainerTeamLinks`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagMaintainerTeamLinks.cs), [`FeatureFlagMigrationSettings`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagMigrationSettings.cs), [`FeatureFlagPrerequisite`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagPrerequisite.cs), [`FeatureFlagResponse`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagResponse.cs), [`FeatureFlagSummary`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagSummary.cs), [`FeatureFlagTarget`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagTarget.cs), [`FeatureFlagVariation`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagVariation.cs), [`FeatureFlagVariationSummary`](../Upmc.Automation.Api/LaunchDarkly/Models/FeatureFlagVariationSummary.cs)

### [Logins](../Upmc.Automation.Api/Logins)

[`MfaApis`](../Upmc.Automation.Api/Logins/MfaApis.cs), [`MfaCodeMessage`](../Upmc.Automation.Api/Logins/MfaCodeMessage.cs)

### [Models](../Upmc.Automation.Api/Models)

[`GenericModelBase`](../Upmc.Automation.Api/Models/GenericModelBase.cs), [`GenericOperationResult`](../Upmc.Automation.Api/Models/GenericOperationResult.cs), [`GenericResponseModel`](../Upmc.Automation.Api/Models/GenericResponseModel.cs), [`Header`](../Upmc.Automation.Api/Models/Header.cs), [`JsonPatchElement`](../Upmc.Automation.Api/Models/JsonPatchElement.cs), [`JsonPatchElementList`](../Upmc.Automation.Api/Models/JsonPatchElementList.cs), [`MessageModel`](../Upmc.Automation.Api/Models/MessageModel.cs), [`NoContentResponse`](../Upmc.Automation.Api/Models/NoContentResponse.cs), [`Parameter`](../Upmc.Automation.Api/Models/Parameter.cs), [`Response`](../Upmc.Automation.Api/Models/Response.cs), [`ServiceRequest`](../Upmc.Automation.Api/Models/ServiceRequest.cs)

### [Reporting/Areas/AgentSettings/V1/Library](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Library)

[`AgentSettingsLibrary`](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Library/AgentSettingsLibrary.cs)

### [Reporting/Areas/AgentSettings/V1/Models](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Models)

[`AgentSettingsModel`](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Models/AgentSettingsModel.cs)

### [Reporting/Areas/AgentSettings/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Queries)

[`AgentSettingsQueries`](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Queries/AgentSettingsQueries.cs)

### [Reporting/Areas/AgentSettings/V1/Service](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Service)

[`AgentSettingsService`](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/Service/AgentSettingsService.cs)

### [Reporting/Areas/AgentSettings/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/SharedSteps)

[`AgentSettingsSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/AgentSettings/V1/SharedSteps/AgentSettingsSharedSteps.cs)

### [Reporting/Areas/ApplicationInsights/V1/Library](../Upmc.Automation.Api/Reporting/Areas/ApplicationInsights/V1/Library)

[`ApplicationInsightsLibrary`](../Upmc.Automation.Api/Reporting/Areas/ApplicationInsights/V1/Library/ApplicationInsightsLibrary.cs)

### [Reporting/Areas/ApplicationInsights/V1/Service](../Upmc.Automation.Api/Reporting/Areas/ApplicationInsights/V1/Service)

[`ApplicationInsightsService`](../Upmc.Automation.Api/Reporting/Areas/ApplicationInsights/V1/Service/ApplicationInsightsService.cs)

### [Reporting/Areas/CommittedWorkItems/V1/Library](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Library)

[`CommittedWorkItemsLibrary`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Library/CommittedWorkItemsLibrary.cs)

### [Reporting/Areas/CommittedWorkItems/V1/Models](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Models)

[`ApiRequest`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Models/ApiRequest.cs), [`BuildReleaseInsert`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Models/BuildReleaseInsert.cs), [`CommittedWorkItemsInsert`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Models/CommittedWorkItemsInsert.cs), [`CommittedWorkItemsModel`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Models/CommittedWorkItemsModel.cs)

### [Reporting/Areas/CommittedWorkItems/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Queries)

[`CommittedWorkItemsQueries`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Queries/CommittedWorkItemsQueries.cs)

### [Reporting/Areas/CommittedWorkItems/V1/Service](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Service)

[`CommittedWorkItemsService`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/Service/CommittedWorkItemsService.cs)

### [Reporting/Areas/CommittedWorkItems/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/SharedSteps)

[`CommittedWorkItemsSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/CommittedWorkItems/V1/SharedSteps/CommittedWorkItemsSharedSteps.cs)

### [Reporting/Areas/DataAccess/V1/Library](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Library)

[`DataAccessLibrary`](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Library/DataAccessLibrary.cs)

### [Reporting/Areas/DataAccess/V1/Models](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Models)

[`DataAccessModel`](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Models/DataAccessModel.cs)

### [Reporting/Areas/DataAccess/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Queries)

[`DataAccessQueries`](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Queries/DataAccessQueries.cs)

### [Reporting/Areas/DataAccess/V1/Service](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Service)

[`DataAccessService`](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/Service/DataAccessService.cs)

### [Reporting/Areas/DataAccess/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/SharedSteps)

[`DataAccessSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/DataAccess/V1/SharedSteps/DataAccessSharedSteps.cs)

### [Reporting/Areas/Email/V1/Library](../Upmc.Automation.Api/Reporting/Areas/Email/V1/Library)

[`EmailLibrary`](../Upmc.Automation.Api/Reporting/Areas/Email/V1/Library/EmailLibrary.cs)

### [Reporting/Areas/Email/V1/Service](../Upmc.Automation.Api/Reporting/Areas/Email/V1/Service)

[`EmailService`](../Upmc.Automation.Api/Reporting/Areas/Email/V1/Service/EmailService.cs)

### [Reporting/Areas/FullyQualifiedTest/V1/Library](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Library)

[`FullyQualifiedTestLibrary`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Library/FullyQualifiedTestLibrary.cs)

### [Reporting/Areas/FullyQualifiedTest/V1/Models](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models)

[`FullyQualifiedTestInsert`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestInsert.cs), [`FullyQualifiedTestModel`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestModel.cs), [`FullyQualifiedTestOwnerDto`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestOwnerDto.cs), [`FullyQualifiedTestOwners`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestOwners.cs), [`FullyQualifiedTestRepository`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestRepository.cs), [`FullyQualifiedTestSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestSearchRequest.cs), [`FullyQualifiedTestSnapshot`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestSnapshot.cs), [`FullyQualifiedTestUpdate`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Models/FullyQualifiedTestUpdate.cs)

### [Reporting/Areas/FullyQualifiedTest/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Queries)

[`FullyQualifiedTestOwnersQueries`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Queries/FullyQualifiedTestOwnersQueries.cs), [`FullyQualifiedTestQueries`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Queries/FullyQualifiedTestQueries.cs)

### [Reporting/Areas/FullyQualifiedTest/V1/Service](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Service)

[`FullyQualifiedTestService`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/Service/FullyQualifiedTestService.cs)

### [Reporting/Areas/FullyQualifiedTest/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/SharedSteps)

[`FullyQualifiedTestSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/FullyQualifiedTest/V1/SharedSteps/FullyQualifiedTestSharedSteps.cs)

### [Reporting/Areas/LaunchDarklyDocumentation/V1/Library](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Library)

[`LaunchDarklyDocumentationLibrary`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Library/LaunchDarklyDocumentationLibrary.cs)

### [Reporting/Areas/LaunchDarklyDocumentation/V1/Models](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Models)

[`LaunchDarklyDocumentationInsert`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Models/LaunchDarklyDocumentationInsert.cs), [`LaunchDarklyDocumentationModel`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Models/LaunchDarklyDocumentationModel.cs), [`LaunchDarklyDocumentationSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Models/LaunchDarklyDocumentationSearchRequest.cs), [`LaunchDarklyDocumentationUpdate`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Models/LaunchDarklyDocumentationUpdate.cs)

### [Reporting/Areas/LaunchDarklyDocumentation/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Queries)

[`LaunchDarklyDocumentationQueries`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Queries/LaunchDarklyDocumentationQueries.cs)

### [Reporting/Areas/LaunchDarklyDocumentation/V1/Service](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Service)

[`LaunchDarklyDocumentationService`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/Service/LaunchDarklyDocumentationService.cs)

### [Reporting/Areas/LaunchDarklyDocumentation/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/SharedSteps)

[`LaunchDarklyDocumentationSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/LaunchDarklyDocumentation/V1/SharedSteps/LaunchDarklyDocumentationSharedSteps.cs)

### [Reporting/Areas/NsbPretestDocumentation/V1/Library](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Library)

[`NsbPretestDocumentationLibrary`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Library/NsbPretestDocumentationLibrary.cs)

### [Reporting/Areas/NsbPretestDocumentation/V1/Models](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models)

[`NsbPretestDocumentationInsert`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationInsert.cs), [`NsbPretestDocumentationModel`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationModel.cs), [`NsbPretestDocumentationOwnerDto`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationOwnerDto.cs), [`NsbPretestDocumentationOwners`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationOwners.cs), [`NsbPretestDocumentationRepository`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationRepository.cs), [`NsbPretestDocumentationSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationSearchRequest.cs), [`NsbPretestDocumentationSnapshot`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationSnapshot.cs), [`NsbPretestDocumentationUpdate`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/NsbPretestDocumentationUpdate.cs), [`TokenInformation`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Models/TokenInformation.cs)

### [Reporting/Areas/NsbPretestDocumentation/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Queries)

[`NsbPretestDocumentationOwnersQueries`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Queries/NsbPretestDocumentationOwnersQueries.cs), [`NsbPretestDocumentationQueries`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Queries/NsbPretestDocumentationQueries.cs)

### [Reporting/Areas/NsbPretestDocumentation/V1/Service](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Service)

[`NsbPretestDocumentationService`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/Service/NsbPretestDocumentationService.cs)

### [Reporting/Areas/NsbPretestDocumentation/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/SharedSteps)

[`NsbPretestDocumentationSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/NsbPretestDocumentation/V1/SharedSteps/NsbPretestDocumentationSharedSteps.cs)

### [Reporting/Areas/RabbitMqMonitor/V1/Library](../Upmc.Automation.Api/Reporting/Areas/RabbitMqMonitor/V1/Library)

[`RabbitMqMonitorLibrary`](../Upmc.Automation.Api/Reporting/Areas/RabbitMqMonitor/V1/Library/RabbitMqMonitorLibrary.cs)

### [Reporting/Areas/RabbitMqMonitor/V1/Service](../Upmc.Automation.Api/Reporting/Areas/RabbitMqMonitor/V1/Service)

[`RabbitMqMonitorService`](../Upmc.Automation.Api/Reporting/Areas/RabbitMqMonitor/V1/Service/RabbitMqMonitorService.cs)

### [Reporting/Areas/SbthDocumentation/V1/Library](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Library)

[`SbthDocumentationLibrary`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Library/SbthDocumentationLibrary.cs)

### [Reporting/Areas/SbthDocumentation/V1/Models](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Models)

[`SbthDocumentationInsert`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Models/SbthDocumentationInsert.cs), [`SbthDocumentationModel`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Models/SbthDocumentationModel.cs), [`SbthDocumentationSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Models/SbthDocumentationSearchRequest.cs), [`SbthDocumentationUpdate`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Models/SbthDocumentationUpdate.cs)

### [Reporting/Areas/SbthDocumentation/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Queries)

[`SbthDocumentationQueries`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Queries/SbthDocumentationQueries.cs)

### [Reporting/Areas/SbthDocumentation/V1/Service](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Service)

[`SbthDocumentationService`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/Service/SbthDocumentationService.cs)

### [Reporting/Areas/SbthDocumentation/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/SharedSteps)

[`SbthDocumentationSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/SbthDocumentation/V1/SharedSteps/SbthDocumentationSharedSteps.cs)

### [Reporting/Areas/ServiceDocumentation/V1/Library](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Library)

[`ServiceDocumentationLibrary`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Library/ServiceDocumentationLibrary.cs)

### [Reporting/Areas/ServiceDocumentation/V1/Models](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models)

[`ApiRequest`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ApiRequest.cs), [`DocumentationSync`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/DocumentationSync.cs), [`ServiceDocumentationModel`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ServiceDocumentationModel.cs), [`ServiceDocumentationOwnerDto`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ServiceDocumentationOwnerDto.cs), [`ServiceDocumentationOwners`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ServiceDocumentationOwners.cs), [`ServiceDocumentationRepository`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ServiceDocumentationRepository.cs), [`ServiceDocumentationSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ServiceDocumentationSearchRequest.cs), [`ServiceDocumentationSnapshot`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Models/ServiceDocumentationSnapshot.cs)

### [Reporting/Areas/ServiceDocumentation/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Queries)

[`ServiceDocumentationOwnersQueries`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Queries/ServiceDocumentationOwnersQueries.cs), [`ServiceDocumentationQueries`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Queries/ServiceDocumentationQueries.cs)

### [Reporting/Areas/ServiceDocumentation/V1/Service](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Service)

[`ServiceDocumentationService`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/Service/ServiceDocumentationService.cs)

### [Reporting/Areas/ServiceDocumentation/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/SharedSteps)

[`ServiceDocumentationSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/ServiceDocumentation/V1/SharedSteps/ServiceDocumentationSharedSteps.cs)

### [Reporting/Areas/Teams/V1/Library](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Library)

[`TeamsLibrary`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Library/TeamsLibrary.cs)

### [Reporting/Areas/Teams/V1/Models](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Models)

[`TeamsInsert`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Models/TeamsInsert.cs), [`TeamsModel`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Models/TeamsModel.cs), [`TeamsUpdate`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Models/TeamsUpdate.cs)

### [Reporting/Areas/Teams/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Queries)

[`TeamsQueries`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Queries/TeamsQueries.cs)

### [Reporting/Areas/Teams/V1/Service](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Service)

[`TeamsService`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/Service/TestingPageService.cs)

### [Reporting/Areas/Teams/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/SharedSteps)

[`TeamsSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/Teams/V1/SharedSteps/TeamsSharedSteps.cs)

### [Reporting/Areas/TestDataRequirements/V1/Library](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Library)

[`TestDataRequirementsLibrary`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Library/TestDataRequirementsLibrary.cs)

### [Reporting/Areas/TestDataRequirements/V1/Models](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Models)

[`TestDataRequirementsInsert`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Models/TestDataRequirementsInsert.cs), [`TestDataRequirementsModel`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Models/TestDataRequirementsModel.cs), [`TestDataRequirementsRepository`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Models/TestDataRequirementsRepository.cs), [`TestDataRequirementsSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Models/TestDataRequirementsSearchRequest.cs), [`TestDataRequirementsSnapshot`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Models/TestDataRequirementsSnapshot.cs)

### [Reporting/Areas/TestDataRequirements/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Queries)

[`TestDataRequirementsQueries`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Queries/TestDataRequirementsQueries.cs)

### [Reporting/Areas/TestDataRequirements/V1/Service](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Service)

[`TestDataRequirementsService`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/Service/TestDataRequirementsService.cs)

### [Reporting/Areas/TestDataRequirements/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/SharedSteps)

[`TestDataRequirementsSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/TestDataRequirements/V1/SharedSteps/TestDataRequirementsSharedSteps.cs)

### [Reporting/Areas/TestingPage/V1/Library](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Library)

[`TestingPageLibrary`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Library/TestingPageLibrary.cs)

### [Reporting/Areas/TestingPage/V1/Models](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Models)

[`TestingPageInsert`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Models/TestingPageInsert.cs), [`TestingPageModel`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Models/TestingPageModel.cs), [`TestingPageUpdate`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Models/TestingPageUpdate.cs)

### [Reporting/Areas/TestingPage/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Queries)

[`TestingPageQueries`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Queries/TestingPageQueries.cs)

### [Reporting/Areas/TestingPage/V1/Service](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Service)

[`TestingPageService`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/Service/TestingPageService.cs)

### [Reporting/Areas/TestingPage/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/SharedSteps)

[`TestingPageSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/TestingPage/V1/SharedSteps/TestingPageSharedSteps.cs)

### [Reporting/Areas/UiPerformance/V1/Library](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Library)

[`UiPerformanceLibrary`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Library/UiPerformanceLibrary.cs)

### [Reporting/Areas/UiPerformance/V1/Models](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models)

[`ApiRequest`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/ApiRequest.cs), [`UiPerformanceInsert`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/UiPerformanceInsert.cs), [`UiPerformanceModel`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/UiPerformanceModel.cs), [`UiPerformanceRepository`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/UiPerformanceRepository.cs), [`UiPerformanceSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/UiPerformanceSearchRequest.cs), [`UiPerformanceSnapshot`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/UiPerformanceSnapshot.cs), [`UiPerformanceUpdate`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Models/UiPerformanceUpdate.cs)

### [Reporting/Areas/UiPerformance/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Queries)

[`UiPerformanceQueries`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Queries/UiPerformanceQueries.cs)

### [Reporting/Areas/UiPerformance/V1/Service](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Service)

[`UiPerformanceService`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/Service/UiPerformanceService.cs)

### [Reporting/Areas/UiPerformance/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/SharedSteps)

[`UiPerformanceSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/UiPerformance/V1/SharedSteps/UiPerformanceSharedSteps.cs)

### [Reporting/Areas/Urls/V1/Library](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Library)

[`UrlsLibrary`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Library/UrlsLibrary.cs)

### [Reporting/Areas/Urls/V1/Models](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Models)

[`UrlsInsert`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Models/UrlsInsert.cs), [`UrlsModel`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Models/UrlsModel.cs), [`UrlsSearchRequest`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Models/UrlsSearchRequest.cs), [`UrlsUpdate`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Models/UrlsUpdate.cs)

### [Reporting/Areas/Urls/V1/Queries](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Queries)

[`UrlsQueries`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Queries/UrlsQueries.cs)

### [Reporting/Areas/Urls/V1/Service](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Service)

[`UrlsService`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/Service/UrlsService.cs)

### [Reporting/Areas/Urls/V1/SharedSteps](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/SharedSteps)

[`UrlsSharedSteps`](../Upmc.Automation.Api/Reporting/Areas/Urls/V1/SharedSteps/UrlsSharedSteps.cs)

### [Reporting/Extensions](../Upmc.Automation.Api/Reporting/Extensions)

[`ServiceRequestExtensions`](../Upmc.Automation.Api/Reporting/Extensions/ServiceRequestExtensions.cs)

### [Reporting/Runner](../Upmc.Automation.Api/Reporting/Runner)

[`DataResponse`](../Upmc.Automation.Api/Reporting/Runner/DataResponse.cs), [`Messages`](../Upmc.Automation.Api/Reporting/Runner/Messages.cs), [`ReportingResponse`](../Upmc.Automation.Api/Reporting/Runner/ReportingResponse.cs)

### [Settings](../Upmc.Automation.Api/Settings)

[`AbsenceMonitorSettings`](../Upmc.Automation.Api/Settings/AbsenceMonitorSettings.cs), [`AdminPortalSettings`](../Upmc.Automation.Api/Settings/AdminPortalSettings.cs), [`ApiSettings`](../Upmc.Automation.Api/Settings/ApiSettings.cs), [`AuthenticationSettings`](../Upmc.Automation.Api/Settings/AuthenticationSettings.cs), [`AzureDevOpsSettings`](../Upmc.Automation.Api/Settings/AzureDevOpsSettings.cs), [`ConsumerPortalSettings`](../Upmc.Automation.Api/Settings/ConsumerPortalSettings.cs), [`EmployerPlaceMuwSettings`](../Upmc.Automation.Api/Settings/EmployerPlaceMuwSettings.cs), [`EmployerPlaceSettings`](../Upmc.Automation.Api/Settings/EmployerPlaceSettings.cs), [`LaunchDarklySettings`](../Upmc.Automation.Api/Settings/LaunchDarklySettings.cs), [`MembersiteSettings`](../Upmc.Automation.Api/Settings/MembersiteSettings.cs), [`ReportingSettings`](../Upmc.Automation.Api/Settings/ReportingSettings.cs), [`SalesForceSettings`](../Upmc.Automation.Api/Settings/SalesForceSettings.cs), [`TestUserFinderSettings`](../Upmc.Automation.Api/Settings/TestUserFinderSettings.cs)

### [Tuf](../Upmc.Automation.Api/Tuf)

[`TestUserFinder`](../Upmc.Automation.Api/Tuf/TestUserFinder.cs), [`TufSearchClient`](../Upmc.Automation.Api/Tuf/TufSearchClient.cs), [`TufSearchOptions`](../Upmc.Automation.Api/Tuf/TufSearchOptions.cs), [`TufSearchRequest`](../Upmc.Automation.Api/Tuf/TufSearchRequest.cs), [`TufSearchResponse`](../Upmc.Automation.Api/Tuf/TufSearchResponse.cs), [`TufTestUser`](../Upmc.Automation.Api/Tuf/TufTestUser.cs)

## Upmc.Automation.Framework.Settings

Settings used for the framework's own tests (internal, not a published NuGet package).

Every public and protected member of this package is listed in [reference/framework.settings.md](reference/framework.settings.md).

### [(root)](../Upmc.Automation.Framework.Settings)

| Type | Kind | Summary |
|---|---|---|
| [`FrameworkTestingSettings`](../Upmc.Automation.Framework.Settings/FrameworkTestingSettings.cs) | class | Provides static properties for framework testing settings. |

### [TestData](../Upmc.Automation.Framework.Settings/TestData)

| Type | Kind | Summary |
|---|---|---|
| [`AppSettings`](../Upmc.Automation.Framework.Settings/TestData/AppSettings.cs) | record |  |
| [`Credential`](../Upmc.Automation.Framework.Settings/TestData/Credential.cs) | record |  |
| [`CredentialType`](../Upmc.Automation.Framework.Settings/TestData/CredentialType.cs) | enum | Represents the type of credential used for authentication. |
