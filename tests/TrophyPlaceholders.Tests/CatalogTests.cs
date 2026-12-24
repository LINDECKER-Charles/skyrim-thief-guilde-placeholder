using TrophyPlaceholders.Plugins;
using TrophyPlaceholders.Trophies;

namespace TrophyPlaceholders.Tests;

public class CatalogTests
{
    private static readonly IReadOnlyList<Trophy> All = TrophyCatalog.All;

    [Fact]
    public void Everything_the_guild_shows_is_there_once()
    {
        Assert.Equal(7, All.Count(t => t.Source == TrophySource.Larceny));
        Assert.Equal(7, All.Count(t => t.Source == TrophySource.OddJobs));
        Assert.Single(All, t => t.Source == TrophySource.Crown);
        Assert.Distinct(All.Select(t => t.Original));
        Assert.Distinct(All.Select(t => t.Mesh), StringComparer.OrdinalIgnoreCase);
        Assert.Distinct(All.Select(t => (t.Source, t.EarnedStage)));
    }

    /// <summary>A saved game keeps the FormIDs, which follow the order of the catalogue.</summary>
    [Fact]
    public void The_order_never_changes() => Assert.Equal(
        ["BeeStatue", "Decanter", "ShippingMap", "ModelShip", "PuzzleCube", "GrayFox", "FalmerEye", "Candlestick", "DrinkingHorn", "GoldenShip", "GoldenUrn", "Goblet", "Pitcher", "Flagon", "Crown"],
        All.Take(15).Select(t => t.Mesh));

    [Fact]
    public void Each_hint_starts_with_the_name_and_asks_for_the_progress_only_where_there_is_one() => Assert.All(All, t =>
    {
        Assert.StartsWith(t.Name + "\n\n", t.Hint, StringComparison.Ordinal);
        Assert.Equal(t.Source != TrophySource.Larceny, t.Hint.Contains("%.0f", StringComparison.Ordinal));
        Assert.Equal(t.Hint.Count(c => c == '%'), t.Source == TrophySource.Larceny ? 0 : 1);
    });

    [Fact]
    public void Form_ids_are_unique_and_in_the_light_range()
    {
        var ids = Enumerable.Range(0, FormIds.MostTrophies)
            .SelectMany(i => new[]
            {
                FormIds.GlassBase(i), FormIds.GlassReference(i), FormIds.CopyBase(i), FormIds.CopyReference(i), FormIds.Hint(i),
                FormIds.LoanBase(i), FormIds.LoanReference(i), FormIds.SlotBase(i), FormIds.SlotReference(i),
            })
            .Concat([FormIds.Shelf, FormIds.LockTrophies, FormIds.Room, FormIds.Watcher, FormIds.KeptMessage, FormIds.LarcenyFoundMessage, FormIds.CrownFoundMessage,
                FormIds.ShowHints, FormIds.HintsOffMessage, FormIds.AbsentMessage, FormIds.Menu])
            .ToList();

        Assert.Distinct(ids);
        Assert.All(ids, id => Assert.InRange(id, FormIds.Min, FormIds.Max));
        Assert.True(All.Count <= FormIds.MostTrophies);
        Assert.Throws<ArgumentOutOfRangeException>(() => FormIds.Hint(FormIds.MostTrophies));
    }
}
