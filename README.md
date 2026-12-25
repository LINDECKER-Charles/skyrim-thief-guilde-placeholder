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
- **Or change the rules.** A menu page hides the hints, or lets you take the trophies and put them back.

No SKSE needed, no new quest in your journal. The plugin is light (ESL) and edits no record of the game.

![The shelves at the start, with 15 glass casts](docs/images/shelves-missing.jpg)

| Examining a cast | A few jobs later |
|---|---|
| ![The message of a cast: quest and hint](docs/images/hint.jpg) | ![Some trophies in place, the others in glass](docs/images/shelves-progress.jpg) |

Every hint, shelf by shelf:

| Left shelf | Right shelf | Bust and crown |
|---|---|---|
| ![The left shelf and its seven hints](docs/images/left-shelf.jpg) | ![The right shelf and its six hints](docs/images/right-shelf.jpg) | ![The bust, the crown and their hints](docs/images/bust-and-crown.jpg) |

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
requirement is Skyrim Special Edition, 1.5.97 or later.
[SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604) adds the settings page, and is optional.
The place of the mod in the load order does not matter.

MO2 and Vortex open a small installer with the banner of the mod and a single *Thanks* option, ticked and locked: there is
nothing to choose, just confirm.

You can add it to a save in progress: trophies that you have already earned are shown at once. If you took an item back
from its shelf before, the shelf is filled again.

## Settings

With [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604), open *Mod Configuration*, *Thieves Guild
Trophies*. Without it, type the command in the console. The choice is kept in your save.

| Setting | Default | Console |
|---|---|---|
| **Show the hints.** Off, a placeholder only tells that the Guild does not have the trophy yet. | On | `set TGTP_ShowHints to 0` (or `1`) |
| **Allow taking trophies back.** On, the seven items given to Delvin Mallory can be taken from their shelf. | Off | `set TGTP_LockTrophies to 0` (or `1`) |

![The settings page: hints on, taking trophies back off](docs/images/menu.jpg)

A trophy that you take leaves its glass on the shelf. Activate that glass with the item in your bag to put it back,
even once the setting is off again. The gifts for the odd jobs and the crown never leave, as in the base game.

Some mods look for the items of the base game themselves: the museum of
[Legacy of the Dragonborn](https://www.nexusmods.com/skyrimspecialedition/mods/11802), for example, collects them from
these shelves. `set TGTP_LockTrophies to 2` brings those very items back a few seconds later.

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

Go to the Cistern, type `set TGTP_LockTrophies to 2`, wait about ten seconds so that the items of the game come back,
leave the Cistern and save. Then remove the mod. A trophy that you carry stays in your bag.

## Building it yourself

The plugin and the meshes are made by a C# tool from your own copy of the game: see
[CONTRIBUTING](.github/CONTRIBUTING.md). The repository holds no game file.

## License

[GPL-3.0-or-later](LICENSE) for the plugin, the scripts and the tool. The glass meshes of the release derive from those
of Skyrim, which belong to Bethesda Softworks.
