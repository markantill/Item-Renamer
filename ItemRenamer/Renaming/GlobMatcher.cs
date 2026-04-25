using System.Text;
using System.Text.RegularExpressions;

namespace ItemRenamer.Renaming;

/// Compiles a glob with `*` wildcards into a case-sensitive anchored regex.
/// Each `*` becomes a capture group `(.*)`. All other characters are matched literally.
public sealed class GlobMatcher
{
    public string Pattern { get; }
    public int CaptureCount { get; }
    private readonly Regex _regex;

    public GlobMatcher(string pattern)
    {
        Pattern = pattern;
        var sb = new StringBuilder();
        sb.Append('^');
        int captures = 0;
        foreach (var ch in pattern)
        {
            if (ch == '*')
            {
                sb.Append("(.*)");
                captures++;
            }
            else
            {
                sb.Append(Regex.Escape(ch.ToString()));
            }
        }
        sb.Append('$');
        CaptureCount = captures;
        _regex = new Regex(sb.ToString(), RegexOptions.CultureInvariant);
    }

    public bool TryMatch(string input, out string[] captures)
    {
        var m = _regex.Match(input);
        if (!m.Success)
        {
            captures = System.Array.Empty<string>();
            return false;
        }
        captures = new string[m.Groups.Count - 1];
        for (int i = 1; i < m.Groups.Count; i++)
            captures[i - 1] = m.Groups[i].Value;
        return true;
    }
}
