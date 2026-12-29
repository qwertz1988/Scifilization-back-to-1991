# Changelog

Changes of this fork (branch `original-graphics`) against
[Scifilization](https://github.com/mwerneburg/Scifilization) 2.5.0.

## Unreleased

### Added

- Setup > Original Civ 1 files: choose the folder of your own copy of the 1991
  game (Shift+F1 on the title screen, or start with `--setup`). The files are read
  there and never copied.
- With those files, the map is drawn in the original graphics: terrain, coasts,
  rivers, specials, roads, improvements, fog, the 28 original units, cities and
  the players' colours. Forested hills are the original hills with original trees
  on top, and join up with bare hills. Other terrain, specials and units that
  Scifilization added keep its art. Lakes look like sea, as in 1991. City squares
  no longer show the three marks for wonders, capital and blocked growth.
- With those files, city squares have the original numbers and names, and a rioting
  city shows the unhappy citizen. Starving, celebrating and cursed cities are not
  marked on the map, as in 1991.
- With those files, a destroyed unit shows the original explosion.
- "Explosions" in the in-game options sets how long an explosion lasts: Fast,
  Normal, Slow or Very Slow. Unit moves are not affected.

### Changed

- Saves, settings and art are kept in `%LOCALAPPDATA%\MyScifilization`, so this
  fork and the official game no longer share the folder `CivOne`. Copy old saves
  from `CivOne\saves` to `MyScifilization\saves` to go on with them.

- Changing what a city builds keeps its shields, as in Civ 1. The old rule is
  back when "Change Penalty" is switched on in the in-game options.
