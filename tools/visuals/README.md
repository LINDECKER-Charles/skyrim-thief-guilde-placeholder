# Pictures

The pictures of `docs/images/` are renders of the Cistern, assembled in Blender from the installed game and from the
built mod. Three steps, everything in the git-ignored `work/visuals/` until the last one:

```
dotnet run tools/visuals/export.cs -- <game folder> <repository>
blender -b --factory-startup --python tools/visuals/cistern.py -- work/visuals tools/visuals/shots.json work/visuals/frames
python tools/visuals/compose.py
```

1. `export.cs` reads the room in `Skyrim.esm` and the trophies in the built plugin, and copies the meshes and the
   textures they name.
2. `cistern.py` assembles the room and renders the views of `shots.json`. Each trophy is there in glass and for real:
   `earned` lists the real ones, or says `all`. `--draft` is small and quick, `--only a,b` limits the views.
3. `compose.py` adds the titles, the captions, the hints, whose text comes from the plugin, and the settings page, drawn
   from its script.

The emblem that the pictures wear is modelled apart, and its render is in the repository. Only when it changes:

```
blender -b --factory-startup --python-exit-code 3 --python tools/visuals/emblem.py -- docs/images
```

Needs the build of the mod, Python 3.13 with Pillow, Blender 5.1 with an OptiX graphics card, and
[PyNifly](https://github.com/BadDogSkyrim/PyNifly) (`PYNIFLY`: the folder that holds `io_scene_nifly`).

A render shows the shapes and the pictures of the game under the lamps of the room. It does not show how the game itself
draws the glass.
