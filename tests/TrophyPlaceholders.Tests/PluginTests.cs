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
        [.. TrophyCatalog.All.Select((t, i) => new VanillaTrophy(t, SpotAt(i), $@"Clutter\{t.Mesh}.nif", new ObjectBounds()))],
        SpotAt(100));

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
        }
    }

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
