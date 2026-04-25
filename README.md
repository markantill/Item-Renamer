# Item Renamer

A [Synthesis](https://github.com/Mutagen-Modding/Synthesis) patcher for Skyrim that renames inventory items via a list of glob-based rename rules.

Supported record types: `WEAP`, `ARMO`, `AMMO`, `BOOK`, `ALCH`, `INGR`, `MISC`, `KEYM`, `SLGM`, `SCRL`. Only the `Name` (FULL) field is changed; no other properties are touched.

## Configuration

Open the patcher's settings in the Synthesis UI. Two fields:

- `Plugins` — optional list of plugin filename globs (e.g. `Skyrim.esm`, `*.esp`, `*Patch*`). If empty, rules apply to records from any plugin in the load order. A record is in scope if its **winning override**'s source plugin matches.
- `Rules` — ordered list of `{ Match, Replace }` rules. Rules apply top-to-bottom; each rule sees the output of the previous rule.

### Wildcard semantics

- `*` in `Match` is a wildcard that captures any sequence of characters (including empty).
- `*` in `Replace` substitutes the captured groups positionally (1st `*` → 1st capture, etc.).
- If `Replace` has fewer `*` tokens than `Match` has captures, trailing captures are appended at the end of the replacement.
- If `Replace` has more `*` tokens than `Match` has captures, the rule is skipped with a warning.
- Matching is **case-sensitive** and anchored to the full item name.

### Examples

| Match | Replace | Input | Output |
|---|---|---|---|
| `DD - *` | `""` | `DD - Sword of Doom` | `Sword of Doom` |
| `my cool sword` | `My Cool Sword` | `my cool sword` | `My Cool Sword` |
| `the * of *` | `Sir * the *` | `the king of fools` | `Sir king the fools` |
| `DD - * of *` | `Sir * the Great` | `DD - Olaf of Riverwood` | `Sir Olaf the GreatRiverwood` |

A sample `settings.json` is included at [ItemRenamer/settings.json](ItemRenamer/settings.json).

## Building

```
dotnet build "Item Renamer.sln" -c Release
dotnet test "Item Renamer.sln"
```

## Project layout

- [ItemRenamer/](ItemRenamer/) — the patcher
  - [Renaming/](ItemRenamer/Renaming/) — glob matcher, rule engine, plugin filter (no Mutagen deps)
  - [Patching/ItemPatcher.cs](ItemRenamer/Patching/ItemPatcher.cs) — iterates inventory record types
  - [Settings/Settings.cs](ItemRenamer/Settings/Settings.cs) — Synthesis-managed settings model
- [ItemRenamer.Tests/](ItemRenamer.Tests/) — xUnit tests for the rule engine and plugin filter
