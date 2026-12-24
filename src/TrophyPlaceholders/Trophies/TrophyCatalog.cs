namespace TrophyPlaceholders.Trophies;

/// <summary>
/// Everything the Guild can show in the Cistern. The place of a trophy in <see cref="All"/> gives its FormIDs
/// (<see cref="Plugins.FormIds"/>), which saves keep: add at the end, never reorder.
/// </summary>
internal static class TrophyCatalog
{
    public static readonly IReadOnlyList<Trophy> All =
    [
        Stolen("Queen Bee Statue", "BeeStatue", 0x0E8EF8, 20, 0x02154E, "Loud and Clear",
            "Brynjolf sends you to Goldenglow Estate, on the lake near Riften. The master of the house keeps it upstairs, beside his bed."),
        Stolen("Honningbrew Decanter", "Decanter", 0x0E8EF9, 30, 0x02154F, "Dampened Spirits",
            "The job is at Honningbrew Meadery, near Whiterun. While you are there, visit the private rooms: it stands next to a strong box."),
        Stolen("East Empire Shipping Map", "ShippingMap", 0x0E8EFA, 40, 0x021550, "Scoundrel's Folly",
            "Your mark leads you to the East Empire Company Warehouse, in Solitude. Look for a hut up on the scaffolds, and for a table covered with gold."),
        Stolen("Model Ship", "ModelShip", 0x0E8EFB, 50, 0x021551, "Speaking With Silence",
            "It waits in the catacombs of Snow Veil Sanctum, on a pedestal, in the middle of a lot of oil. Think before you lift it."),
        Stolen("Dwemer Puzzle Cube", "PuzzleCube", 0x0E8EFC, 60, 0x021552, "Hard Answers",
            "A scholar of Markarth studies the Dwemer in the laboratory next to his museum. Look at his tables."),
        Stolen("Bust of the Gray Fox", "GrayFox", 0x0E8EFD, 70, 0x021553, "The Pursuit",
            "You will search Riftweald Manor, in Riften, down to its last room. It stands on the table that holds the plans you came for."),
        Stolen("Left Eye of the Falmer", "FalmerEye", 0x0E8EFE, 80, 0x021554, "Blindsighted",
            "The thief you hunt in Irkngthand carries it. Search the body before you leave: there is no coming back.") with
        {
            // Three spheres one inside the other: seen through each other, they would hide what is behind.
            WithoutShapes = ["MidCore01", "OuterSheen02"],
        },
        Gift("Jeweled Candlestick", "Candlestick", 0x0E8EFF, 10, "First", 5),
        Gift("Ornate Drinking Horn", "DrinkingHorn", 0x0E8F00, 20, "Second", 15),
        Gift("Golden Ship Model", "GoldenShip", 0x0E8F05, 30, "Third", 25),
        Gift("Golden Urn", "GoldenUrn", 0x0E8F03, 40, "Fourth", 35),
        Gift("Jeweled Goblet", "Goblet", 0x0E8F02, 50, "Fifth", 45),
        Gift("Jeweled Pitcher", "Pitcher", 0x0E8F04, 60, "Sixth", 55) with { IsForgotten = true },
        Gift("Jeweled Flagon", "Flagon", 0x0E8F01, 70, "Last", 75),
        new("Barenziah's Crown", "Crown", 0x06D625, TrophySource.Crown, 200, 50,
            "Barenziah's Crown\n\nQuest: No Stone Unturned\n\nTwenty-four stones were taken from it and scattered all over Skyrim. Show the first one you find to Vex. Once you have them all, she knows where to look for the crown.\n\nStones found so far: %.0f")
        {
            Quest = (0x09DD77, "No Stone Unturned"),

            // The stand is in the room from the start.
            WithoutShapes = [":1"],
        },
    ];

    private static Trophy Stolen(string name, string mesh, uint original, int foundStage, uint quest, string questName, string hint) =>
        new(name, mesh, original, TrophySource.Larceny, foundStage + 5, foundStage, $"{name}\n\nQuest: {questName}\n\n{hint}")
        {
            Quest = (quest, questName),
        };

    private static Trophy Gift(string name, string mesh, uint original, int stage, string rank, int jobs) =>
        new(name, mesh, original, TrophySource.OddJobs, stage, 0,
            $"{name}\n\n{rank} gift for your odd jobs\n\nDelvin Mallory and Vex always have work for you in the Ragged Flagon. This gift usually comes after {jobs} jobs.\n\nJobs done so far: %.0f");
}
