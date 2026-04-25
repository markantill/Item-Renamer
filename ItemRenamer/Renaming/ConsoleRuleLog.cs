using System;

namespace ItemRenamer.Renaming;

public sealed class ConsoleRuleLog : IRuleLog
{
    public void WarnRuleSkipped(int index, string match, string replace, int captureCount, int tokenCount)
    {
        Console.WriteLine(
            $"[warn] Rule #{index} skipped: replacement has {tokenCount} `*` token(s) " +
            $"but match has only {captureCount} capture(s). match=\"{match}\" replace=\"{replace}\"");
    }
}
