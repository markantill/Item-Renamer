using System.Collections.Generic;
using System.Linq;

namespace ItemRenamer.Renaming;

public sealed class PluginFilter
{
    private readonly List<GlobMatcher> _matchers;

    public PluginFilter(IEnumerable<string> patterns)
    {
        _matchers = patterns
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Select(p => new GlobMatcher(p))
            .ToList();
    }

    public bool MatchesAll => _matchers.Count == 0;

    public bool IsMatch(string fileName)
    {
        if (MatchesAll) return true;
        foreach (var m in _matchers)
            if (m.TryMatch(fileName, out _)) return true;
        return false;
    }
}
