using Mutagen.Bethesda.Plugins;

namespace TrophyPlaceholders.Game;

/// <summary>Records of Skyrim.esm that the mod reads or links to. It overrides none of them.</summary>
internal static class Vanilla
{
    public static readonly ModKey Skyrim = new("Skyrim", ModType.Master);

    public static readonly FormKey PlayerRef = Form(0x000014);
    public static readonly FormKey XMarker = Form(0x00003B);

    /// <summary>The Ragged Flagon - Cistern.</summary>
    public static readonly FormKey Cistern = Form(0x016BD0);

    /// <summary>TGLeaderSandboxMarker: persistent, always enabled, a few steps from the shelves.</summary>
    public static readonly FormKey ShelfAnchor = Form(0x106A31);

    public static readonly FormKey LarcenyQuest = Form(0x04C6C2);
    public static readonly FormKey OddJobsQuest = Form(0x103395);
    public static readonly FormKey CrownQuest = Form(0x09DD77);

    /// <summary>TGRMasterTotal: jobs done for Delvin Mallory and Vex.</summary>
    public static readonly FormKey JobsDone = Form(0x103396);

    /// <summary>TGCrownGemsFound: stones of Barenziah found.</summary>
    public static readonly FormKey StonesFound = Form(0x06D53F);

    public static FormKey Form(uint id) => new(Skyrim, id);
}
