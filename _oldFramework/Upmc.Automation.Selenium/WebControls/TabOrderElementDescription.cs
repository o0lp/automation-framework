#nullable enable

namespace Upmc.Automation.Selenium.WebControls;

/// <summary>
/// Builds diagnostic descriptions of Selenium elements used in focus transition results.
/// </summary>
internal static class TabOrderElementDescription
{
    internal static string Create(IWebElement element)
    {
        try
        {
            var attributes = new List<string>();

            Add(attributes, "id", element.GetDomAttribute("id"));
            Add(attributes, "name", element.GetDomAttribute("name"));
            Add(attributes, "aria-label", element.GetDomAttribute("aria-label"));
            Add(attributes, "role", element.GetDomAttribute("role"));

            var text = element.Text?.Trim();

            if (!string.IsNullOrWhiteSpace(text))
            {
                attributes.Add($"text=\"{Shorten(text, 80)}\"");
            }

            return attributes.Count == 0
                ? $"<{element.TagName}>"
                : $"<{element.TagName} {string.Join(" ", attributes)}>";
        } catch (StaleElementReferenceException)
        {
            return "<stale-element>";
        }
    }

    private static void Add(ICollection<string> attributes, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            attributes.Add($"{name}=\"{value}\"");
        }
    }

    private static string Shorten(string value, int maximumLength) =>
        value.Length <= maximumLength
            ? value
            : $"{value[..maximumLength]}...";
}
