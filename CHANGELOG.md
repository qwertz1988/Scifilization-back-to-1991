# Changelog

Changes of this fork (branch `original-graphics`) against
[Scifilization](https://github.com/mwerneburg/Scifilization) 2.5.0.

## Unreleased

### Added

- Setup > Original Civ 1 files: choose the folder of your own copy of the 1991
  game. The files are read there and never copied. Nothing is drawn from them yet.

### Changed

- Saves, settings and art are kept in `%LOCALAPPDATA%\MyScifilization`, so this
  fork and the official game no longer share the folder `CivOne`. Copy old saves
  from `CivOne\saves` to `MyScifilization\saves` to go on with them.

- Changing what a city builds keeps its shields, as in Civ 1. The old rule is
  back when "Change Penalty" is switched on in the in-game options.
