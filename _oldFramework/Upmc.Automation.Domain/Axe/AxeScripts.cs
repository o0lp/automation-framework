namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Provides shared JavaScript snippets for executing axe-core in browser automation frameworks.
/// </summary>
public static class AxeScripts
{
    /// <summary>
    /// JavaScript used to check whether axe-core is loaded in the current page context.
    /// </summary>
    public const string IsLoaded = "async () => typeof window.axe !== 'undefined'";

    /// <summary>
    /// JavaScript used to check whether axe-core is loaded in the current page context when running with Selenium.
    /// </summary>
    public const string SeleniumIsLoaded = "return typeof window.axe !== 'undefined';";

    /// <summary>
    /// JavaScript used to run axe-core and return the results as a JSON string.
    /// </summary>
    public const string RunAndSerialize = """
        async () => {
            const results = await window.axe.run(document);
            return JSON.stringify(results);
        }
        """;

    /// <summary>
    /// JavaScript used to run axe-core and return the serialized result through Selenium async script callback.
    /// </summary>
    public const string SeleniumRunAndSerialize = """
        var callback = arguments[arguments.length - 1];
        window.axe.run(document)
            .then(function(results) {
                callback(JSON.stringify(results));
            })
            .catch(function(error) {
                var message = error && error.message ? error.message : error;
                callback('__AXE_ERROR__ ' + message);
            });
        """;
}
