# Assets

The only files the game loads besides its own scene and shaders. Everything else that is seen and heard is made in code: heroes, monsters and weapons are sculpted and painted, the arenas are turned from outlines, and sounds and music are synthesized waves.

## What is where

- `Animations/UAL1.glb`, `Animations/UAL2.glb`: the two animation libraries every humanoid body shares. They are kept as they were downloaded. Their `.import` files retarget both onto Godot's humanoid skeleton profile with the bone maps beside them (`Rigify.bonemap.tres`, `Unreal.bonemap.tres`), so that the tracks of both are named alike.
- `Interface/Fonts/`: the typefaces of the menus and the display, with their license texts.

## Sources and licenses

| What | Source | License |
| --- | --- | --- |
| Animations | [Quaternius](https://quaternius.com) Universal Animation Library 1 and 2, see `Animations/License.txt` | CC0 |
| Fonts | [Cinzel](https://github.com/NDISCOVER/Cinzel) and [Alegreya Sans](https://github.com/huertatipografica/Alegreya-Sans), see `Interface/Fonts/OFL-*.txt` | SIL Open Font License 1.1 |

The fonts' license is also reproduced in `THIRD-PARTY-NOTICES.txt`, which ships with every build.

## Rules for new assets

- Binary files go through Git LFS; the patterns are in `.gitattributes`.
- A new file needs a row in the table above, and its license text in `THIRD-PARTY-NOTICES.txt` when the license asks for one.
- A new animation library has to be imported onto the same skeleton profile, with a bone map of its own, or its clips cannot be read by name.
