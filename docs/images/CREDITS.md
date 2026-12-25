# Image credits

The images of this folder are **renders, not in-game screenshots**. [`tools/visuals/`](../../tools/visuals/README.md)
reads an installed copy of **The Elder Scrolls V: Skyrim Special Edition** on the maintainer's machine, assembles the
Cistern in Blender at the positions of `Skyrim.esm`, adds the glass casts of the built mod, and lays the titles over the
view. Each image says so in a corner.

The meshes and the textures of the game belong to Bethesda Game Studios. No file of the game is in this repository, not
even in converted form: the tools copy what they need into the git-ignored `work/` folder, and only the rendered images
are versioned. The archive of the mod contains none of these images.

| File | Size | Content |
|---|---|---|
| `banner.jpg` | 1280x400 | the shelves, title of the mod |
| `nexus-cover.jpg` | 1920x1080 | the shelves, title of the mod |
| `nexus-header.jpg` | 1300x372 | the shelves, without a title: Nexus writes the name of the mod over it |
| `shelves-missing.jpg` | 1920x1080 | the 15 glass casts |
| `hint.jpg` | 1920x1080 | the message of the Queen Bee Statue, with the text of the plugin |
| `shelves-progress.jpg` | 1920x1080 | some trophies earned, the others in glass |
| `left-shelf.jpg`, `right-shelf.jpg` | 1920x1080 | each shelf in glass, with the text of its hints |
| `bust-and-crown.jpg` | 1920x1080 | the Bust of the Gray Fox and Barenziah's Crown in glass, with their hints |
| `menu.jpg` | 1920x1080 | the settings page, with the text of its script and the default settings |
| `shelves-full.jpg` | 1920x1080 | the 15 trophies earned |
| `emblem.png` | 900x900 | the emblem of the mod, transparent background |

**What differs from the game.** The renderer is Blender's Cycles, not the engine of the game: light bounces, materials
are approximated, and a few fill lights are added. The message box of `hint.jpg` and the settings
page of `menu.jpg` are drawn, not captured.

The emblem, a ring in a diamond, is modelled by [`emblem.py`](../../tools/visuals/emblem.py) after the mark of the Guild on the
banners of the Cistern, without any file of the game.
