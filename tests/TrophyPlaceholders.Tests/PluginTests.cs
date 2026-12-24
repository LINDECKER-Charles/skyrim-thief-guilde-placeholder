using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using TrophyPlaceholders.Game;
using TrophyPlaceholders.Papyrus;
using TrophyPlaceholders.Plugins;
using TrophyPlaceholders.Trophies;
using TrophyPlaceholders.Verification;

namespace TrophyPlaceholders.Tests;

public class PluginTests
{
    private static readonly Workspace Repo = Workspace.Locate();
    private static readonly IReadOnlyDictionary<string, ScriptSource> Sources =
        ScriptCompiler.Sources(Repo).Select(ScriptSource.Read).ToDictionary(s => s.Name, StringComparer.OrdinalIgnoreCase);

    private static SkyrimMod Build() => PluginBuilder.Build(
        [.. TrophyCatalog.All.Select((t, i) => new VanillaTrophy(t, SpotAt(i), Vanilla.Form(ItemOf(i)), $@"Clutter\{t.Mesh}.nif", new ObjectBounds()))],
        SpotAt(100));

    private static uint ItemOf(int trophy) => 0x0F0000 + (uint)trophy;

    private static Spot SpotAt(float x) => new(new Placement { Position = new P3Float(x, 0, 0) }, null);

    [Fact]
    public void A_built_plugin_keeps_its_contract() => Assert.Empty(PluginVerifier.Verify(Build(), Sources));

    /// <summary>The one of the repository, which the release ships.</summary>
    [Fact]
    public void The_committed_plugin_keeps_its_contract()
    {
        using var plugin = SkyrimMod.CreateFromBinaryOverlay(new ModPath(Repo.PluginPath), SkyrimRelease.SkyrimSE);

        Assert.Empty(PluginVerifier.Verify(plugin, Sources));
    }

    [Fact]
    public void The_committed_scripts_come_from_the_current_sources() => Assert.All(ScriptCompiler.Sources(Repo), source =>
    {
        Assert.True(File.Exists(ScriptCompiler.PexPath(Repo, source)));
        Assert.Equal(File.ReadLines(source), File.ReadLines(Path.Combine(Repo.ScriptSourcesDirectory, Path.GetFileName(source))));
    });

    [Fact]
    public void Our_objects_stand_where_the_game_puts_the_originals()
    {
        var references = Build().EnumerateMajorRecords<IPlacedObjectGetter>().ToDictionary(r => r.FormKey.ID);

        for (var i = 0; i < TrophyCatalog.All.Count; i++)
        {
            Assert.Equal(i, references[FormIds.GlassReference(i)].Placement!.Position.X);
            Assert.Equal(TrophyCatalog.All[i].HasCopy, references.TryGetValue(FormIds.CopyReference(i), out var copy));
            Assert.True(copy is null || copy.Placement!.Position.X == i);
            foreach (var id in new[] { FormIds.LoanReference(i), FormIds.SlotReference(i) })
            {
                Assert.Equal(TrophyCatalog.All[i].CanBeTakenBack, references.TryGetValue(id, out var loan));
                Assert.True(loan is null || loan.Placement!.Position.X == i);
            }
        }
    }

    /// <summary>What the player gets, and gives back, is the item that stands on this very shelf.</summary>
    [Fact]
    public void A_trophy_is_lent_as_the_item_of_the_game()
    {
        var references = Build().EnumerateMajorRecords<IPlacedObjectGetter>().ToDictionary(r => r.FormKey.ID);

        for (var i = 0; i < TrophyCatalog.All.Count; i++)
        {
            if (TrophyCatalog.All[i].CanBeTakenBack)
            {
                var script = Assert.Single(references[FormIds.LoanReference(i)].VirtualMachineAdapter!.Scripts);
                Assert.Equal(Vanilla.Form(ItemOf(i)), script.Properties.OfType<IScriptObjectPropertyGetter>().Single(p => p.Name == "Item").Object.FormKey);
            }
        }
    }

