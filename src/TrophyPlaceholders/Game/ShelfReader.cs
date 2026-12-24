using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Cache;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using TrophyPlaceholders.Trophies;

namespace TrophyPlaceholders.Game;

/// <summary>Where the base game puts something in the Cistern.</summary>
internal sealed record Spot(Placement Placement, float? Scale);

/// <summary>What the base game knows of a trophy: its place, the form that stands there, its model, its bounds.</summary>
internal sealed record VanillaTrophy(Trophy Trophy, Spot Spot, FormKey Item, string Model, ObjectBounds Bounds);

/// <summary>Reads the shelves in Skyrim.esm, and checks what the scripts rely on.</summary>
internal static class ShelfReader
{
    private const int Persistent = 0x400, InitiallyDisabled = 0x800;

    public static IReadOnlyList<VanillaTrophy> ReadTrophies(ILinkCache<ISkyrimMod, ISkyrimModGetter> cache) =>
        [.. TrophyCatalog.All.Select(t => ReadTrophy(cache, t))];

    /// <summary>The marker our objects are moved to: it must be found, and enabled, whatever the state of the quests.</summary>
    public static Spot ReadAnchor(ILinkCache<ISkyrimMod, ISkyrimModGetter> cache)
    {
        var anchor = InCistern(cache, Vanilla.ShelfAnchor);
        Require((anchor.MajorRecordFlagsRaw & Persistent) != 0, "le repère des étagères devait être persistant");
        Require((anchor.MajorRecordFlagsRaw & InitiallyDisabled) == 0 && anchor.EnableParent is null, "le repère des étagères devait être toujours activé");
        return SpotOf(anchor);
    }

    public static FormKey QuestOf(TrophySource source) => source switch
    {
        TrophySource.Larceny => Vanilla.LarcenyQuest,
        TrophySource.OddJobs => Vanilla.OddJobsQuest,
        TrophySource.Crown => Vanilla.CrownQuest,
        _ => throw new ArgumentOutOfRangeException(nameof(source)),
    };

    private static VanillaTrophy ReadTrophy(ILinkCache<ISkyrimMod, ISkyrimModGetter> cache, Trophy trophy)
    {
        var original = InCistern(cache, Vanilla.Form(trophy.Original));
        Require((original.MajorRecordFlagsRaw & Persistent) != 0 == !trophy.IsForgotten, $"{trophy.Name} : l'original devait être {(trophy.IsForgotten ? "temporaire" : "persistant")}");
        Require((original.MajorRecordFlagsRaw & InitiallyDisabled) != 0, $"{trophy.Name} : l'original devait être désactivé au départ");

        var stages = cache.Resolve<IQuestGetter>(QuestOf(trophy.Source)).Stages.Select(s => (int)s.Index).ToHashSet();
        Require(stages.Contains(trophy.EarnedStage), $"{trophy.Name} : étape {trophy.EarnedStage} absente de sa quête");
        Require(trophy.FoundStage == 0 || stages.Contains(trophy.FoundStage), $"{trophy.Name} : étape {trophy.FoundStage} absente de sa quête");
        if (trophy.Quest is { } quest)
        {
            var name = cache.Resolve<IQuestGetter>(Vanilla.Form(quest.Form)).Name?.String;
            Require(name == quest.Name, $"{trophy.Name} : la quête s'appelle « {name} », pas « {quest.Name} »");
            Require(trophy.Hint.Contains($"Quest: {quest.Name}\n", StringComparison.Ordinal), $"{trophy.Name} : l'indice ne nomme pas sa quête");
        }

        var item = cache.Resolve<ISkyrimMajorRecordGetter>(original.Base.FormKey);
        var (gameName, model, bounds, takeable) = item switch
        {
            IMiscItemGetter misc => (misc.Name?.String, misc.Model, misc.ObjectBounds, true),
            IActivatorGetter activator => (activator.Name?.String, activator.Model, activator.ObjectBounds, false),
            _ => throw new BuildException($"{trophy.Name} : {item.Registration.Name} inattendu sur l'étagère."),
        };
        // The game forgets the apostrophe of "Barenziahs Crown".
        Require(gameName == trophy.Name || gameName == trophy.Name.Replace("'", string.Empty), $"{trophy.Name} : le jeu l'appelle « {gameName} »");
        Require(takeable == trophy.CanBeTakenBack, $"{trophy.Name} : le jeu {(takeable ? "permet" : "ne permet pas")} de le reprendre");
        return new(trophy, SpotOf(original), item.FormKey, model!.File.GivenPath, bounds.DeepCopy());
    }

    private static IPlacedObjectGetter InCistern(ILinkCache<ISkyrimMod, ISkyrimModGetter> cache, FormKey key)
    {
        var context = cache.ResolveContext<IPlacedObject, IPlacedObjectGetter>(key);
        Require((context.Parent?.Record as IMajorRecordGetter)?.FormKey == Vanilla.Cistern, $"{key} devait être dans la Citerne");
        return context.Record;
    }

    private static Spot SpotOf(IPlacedObjectGetter reference) => new(reference.Placement!.DeepCopy(), reference.Scale);

    private static void Require(bool condition, string problem)
    {
        if (!condition)
        {
            throw new BuildException($"Skyrim.esm inattendu : {problem}.");
        }
    }
}
