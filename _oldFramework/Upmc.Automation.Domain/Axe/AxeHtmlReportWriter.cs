#nullable enable

namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Writes HTML accessibility reports for axe results.
/// </summary>
public static class AxeHtmlReportWriter
{
    /// <summary>
    /// Writes a single HTML report file for the provided axe scan results.
    /// </summary>
    /// <param name="axeResults">The axe scan results.</param>
    /// <param name="pageUrl">The scanned page URL.</param>
    /// <param name="screenshotPath">Optional screenshot path to include in the report.</param>
    /// <param name="reportDirectory">The directory where the HTML report should be written.</param>
    /// <param name="artifactName">The sanitized artifact name used in report file naming.</param>
    /// <returns>The full report file path.</returns>
    public static async Task<string> WriteReportAsync(
        AxeResults axeResults,
        string pageUrl,
        string? screenshotPath,
        string reportDirectory,
        string artifactName)
    {
        var violationNodesCount = axeResults.Violations.Sum(x => x.Nodes.Count);
        var incompleteNodesCount = axeResults.Incomplete.Sum(x => x.Nodes.Count);

        Directory.CreateDirectory(reportDirectory);
        var reportPath = Path.Combine(reportDirectory, $"{artifactName}_axe_results_{DateTime.Now:yyyyMMddHHmmssfff}.html");

        var html = BuildHtml(
            axeResults,
            pageUrl,
            screenshotPath,
            violationNodesCount,
            incompleteNodesCount);

        await File.WriteAllTextAsync(reportPath, html);
        return reportPath;
    }

    private static string BuildHtml(
        AxeResults axeResults,
        string pageUrl,
        string? screenshotPath,
        int violationNodesCount,
        int incompleteNodesCount)
    {
        var sb = new StringBuilder();
        var encodedPageUrl = WebUtility.HtmlEncode(pageUrl);
        var generatedUtc = DateTime.UtcNow.ToString("u");

        sb.AppendLine("<!DOCTYPE html>");
        sb.AppendLine("<html lang=\"en\">");
        sb.AppendLine("<head>");
        sb.AppendLine("  <meta charset=\"utf-8\" />");
        sb.AppendLine("  <meta name=\"viewport\" content=\"width=device-width, initial-scale=1\" />");
        sb.AppendLine("  <title>Axe Accessibility Report</title>");
        sb.AppendLine("  <style>");
        sb.AppendLine("    body { font-family: Segoe UI, Arial, sans-serif; margin: 16px; background: #f7f7f7; color: #1f1f1f; }");
        sb.AppendLine("    h1, h2, h3, h4 { margin: 0 0 10px 0; }");
        sb.AppendLine("    .card { background: #fff; border: 1px solid #ddd; border-radius: 8px; padding: 14px; margin-bottom: 14px; }");
        sb.AppendLine("    .summary-grid { display: grid; grid-template-columns: repeat(4, minmax(160px, 1fr)); gap: 8px; }");
        sb.AppendLine("    .summary-item { background: #fafafa; border: 1px solid #e5e5e5; border-radius: 6px; padding: 8px; }");
        sb.AppendLine("    .meta { color: #555; font-size: 0.92rem; }");
        sb.AppendLine("    .rule { border-left: 4px solid #d83b01; padding-left: 10px; margin-top: 8px; }");
        sb.AppendLine("    .rule.incomplete { border-left-color: #ffb900; }");
        sb.AppendLine("    .node { background: #fafafa; border: 1px solid #ececec; border-radius: 6px; padding: 8px; margin-top: 6px; }");
        sb.AppendLine("    code, pre { font-family: Consolas, monospace; white-space: pre-wrap; word-break: break-word; }");
        sb.AppendLine("    .pill { display: inline-block; background: #eee; border-radius: 999px; padding: 2px 8px; margin-right: 6px; font-size: 0.85rem; }");
        sb.AppendLine("    img { max-width: 100%; border: 1px solid #ddd; border-radius: 6px; }");
        sb.AppendLine("  </style>");
        sb.AppendLine("</head>");
        sb.AppendLine("<body>");

        sb.AppendLine("  <div class=\"card\">");
        sb.AppendLine("    <h1>Axe Accessibility Report</h1>");
        sb.AppendLine($"    <div class=\"meta\">Generated (UTC): {WebUtility.HtmlEncode(generatedUtc)}</div>");
        sb.AppendLine($"    <div class=\"meta\">Page URL: <a href=\"{encodedPageUrl}\" target=\"_blank\">{encodedPageUrl}</a></div>");
        sb.AppendLine("    <div class=\"meta\">Rule = unique axe check, Node = affected element instance.</div>");
        sb.AppendLine("  </div>");

        sb.AppendLine("  <div class=\"card\">");
        sb.AppendLine("    <h2>Summary</h2>");
        sb.AppendLine("    <div class=\"summary-grid\">");
        sb.AppendLine($"      <div class=\"summary-item\"><strong>Violation Rules</strong><div>{axeResults.Violations.Count}</div></div>");
        sb.AppendLine($"      <div class=\"summary-item\"><strong>Violation Nodes</strong><div>{violationNodesCount}</div></div>");
        sb.AppendLine($"      <div class=\"summary-item\"><strong>Incomplete Rules</strong><div>{axeResults.Incomplete.Count}</div></div>");
        sb.AppendLine($"      <div class=\"summary-item\"><strong>Incomplete Nodes</strong><div>{incompleteNodesCount}</div></div>");
        sb.AppendLine($"      <div class=\"summary-item\"><strong>Passes</strong><div>{axeResults.Passes.Count}</div></div>");
        sb.AppendLine($"      <div class=\"summary-item\"><strong>Inapplicable</strong><div>{axeResults.Inapplicable.Count}</div></div>");
        sb.AppendLine("    </div>");
        sb.AppendLine("  </div>");

        if (!string.IsNullOrWhiteSpace(screenshotPath))
        {
            var screenshotFileName = Path.GetFileName(screenshotPath);
            var screenshotRelativePath = WebUtility.HtmlEncode(screenshotFileName);
            sb.AppendLine("  <div class=\"card\">");
            sb.AppendLine("    <h2>Screenshot</h2>");
            sb.AppendLine($"    <div class=\"meta\">{WebUtility.HtmlEncode(screenshotPath)}</div>");
            sb.AppendLine($"    <img src=\"{screenshotRelativePath}\" alt=\"Captured page screenshot\" />");
            sb.AppendLine("  </div>");
        }

        AppendSection(sb, "Violations", "violation", axeResults.Violations);
        AppendSection(sb, "Incomplete", "incomplete", axeResults.Incomplete);

        sb.AppendLine("</body>");
        sb.AppendLine("</html>");

        return sb.ToString();
    }

