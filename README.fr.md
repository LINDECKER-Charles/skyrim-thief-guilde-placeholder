![Thieves Guild Trophy Placeholders](docs/images/banner.jpg)

# Thieves Guild Trophy Placeholders

[English](README.md) | **Français**

[![CI](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/ci.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/ci.yml)
[![CodeQL](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/codeql.yml/badge.svg)](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/actions/workflows/codeql.yml)
[![Licence : GPL-3.0-or-later](https://img.shields.io/badge/license-GPL--3.0--or--later-blue.svg)](LICENSE)

Un petit mod pour Skyrim Special Edition. Dans la Citerne, les étagères de la Guilde des voleurs montrent chaque trophée
qu'il vous reste à rapporter, sous la forme d'un moulage en verre transparent.

- **Voir ce qui manque.** 15 moulages en verre attendent à la place des trophées. Chacun disparaît quand son trophée
  arrive.
- **Savoir où chercher.** Examinez un moulage : il nomme la quête et donne un petit indice, sans raconter l'histoire.
- **Garder les étagères pleines.** Un objet remis à Delvin Mallory reste exposé. Impossible de le reprendre pour le
  revendre.
- **Ou changer les règles.** Une page de menu cache les indices, ou permet de prendre les trophées et de les remettre.

SKSE n'est pas nécessaire, pas de nouvelle quête dans le journal. Le plugin est léger (ESL) et ne modifie aucun record du
jeu. Les textes du mod sont en anglais.

![Les étagères au départ, avec 15 moulages en verre](docs/images/shelves-missing.jpg)

| Examiner un moulage | Quelques contrats plus tard |
|---|---|
| ![Le message d'un moulage : quête et indice](docs/images/hint.jpg) | ![Une partie des trophées en place, les autres en verre](docs/images/shelves-progress.jpg) |

Tous les indices, étagère par étagère :

| Étagère de gauche | Étagère de droite | Buste et couronne |
|---|---|---|
| ![L'étagère de gauche et ses sept indices](docs/images/left-shelf.jpg) | ![L'étagère de droite et ses six indices](docs/images/right-shelf.jpg) | ![Le buste, la couronne et leurs indices](docs/images/bust-and-crown.jpg) |

*Rendus faits dans Blender à partir des fichiers du jeu, pas des captures en jeu
([crédits](docs/images/CREDITS.md)).*

## Les 15 trophées

Les noms sont ceux de la version anglaise du jeu.

| Trophées | Comment les obtenir | Ce que dit l'indice |
|---|---|---|
| Queen Bee Statue, Honningbrew Decanter, East Empire Shipping Map, Model Ship, Dwemer Puzzle Cube, Bust of the Gray Fox, Left Eye of the Falmer | Trouvés pendant les quêtes de la Guilde, puis remis à Delvin Mallory | La quête et le lieu. Une fois l'objet en poche, il vous envoie voir Delvin. |
| Jeweled Candlestick, Ornate Drinking Horn, Golden Ship Model, Golden Urn, Jeweled Goblet, Jeweled Pitcher, Jeweled Flagon | Cadeaux pour les petits contrats de Delvin et de Vex | Le nombre habituel de contrats, et combien vous en avez fait |
| Barenziah's Crown | *No Stone Unturned* | Combien de pierres vous avez trouvées, et à qui parler |

## Installation

Téléchargez l'archive depuis les [releases](https://github.com/LINDECKER-Charles/skyrim-thief-guilde-placeholder/releases/latest) et installez-la avec votre gestionnaire de mods. Il ne
faut que Skyrim Special Edition, 1.5.97 ou plus récent. La place dans l'ordre de chargement n'a pas d'importance.
[SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604) ajoute la page de réglages, et reste facultatif.

MO2 et Vortex ouvrent un petit installeur avec la bannière du mod et une seule option *Thanks*, cochée et verrouillée :
rien à choisir, il suffit de valider.

Le mod s'ajoute à une partie en cours : les trophées déjà gagnés s'affichent tout de suite. Si vous aviez repris un objet
sur son étagère, l'étagère est de nouveau garnie.

## Réglages

Avec [SkyUI](https://www.nexusmods.com/skyrimspecialedition/mods/12604), ouvrez la configuration des mods, puis *Thieves
Guild Trophies*. Sans lui, tapez la commande dans la console. Le choix est gardé dans la sauvegarde.

| Réglage | Par défaut | Console |
|---|---|---|
| **Show the hints** (montrer les indices). Désactivé, un moulage dit seulement que la Guilde n'a pas encore ce trophée. | Activé | `set TGTP_ShowHints to 0` (ou `1`) |
| **Allow taking trophies back** (permettre de reprendre les trophées). Activé, les sept objets remis à Delvin Mallory peuvent être pris sur leur étagère. | Désactivé | `set TGTP_LockTrophies to 0` (ou `1`) |

![La page de réglages : indices activés, reprise des trophées désactivée](docs/images/menu.jpg)

Un trophée pris laisse son moulage en verre sur l'étagère. Activez ce verre avec l'objet dans votre sac pour l'y
remettre, même une fois le réglage désactivé. Les cadeaux des petits contrats et la couronne ne partent jamais, comme dans
le jeu de base.

Certains mods cherchent les objets du jeu de base eux-mêmes : le musée de
[Legacy of the Dragonborn](https://www.nexusmods.com/skyrimspecialedition/mods/11802), par exemple, les récupère sur ces
étagères. `set TGTP_LockTrophies to 2` ramène ces objets-là quelques secondes plus tard.

## Compatibilité

- **Refontes de la Citerne :** le plugin ne touche pas à la cellule, donc leur lumière, leur musique et leurs meubles
  restent. Si l'une d'elles déplace les trophées, les moulages suivent.
- **Remplacements de meshes et de textures :** un trophée remis à la Guilde utilise votre version. Le moulage en verre
  garde la forme du jeu de base.
- **Mods qui changent le nombre de contrats :** les moulages suivent la quête, quel que soit ce nombre. Seul le nombre
  « habituel » de l'indice est celui du jeu de base.
- **Unofficial Skyrim Special Edition Patch :** fonctionne avec ou sans. Sans lui, le Jeweled Pitcher n'arrive jamais sur
  son étagère dans le jeu de base ; ce mod l'y met.

## Désinstallation

Allez dans la Citerne, tapez `set TGTP_LockTrophies to 2`, attendez une dizaine de secondes que les objets du jeu
reviennent, sortez de la Citerne et sauvegardez. Retirez ensuite le mod. Un trophée que vous
portez reste dans votre sac.

## Le construire soi-même

Le plugin et les meshes sont faits par un outil C# à partir de votre propre copie du jeu : voir
[CONTRIBUTING](.github/CONTRIBUTING.md) (en anglais). Le dépôt ne contient aucun fichier du jeu.

## Licence

[GPL-3.0-or-later](LICENSE) pour le plugin, les scripts et l'outil. Les moulages en verre de la release dérivent des
meshes de Skyrim, qui appartiennent à Bethesda Softworks.
