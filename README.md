![Thieves Guild Trophy Placeholders](docs/images/banner.jpg)

# Thieves Guild Trophy Placeholders

**English** | [Français](README.fr.md)

[![CI](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/ci.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/ci.yml)
[![CodeQL](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/codeql.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/codeql.yml)
[![License: GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

A small mod for Skyrim Special Edition. The shelves of the Thieves Guild, in the Cistern, show every trophy you can
still bring back, as a see-through glass cast of the object.

- **See what is missing.** 15 glass placeholders stand where the trophies will go. Each one leaves when its trophy
  arrives.
- **Know where to look.** Examine a placeholder: it names the quest and gives a small hint, without telling the story.
- **Keep the shelves full.** An item given to Delvin Mallory stays on display. You cannot take it back to sell it again.

No SKSE, no menu, no new quest in your journal. The plugin is light (ESL) and edits no record of the game.

![The shelves at the start, with 15 glass casts](docs/images/shelves-missing.jpg)

| Examining a cast | A few jobs later |
|---|---|
| ![The message of a cast: quest and hint](docs/images/hint.jpg) | ![Some trophies in place, the others in glass](docs/images/shelves-progress.jpg) |

*Renders made in Blender from the files of the game, not in-game screenshots
([credits](docs/images/CREDITS.md)).*

## The 15 trophies

| Trophies | How they are earned | What the hint says |
|---|---|---|
| Queen Bee Statue, Honningbrew Decanter, East Empire Shipping Map, Model Ship, Dwemer Puzzle Cube, Bust of the Gray Fox, Left Eye of the Falmer | Found during the quests of the Guild, then given to Delvin Mallory | The quest and the place. Once you carry the item, it sends you to Delvin. |
| Jeweled Candlestick, Ornate Drinking Horn, Golden Ship Model, Golden Urn, Jeweled Goblet, Jeweled Pitcher, Jeweled Flagon | Gifts for the odd jobs of Delvin and Vex | The usual number of jobs, and how many you have done |
| Barenziah's Crown | *No Stone Unturned* | How many stones you have found, and who to talk to |

## Installation

Download the archive from the [releases](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/releases/latest) and install it with your mod manager. Its only
requirement is Skyrim Special Edition, 1.5.97 or later. Its place in the load order does not matter.

You can add it to a save in progress: trophies that you have already earned are shown at once. If you took an item back
from its shelf before, the shelf is filled again.

## Taking the trophies back

Some mods need the real items: the museum of
[Legacy of the Dragonborn](https://www.nexusmods.com/skyrimspecialedition/mods/11802), for example, collects them from
these shelves. Type this in the console, and the rule of the base game is back a few seconds later:

```
set TGTP_LockTrophies to 0
```

`set TGTP_LockTrophies to 1` locks the shelves again. The choice is kept in your save.

## Compatibility

- **Overhauls of the Cistern:** the plugin does not touch the cell, so their light, music and furniture stay. If one
  moves the trophies, the placeholders follow.
- **Mesh and texture replacers:** a trophy given to the Guild uses your replacer. The glass cast keeps the shape of the
  base game.
- **Mods that change the number of odd jobs:** the placeholders follow the quest, whatever the number. Only the "usually"
  of the hint is the one of the base game.
- **Unofficial Skyrim Special Edition Patch:** works with it and without it. Without it, the Jeweled Pitcher never
  reaches its shelf in the base game; this mod puts it there.

## Uninstalling

Go to the Cistern, type `set TGTP_LockTrophies to 0`, wait about ten seconds so that the items of the game come back,
leave the Cistern and save. Then remove the mod.

## Building it yourself

The plugin and the meshes are made by a C# tool from your own copy of the game: see
[CONTRIBUTING](.github/CONTRIBUTING.md). The repository holds no game file.

## License

[GPL-3.0-or-later](LICENSE) for the plugin, the scripts and the tool. The glass meshes of the release derive from those
of Skyrim, which belong to Bethesda Softworks.
