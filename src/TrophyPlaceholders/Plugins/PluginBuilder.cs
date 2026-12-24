using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Binary.Parameters;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Noggog;
using TrophyPlaceholders.Game;
using TrophyPlaceholders.Trophies;
using static TrophyPlaceholders.Plugins.ScriptProperties;

namespace TrophyPlaceholders.Plugins;

/// <summary>
/// Makes the plugin: new records only. Our objects stand in a room of our own, at the coordinates they have in the
/// Cistern, and TGTP_Shelf moves them there in game. Placing them in the Cistern itself would take an override of its
/// cell record, and undo the light and the music another mod gives it.
/// </summary>
internal static class PluginBuilder
{
    /// <summary>Every version of the game reads it. Our FormIDs do not need the longer range of 1.71.</summary>
    public const float HeaderVersion = 1.70f;

    public const string Description = "Glass placeholders for the trophies of the Thieves Guild, with hints. Trophies given to the Guild stay on their shelves.";

    private const string Examine = "Examine", Take = "Take", PutBack = "Put back";
    private const int Persistent = 0x400, InitiallyDisabled = 0x800, DoNotSettle = 0x2000_0000;

    /// <summary>Mutagen gives no name to the second flag. The Creation Kit sets it on the quests of the game that start by themselves.</summary>
    private const Quest.Flag StartsWithTheGame = Quest.Flag.StartGameEnabled | (Quest.Flag)0x10;

    public static readonly ModKey Key = new(Workspace.PluginName, ModType.Plugin);

    public static SkyrimMod Build(IReadOnlyList<VanillaTrophy> trophies, Spot anchor)
    {
        var plugin = new SkyrimMod(Key, SkyrimRelease.SkyrimSE, HeaderVersion);
        plugin.ModHeader.Flags |= SkyrimModHeader.HeaderFlag.Small;
        plugin.ModHeader.Description = Description;
        plugin.ModHeader.MasterReferences.Add(new MasterReference { Master = Vanilla.Skyrim });

        plugin.Globals.Add(new GlobalShort(Form(FormIds.LockTrophies), SkyrimRelease.SkyrimSE) { EditorID = "TGTP_LockTrophies", Data = 1 });
        plugin.Globals.Add(new GlobalShort(Form(FormIds.ShowHints), SkyrimRelease.SkyrimSE) { EditorID = "TGTP_ShowHints", Data = 1 });
        AddMessage(plugin, FormIds.KeptMessage, "TGTP_KeptMessage", "This one belongs to the Guild now. It stays on its shelf.", isBox: false);
        AddMessage(plugin, FormIds.LarcenyFoundMessage, "TGTP_LarcenyFoundMessage", "You have already found this one.\n\nShow it to Delvin Mallory, in the Ragged Flagon. He pays for it, and it gets its place here.", isBox: true);
        AddMessage(plugin, FormIds.CrownFoundMessage, "TGTP_CrownFoundMessage", "You have already found the crown.\n\nTake it to Vex, in the Ragged Flagon. She will put it back together.", isBox: true);
        AddMessage(plugin, FormIds.HintsOffMessage, "TGTP_HintsOffMessage", "The Guild does not have this one yet.", isBox: false);
        AddMessage(plugin, FormIds.AbsentMessage, "TGTP_AbsentMessage", "You do not have it with you.", isBox: false);

        var room = AddRoom(plugin);
        room.Persistent.Add(Reference(FormIds.Watcher, "TGTP_WatcherRef", Vanilla.XMarker, anchor, 0, Script("TGTP_Watcher", Object("Shelf", Form(FormIds.Shelf)))));
        for (var i = 0; i < trophies.Count; i++)
        {
            AddTrophy(plugin, room, trophies[i], i);
        }

        AddShelf(plugin, trophies.Count);
        AddMenu(plugin);
        return plugin;
    }

