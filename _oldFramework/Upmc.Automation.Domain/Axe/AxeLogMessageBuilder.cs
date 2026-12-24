#nullable enable
namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Builds standardized Axe accessibility log and exception messages that can be shared across UI frameworks.
/// </summary>
public static class AxeLogMessageBuilder
{
    /// <summary>
    /// Builds the primary Axe scan log message.
    /// </summary>
    /// <param name="axeResults">The Axe scan results.</param>
    /// <param name="pageUrl">The scanned page URL.</param>
    /// <param name="reportPath">The generated report path, when available.</param>
    /// <param name="reportWriteError">The report generation error, when report creation fails.</param>
    /// <returns>The formatted log message.</returns>
    public static string BuildScanLogMessage(
        AxeResults axeResults,
        string pageUrl,
        string? reportPath,
        string? reportWriteError)
    {
        const string axeLogBorder = "==================== [AXE ACCESSIBILITY] ====================";

        var violationNodesCount = axeResults.Violations.Sum(x => x.Nodes.Count);
        var incompleteNodesCount = axeResults.Incomplete.Sum(x => x.Nodes.Count);

        var axeMessage = new StringBuilder()
            .AppendLine()
            .AppendLine(axeLogBorder)
            .AppendLine("[AXE][SUMMARY] Accessibility scan summary")
            .AppendLine("[AXE][SUMMARY] Note: Rule = unique axe check, Node = affected element instance")
            .AppendLine($"[AXE][SUMMARY] Page URL: {pageUrl}")
            .AppendLine($"[AXE][SUMMARY] Violation Rules: {axeResults.Violations.Count}")
            .AppendLine($"[AXE][SUMMARY] Violation Nodes: {violationNodesCount}")
            .AppendLine($"[AXE][SUMMARY] Incomplete Rules: {axeResults.Incomplete.Count}")
            .AppendLine($"[AXE][SUMMARY] Incomplete Nodes: {incompleteNodesCount}")
            .AppendLine($"[AXE][SUMMARY] Passes: {axeResults.Passes.Count}")
            .AppendLine($"[AXE][SUMMARY] Inapplicable: {axeResults.Inapplicable.Count}")
            .AppendLine();

        if (axeResults.Violations.Count == 0 && axeResults.Incomplete.Count == 0)
        {
            axeMessage.AppendLine("[AXE][SUMMARY] No violations or incomplete results were reported.");
            axeMessage.AppendLine();
        }

        if (axeResults.Incomplete.Count > 0)
        {
            axeMessage.AppendLine($"[AXE][INCOMPLETE] Incomplete Results - Rules: {axeResults.Incomplete.Count}, Nodes: {incompleteNodesCount}");
            axeMessage.AppendLine();
        }

        for (var incompleteRuleIndex = 0; incompleteRuleIndex < axeResults.Incomplete.Count; incompleteRuleIndex++)
        {
            var axeResultIncomplete = axeResults.Incomplete[incompleteRuleIndex];
            var incompleteNodesForRuleCount = axeResultIncomplete.Nodes.Count;

            axeMessage
                .AppendLine($"[AXE][INCOMPLETE][Rule {incompleteRuleIndex + 1}/{axeResults.Incomplete.Count}] Id: {axeResultIncomplete.Id}")
                .AppendLine($"[AXE][INCOMPLETE] Impact: {axeResultIncomplete.Impact}")
                .AppendLine($"[AXE][INCOMPLETE] Description: {axeResultIncomplete.Description}")
                .AppendLine($"[AXE][INCOMPLETE] Help: {axeResultIncomplete.Help}")
                .AppendLine($"[AXE][INCOMPLETE] Help URL: {axeResultIncomplete.HelpUrl}")
                .AppendLine($"[AXE][INCOMPLETE] Nodes for Rule: {incompleteNodesForRuleCount}");

            for (var incompleteNodeIndex = 0; incompleteNodeIndex < incompleteNodesForRuleCount; incompleteNodeIndex++)
            {
                var axeResultIncompleteNode = axeResultIncomplete.Nodes[incompleteNodeIndex];
                axeMessage.AppendLine($"[AXE][INCOMPLETE][Node {incompleteNodeIndex + 1}/{incompleteNodesForRuleCount}] Target: {string.Join(", ", axeResultIncompleteNode.Target)}");

                if (!string.IsNullOrWhiteSpace(axeResultIncompleteNode.FailureSummary))
                {
                    axeMessage.AppendLine($"[AXE][INCOMPLETE] Failure: {axeResultIncompleteNode.FailureSummary}");
                }

                if (!string.IsNullOrWhiteSpace(axeResultIncompleteNode.Html))
                {
                    axeMessage.AppendLine($"[AXE][INCOMPLETE] Html: {axeResultIncompleteNode.Html}");
                }

                axeMessage.AppendLine();
            }

            axeMessage.AppendLine();
        }

        var violationDetails = BuildViolationDetails(axeResults);
        if (!string.IsNullOrWhiteSpace(violationDetails))
        {
            axeMessage.Append(violationDetails);
        }

        if (!string.IsNullOrWhiteSpace(reportPath))
        {
            axeMessage.AppendLine($"[AXE][SUMMARY] Report Path: {reportPath}");
        } else if (!string.IsNullOrWhiteSpace(reportWriteError))
        {
            axeMessage.AppendLine($"[AXE][SUMMARY] Report write failed: {reportWriteError}");
        }

        axeMessage.AppendLine();
        axeMessage.AppendLine(axeLogBorder);

        return axeMessage.ToString();
    }

