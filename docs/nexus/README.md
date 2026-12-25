# Page Nexus Mods

**La page est en ligne** : <https://www.nexusmods.com/skyrimspecialedition/mods/204924>, depuis le 2026-12-24. Les
versions 1.0.0 et 1.1.0 ont été envoyées à la main ; les suivantes partent de la CI (« Versions suivantes »).

Ce que contient chaque champ du formulaire de la page :

| Champ | Valeur |
|---|---|
| Mod name | `Thieves Guild Trophy Placeholders` |
| Category | *Guilds/Factions* |
| Language | English |
| Version | `1.2.0` |
| Adult content | non |
| Brief overview | `summary.txt` (350 caractères au plus) |
| Description | `description.bbcode`, collée dans l'éditeur en mode BBCode |
| Requirements | SkyUI (12604), avec la note « Optional: only for the settings page. » |
| Tags | *Gameplay*, *Quality of Life* |
| Header | `../images/nexus-header.jpg` |
| Images | `screenshots.md` |

## Fichier

`ThievesGuildTrophyPlaceholders-<version>.zip`, pris sur la release GitHub `v<version>` et contrôlé avec
`SHA256SUMS.txt`. Catégorie *Main*, description `file-description.txt`, téléchargement par gestionnaire de mods activé.

## Versions suivantes

1. Publier la release GitHub `v<version>` (`.github/CONTRIBUTING.md`, « Releases »).
2. `nexus.yml` contrôle le SHA-256 de son archive et l'envoie sur Nexus : la version précédente est archivée, la version
   du mod mise à jour et les lignes du changelog ajoutées. Une pré-release reste sur GitHub.
3. Relire le run : une quarantaine antivirus y est signalée sans le faire échouer.
4. Mettre à jour à la main ce qui a changé dans le résumé, la description et les images : la CI n'y touche pas.

Relancer après un échec : `gh workflow run nexus.yml --ref main -f version=<version>`. Une version déjà sur Nexus ne
repart jamais.

Le workflow ne part que si l'environnement GitHub `nexus-mods`, ouvert à `main` et aux tags `v*`, porte le secret
`NEXUS_API_KEY` (clé d'API du compte Nexus, tirée du coffre du mainteneur) et si la variable de dépôt `NEXUS_PUBLISH` vaut
`true`. Les identifiants de `release/nexus.json` viennent de l'onglet *Advanced* du fichier.

## Permissions

- Fichiers de Bethesda : les moulages en verre dérivent des meshes du jeu. Aucun fichier d'un autre auteur.
- Le code, le plugin et les scripts sont sous GPL-3.0-or-later : modification, traduction et partage permis aux conditions
  de la licence, avec crédit.
- Pas de vente. Donation Points désactivés.

## Avant de publier

1. Les images de la description s'affichent dans l'aperçu : elles viennent de `docs/images/` sur `main`.
2. Le fichier est celui de la release, et son SHA-256 est le bon.
3. Le lien « GitHub » mène à la bonne version.
4. Les commentaires et l'onglet *Bugs* sont ouverts.