    private static void AppendSection(StringBuilder sb, string sectionTitle, string sectionClass, List<AxeResultItem> items)
    {
        sb.AppendLine("  <div class=\"card\">");
        sb.AppendLine($"    <h2>{WebUtility.HtmlEncode(sectionTitle)} ({items.Count} rule(s))</h2>");

        if (items.Count == 0)
        {
            sb.AppendLine("    <div class=\"meta\">No results.</div>");
            sb.AppendLine("  </div>");
            return;
        }

        for (var i = 0; i < items.Count; i++)
        {
            var item = items[i];
            sb.AppendLine($"    <div class=\"rule {WebUtility.HtmlEncode(sectionClass)}\">");
            sb.AppendLine($"      <h3>Rule {i + 1}/{items.Count}: {WebUtility.HtmlEncode(item.Id)}</h3>");
            sb.AppendLine($"      <div><span class=\"pill\">Impact: {WebUtility.HtmlEncode(item.Impact)}</span><span class=\"pill\">Nodes: {item.Nodes.Count}</span></div>");
            sb.AppendLine($"      <div><strong>Description:</strong> {WebUtility.HtmlEncode(item.Description)}</div>");
            sb.AppendLine($"      <div><strong>Help:</strong> {WebUtility.HtmlEncode(item.Help)}</div>");

            if (!string.IsNullOrWhiteSpace(item.HelpUrl))
            {
                var encodedHelpUrl = WebUtility.HtmlEncode(item.HelpUrl);
                sb.AppendLine($"      <div><strong>Help URL:</strong> <a href=\"{encodedHelpUrl}\" target=\"_blank\">{encodedHelpUrl}</a></div>");
            }

            for (var nodeIndex = 0; nodeIndex < item.Nodes.Count; nodeIndex++)
            {
                var node = item.Nodes[nodeIndex];
                sb.AppendLine("      <div class=\"node\">");
                sb.AppendLine($"        <h4>Node {nodeIndex + 1}/{item.Nodes.Count}</h4>");
                sb.AppendLine($"        <div><strong>Target:</strong> <code>{WebUtility.HtmlEncode(string.Join(", ", node.Target))}</code></div>");

                if (!string.IsNullOrWhiteSpace(node.FailureSummary))
                {
                    sb.AppendLine($"        <div><strong>Failure:</strong><pre>{WebUtility.HtmlEncode(node.FailureSummary)}</pre></div>");
                }

                if (!string.IsNullOrWhiteSpace(node.Html))
                {
                    sb.AppendLine($"        <div><strong>HTML:</strong><pre>{WebUtility.HtmlEncode(node.Html)}</pre></div>");
                }

                sb.AppendLine("      </div>");
            }

            sb.AppendLine("    </div>");
        }

        sb.AppendLine("  </div>");
    }
}
