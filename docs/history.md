# History: from Civilization to this fork

Dates and names come from the git histories, `AUTHORS`,
`NOTICE` and the other projects' own READMEs.

| When | Project | Who | Licence |
|---|---|---|---|
| 1991 | Sid Meier's Civilization for DOS, the game all of this goes back to | Sid Meier, Bruce Shelley and MicroProse | commercial |
| 2015-2020 | [CivOne](https://github.com/Solen1985/CivOne), a new engine in C# that read the original's files | Stefan Wouters (SWY1985, now Solen1985) and contributors | CC0 1.0 |
| 2019-2022 | [fire-eggs/CivOne](https://github.com/fire-eggs/CivOne), a fork of CivOne | Kevin Routley | CC0 1.0 |
| 2025- | [CivOneX](https://github.com/ChrisWiGit/CivOne), which continues the fire-eggs fork | Christian Wimmer (ChrisWiGit) | CC0 1.0, new files MIT |
| 2026- | [Scifilization](https://github.com/mwerneburg/Scifilization), a fork of CivOne with a science-fiction story, a stronger computer player, new units, buildings, wonders and its own amber art. It also took work from ChrisWiGit's fork | Michael Werneburg | GPL-3.0-or-later |
| December 2026- | This fork, "Scifilization - back to 1991": Scifilization with the look of 1991 | qwertz1988 | GPL-3.0-or-later |

```
Civilization (1991)
 |- CivOne (2015)
 |   |- fire-eggs/CivOne (2019) -> CivOneX (2025)
 |   |                                |  17 commits
 |   '- Scifilization (2026) <--------'
 |       '- this fork (December 2026)
 '- OpenCiv1, a separate rewrite, not related by code
```

[OpenCiv1](https://codeberg.org/rhorvat/OpenCivOne) is a separate rewrite, based on version
475.05 of the DOS game and mostly under the MIT licence. This fork only read it, to compare
rules with the original's. No code was taken from it.

## What this fork adds

- The original art, font and screens, read while the game runs from the player's own copy of
  the 1991 game. No file or picture of it is part of this project.
- New pictures in the same style for everything the original did not have.
- Switches for a new game: graphics, aliens, new technologies and cursed wonders.
- A few rule changes, each listed in `CHANGELOG.md`.

Without the original files, the game keeps Scifilization's own look.

This project is not affiliated with or endorsed by the owners of the Civilization trademark.
