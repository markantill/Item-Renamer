using System;
using System.Collections.Generic;
using ItemRenamer.Renaming;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;

namespace ItemRenamer.Patching;

public sealed class ItemPatcher
{
    private readonly IPatcherState<ISkyrimMod, ISkyrimModGetter> _state;
    private readonly RuleEngine _rules;
    private readonly PluginFilter _plugins;

    public ItemPatcher(
        IPatcherState<ISkyrimMod, ISkyrimModGetter> state,
        RuleEngine rules,
        PluginFilter plugins)
    {
        _state = state;
        _rules = rules;
        _plugins = plugins;
    }

    public PatchSummary Run()
    {
        var summary = new PatchSummary();
        Process<IWeaponGetter, Weapon>(summary, "WEAP",
            getter => getter.Name?.String,
            (mod, getter) => mod.Weapons.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IArmorGetter, Armor>(summary, "ARMO",
            getter => getter.Name?.String,
            (mod, getter) => mod.Armors.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IAmmunitionGetter, Ammunition>(summary, "AMMO",
            getter => getter.Name?.String,
            (mod, getter) => mod.Ammunitions.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IBookGetter, Book>(summary, "BOOK",
            getter => getter.Name?.String,
            (mod, getter) => mod.Books.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IIngestibleGetter, Ingestible>(summary, "ALCH",
            getter => getter.Name?.String,
            (mod, getter) => mod.Ingestibles.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IIngredientGetter, Ingredient>(summary, "INGR",
            getter => getter.Name?.String,
            (mod, getter) => mod.Ingredients.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IMiscItemGetter, MiscItem>(summary, "MISC",
            getter => getter.Name?.String,
            (mod, getter) => mod.MiscItems.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IKeyGetter, Key>(summary, "KEYM",
            getter => getter.Name?.String,
            (mod, getter) => mod.Keys.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<ISoulGemGetter, SoulGem>(summary, "SLGM",
            getter => getter.Name?.String,
            (mod, getter) => mod.SoulGems.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        Process<IScrollGetter, Scroll>(summary, "SCRL",
            getter => getter.Name?.String,
            (mod, getter) => mod.Scrolls.GetOrAddAsOverride(getter),
            (record, name) => record.Name = name);
        return summary;
    }

    private void Process<TGetter, TSetter>(
        PatchSummary summary,
        string typeLabel,
        Func<TGetter, string?> readName,
        Func<ISkyrimMod, TGetter, TSetter> getOrAddOverride,
        Action<TSetter, string> writeName)
        where TGetter : class, ISkyrimMajorRecordGetter
        where TSetter : class, TGetter
    {
        foreach (var winning in _state.LoadOrder.PriorityOrder.WinningOverrides<TGetter>())
        {
            var sourceFile = winning.FormKey.ModKey.FileName.String;
            if (!_plugins.IsMatch(sourceFile)) continue;

            var original = readName(winning);
            if (string.IsNullOrEmpty(original))
            {
                Console.WriteLine($"[warn] {typeLabel} {winning.FormKey} has empty name; skipping.");
                summary.EmptyNameSkipped++;
                continue;
            }

            var renamed = _rules.Apply(original);
            if (renamed == original) continue;

            var record = getOrAddOverride(_state.PatchMod, winning);
            writeName(record, renamed);
            summary.Renamed++;
            Console.WriteLine($"[rename] {typeLabel} {winning.FormKey} \"{original}\" -> \"{renamed}\"");
        }
    }
}

public sealed class PatchSummary
{
    public int Renamed { get; set; }
    public int EmptyNameSkipped { get; set; }
}
