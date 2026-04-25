using System.Collections.Generic;
using ItemRenamer.Config;

namespace ItemRenamer.Settings;

public class Settings
{
    /// <summary>
    /// Optional list of plugin filename globs (e.g. "Skyrim.esm", "MyMod*.esp").
    /// If empty, rules apply to records from any plugin in the load order.
    /// Matching is case-sensitive against the winning override's source plugin filename.
    /// </summary>
    public List<string> Plugins { get; set; } = new();

    /// <summary>
    /// Ordered list of rename rules. Each rule is applied in order; later rules see
    /// the output of earlier rules. The `*` wildcard captures any text; tokens in
    /// Replace substitute captures positionally. Trailing unmatched captures are
    /// appended to the replacement.
    /// </summary>
    public List<RenameRule> Rules { get; set; } = new();
}
