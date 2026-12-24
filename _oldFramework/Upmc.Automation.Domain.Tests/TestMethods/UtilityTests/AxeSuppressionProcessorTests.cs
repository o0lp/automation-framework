#nullable enable
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Linq;
using Upmc.Automation.Domain.Axe;

namespace Upmc.Automation.Domain.Tests.TestMethods.UtilityTests;

[TestClass]
[TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Domain, TestTrait.Axe, TestTrait.Accessibility)]
public sealed class AxeSuppressionProcessorTests : BaseTest
{
    [TestMethod, Description("Verifies null and whitespace only suppression entries are ignored during normalization and do not cause accidental suppression.")]
    public void Apply_WithNullOrWhitespaceSuppressionEntries_IgnoresInvalidEntries()
    {
        AxeIgnoredRuleTarget nullIgnoredTarget = null!;
        var axeResults = new AxeResults
        {
            Violations =
            [
                new AxeResultItem
                {
                    Id = "nested-interactive",
                    Nodes =
                    [
                        new AxeResultNode { Target = [".wbIKIe"] }
                    ]
                }
            ]
        };
        var suppressionResult = AxeSuppressionProcessor
            .Apply(
                axeResults,
                ignoredRules: ["", "   "],
                ignoredRuleTargets:
                [
                    nullIgnoredTarget,
                    new AxeIgnoredRuleTarget
                    {
                        RuleId = "",
                        Target = ".wbIKIe"
                    },
                    new AxeIgnoredRuleTarget
                    {
                        RuleId = "nested-interactive",
                        Target = "   "
                    }
                ]);

        Verify(suppressionResult.FilteredResults.Violations.Count).Equals(1, "Verifies invalid suppression entries do not remove violations.");
        Verify(suppressionResult.FilteredResults.Violations.Single().Nodes.Count).Equals(1, "Verifies invalid suppression entries do not remove nodes.");
        Verify(suppressionResult.UnusedIgnoredRules.Count).Equals(0, "Verifies blank ignored rules are discarded during normalization.");
        Verify(suppressionResult.UnusedIgnoredRuleTargets.Count).Equals(0, "Verifies null or blank ignored rule-target entries are discarded during normalization.");
    }

    [TestMethod, Description("Verifies target based suppression only removes nodes that exactly match the configured selector, while leaving descendant and similarly named selectors in place.")]
    public void Apply_WithTargetSuppression_MatchesOnlyExactTargetOrExactJoinedPath()
    {
        var axeResults = new AxeResults
        {
            Violations =
            [
                new AxeResultItem
                {
                    Id = "nested-interactive",
                    Nodes =
                    [
                        new AxeResultNode { Target = [".wbIKIe"] },
                        new AxeResultNode { Target = [".wbIKIe", "a"] },
                        new AxeResultNode { Target = [".wbIKIeFoo"] }
                    ]
                }
            ]
        };
        var suppressionResult = AxeSuppressionProcessor.Apply(
            axeResults,
            ignoredRules: null,
            ignoredRuleTargets:
            [
                new AxeIgnoredRuleTarget
                {
                    RuleId = "nested-interactive",
                    Target = ".wbIKIe"
                }
            ]);

        Verify(suppressionResult.FilteredResults.Violations.Count).Equals(1, "Verifies the violation rule remains because only one node was suppressed.");

        var remainingNodeTargets = suppressionResult.FilteredResults.Violations
            .Single()
            .Nodes
            .Select(node => string.Join(" > ", node.Target))
            .ToList();

        Verify(remainingNodeTargets.Any(target => target.Equals(".wbIKIe", StringComparison.OrdinalIgnoreCase)))
            .IsFalse("Verifies exact target '.wbIKIe' is suppressed.");
        Verify(remainingNodeTargets.Any(target => target.Equals(".wbIKIe > a", StringComparison.OrdinalIgnoreCase)))
            .IsTrue("Verifies descendant target '.wbIKIe > a' is not suppressed by exact '.wbIKIe' match.");
        Verify(remainingNodeTargets.Any(target => target.Equals(".wbIKIeFoo", StringComparison.OrdinalIgnoreCase)))
            .IsTrue("Verifies similar target '.wbIKIeFoo' is not suppressed by exact '.wbIKIe' match.");

        Verify(suppressionResult.UnusedIgnoredRuleTargets.Count).Equals(0, "Verifies the configured ignored rule target is consumed by an exact match.");
    }

    [TestMethod, Description("Verifies a selector match is not enough for suppression when the ignored rule id does not match the violation rule id.")]
    public void Apply_WithTargetSuppressionAndDifferentRuleId_DoesNotSuppressNode()
    {
        var axeResults = new AxeResults
        {
            Violations =
            [
                new AxeResultItem
                {
                    Id = "color-contrast",
                    Nodes =
                    [
                        new AxeResultNode { Target = [".wbIKIe"] }
                    ]
                }
            ]
        };

        var suppressionResult = AxeSuppressionProcessor.Apply(
            axeResults,
            ignoredRules: null,
            ignoredRuleTargets:
            [
                new AxeIgnoredRuleTarget
                {
                    RuleId = "nested-interactive",
                    Target = ".wbIKIe"
                }
            ]);

        Verify(suppressionResult.FilteredResults.Violations.Count).Equals(1, "Verifies violation remains when ignored rule id does not match.");
        Verify(suppressionResult.FilteredResults.Violations.Single().Nodes.Count).Equals(1, "Verifies node is not suppressed when ignored rule id differs.");
        Verify(suppressionResult.UnusedIgnoredRuleTargets.Count).Equals(1, "Verifies unmatched rule-target suppression is tracked as unused.");
    }

    [TestMethod, Description("Verifies non-matching rule target suppressions are surfaced as unused so stale suppression configuration can be detected.")]
    public void Apply_WithUnusedIgnoredRuleTarget_ReportsUnusedSuppression()
    {
        var axeResults = new AxeResults
        {
            Violations =
            [
                new AxeResultItem
                {
                    Id = "nested-interactive",
                    Nodes =
                    [
                        new AxeResultNode { Target = [".actualTarget"] }
                    ]
                }
            ]
        };

        var suppressionResult = AxeSuppressionProcessor.Apply(
            axeResults,
            ignoredRules: null,
            ignoredRuleTargets:
            [
                new AxeIgnoredRuleTarget
                {
                    RuleId = "nested-interactive",
                    Target = ".notPresent"
                }
            ]);

        Verify(suppressionResult.FilteredResults.Violations.Count).Equals(1, "Verifies violation remains when ignored target selector does not match any node.");
        Verify(suppressionResult.UnusedIgnoredRuleTargets.Count).Equals(1, "Verifies unmatched ignored rule-target is returned as unused.");
        Verify(suppressionResult.UnusedIgnoredRuleTargets.Single().RuleId).Equals("nested-interactive", "Verifies unused ignored rule-target keeps the configured rule id.");
        Verify(suppressionResult.UnusedIgnoredRuleTargets.Single().Target).Equals(".notPresent", "Verifies unused ignored rule-target keeps the configured selector.");
    }
}