    private static void AddTrophy(SkyrimMod plugin, Cell room, VanillaTrophy vanilla, int index)
    {
        var trophy = vanilla.Trophy;
        AddMessage(plugin, FormIds.Hint(index), $"TGTP_{trophy.Mesh}Hint", trophy.Hint, isBox: true);

        var glass = AddActivator(plugin, FormIds.GlassBase(index), $"TGTP_{trophy.Mesh}Glass", $"{trophy.Name} (missing)", Examine, Workspace.GlassModel(trophy), vanilla.Bounds);
        room.Persistent.Add(Reference(FormIds.GlassReference(index), $"TGTP_{trophy.Mesh}GlassRef", glass, vanilla.Spot, InitiallyDisabled, Script(
            "TGTP_Placeholder",
            Object("Original", Vanilla.Form(trophy.Original)),
            trophy.HasCopy ? Object("Trophy", Form(FormIds.CopyReference(index))) : null,
            trophy.CanBeTakenBack ? Object("Loan", Form(FormIds.LoanReference(index))) : null,
            trophy.CanBeTakenBack ? Object("Slot", Form(FormIds.SlotReference(index))) : null,
            trophy.CanBeTakenBack ? Object("Item", vanilla.Item) : null,
            Object("Source", ShelfReader.QuestOf(trophy.Source)),
            Int("EarnedStage", trophy.EarnedStage),
            Int("FoundStage", trophy.FoundStage),
            Object("Hint", Form(FormIds.Hint(index))),
            FoundMessage(trophy.Source) is { } found ? Object("FoundHint", found) : null,
            Progress(trophy.Source) is { } progress ? Object("Progress", progress) : null,
            Object("ShowHints", Form(FormIds.ShowHints)),
            Object("HintsOff", Form(FormIds.HintsOffMessage)))));

        if (trophy.HasCopy)
        {
            // The model of the item itself: a replacer the player installed shows here too.
            var copy = AddActivator(plugin, FormIds.CopyBase(index), $"TGTP_{trophy.Mesh}Copy", trophy.Name, Examine, vanilla.Model, vanilla.Bounds);
            room.Persistent.Add(Reference(FormIds.CopyReference(index), $"TGTP_{trophy.Mesh}CopyRef", copy, vanilla.Spot, InitiallyDisabled | DoNotSettle,
                Script("TGTP_Trophy", Object("KeptMessage", Form(FormIds.KeptMessage)))));
        }

        if (trophy.CanBeTakenBack)
        {
            AddLoan(plugin, room, vanilla, index);
        }
    }

    /// <summary>The trophy that the player may take, and the glass that keeps its place until it comes back.</summary>
    private static void AddLoan(SkyrimMod plugin, Cell room, VanillaTrophy vanilla, int index)
    {
        var trophy = vanilla.Trophy;
        var placeholder = Object("Placeholder", Form(FormIds.GlassReference(index)));

        var loan = AddActivator(plugin, FormIds.LoanBase(index), $"TGTP_{trophy.Mesh}Loan", trophy.Name, Take, vanilla.Model, vanilla.Bounds);
        room.Persistent.Add(Reference(FormIds.LoanReference(index), $"TGTP_{trophy.Mesh}LoanRef", loan, vanilla.Spot, InitiallyDisabled | DoNotSettle,
            Script("TGTP_Loan", placeholder)));

        var slot = AddActivator(plugin, FormIds.SlotBase(index), $"TGTP_{trophy.Mesh}Slot", trophy.Name, PutBack, Workspace.GlassModel(trophy), vanilla.Bounds);
        room.Persistent.Add(Reference(FormIds.SlotReference(index), $"TGTP_{trophy.Mesh}SlotRef", slot, vanilla.Spot, InitiallyDisabled,
            Script("TGTP_Slot", placeholder.DeepCopy(), Object("Shelf", Form(FormIds.Shelf)), Object("AbsentMessage", Form(FormIds.AbsentMessage)))));
    }

    private static FormKey? FoundMessage(TrophySource source) => source switch
    {
        TrophySource.Larceny => Form(FormIds.LarcenyFoundMessage),
        TrophySource.Crown => Form(FormIds.CrownFoundMessage),
        _ => null,
    };

    private static FormKey? Progress(TrophySource source) => source switch
    {
        TrophySource.OddJobs => Vanilla.JobsDone,
        TrophySource.Crown => Vanilla.StonesFound,
        _ => null,
    };

    private static void AddShelf(SkyrimMod plugin, int trophies) => AddQuest(
        plugin,
        FormIds.Shelf,
        "TGTP_Shelf",
        Script(
            "TGTP_Shelf",
            Objects("Placeholders", Enumerable.Range(0, trophies).Select(i => Form(FormIds.GlassReference(i)))),
            Object("Watcher", Form(FormIds.Watcher)),
            Object("Anchor", Vanilla.ShelfAnchor),
            Object("LockTrophies", Form(FormIds.LockTrophies)),
            Object("Menu", Form(FormIds.Menu))),
        "TGTP_Player");

    /// <summary>On its own quest: without SkyUI its script does not load, and nothing else must depend on it.</summary>
    private static void AddMenu(SkyrimMod plugin) => AddQuest(
        plugin,
        FormIds.Menu,
        "TGTP_Menu",
        Script(
            "TGTP_Menu",
            Object("ShowHints", Form(FormIds.ShowHints)),
            Object("LockTrophies", Form(FormIds.LockTrophies)),
            Object("Shelf", Form(FormIds.Shelf))),
        SkyUi.PlayerAliasScript);

