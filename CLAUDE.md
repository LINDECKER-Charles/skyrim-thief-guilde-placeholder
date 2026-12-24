# Thieves Guild Trophy Placeholders — brief projet

Petit mod Skyrim SE sans SKSE : sur les étagères de la Citerne (Guilde des voleurs), chaque trophée pas encore obtenu
apparaît en verre ; l'examiner donne la quête et un indice ; un trophée remis à la Guilde ne peut plus être repris.
`ThievesGuildTrophyPlaceholders.esp` (ESL, seul master `Skyrim.esm`), préfixe `TGTP_`.

## Règles

- **Aucun record du jeu modifié.** Une cellule éditée annulerait la lumière et la musique d'un autre mod : nos objets
  naissent dans la cellule `TGTP_Room`, aux coordonnées de la Citerne, et `TGTP_Shelf` les y déplace.
- **FormIDs figés** (`Plugins/FormIds.cs`, ordre de `TrophyCatalog.All`) : les sauvegardes les gardent. Ajouter à la fin.
- **Aucun fichier du jeu dans git.** Les meshes en verre sont faits à la compilation depuis les archives du jeu :
  ignorés par git, livrés seulement dans l'archive de release.
- Positions, noms, étapes et modèles sont lus et contrôlés dans `Skyrim.esm` (`Game/ShelfReader.cs`), jamais recopiés.
- Hors du dépôt : lecture seule, sauf `deploy` dans le dossier du mod chez MO2, jamais activé d'office.
- Textes du mod, docs publiques et sources en anglais ; `README.fr.md` et sorties de l'outil en français.

## Pièges du jeu

- L'alias du pichet de `TGREnablerHandler` pointe vers la chope et sa référence n'est pas persistante ; l'Unofficial
  Patch corrige les deux. D'où `Trophy.IsForgotten` et `Original` éventuellement vide dans `TGTP_Placeholder`.
- Des mods changent le nombre de contrats de chaque cadeau : l'indice dit « usually », et les étapes font foi.
- Legacy of the Dragonborn et les autres musées reprennent les objets de l'étagère : `set TGTP_LockTrophies to 0`.

## Commandes

```
dotnet run --project src/TrophyPlaceholders -- build     # meshes, plugin et scripts dans dist/, puis verify
dotnet run --project src/TrophyPlaceholders -- verify    # relit dist/
dotnet run --project src/TrophyPlaceholders -- package   # archive de release dans artifacts/
dotnet run --project src/TrophyPlaceholders -- deploy --mods <dossier mods de MO2>
dotnet test --solution ThievesGuildTrophyPlaceholders.slnx
```

## commit

Carte `chemin → scope` (Conventional Commits en français).

| Chemin | Scope |
|---|---|
| `src/Papyrus/` | `(scripts)` |
| `src/TrophyPlaceholders/Trophies/` | `(trophees)` |
| `src/TrophyPlaceholders/Meshes/` | `(meshes)` |
| `src/TrophyPlaceholders/Plugins/`, `Game/` | `(plugin)` |
| reste de `src/TrophyPlaceholders/` | `(outil)` |
| `tests/` | scope du code testé, sinon `test` |
| `dist/` | `build(dist)` |
| `README.md`, `README.fr.md` | `docs(readme)` |
| `docs/images/`, `tools/visuals/` | `docs(images)` |
| `docs/nexus/` | `docs(nexus)` |
| autres docs | `docs` |
| `.github/workflows/`, `.github/dependabot.yml` | `ci` |
| fichiers de build racine, `CLAUDE.md`, `.gitignore`, `.gitattributes` | `build` / `chore` |