    /// <summary>An older save may leave a new property empty: the scripts then look for the record by its number.</summary>
    [Fact]
    public void The_scripts_name_our_records_by_their_real_numbers()
    {
        string Script(string name) => File.ReadAllText(Path.Combine(Repo.PapyrusSourceDirectory, name + ".psc"));
        var placeholder = Script("TGTP_Placeholder");

        Assert.Contains($"\"{Workspace.PluginFileName}\"", Script("TGTP_Room"), StringComparison.Ordinal);
        Assert.Contains($"Menu = TGTP_Room.Ours(0x{FormIds.Menu:X3}) as Quest", Script("TGTP_Shelf"), StringComparison.Ordinal);
        Assert.Contains($"ShowHints = TGTP_Room.Ours(0x{FormIds.ShowHints:X3})", placeholder, StringComparison.Ordinal);
        Assert.Contains($"HintsOff = TGTP_Room.Ours(0x{FormIds.HintsOffMessage:X3})", placeholder, StringComparison.Ordinal);
        Assert.Contains($"Loan = TGTP_Room.Ours(0x{FormIds.LoanReference(0):X3} + aiIndex)", placeholder, StringComparison.Ordinal);
        Assert.Contains($"Slot = TGTP_Room.Ours(0x{FormIds.SlotReference(0):X3} + aiIndex)", placeholder, StringComparison.Ordinal);
        Assert.All(TrophyCatalog.All, t => Assert.Equal(t.CanBeTakenBack, t.HasCopy && t.FoundStage != 0));
    }

    /// <summary>Hints shown and shelves locked, unless the player says otherwise.</summary>
    [Fact]
    public void Both_settings_are_on_by_default() =>
        Assert.All(Build().Globals, global => Assert.True(global is IGlobalShortGetter { Data: 1 }, global.EditorID));

    [Fact]
    public void Both_quests_start_in_a_save_already_in_progress() =>
        Assert.Equal([0x00, 0x08, 0x00, 0x01, 0x0A, 0x08, 0x00, 0x01], PluginBuilder.Sequence(Build()));

    [Fact]
    public void An_edit_of_the_game_is_reported()
    {
        var plugin = Build();
        plugin.Activators.Add(new Mutagen.Bethesda.Skyrim.Activator(Vanilla.Form(0x0905DF), SkyrimRelease.SkyrimSE) { EditorID = "TGTP_Edit" });

        Assert.Contains(PluginVerifier.Verify(plugin, Sources), p => p.Contains("modifie un record du jeu", StringComparison.Ordinal));
    }

    [Fact]
    public void A_link_to_nothing_is_reported()
    {
        var plugin = Build();
        plugin.Messages.Remove(new FormKey(PluginBuilder.Key, FormIds.KeptMessage));

        Assert.Contains(PluginVerifier.Verify(plugin, Sources), p => p.Contains("absent du plugin", StringComparison.Ordinal));
    }

    [Fact]
    public void A_property_that_a_script_lost_or_gained_is_reported()
    {
        var sources = Sources.ToDictionary(StringComparer.OrdinalIgnoreCase);
        sources["TGTP_Watcher"] = new("TGTP_Watcher", new HashSet<string> { "Other" });

        var problems = PluginVerifier.Verify(Build(), sources);

        Assert.Contains(problems, p => p.Contains("ne déclare pas Shelf", StringComparison.Ordinal));
        Assert.Contains(problems, p => p.Contains("TGTP_Watcher.Other n'est pas rempli", StringComparison.Ordinal));
    }

    [Fact]
    public void Only_auto_properties_count()
    {
        var source = ScriptSource.Parse("ScriptName A Extends Quest\nInt[] Property One Auto\nFloat Property Two = 1.0 Auto\nFloat Property Three = 5.0 AutoReadOnly\nInt Four\n");

        Assert.Equal("A", source.Name);
        Assert.Equal(["One", "Two"], source.Properties.Order());
    }
}
