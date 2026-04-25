using System.Collections.Generic;
using System.Text;
using ItemRenamer.Config;

namespace ItemRenamer.Renaming;

public sealed class RuleEngine
{
    private readonly List<CompiledRule> _rules;
    private readonly IRuleLog _log;

    public RuleEngine(IEnumerable<RenameRule> rules, IRuleLog? log = null)
    {
        _log = log ?? NullRuleLog.Instance;
        _rules = new List<CompiledRule>();
        int index = 0;
        foreach (var rule in rules)
        {
            var compiled = CompileOrNull(rule, index, _log);
            if (compiled != null) _rules.Add(compiled);
            index++;
        }
    }

    public string Apply(string name)
    {
        var current = name;
        foreach (var rule in _rules)
        {
            if (rule.Matcher.TryMatch(current, out var captures))
            {
                current = ApplyReplacement(rule.Replace, captures, rule.ReplaceTokenCount);
            }
        }
        return current;
    }

    private static string ApplyReplacement(string replace, string[] captures, int tokenCount)
    {
        var sb = new StringBuilder();
        int captureIdx = 0;
        for (int i = 0; i < replace.Length; i++)
        {
            if (replace[i] == '*')
            {
                sb.Append(captures[captureIdx++]);
            }
            else
            {
                sb.Append(replace[i]);
            }
        }
        // Append remaining captures that had no `*` slot.
        for (; captureIdx < captures.Length; captureIdx++)
        {
            sb.Append(captures[captureIdx]);
        }
        return sb.ToString();
    }

    private static CompiledRule? CompileOrNull(RenameRule rule, int index, IRuleLog log)
    {
        var matcher = new GlobMatcher(rule.Match);
        int replaceTokens = CountTokens(rule.Replace);
        if (replaceTokens > matcher.CaptureCount)
        {
            log.WarnRuleSkipped(index, rule.Match, rule.Replace, matcher.CaptureCount, replaceTokens);
            return null;
        }
        return new CompiledRule(matcher, rule.Replace, replaceTokens);
    }

    private static int CountTokens(string replace)
    {
        int count = 0;
        foreach (var ch in replace) if (ch == '*') count++;
        return count;
    }

    private sealed class CompiledRule
    {
        public GlobMatcher Matcher { get; }
        public string Replace { get; }
        public int ReplaceTokenCount { get; }

        public CompiledRule(GlobMatcher matcher, string replace, int replaceTokenCount)
        {
            Matcher = matcher;
            Replace = replace;
            ReplaceTokenCount = replaceTokenCount;
        }
    }
}

public interface IRuleLog
{
    void WarnRuleSkipped(int index, string match, string replace, int captureCount, int tokenCount);
}

public sealed class NullRuleLog : IRuleLog
{
    public static readonly NullRuleLog Instance = new();
    public void WarnRuleSkipped(int index, string match, string replace, int captureCount, int tokenCount) { }
}
