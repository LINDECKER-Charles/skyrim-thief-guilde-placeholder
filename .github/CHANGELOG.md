# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.2.1] - 2026-12-25

### Fixed

- The installer names HexAnti as the author of the mod. The installed files are unchanged.

## [1.2.0] - 2026-12-25

### Added

- An installer for MO2 and Vortex: the banner of the mod and a single "Thanks" option, ticked and locked. The installed
  files are unchanged.

## [1.1.0] - 2026-12-24

### Added

- A page in the menu of SkyUI, with two settings. SkyUI is optional: without it, the console sets the same two globals.
- *Show the hints* (`TGTP_ShowHints`, on by default). Off, a placeholder only tells that the Guild does not have the
  trophy yet.
- *Allow taking trophies back* (`TGTP_LockTrophies` at 0, off by default). A trophy taken leaves its glass on the shelf:
  activate it with the item in your bag to put it back.

### Changed

- `set TGTP_LockTrophies to 0` lets you take the seven items given to Delvin Mallory, then put them back. The items of
  the base game themselves come back with `set TGTP_LockTrophies to 2`, which is also the way to uninstall the mod.
- The quest of the mod carries the same start flags as the quests of the game that start by themselves.

## [1.0.1] - 2026-12-24

### Changed

- The placeholders are clear glass, more see-through and without the colours of the trophy: gold and jewels showed
  through, and some placeholders passed for the real item.

## [1.0.0] - 2026-12-24

### Added

- Glass placeholders on the shelves of the Cistern for the 15 trophies of the Thieves Guild: the 7 items of the Litany
  of Larceny, the 7 gifts for the odd jobs and Barenziah's Crown. Each one leaves when its trophy arrives.
- A hint when a placeholder is examined: the quest, where to look, and the progress of the odd jobs or of the stones of
  Barenziah.
- Items given to Delvin Mallory stay on their shelves. `set TGTP_LockTrophies to 0` in the console brings the rule of the
  base game back.
- The Jeweled Pitcher reaches its shelf without the Unofficial Patch too: in the base game, its quest shows the Jeweled
  Flagon instead.
