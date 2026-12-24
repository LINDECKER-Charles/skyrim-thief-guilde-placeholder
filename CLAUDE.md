# Thieves Guild Trophy Placeholders — brief projet

Petit mod Skyrim SE sans SKSE (menu facultatif avec SkyUI) : sur les étagères de la Citerne (Guilde des voleurs), chaque
trophée pas encore obtenu apparaît en verre ; l'examiner donne la quête et un indice ; un trophée remis à la Guilde ne peut
plus être repris, sauf si le joueur le permet : il laisse alors sa place en verre, qui sert à le remettre.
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
- Legacy of the Dragonborn et les autres musées reprennent les objets de l'étagère : `set TGTP_LockTrophies to 2`, qui rend
  aussi l'étagère au jeu avant de retirer le mod. 0 prête nos copies, 1 verrouille.
- Un trophée est chez la Guilde ou dans le sac, jamais les deux : `Replaced`, `Lent` et `Gone` de `TGTP_Placeholder`.
- `TGTP_Menu` ne se charge pas sans SkyUI : rien d'autre ne doit dépendre de lui. Les scripts de SkyUI ne sont que déclarés,
  dans `src/Papyrus/Stubs/` ; livrés, ils casseraient les menus de tous les mods.

## Commandes

```
dotnet run --project src/TrophyPlaceholders -- build     # meshes, plugin et scripts dans dist/, puis verify
dotnet run --project src/TrophyPlaceholders -- verify    # relit dist/
dotnet run --project src/TrophyPlaceholders -- package   # archive de release dans artifacts/
dotnet run --project src/TrophyPlaceholders -- deploy --mods <dossier mods de MO2>
dotnet test --solution ThievesGuildTrophyPlaceholders.slnx
python -m unittest discover -s release/tests -t .        # publieur Nexus
```

Publier la release GitHub `v<version>` envoie son archive sur Nexus (`nexus.yml`) : ne la créer qu'une fois le mod prêt.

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
| `docs/images/`, `tools/visuals/` | `(images)` |
| `docs/nexus/` | `docs(nexus)` |
| `release/` (publieur Nexus en Python, `nexus.json`) | `(release)` |
| autres docs | `docs` |
| `.github/workflows/`, `.github/dependabot.yml` | `ci` |
| fichiers de build racine, `CLAUDE.md`, `.gitignore`, `.gitattributes` | `build` / `chore` |