    /// <summary>A quest that starts with the game, and an alias of the player that hears when a save is loaded.</summary>
    private static void AddQuest(SkyrimMod plugin, uint id, string editorId, ScriptEntry script, string playerScript)
    {
        var quest = new Quest(Form(id), SkyrimRelease.SkyrimSE)
        {
            EditorID = editorId,
            Flags = StartsWithTheGame,
            Type = Quest.TypeEnum.Misc,
            NextAliasID = 1,
        };
        quest.Aliases.Add(new QuestAlias
        {
            ID = 0,
            Name = "Player",
            Type = QuestAlias.TypeEnum.Reference,
            ForcedReference = new FormLinkNullable<IPlacedGetter>(Vanilla.PlayerRef),
        });
        quest.VirtualMachineAdapter = new QuestAdapter
        {
            Scripts = [script],
            Aliases =
            [
                new QuestFragmentAlias
                {
                    Property = new ScriptObjectProperty { Object = quest.ToLink(), Alias = 0, Name = string.Empty },
                    Scripts = [Script(playerScript)],
                },
            ],
        };
        plugin.Quests.Add(quest);
    }

    /// <summary>Interior cells are filed under the last two decimal digits of their ID.</summary>
    private static Cell AddRoom(SkyrimMod plugin)
    {
        var room = new Cell(Form(FormIds.Room), SkyrimRelease.SkyrimSE)
        {
            EditorID = "TGTP_Room",
            Flags = Cell.Flag.IsInteriorCell,
            Lighting = new CellLighting(),
        };
        var subBlock = new CellSubBlock { BlockNumber = (int)(FormIds.Room / 10 % 10), GroupType = GroupTypeEnum.InteriorCellSubBlock };
        subBlock.Cells.Add(room);
        var block = new CellBlock { BlockNumber = (int)(FormIds.Room % 10), GroupType = GroupTypeEnum.InteriorCellBlock };
        block.SubBlocks.Add(subBlock);
        plugin.Cells.Add(block);
        return room;
    }

    private static PlacedObject Reference(uint id, string editorId, FormKey what, Spot spot, int flags, ScriptEntry script) => new(Form(id), SkyrimRelease.SkyrimSE)
    {
        EditorID = editorId,
        Base = new FormLinkNullable<IPlaceableObjectGetter>(what),
        Placement = spot.Placement.DeepCopy(),
        Scale = spot.Scale,
        MajorRecordFlagsRaw = Persistent | flags,
        VirtualMachineAdapter = new VirtualMachineAdapter { Scripts = [script] },
    };

    private static FormKey AddActivator(SkyrimMod plugin, uint id, string editorId, string name, string verb, string model, ObjectBounds bounds)
    {
        plugin.Activators.Add(new Mutagen.Bethesda.Skyrim.Activator(Form(id), SkyrimRelease.SkyrimSE)
        {
            EditorID = editorId,
            Name = name,
            ActivateTextOverride = verb,
            Model = new Model { File = model },
            ObjectBounds = bounds.DeepCopy(),
        });
        return Form(id);
    }

    private static void AddMessage(SkyrimMod plugin, uint id, string editorId, string text, bool isBox) =>
        plugin.Messages.Add(new Message(Form(id), SkyrimRelease.SkyrimSE)
        {
            EditorID = editorId,
            // The messages of the game use no other line break.
            Description = text.ReplaceLineEndings("\r\n"),
            Flags = isBox ? Message.Flag.MessageBox : 0,
            DisplayTime = isBox ? null : 2,
            INAM = new byte[sizeof(uint)],
        });

    private static FormKey Form(uint id) => new(Key, id);

    /// <summary>FormIDs of the quests that start by themselves, as the plugin writes them: our own index comes after the one of our only master.</summary>
    public static byte[] Sequence(ISkyrimModGetter plugin) =>
    [
        .. plugin.Quests.Where(q => q.Flags.HasFlag(Quest.Flag.StartGameEnabled)).Select(q => q.FormKey.ID).Order()
            .SelectMany(id => BitConverter.GetBytes(0x0100_0000 | id)),
    ];

    /// <summary>Written aside under its real name, which Mutagen checks, then moved into place.</summary>
    public static void Write(SkyrimMod plugin, Workspace workspace)
    {
        workspace.Fs.CreateDirectory(workspace.BuildDirectory);
        var staging = Path.Combine(workspace.BuildDirectory, Workspace.PluginFileName);
        plugin.WriteToBinary(staging, new BinaryWriteParameters
        {
            MastersListContent = MastersListContentOption.NoCheck,
            MastersListOrdering = MastersListOrderingOption.NoCheck,
            NextFormID = NextFormIDOption.Iterate,
        });
        workspace.Fs.WriteAllBytes(workspace.PluginPath, File.ReadAllBytes(staging));
        workspace.Fs.DeleteFile(staging);
        workspace.Fs.WriteAllBytes(workspace.SequencePath, Sequence(plugin));
    }
}
