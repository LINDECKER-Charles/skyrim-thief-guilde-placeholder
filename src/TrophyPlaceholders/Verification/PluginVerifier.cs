using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using TrophyPlaceholders.Game;
using TrophyPlaceholders.Plugins;
using TrophyPlaceholders.Trophies;

namespace TrophyPlaceholders.Verification;

/// <summary>Reads the built plugin back and checks its contract. Needs neither the game nor the Creation Kit.</summary>
internal static class PluginVerifier
{
    private const int Persistent = 0x400, InitiallyDisabled = 0x800;

    /// <summary>Properties a script lives without: a trophy that has no copy, cannot be taken, has no progress or no message of its own.</summary>
    private static readonly HashSet<string> Optional = new(StringComparer.OrdinalIgnoreCase) { "Trophy", "Loan", "Slot", "Item", "FoundHint", "Progress" };

    /// <param name="sources">Every script the mod ships, by name.</param>
    public static IReadOnlyList<string> Verify(ISkyrimModGetter plugin, IReadOnlyDictionary<string, ScriptSource> sources)
    {
        var problems = new List<string>();
        void Check(bool condition, string problem)
        {
            if (!condition)
            {
                problems.Add(problem);
            }
        }

        Check(plugin.ModHeader.Flags.HasFlag(SkyrimModHeader.HeaderFlag.Small), "drapeau ESL absent");
        Check(plugin.ModHeader.Stats.Version is > 1.695f and < 1.705f, $"en-tête {plugin.ModHeader.Stats.Version:0.00} au lieu de {PluginBuilder.HeaderVersion:0.00}");
        Check(plugin.ModHeader.MasterReferences.Select(m => m.Master).SequenceEqual([Vanilla.Skyrim]), "seul master attendu : Skyrim.esm");

        var records = plugin.EnumerateMajorRecords().ToList();
        var ids = records.Select(r => r.FormKey).ToHashSet();
        foreach (var record in records)
        {
            Check(record.FormKey.ModKey == plugin.ModKey, $"{Describe(record)} : modifie un record du jeu");
            Check(record.FormKey.ID is >= FormIds.Min and <= FormIds.Max, $"{Describe(record)} : hors de la plage ESL");
            Check(record.EditorID?.StartsWith("TGTP_", StringComparison.Ordinal) == true, $"{Describe(record)} : EditorID sans préfixe TGTP_");
            foreach (var link in record.EnumerateFormLinks().Where(l => l.FormKey.ModKey == plugin.ModKey && !ids.Contains(l.FormKey)))
            {
                Check(false, $"{Describe(record)} : lié à {link.FormKey}, absent du plugin");
            }
        }

        var references = records.OfType<IPlacedObjectGetter>().ToDictionary(r => r.FormKey.ID);
        for (var i = 0; i < TrophyCatalog.All.Count; i++)
        {
            var trophy = TrophyCatalog.All[i];
            CheckHidden(references.GetValueOrDefault(FormIds.GlassReference(i)), $"{trophy.Name} : verre");
            if (trophy.HasCopy)
            {
                CheckHidden(references.GetValueOrDefault(FormIds.CopyReference(i)), $"{trophy.Name} : copie");
            }

            if (trophy.CanBeTakenBack)
            {
                CheckHidden(references.GetValueOrDefault(FormIds.LoanReference(i)), $"{trophy.Name} : copie à prendre");
                CheckHidden(references.GetValueOrDefault(FormIds.SlotReference(i)), $"{trophy.Name} : place vide");
            }
        }

        foreach (var (owner, script) in Scripts(records).Where(s => s.Script.Name != SkyUi.PlayerAliasScript))
        {
            if (!sources.TryGetValue(script.Name, out var source))
            {
                Check(false, $"{owner} : script {script.Name} sans source");
                continue;
            }

            var filled = script.Properties.Select(p => p.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var unknown in filled.Except(source.Properties, StringComparer.OrdinalIgnoreCase))
            {
                Check(false, $"{owner} : {script.Name} ne déclare pas {unknown}");
            }

            foreach (var empty in source.Properties.Except(filled, StringComparer.OrdinalIgnoreCase).Except(Optional, StringComparer.OrdinalIgnoreCase))
            {
                Check(false, $"{owner} : {script.Name}.{empty} n'est pas rempli");
            }
        }

        return problems;

        void CheckHidden(IPlacedObjectGetter? reference, string what)
        {
            Check(reference is not null, $"{what} absent");
            Check(reference is null || (reference.MajorRecordFlagsRaw & (Persistent | InitiallyDisabled)) == (Persistent | InitiallyDisabled), $"{what} : doit être persistant et désactivé au départ");
        }
    }

    private static IEnumerable<(string Owner, IScriptEntryGetter Script)> Scripts(IEnumerable<IMajorRecordGetter> records)
    {
        foreach (var record in records)
        {
            var scripts = record switch
            {
                IQuestGetter { VirtualMachineAdapter: { } quest } => quest.Scripts.Concat(quest.Aliases.SelectMany(a => a.Scripts)),
                IPlacedObjectGetter { VirtualMachineAdapter: { } reference } => reference.Scripts,
                _ => [],
            };
            foreach (var script in scripts)
            {
                yield return (Describe(record), script);
            }
        }
    }

    private static string Describe(IMajorRecordGetter record) => $"{record.EditorID ?? record.Registration.Name} [{record.FormKey.IDString()}]";
}
