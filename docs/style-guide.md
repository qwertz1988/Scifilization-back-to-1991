# Style guide for the 1991 look

For everyone who adds a picture or a screen. The drawing scripts are in `tools/new_art/`
and `tools/unit_art/`.

## Never

- Add a file of the 1991 game or a picture cut from one. The only exception are the small screenshots
  of the README in `docs/images/`, which show how the game looks.
- Trace or recolour its art. Look at it, then draw your own.
- Paint over a photograph, or use a photograph of a real person for a leader.
- Name an original file outside `src/Original/`. A test (`NoDosAssetsTests`) checks this.

## Sizes

| Picture | Pixels |
|---|---|
| Unit or terrain on the map | 16 x 16 |
| Building or wonder icon in the city screen | 20 x 10 |
| Encyclopedia: invention | 104 x 66 |
| Encyclopedia: terrain | 106 x 84 |
| Encyclopedia: building, wonder, unit | varies, see `resources/new_art.txt` |
| Event | 320 x 200 |
| Leader | 139 x 133, three faces side by side: neutral, smiling, angry |

## Units on the map

- Fill the tile with the owner's colour and draw the unit on it, like the original units.
- Use only colours of the original palette, and check the unit in several player colours.
- One clear outline. If you can't tell what it is at real size, simplify it.

## Encyclopedia pictures

- **Inventions:** one object on white, at most a pale oval behind it. No scenes.
- **Units:** on a patch of pale blue sky with ragged edges. Foot soldiers may have two faded
  companions, ships a reflection in the water.
- **Colours:** muted browns, brick red, soft greens, pale blue. No neon.
- **Brush:** soft, rounded shading with the light from the upper left and a fine pixel grain.
  No checkerboard patterns and no hard black outlines.

## Events and leaders

- Full colour with the grain of 1991, not amber.
- No writing inside the picture. The game writes the caption.
- A leader has three faces side by side: neutral, smiling, angry. Only the face changes. Draw them on
  flat magenta and cut them out with `tools/new_art/take_leader.py`.

## Text and title

- Use the original font when it is there. A letter it lacks falls back to the built-in font.
- Title letters all start and end on the same row. Light edges are on the left and top, dark
  ones on the right and bottom, and curves get one softer blue pixel.

## Code

- Keep everything about the original files in `src/Original/`, apart from the game rules, so
  that updates from Scifilization stay easy to merge.
- A missing or damaged file must never stop the game. It falls back to the built-in art.
- A changed rule gets a setting, a test and a line in `CHANGELOG.md`.

## Before a new picture goes in

1. Draw two or three versions and put them beside original pictures on your own computer.
2. Look at the chosen one at real size, in the game.
3. Rebuild the sheets with `tools/new_art/pack.py` or `pack_scenes.py` and run the tests
   `OriginalGraphics`, `OriginalScenes` and `NoDosAssets`.
