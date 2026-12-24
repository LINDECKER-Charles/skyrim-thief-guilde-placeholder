namespace TrophyPlaceholders.Plugins;

/// <summary>Object IDs of our records. Saves refer to them: once released, an ID never changes meaning.</summary>
internal static class FormIds
{
    /// <summary>Range of a light plugin that every version of the game reads.</summary>
    public const uint Min = 0x800, Max = 0xFFF;

    public const uint Shelf = 0x800;
    public const uint LockTrophies = 0x801;
    public const uint Room = 0x802;
    public const uint Watcher = 0x803;
    public const uint KeptMessage = 0x804;
    public const uint LarcenyFoundMessage = 0x805;
    public const uint CrownFoundMessage = 0x806;
    public const uint ShowHints = 0x807;
    public const uint HintsOffMessage = 0x808;
    public const uint AbsentMessage = 0x809;
    public const uint Menu = 0x80A;

    /// <summary>Trophies the ranges below have room for.</summary>
    public const int MostTrophies = 0x20;

    public static uint GlassBase(int trophy) => At(0x820, trophy);

    public static uint GlassReference(int trophy) => At(0x840, trophy);

    public static uint CopyBase(int trophy) => At(0x860, trophy);

    public static uint CopyReference(int trophy) => At(0x880, trophy);

    public static uint Hint(int trophy) => At(0x8A0, trophy);

    public static uint LoanBase(int trophy) => At(0x8C0, trophy);

    public static uint LoanReference(int trophy) => At(0x8E0, trophy);

    public static uint SlotBase(int trophy) => At(0x900, trophy);

    public static uint SlotReference(int trophy) => At(0x920, trophy);

    private static uint At(uint start, int trophy)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(trophy);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(trophy, MostTrophies);
        return start + (uint)trophy;
    }
}
