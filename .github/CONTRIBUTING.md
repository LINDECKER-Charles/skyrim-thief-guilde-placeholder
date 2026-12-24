# Contributing

Bug reports, compatibility reports and pull requests are welcome. Report a bug with the
[issue template](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/issues/new/choose).

## Ground rules

- **No game file, ever.** The glass meshes are made on your machine from the archives of your own game. They are
  git-ignored, and only the release archive holds them.
- **No edit of a record of the game.** Our objects start in a room of their own and `TGTP_Shelf` moves them to the
  Cistern, so that the light, the music and the furniture of other mods stay as they are.
- **FormIDs never move.** Saves keep them. A new trophy goes at the end of `TrophyCatalog.All`.
- No SKSE. The menu needs SkyUI, and nothing else in the mod may need the menu.
- Scripts of other mods are declared in `src/Papyrus/Stubs`, for the compiler only. They never go to `dist/`: a copy of
  ours would replace the real script.
- Security issues are reported privately: see [SECURITY.md](../SECURITY.md).

## Build and test

Tests need the .NET SDK of `global.json`, and nothing else:

```
dotnet test --solution ThievesGuildTrophyPlaceholders.slnx
```

Building the mod also needs Skyrim Special Edition and the Creation Kit (Papyrus compiler and `Data\Scripts.zip`):

```
dotnet run --project src/TrophyPlaceholders -- <verb> [--game <folder>] [--mods <folder>]
```

| Verb | Effect |
|---|---|
| `build` | Read the shelves in `Skyrim.esm`, make the glass meshes, the plugin and the scripts in `dist/`, then verify. |
| `verify` | Check `dist/` again. Writes nothing. |
| `package` | Verify, then write `artifacts/ThievesGuildTrophyPlaceholders-<version>.zip` and `SHA256SUMS.txt`. |
| `deploy` | Verify, then copy `dist/` to the mods folder of Mod Organizer 2. Never enables the mod. |
| `version` | Print the version. |

Without `--game` and `--mods`, the folders come from the global instance of Mod Organizer 2.

## Commits and branches

[Conventional Commits](https://www.conventionalcommits.org/) in French: `type(scope): description`, infinitive, lower
case, no final period, 72 characters at most, one coherent change per commit. The scopes are listed in
[CLAUDE.md](../CLAUDE.md#commit). Branches are named `type/short-description`, start from `main` and come back by pull
request.

## Releases

The version has one source, `ModVersion.Current`. A release is made on a machine that has the game:

1. Change `ModVersion.Current`, date the section of `.github/CHANGELOG.md`, run `build` and commit `dist/`.
2. Merge to `main`, then run `package` there.
3. `gh release create v<version> artifacts/ThievesGuildTrophyPlaceholders-<version>.zip artifacts/SHA256SUMS.txt`.
4. Publishing the release starts `.github/workflows/nexus.yml`, which checks the SHA-256 of the archive and adds it to
   the Nexus Mods file of `release/nexus.json`, with the changes of the version. A version already there is never sent
   twice, a lower one is refused and a pre-release is never sent. After a failure:
   `gh workflow run nexus.yml --ref main -f version=<version>`. The repository variable `NEXUS_PUBLISH` turns this off
   when it is not `true`. The text and the pictures of the page stay manual (`docs/nexus/`).

The publisher only needs Python: `python -m unittest discover -s release/tests -t .`