    /// <summary>
    /// Builds detailed violation lines.
    /// </summary>
    /// <param name="axeResults">The Axe scan results.</param>
    /// <returns>The formatted violation details.</returns>
    public static string BuildViolationDetails(AxeResults axeResults)
    {
        if (axeResults.Violations.Count == 0)
        {
            return string.Empty;
        }

        var violationNodesCount = axeResults.Violations.Sum(x => x.Nodes.Count);
        var violationDetails = new StringBuilder()
            .AppendLine($"[AXE][VIOLATION] Violation Results - Rules: {axeResults.Violations.Count}, Nodes: {violationNodesCount}")
            .AppendLine();

        for (var violationRuleIndex = 0; violationRuleIndex < axeResults.Violations.Count; violationRuleIndex++)
        {
            var axeResultViolations = axeResults.Violations[violationRuleIndex];
            var violationNodesForRuleCount = axeResultViolations.Nodes.Count;

            violationDetails.AppendLine($"[AXE][VIOLATION][Rule {violationRuleIndex + 1}/{axeResults.Violations.Count}] Id: {axeResultViolations.Id}");
            violationDetails.AppendLine($"[AXE][VIOLATION] Impact: {axeResultViolations.Impact}");
            violationDetails.AppendLine($"[AXE][VIOLATION] Description: {axeResultViolations.Description}");
            violationDetails.AppendLine($"[AXE][VIOLATION] Help: {axeResultViolations.Help}");
            violationDetails.AppendLine($"[AXE][VIOLATION] Help URL: {axeResultViolations.HelpUrl}");
            violationDetails.AppendLine($"[AXE][VIOLATION] Nodes for Rule: {violationNodesForRuleCount}");

            for (var violationNodeIndex = 0; violationNodeIndex < violationNodesForRuleCount; violationNodeIndex++)
            {
                var axeResultViolationsNode = axeResultViolations.Nodes[violationNodeIndex];
                violationDetails.AppendLine($"[AXE][VIOLATION][Node {violationNodeIndex + 1}/{violationNodesForRuleCount}] Target: {string.Join(", ", axeResultViolationsNode.Target)}");

                if (!string.IsNullOrWhiteSpace(axeResultViolationsNode.FailureSummary))
                {
                    violationDetails.AppendLine($"[AXE][VIOLATION] Failure: {axeResultViolationsNode.FailureSummary}");
                }

                if (!string.IsNullOrWhiteSpace(axeResultViolationsNode.Html))
                {
                    violationDetails.AppendLine($"[AXE][VIOLATION] Html: {axeResultViolationsNode.Html}");
                }

                violationDetails.AppendLine();
            }

            violationDetails.AppendLine();
        }

        return violationDetails.ToString();
    }

    /// <summary>
    /// Builds the TestException message for Axe violations.
    /// </summary>
    /// <param name="axeResults">The Axe scan results.</param>
    /// <param name="pageUrl">The scanned page URL.</param>
    /// <param name="reportPath">The generated report path, when available.</param>
    /// <param name="screenshotPath">The generated screenshot path, when available.</param>
    /// <returns>The formatted exception message.</returns>
    public static string BuildViolationExceptionMessage(
        AxeResults axeResults,
        string pageUrl,
        string? reportPath,
        string? screenshotPath)
    {
        var violationNodesCount = axeResults.Violations.Sum(x => x.Nodes.Count);
        var violationDetails = BuildViolationDetails(axeResults);

        return new StringBuilder()
            .AppendLine("==================== [AXE TEST FAILURE] ====================")
            .AppendLine($"Axe accessibility scan found {axeResults.Violations.Count} violation rule(s) across {violationNodesCount} node(s).")
            .AppendLine($"Page URL: {pageUrl}")
            .AppendLine($"Report Path: {reportPath ?? "Not generated"}")
            .AppendLine($"Screenshot: {screenshotPath ?? "Not captured"}")
            .AppendLine()
            .Append(violationDetails)
            .AppendLine("============================================================")
            .ToString();
    }
}
