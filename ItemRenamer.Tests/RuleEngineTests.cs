using System.Collections.Generic;
using FluentAssertions;
using ItemRenamer.Config;
using ItemRenamer.Renaming;
using Xunit;

namespace ItemRenamer.Tests;

public class RuleEngineTests
{
    private static RuleEngine Engine(params (string match, string replace)[] rules)
    {
        var list = new List<RenameRule>();
        foreach (var (m, r) in rules) list.Add(new RenameRule { Match = m, Replace = r });
        return new RuleEngine(list);
    }

    [Fact]
    public void ExactMatch_ReplacesWholeName()
    {
        var engine = Engine(("my cool sword", "My Cool Sword"));
        engine.Apply("my cool sword").Should().Be("My Cool Sword");
    }

    [Fact]
    public void NonMatchingRule_LeavesNameUntouched()
    {
        var engine = Engine(("Iron Sword", "Steel Sword"));
        engine.Apply("Daedric Bow").Should().Be("Daedric Bow");
    }

    [Fact]
    public void TrailingWildcard_EmptyReplace_StripsLiteralPrefix()
    {
        var engine = Engine(("DD - *", ""));
        engine.Apply("DD - Sword of Doom").Should().Be("Sword of Doom");
    }

    [Fact]
    public void TokenSubstitution_ReplacesPositionally()
    {
        var engine = Engine(("the * of *", "Sir * the *"));
        engine.Apply("the king of fools").Should().Be("Sir king the fools");
    }

    [Fact]
    public void FewerTokensThanCaptures_AppendsRemainingCaptures()
    {
        var engine = Engine(("DD - * of *", "Sir * the Great"));
        engine.Apply("DD - Olaf of Riverwood").Should().Be("Sir Olaf the GreatRiverwood");
    }

    [Fact]
    public void MoreTokensThanCaptures_RuleIsSkipped()
    {
        var log = new RecordingLog();
        var engine = new RuleEngine(new[] { new RenameRule { Match = "Sword", Replace = "*" } }, log);
        engine.Apply("Sword").Should().Be("Sword");
        log.Skipped.Should().HaveCount(1);
        log.Skipped[0].captureCount.Should().Be(0);
        log.Skipped[0].tokenCount.Should().Be(1);
    }

    [Fact]
    public void RulesApplyInOrder_LaterRuleSeesEarlierOutput()
    {
        var engine = Engine(
            ("DD - *", ""),
            ("Sword of Doom", "Greatsword of Doom"));
        engine.Apply("DD - Sword of Doom").Should().Be("Greatsword of Doom");
    }

    [Fact]
    public void CaseSensitive_NoMatchOnDifferentCase()
    {
        var engine = Engine(("iron sword", "Iron Sword"));
        engine.Apply("Iron Sword").Should().Be("Iron Sword");
    }

    [Fact]
    public void LiteralAsteriskInName_IsCapturedByWildcard()
    {
        var engine = Engine(("foo*bar", "*"));
        engine.Apply("foo*bar").Should().Be("*");
    }

    private sealed class RecordingLog : IRuleLog
    {
        public List<(int index, string match, string replace, int captureCount, int tokenCount)> Skipped { get; } = new();
        public void WarnRuleSkipped(int index, string match, string replace, int captureCount, int tokenCount)
            => Skipped.Add((index, match, replace, captureCount, tokenCount));
    }
}
