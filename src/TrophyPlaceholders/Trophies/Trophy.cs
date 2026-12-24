namespace TrophyPlaceholders.Trophies;

/// <summary>Quest of the base game whose stages tell what the Guild already has on its shelves.</summary>
internal enum TrophySource
{
    /// <summary>The Litany of Larceny: one item to steal in each quest of the Guild, given to Delvin Mallory.</summary>
    Larceny,

    /// <summary>Gifts for the odd jobs of Delvin Mallory and Vex.</summary>
    OddJobs,

    /// <summary>No Stone Unturned: the crown of Barenziah.</summary>
    Crown,
}

/// <summary>One object of the shelves. Object IDs are those of Skyrim.esm.</summary>
/// <param name="Name">Its name in the game.</param>
/// <param name="Mesh">Name of the glass mesh that the build makes.</param>
/// <param name="Original">Reference that the quest enables on the shelf.</param>
/// <param name="EarnedStage">Stage of the source that enables it.</param>
/// <param name="FoundStage">Stage reached once the player has the object, before giving it. 0: none.</param>
/// <param name="Hint">What the placeholder says. <c>%.0f</c> is the progress of the source.</param>
internal sealed record Trophy(string Name, string Mesh, uint Original, TrophySource Source, int EarnedStage, int FoundStage, string Hint)
{
    /// <summary>Quest that the hint names: its form, and the name it has in the game. Null when there is none to name.</summary>
    public (uint Form, string Name)? Quest { get; init; }

    /// <summary>Shapes of the mesh that stay out of the glass one, by the end of their name.</summary>
    public IReadOnlyList<string> WithoutShapes { get; init; } = [];

    /// <summary>
    /// The base game never shows it: the alias of its quest names another object. The Unofficial Patch repairs that, and
    /// makes the reference persistent, which it is not in Skyrim.esm.
    /// </summary>
    public bool IsForgotten { get; init; }

    /// <summary>In the base game, the player can take the original back from its shelf.</summary>
    public bool CanBeTakenBack => Source == TrophySource.Larceny;

    /// <summary>A copy of ours stands on the shelf in place of the original.</summary>
    public bool HasCopy => CanBeTakenBack || IsForgotten;
}
