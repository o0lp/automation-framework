// ReSharper disable ConditionIsAlwaysTrueOrFalseAccordingToNullableAPIContract
#nullable enable
namespace Upmc.Automation.Domain.Axe;

/// <summary>
/// Applies rule and rule-target suppressions to Axe violation results.
/// </summary>
public static class AxeSuppressionProcessor
{
    /// <summary>
    /// Applies suppression rules and returns filtered results along with unused suppression metadata.
    /// </summary>
    /// <param name="axeResults">The original Axe results.</param>
    /// <param name="ignoredRules">Rule ids to suppress entirely.</param>
    /// <param name="ignoredRuleTargets">Rule-target combinations to suppress specific violation nodes.</param>
    /// <returns>The suppression result including filtered violations and unused suppression entries.</returns>
    public static AxeSuppressionResult Apply(
        AxeResults axeResults,
        IReadOnlyList<string>? ignoredRules,
        IReadOnlyList<AxeIgnoredRuleTarget>? ignoredRuleTargets)
    {
        var normalizedIgnoredRules = (ignoredRules ?? [])
           .Where(ruleId => !string.IsNullOrWhiteSpace(ruleId))
           .Select(ruleId => ruleId.Trim())
           .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var normalizedIgnoredRuleTargets = (ignoredRuleTargets ?? [])
            .Where(ignore => ignore is not null &&
                             !string.IsNullOrWhiteSpace(ignore.RuleId) &&
                             !string.IsNullOrWhiteSpace(ignore.Target))
            .Select(ignore => new AxeIgnoredRuleTarget
            {
                RuleId = ignore.RuleId.Trim(),
                Target = ignore.Target.Trim()
            }).ToList();

        var matchedIgnoredRules = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var matchedIgnoredRuleTargetIndexes = new HashSet<int>();
        var filteredViolations = new List<AxeResultItem>();
        var suppressedRuleCount = 0;
        var suppressedNodeCount = 0;

        foreach (var violation in axeResults.Violations)
        {
            if (normalizedIgnoredRules.Contains(violation.Id))
            {
                matchedIgnoredRules.Add(violation.Id);
                suppressedRuleCount++;
                continue;
            }

            var remainingNodes = new List<AxeResultNode>();

            foreach (var node in violation.Nodes)
            {
                var suppressNode = false;

                for (var index = 0; index < normalizedIgnoredRuleTargets.Count; index++)
                {
                    var ignoredTarget = normalizedIgnoredRuleTargets[index];
                    if (!violation.Id.Equals(ignoredTarget.RuleId, StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    if (!NodeMatchesTarget(node, ignoredTarget.Target))
                    {
                        continue;
                    }

                    suppressNode = true;
                    suppressedNodeCount++;
                    matchedIgnoredRuleTargetIndexes.Add(index);
                    break;
                }

                if (!suppressNode)
                {
                    remainingNodes.Add(node);
                }
            }

            if (remainingNodes.Count > 0)
            {
                filteredViolations.Add(new AxeResultItem
                {
                    Id = violation.Id,
                    Impact = violation.Impact,
                    Description = violation.Description,
                    Help = violation.Help,
                    HelpUrl = violation.HelpUrl,
                    Tags = [.. violation.Tags],
                    Nodes = remainingNodes
                });
            } else if (violation.Nodes.Count > 0)
            {
                suppressedRuleCount++;
            }
        }

        var filteredResults = new AxeResults
        {
            Violations = filteredViolations,
            Incomplete = [.. axeResults.Incomplete],
            Passes = [.. axeResults.Passes],
            Inapplicable = [.. axeResults.Inapplicable]
        };

        var unusedIgnoredRules = normalizedIgnoredRules
            .Where(ruleId => !matchedIgnoredRules.Contains(ruleId))
            .OrderBy(ruleId => ruleId, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var unusedIgnoredRuleTargets = normalizedIgnoredRuleTargets
            .Where((_, index) => !matchedIgnoredRuleTargetIndexes.Contains(index))
            .ToList();

        return new AxeSuppressionResult
        {
            FilteredResults = filteredResults,
            UnusedIgnoredRules = unusedIgnoredRules,
            UnusedIgnoredRuleTargets = unusedIgnoredRuleTargets,
            SuppressedRuleCount = suppressedRuleCount,
            SuppressedNodeCount = suppressedNodeCount
        };
    }

    private static bool NodeMatchesTarget(AxeResultNode node, string ignoredTarget)
    {
        if (node.Target.Count == 1)
        {
            return string.Equals(node.Target[0], ignoredTarget, StringComparison.OrdinalIgnoreCase);
        }

        var joinedTarget = string.Join(" > ", node.Target);
        return string.Equals(joinedTarget, ignoredTarget, StringComparison.OrdinalIgnoreCase);
    }
}
