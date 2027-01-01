# Scifilization - back to 1991

A fork of [Scifilization](https://github.com/mwerneburg/Scifilization) that can look and sound like
the Civilization of 1991. It reads the art, font and music from **your own copy** of the DOS game
while it runs, and shows everything the old game never had in the same style.

<a href="docs/images/game_1956.png"><img src="docs/images/game_1956.png" width="100%" alt="Alien cities in 1956" title="Alien cities in 1956"></a>

*1956 CE in a game the computer played: alien cities on the sea, joined by transport tubes. The land and most
units come from the player's own 1991 files; the tubes, the sea cities and the farms are drawn for this fork.*

**[Download for Windows (beta 4, zip)](https://github.com/qwertz1988/Scifilization-back-to-1991/releases/download/beta4/Scifilization-back-to-1991-beta4-windows-x64.zip)** · [All releases](https://github.com/qwertz1988/Scifilization-back-to-1991/releases) · [How to install](#install)

> [!WARNING]
> **This is a beta and can contain many bugs.** Save often, and please report what goes wrong.

> [!IMPORTANT]
> No file of the 1991 game is included here, and please do not ask for them. Without your own copy
> the game still runs, with Scifilization's own look.

**Contents:** [New in beta 4](#new-in-beta-4) · [For players of the classic game](#for-players-of-the-classic-game) · [Why this fork](#why-this-fork) · [Install](#install) · [Pictures](#pictures) · [New in this fork](#new-in-this-fork) · [What is different](#what-is-different) · [How it works](#how-it-works) · [History](#history) · [Contributing](#contributing) · [Legal](#legal)

## New in beta 4

**Zoom with the mouse wheel.** The map glides smoothly in and out, to the square under the mouse: from three times
the normal size, with big units, to the whole world.

<a href="docs/images/zoom_far.png"><img src="docs/images/zoom_far.png" width="32%" alt="The whole world" title="The whole world"></a>
<a href="docs/images/zoom_normal.png"><img src="docs/images/zoom_normal.png" width="32%" alt="The normal size" title="The normal size"></a>
<a href="docs/images/zoom_near.png"><img src="docs/images/zoom_near.png" width="32%" alt="Zoomed in" title="Zoomed in"></a>

**Discoveries appear as in 1991.** The picture comes slowly out of the white board.

<a href="docs/images/discovery.png"><img src="docs/images/discovery.png" width="100%" alt="A discovery appears on the board" title="A discovery appears on the board"></a>

**And more:**

- **Explosions** are seen everywhere on the map. Before, a larger window showed only those at the top left.
- **No year ends the game.** You play until somebody wins or you lose. Only the aliens' story has a time limit.
- **W is Wait,** as in 1991, and no longer wakes fortified units.
- **Right-click** a building or wonder in a city, or anything you can build, to read about it in the Civilopedia.
- **Levels of difficulty and ways to win** are explained in detail when you start a game.
- **Small maps** allow as many nations as large ones, with a warning when it gets crowded.
- **History playback and final score** show the map correctly and list the destroyed nations too.
- **Vesta** is an advisor with a portrait of her own, and the game offers to make a **desktop shortcut**.

Everything else that this fork adds is under [New in this fork](#new-in-this-fork).

## For players of the classic game

**You only want the Civilization you know? What Scifilization and this fork added is optional.** A new game asks
about each part on its own page, and you can leave out as much as you like:

| Page | For a classic game, choose |
|---|---|
| Style | "Scifilization 1991": the graphics of your own copy |
| Nations | "The 14 of 1991" |
| Civilizations | 7, the most there could be in 1991 |
| Units and wonders | "Only 1991": no new units, buildings, wonders or technologies, and the rules of 1991 for growth, trade, upkeep and happiness |
| Land | Resources, new terrains and new improvements off |
| Story | Aliens and cursed wonders off. The race to space is then that of 1991 |
| Rules | War until a treaty and civil war on, as in 1991 |
| Ways to win | World economy and culture off |
| Palace | Yes |

Or mix: the old rules with aliens, all new units without them, whatever you enjoy. Combat Analysis, music and
animations can be switched at any time in the options. "New Game (as last)" remembers your answers.

A few things always stay, because they are part of the engine: the production queue, the wider choice in talks
with other leaders, and Scifilization's computer player.

## Why this fork

Scifilization adds many good ideas to the first Civilization: new units, buildings and wonders, a
production queue and a stronger computer player. It also has its own amber look, and that look is
not for me. I wanted to play those ideas with the graphics of 1991.

So this fork reads the original art from the player's own copy, and everything the old game never had
is drawn new or painted again in the same style. And nobody has to take all of it: the new
things can be left out one by one, down to a game close to the original.

## Install

**Windows, no other program needed:**

1. [Download the zip](https://github.com/qwertz1988/Scifilization-back-to-1991/releases/download/beta4/Scifilization-back-to-1991-beta4-windows-x64.zip) and unpack it. Older and newer versions are on the [Releases page](https://github.com/qwertz1988/Scifilization-back-to-1991/releases).
2. Copy the files of your own Civilization (DOS, 1991) into the folder `Civ1`. No copy? Skip this step.
3. Double-click `Scifilization.exe`.

That is all. If the files are somewhere else, the game asks for their folder at the first start. Windows
may warn about an unknown program: choose **More info**, then **Run anyway**.

It was made with the English DOS version 475.01. Other versions have not been tried.

<details>
<summary>Build it yourself</summary>

You need the [.NET 10 SDK](https://dotnet.microsoft.com/download). This makes the same zip in `bin/`:

```powershell
pwsh tools/package_windows.ps1
```

This fork has only been built on Windows. For macOS and Linux see Scifilization's own README below.

</details>

## Pictures

Click a small picture to see it large.

### Played games

The computer played these games from the first turn, with up to 15 nations. Cities on the sea, transport tubes and
alien cities all grew by themselves.

<a href="docs/images/game_1983.png"><img src="docs/images/game_1983.png" width="32%" alt="15 nations in 1983" title="15 nations in 1983"></a>
<a href="docs/images/game_2050.png"><img src="docs/images/game_2050.png" width="32%" alt="2050 CE: railways and the first tubes across the sea" title="2050 CE: railways and the first tubes across the sea"></a>
<a href="docs/images/game_2100.png"><img src="docs/images/game_2100.png" width="32%" alt="2100 CE: cities on the open sea" title="2100 CE: cities on the open sea"></a>
<a href="docs/images/game_2100_europe.png"><img src="docs/images/game_2100_europe.png" width="32%" alt="2100 CE on the map of the Earth" title="2100 CE on the map of the Earth"></a>
<a href="docs/images/game_2150.png"><img src="docs/images/game_2150.png" width="32%" alt="2150 CE: a crowded continent" title="2150 CE: a crowded continent"></a>
<a href="docs/images/game_1960.png"><img src="docs/images/game_1960.png" width="32%" alt="1960 CE: cities and tubes all over the sea" title="1960 CE: cities and tubes all over the sea"></a>
<a href="docs/images/game_1940.png"><img src="docs/images/game_1940.png" width="32%" alt="1940 CE: Africa and Europe" title="1940 CE: Africa and Europe"></a>
<a href="docs/images/game_2200.png"><img src="docs/images/game_2200.png" width="32%" alt="2200 CE: tubes join the cities on the sea" title="2200 CE: tubes join the cities on the sea"></a>

These three were set up for the picture:

<a href="docs/images/creatures.png"><img src="docs/images/creatures.png" width="32%" alt="2090 CE: Hover Tanks, Fusion Infantry, a Harvester, Gozira and a Leviathan" title="2090 CE: Hover Tanks, Fusion Infantry, a Harvester, Gozira and a Leviathan"></a>
<a href="docs/images/9_future.png"><img src="docs/images/9_future.png" width="32%" alt="War in 2090" title="War in 2090"></a>
<a href="docs/images/aliens_map.png"><img src="docs/images/aliens_map.png" width="32%" alt="Alien cities and two Harvesters in 1998" title="Alien cities and two Harvesters in 1998"></a>

### The story

Twelve of the more than forty events that can happen. They start from Scifilization's own pictures and were painted
again in the colours of 1991.

<a href="docs/images/event_auriga_adrift.png"><img src="docs/images/event_auriga_adrift.png" width="32%" alt="A starship adrift" title="A starship adrift"></a>
<a href="docs/images/event_auriga_awakening.png"><img src="docs/images/event_auriga_awakening.png" width="32%" alt="Awakening on a new world" title="Awakening on a new world"></a>
<a href="docs/images/event_evaluator_construct.png"><img src="docs/images/event_evaluator_construct.png" width="32%" alt="The construct above the Earth" title="The construct above the Earth"></a>
<a href="docs/images/event_leviathan.png"><img src="docs/images/event_leviathan.png" width="32%" alt="The Leviathan" title="The Leviathan"></a>
<a href="docs/images/event_king_in_yellow.png"><img src="docs/images/event_king_in_yellow.png" width="32%" alt="The King in Yellow" title="The King in Yellow"></a>
<a href="docs/images/event_grey_goo.png"><img src="docs/images/event_grey_goo.png" width="32%" alt="Grey goo" title="Grey goo"></a>
<a href="docs/images/event_the_greys.png"><img src="docs/images/event_the_greys.png" width="32%" alt="The Greys" title="The Greys"></a>
<a href="docs/images/event_the_door.png"><img src="docs/images/event_the_door.png" width="32%" alt="The door between the stones" title="The door between the stones"></a>
<a href="docs/images/event_others_at_luna.png"><img src="docs/images/event_others_at_luna.png" width="32%" alt="The Others at the Moon" title="The Others at the Moon"></a>
<a href="docs/images/event_cultural_ascendancy.png"><img src="docs/images/event_cultural_ascendancy.png" width="32%" alt="Cultural Ascendancy" title="Cultural Ascendancy"></a>
<a href="docs/images/event_koan2.png"><img src="docs/images/event_koan2.png" width="32%" alt="Something in the laboratory" title="Something in the laboratory"></a>
<a href="docs/images/event_visitations.png"><img src="docs/images/event_visitations.png" width="32%" alt="Old visitations" title="Old visitations"></a>

### The aliens

Refugees, machines or a fleet can arrive, and they do not all want the same thing. Aliens can be switched off when
a new game starts.

<a href="docs/images/event_meet_the_olvir.png"><img src="docs/images/event_meet_the_olvir.png" width="32%" alt="Meeting the Olvir" title="Meeting the Olvir"></a>
<a href="docs/images/event_olvir_in_space.png"><img src="docs/images/event_olvir_in_space.png" width="32%" alt="An Olvir ship" title="An Olvir ship"></a>
<a href="docs/images/event_federation_arrival.png"><img src="docs/images/event_federation_arrival.png" width="32%" alt="The Federation arrives" title="The Federation arrives"></a>
<a href="docs/images/event_scavenger_extraction.png"><img src="docs/images/event_scavenger_extraction.png" width="32%" alt="Scavengers at work" title="Scavengers at work"></a>
<a href="docs/images/event_others_sighted.png"><img src="docs/images/event_others_sighted.png" width="32%" alt="The Others are sighted" title="The Others are sighted"></a>
<a href="docs/images/event_the_others_arrive.png"><img src="docs/images/event_the_others_arrive.png" width="32%" alt="The Others arrive" title="The Others arrive"></a>

### Units, wonders, buildings and inventions

The old game never had these, so they were drawn new for this fork.

<a href="docs/images/page_fusioninf.png"><img src="docs/images/page_fusioninf.png" width="32%" alt="Fusion Infantry" title="Fusion Infantry"></a>
<a href="docs/images/page_hovertank.png"><img src="docs/images/page_hovertank.png" width="32%" alt="Hover Tank" title="Hover Tank"></a>
<a href="docs/images/page_reaperdrone.png"><img src="docs/images/page_reaperdrone.png" width="32%" alt="Reaper Drone" title="Reaper Drone"></a>
<a href="docs/images/page_dirigible.png"><img src="docs/images/page_dirigible.png" width="32%" alt="Dirigible" title="Dirigible"></a>
<a href="docs/images/page_longboat.png"><img src="docs/images/page_longboat.png" width="32%" alt="Longboat" title="Longboat"></a>
<a href="docs/images/page_hydroengineer.png"><img src="docs/images/page_hydroengineer.png" width="32%" alt="Hydro Engineer" title="Hydro Engineer"></a>
<a href="docs/images/page_hengeguardian.png"><img src="docs/images/page_hengeguardian.png" width="32%" alt="Guardian" title="Guardian"></a>
<a href="docs/images/page_leviathan.png"><img src="docs/images/page_leviathan.png" width="32%" alt="Leviathan" title="Leviathan"></a>
<a href="docs/images/page_cruisemissile.png"><img src="docs/images/page_cruisemissile.png" width="32%" alt="Cruise Missile" title="Cruise Missile"></a>
<a href="docs/images/page_nanobotfactory.png"><img src="docs/images/page_nanobotfactory.png" width="32%" alt="Nanobot Factory" title="Nanobot Factory"></a>
<a href="docs/images/page_theportal.png"><img src="docs/images/page_theportal.png" width="32%" alt="The Portal" title="The Portal"></a>
<a href="docs/images/page_starlab.png"><img src="docs/images/page_starlab.png" width="32%" alt="Starlab" title="Starlab"></a>
<a href="docs/images/page_fusioncore.png"><img src="docs/images/page_fusioncore.png" width="32%" alt="Fusion Core" title="Fusion Core"></a>
<a href="docs/images/page_domeemitterarray.png"><img src="docs/images/page_domeemitterarray.png" width="32%" alt="Dome Emitter Array" title="Dome Emitter Array"></a>
<a href="docs/images/page_interstellarprobe.png"><img src="docs/images/page_interstellarprobe.png" width="32%" alt="Interstellar Probe" title="Interstellar Probe"></a>
<a href="docs/images/page_xenolab.png"><img src="docs/images/page_xenolab.png" width="32%" alt="Xenolab" title="Xenolab"></a>
<a href="docs/images/page_breedingshrine.png"><img src="docs/images/page_breedingshrine.png" width="32%" alt="Breeding Shrine" title="Breeding Shrine"></a>
<a href="docs/images/page_cascadecathedral.png"><img src="docs/images/page_cascadecathedral.png" width="32%" alt="Cascade Cathedral" title="Cascade Cathedral"></a>
<a href="docs/images/page_neuralinterface.png"><img src="docs/images/page_neuralinterface.png" width="32%" alt="Neural Interface" title="Neural Interface"></a>
<a href="docs/images/page_transitconduit.png"><img src="docs/images/page_transitconduit.png" width="32%" alt="Transit Conduit" title="Transit Conduit"></a>
<a href="docs/images/page_memeticprotocols.png"><img src="docs/images/page_memeticprotocols.png" width="32%" alt="Memetic Protocols" title="Memetic Protocols"></a>

### All newly drawn units

Map icons of the 18 units the 1991 game did not have, drawn for this fork in its style. Units you can build are shown in
green, the monsters in red. The Sea Caravan has no drawing of its own: it uses the Sail of 1991. The Fighter got a new icon too: ![Fighter](docs/images/icon_fighter.png)

**From Scifilization**

| Icon | Unit | Attack | Defense | Moves | Shields | Needs | What it does |
|---|---|---|---|---|---|---|---|
| ![Explorer](docs/images/icon_explorer.png) | **Explorer** | 0 | 1 | 2 | 20 | From the start | Charts the map, ignores zones of control, cannot attack |
| ![Longboat](docs/images/icon_longboat.png) | **Longboat** | 0 | 1 | 5 | 60 | Map Making | A settler that sails and founds a city on a coast |
| ![Dirigible](docs/images/icon_dirigible.png) | **Dirigible** | 0 | 1 | 16 | 50 | Flight | Carries four land units over land and sea, unarmed |
| ![Cruise Missile](docs/images/icon_cruisemissile.png) | **Cruise Missile** | 12 | 0 | 8 | 40 | Rocketry | A single strike from a city or a warship, without fallout |
| ![Reaper Drone](docs/images/icon_reaperdrone.png) | **Reaper Drone** | 4 | 2 | 14 | 50 | Robotics | Replaces the Fighter, with a longer range |
| ![Hydro Engineer](docs/images/icon_hydroengineer.png) | **Hydro Engineer** | 0 | 1 | 6 | 40 | Aquatic Colonization | Founds cities on the sea, lays transport tubes, builds aquafarms, reclaims land |
| ![Hover Tank](docs/images/icon_hovertank.png) | **Hover Tank** | 14 | 8 | 4 | 90 | Fusion Power and your own Fusion Core | A fast and very strong attacker |
| ![Fusion Inf.](docs/images/icon_fusioninf.png) | **Fusion Inf.** | 6 | 10 | 4 | 60 | Fusion Power and your own Fusion Core | A strong defender that keeps up with the Hover Tank |

**Monsters from Scifilization, which nobody can build**

| Icon | Unit | Attack | Defense | Moves | Where from | What it does |
|---|---|---|---|---|---|---|
| ![Guardian](docs/images/icon_hengeguardian.png) | **Guardian** | 12 | 8 | 1 | Can come with Stonehenge | Stands beside the stones until it is killed |
| ![Leviathan](docs/images/icon_leviathan.png) | **Leviathan** | 8 | 6 | 2 | Can come with the Lighthouse | Hunts ships |
| ![Gozira](docs/images/icon_gozira.png) | **Gozira** | 30 | 24 | 1 | Can come with the Manhattan Project, at the first nuclear explosion | Walks inland, immune to nuclear weapons |
| ![Harvester](docs/images/icon_harvester.png) | **Harvester** | 1 | 6 | 1 | Comes with the Scavengers | Drains the water beside it |

**New in this fork**, explained under [Five units](#five-units) and [Nuclear weapons and bombers](#nuclear-weapons-and-bombers)

| Icon | Unit | Attack | Defense | Moves | Shields | Needs | What it does |
|---|---|---|---|---|---|---|---|
| ![Pikemen](docs/images/icon_pikemen.png) | **Pikemen** | 1 | 2 | 1 | 20 | Feudalism | A cheap guard against riders |
| ![Dragoons](docs/images/icon_dragoons.png) | **Dragoons** | 5 | 2 | 2 | 50 | Gunpowder | A fast attacker for open country |
| ![Machine Gunners](docs/images/icon_machinegunners.png) | **Machine Gunners** | 2 | 6 | 1 | 40 | Steel | Infantry that holds a line |
| ![Mobile SAM](docs/images/icon_mobilesam.png) | **Mobile SAM** | 6 | 1 | 2 | 50 | Rocketry | Air defense that moves with the army |
| ![Attack Helicopter](docs/images/icon_attackhelicopter.png) | **Attack Helicopter** | 8 | 3 | 6 | 80 | Robotics | A fast tank hunter |
| ![Stealth Bomber](docs/images/icon_stealthbomber.png) | **Stealth Bomber** | 16 | 2 | 12 | 240 | Stealth | Flies past SAM Batteries, and is hard to see |

### Leaders

The 18 leaders the 1991 game did not have, new for this fork, after what is known of the real people. They were generated with ChatGPT and Gemini. Each one
has a neutral, a smiling and an angry face.

<a href="docs/images/leaders.png"><img src="docs/images/leaders.png" width="80%" alt="The 18 new leaders" title="The 18 new leaders"></a>

## New in this fork

### Emissaries and diplomacy

When units of two nations stand side by side, the rival sends an emissary, as in 1991. You may refuse. There is much
more to talk about than in the old game: gold, advances, cities, treaties, tribute, alliances, embargoes and threats.
These meetings were set up for the pictures.

<a href="docs/images/talk_emissary.png"><img src="docs/images/talk_emissary.png" width="32%" alt="An emissary asks to speak with you" title="An emissary asks to speak with you"></a>
<a href="docs/images/talk_knowledge.png"><img src="docs/images/talk_knowledge.png" width="32%" alt="They offer to exchange knowledge" title="They offer to exchange knowledge"></a>
<a href="docs/images/talk_threat.png"><img src="docs/images/talk_threat.png" width="32%" alt="They demand gold" title="They demand gold"></a>
<a href="docs/images/talk_main.png"><img src="docs/images/talk_main.png" width="32%" alt="What you can talk about" title="What you can talk about"></a>
<a href="docs/images/talk_trade.png"><img src="docs/images/talk_trade.png" width="32%" alt="Trade" title="Trade"></a>
<a href="docs/images/talk_peace.png"><img src="docs/images/talk_peace.png" width="32%" alt="Peace and war" title="Peace and war"></a>
<a href="docs/images/talk_demands.png"><img src="docs/images/talk_demands.png" width="32%" alt="Your demands" title="Your demands"></a>
<a href="docs/images/talk_gift.png"><img src="docs/images/talk_gift.png" width="32%" alt="A gift of gold" title="A gift of gold"></a>
<a href="docs/images/talk_city.png"><img src="docs/images/talk_city.png" width="32%" alt="Buy, sell or swap a city" title="Buy, sell or swap a city"></a>

### Rules, advisors and options

- **Peace needs a treaty.** Nations that meet are at war until they sign one. A treaty binds you too: before an
  attack on a partner the game asks, and the partner remembers.
- **Civil war.** A large empire can split in two when its capital falls.
- **Late alliances.** From Industrialization on, computer players form alliances. Who attacks one of them meets the other.
- **SDI Defense** protects a city against nuclear weapons.
- **Advisors** ask what to research and report disorder and money trouble. In the look of 1991, Vesta is one of them.
- **Up to 14 rivals** in one game, on small maps too, with a warning when it gets crowded. The Germans, French, Americans and Inca are back.
- **The race to space.** Without the aliens it is the race of 1991: the first ship to land wins, and the computer
  players race too.
- **No year ends the game.** You play until somebody wins or you lose. Only the aliens' story has an end, 200 turns
  after their signal (more on wider maps).
- **Longer games on wide maps.** The years pass more slowly there: 2100 comes after 650 turns on a normal map, 975 on
  a large one, 1300 on a huge one and 2600 on an epic one.

<a href="docs/images/advisor_science.png"><img src="docs/images/advisor_science.png" width="32%" alt="The Science Advisor" title="The Science Advisor"></a>
<a href="docs/images/advisor_domestic.png"><img src="docs/images/advisor_domestic.png" width="32%" alt="The Domestic Advisor" title="The Domestic Advisor"></a>
<a href="docs/images/treaty.png"><img src="docs/images/treaty.png" width="32%" alt="Before you break a treaty" title="Before you break a treaty"></a>
<a href="docs/images/page_civil_war.png"><img src="docs/images/page_civil_war.png" width="32%" alt="Civil war" title="Civil war"></a>

### Map, keys and screens

- **Smooth zoom.** The mouse wheel zooms to the square under the mouse, in up to three times the normal size and out
  until the whole world fits. With Shift the wheel moves the map.
- **Discoveries appear as in 1991.** The picture comes slowly out of the white board. A key shows it at once.
- **W is Wait,** as in 1991, and goes only through units that still need orders. Shift+W wakes the next sleeping unit.
- **Right-click** a building or wonder in a city, or anything you can build, to open its page in the Civilopedia.
- **The end of a game** lists the destroyed nations too, and the history playback shows every city in the colour of its nation.
- **Desktop shortcut.** On Windows the game offers to make one if there is none.

### A new game, question by question

Each question has its own page with a picture and a help text. You can mix everything as you like, or answer
"Only 1991" and get the units, buildings, wonders and rules of 1991, such as Despotism's penalty and three trade
routes for a city. The levels of difficulty and the ways to win are explained with their numbers. "New Game (as last)"
starts again with the same answers.

<a href="docs/images/q_style.png"><img src="docs/images/q_style.png" width="32%" alt="The look: 1991 or Scifilization" title="The look: 1991 or Scifilization"></a>
<a href="docs/images/q_nations.png"><img src="docs/images/q_nations.png" width="32%" alt="Which nations" title="Which nations"></a>
<a href="docs/images/q_number.png"><img src="docs/images/q_number.png" width="32%" alt="How many" title="How many"></a>
<a href="docs/images/q_units.png"><img src="docs/images/q_units.png" width="32%" alt="Only 1991, or everything" title="Only 1991, or everything"></a>
<a href="docs/images/q_land.png"><img src="docs/images/q_land.png" width="32%" alt="The land" title="The land"></a>
<a href="docs/images/q_story.png"><img src="docs/images/q_story.png" width="32%" alt="The story" title="The story"></a>
<a href="docs/images/q_rules.png"><img src="docs/images/q_rules.png" width="32%" alt="The rules" title="The rules"></a>
<a href="docs/images/q_win.png"><img src="docs/images/q_win.png" width="32%" alt="Ways to win" title="Ways to win"></a>
<a href="docs/images/q_summary.png"><img src="docs/images/q_summary.png" width="32%" alt="Everything at a glance" title="Everything at a glance"></a>

### Five units

They fill gaps in the original list, for you and for the computer players.

<a href="docs/images/page_pikemen.png"><img src="docs/images/page_pikemen.png" width="32%" alt="Pikemen" title="Pikemen"></a>
<a href="docs/images/page_dragoons.png"><img src="docs/images/page_dragoons.png" width="32%" alt="Dragoons" title="Dragoons"></a>
<a href="docs/images/page_machinegunners.png"><img src="docs/images/page_machinegunners.png" width="32%" alt="Machine Gunners" title="Machine Gunners"></a>
<a href="docs/images/page_mobilesam.png"><img src="docs/images/page_mobilesam.png" width="32%" alt="Mobile SAM" title="Mobile SAM"></a>
<a href="docs/images/page_attackhelicopter.png"><img src="docs/images/page_attackhelicopter.png" width="32%" alt="Attack Helicopter" title="Attack Helicopter"></a>

The numbers are attack/defense/move and the cost in shields. The win chances are for one attack on flat land, without veterans. "Fortified" means without city walls.

![Pikemen](docs/images/icon_pikemen.png) **Pikemen** (1/2/1, 20 shields, Feudalism): a cheap guard against riders.

- **Why:** Knights and Chariots attack with 4, but the best cheap defender, the Phalanx, only has 2. A fortified Phalanx loses to them 61% of the time.
- **Benefit:** against Cavalry, Chariots, Knights and Dragoons, Pikemen defend with 3 instead of 2. That cuts the Knights' chance to 43%. Against riders they are as good as Musketeers, for 20 shields instead of 30 and before Gunpowder.
- **Limits:** against Legions, Catapults and everything else they are no better than a Phalanx. Unlike the Phalanx they need no copper; without copper, a Phalanx costs 30 shields instead of 20. Phalanxes upgrade to Pikemen, and Pikemen to Musketeers.

![Dragoons](docs/images/icon_dragoons.png) **Dragoons** (5/2/2, 50 shields, Gunpowder): a fast attacker for open country.

- **Why:** between Knights and Armor there was no new fast land unit.
- **Benefit:** with 2 moves they reach units that a Cannon can't catch. They beat unfortified Musketeers 69% of the time (Knights 61%) and an unprotected Cannon 89%. They also defend with 2, a Cannon only with 1, and they need no iron. Knights upgrade to Dragoons, and Dragoons to Armor.
- **Limits:** for cities the Cannon (8/1/1) is still better. Against fortified Musketeers it wins 71%, Dragoons 54%. Behind city walls it is 44% against 27%. So use Cannons for the siege, and Dragoons to protect them and to hunt whatever leaves the city.

![Machine Gunners](docs/images/icon_machinegunners.png) **Machine Gunners** (2/6/1, 40 shields, Steel): the strongest infantry of its time for holding a line.

- **Why:** they bring the trench warfare of the First World War, when attacking was costly.
- **Benefit:** 6 defense instead of the Riflemen's 5, for 10 more shields. When fortified, they lower a Cannon's chance from 52% to 44% and Armor's from 62% to 54%. They defend as well as Mech. Inf., for 10 shields less and without copper. Riflemen upgrade to them.
- **Limits:** 2 attack and 1 move, so they only hold ground. Artillery ignores city walls and still beats them 62% of the time.

![Mobile SAM](docs/images/icon_mobilesam.png) **Mobile SAM** (6/1/2, 50 shields, Rocketry): air defense that moves with the army.

- **Why:** the SAM Battery only protects a city. In the open, a Bomber beats even Mech. Inf. 93% of the time.
- **Benefit:** against aircraft it defends with 10 instead of 1 and protects the whole stack. That cuts the Bomber's chance to 58% and a Fighter's to 19%. It can also attack aircraft in the open, and beats a Bomber there 91% of the time.
- **Limits:** it can't attack ground units or take a city, and with 1 defense against them it needs an escort.

![Attack Helicopter](docs/images/icon_attackhelicopter.png) **Attack Helicopter** (8/3/6, 80 shields, Robotics): a fast tank hunter.

- **Why:** Armor had little to fear except other Armor.
- **Flying:** 6 moves over any land or water. Unlike a Fighter or Bomber it needs no city or Carrier: at the end of the turn it just lands where it is. Only at sea it must reach a city or a Carrier, or it is lost.
- **Attacking:** twice a turn. Each attack it wins costs 1 move, and it may use the rest to fly away again. An attack it loses destroys it.
- **Against tanks:** Armor, Mech. Inf. and Hover Tanks are attacked with 12 instead of 8.
- **Terrain and walls count:** it comes in low, so the defender keeps the bonus for hills, a fortress or city walls. A Bomber ignores them.
- **What stops it:** Fighters and Reaper Drones attack it with double strength, and a Mobile SAM defends against it with 10. Once it has landed, any ground unit can attack it, and it defends with only 3.
- **What it cannot do:** take a city, or attack aeroplanes.

**A turn with it:** fly 2 squares to the enemy column, destroy one Armor (1 move), destroy a second one (1 move), then fly
2 squares back behind your own lines. Land it beside your infantry rather than alone in front of the enemy.

| Battle | Chance to win |
|---|---|
| Helicopter attacks Armor in the open | 79% |
| Armor attacks a landed helicopter | 84% |
| Fighter attacks a helicopter | 80% |

### Nuclear weapons and bombers

**Nobody fires first when everybody can fire back.** With "Nuclear deterrence" on (Rules page of a new game), it works as it did in the Cold War:

- **Arsenals.** Computer players build up to one missile for every enemy city, and keep some of them on submarines.
- **Deterrence.** They don't attack a nation that could answer with enough missiles. Missiles at sea count in full, those
  in cities by half, because a first strike can destroy them. This protects you too.
- **Revenge.** Whoever uses the bomb on people gets two missiles back from the victim, and two from each of its allies in range. Nations that are not allied with the victim don't fire.
- **Full retaliation.** More than two bombs on the same nation in one turn, and the victim and its allies fire everything they have, up to one missile at each of the attacker's cities.
- **Headlines.** The first bomb of a game and every full retaliation get a newspaper with a picture of their own.
- **A last stand.** A nation that has lost half its cities fears nothing any more.
- **The aliens have no missiles**, so nobody has to fear an answer from them.
- **Atomic Agency.** This report in the Advisors menu shows everybody's missiles, and how many would come back if you fired first.

<a href="docs/images/news_strike.png"><img src="docs/images/news_strike.png" width="49%" alt="The newspaper on the first nuclear strike" title="The first nuclear strike"></a>
<a href="docs/images/news_war.png"><img src="docs/images/news_war.png" width="49%" alt="The newspaper on a nuclear war" title="Full retaliation"></a>

**Bombers fly home.** A Bomber that loses its attack is shot down in only 20% of cases, or 80% where a SAM Battery, a
Mobile SAM or a Fighter stands. Otherwise it flies home.

![Stealth Bomber](docs/images/icon_stealthbomber.png) **Stealth Bomber** (new technology: Stealth, after Superconductor and Robotics)

| | Bomber | Stealth Bomber |
|---|---|---|
| Attack / defense | 12 / 1 | 16 / 2 |
| Moves | 2 turns of 8 | 2 turns of 12 |
| Shields | 120 | 240 |
| Shot down after a lost attack | 20%, or 80% against air defense | 10%, or 40% |
| SAM Battery | Triples the city's defense | Does not |
| Others see it | As any unit | Only from the next square, or in a city |

"Only 1991" has none of this.

### Combat Analysis

After each of your battles a window shows every bonus, the chance and the two numbers that were rolled. These
battles were set up for the pictures.

<a href="docs/images/combat_analysis.png"><img src="docs/images/combat_analysis.png" width="100%" alt="An Attack Helicopter against tanks" title="An Attack Helicopter against tanks"></a>

*An Attack Helicopter hits tanks in the desert: 8, doubled on the easiest level, and half as much again against tanks.
The columns show the strength; the filled part is the number rolled. The higher one wins.*

<a href="docs/images/combat_hover.png"><img src="docs/images/combat_hover.png" width="49%" alt="A Hover Tank against Fusion Infantry" title="A Hover Tank against Fusion Infantry"></a>
<a href="docs/images/combat_sam.png"><img src="docs/images/combat_sam.png" width="49%" alt="A Mobile SAM against a Bomber" title="A Mobile SAM against a Bomber"></a>

## What is different

| | Scifilization | This fork |
|---|---|---|
| Look | Its own amber style | The same, or the look of 1991 from your own files |
| City screen | New layout | The 1991 layout, with the production queue and extra figures fitted in |
| Music and sound | None | The tunes and battle sounds of 1991, from your own files |
| Changing production | Loses the collected shields | Keeps them (the old rule is an option) |
| After a battle | A short flicker | The original explosion, and a window that explains the result |
| Palace | Not included | Build your palace, as in 1991 (optional) |
| Units | 28 original and 13 new ones | Six more: Pikemen, Dragoons, Machine Gunners, Mobile SAM, Attack Helicopter, Stealth Bomber |
| Talks | Rivals come with demands, offers or pleas | Emissaries as in 1991, and much more to trade, promise and threaten |
| Start | Peace | War until a treaty is signed, as in 1991 |
| Nations | 24 to play, about 7 in a game on the standard map | Four more: Germans, French, Americans and Inca. Up to 15 in one game |
| Capital falls | The empire goes on | A large empire can split in a civil war |
| Nuclear missiles | End the turn in a city or on a Carrier | Also on a Submarine, up to 16 |
| Nuclear war | Computer players hardly build missiles | They build arsenals, fear the answer, and the victim and its allies strike back (optional) |
| A beaten Bomber | Is lost | Usually flies home |
| New game | Difficulty and number of rivals | Also asks for the look, nations, units, land, story, rules, ways to win and the palace |
| Rules | Scifilization's | The same, or those of 1991 with "Only 1991" |
| End of the game | By score in 2100 at the latest | When somebody wins, whatever the year |
| Map | Zooms out in steps, with Ctrl and the wheel | Glides in and out with the wheel, to the square under the mouse |
| Race to space | The aliens' fuel makes ships twice as fast, and the colony must hold for a while | The same, or the race of 1991 in a game without aliens |

The look, the music and the palace need your own files. Every change is listed in the
[changelog](CHANGELOG.md). This page and the changelog
describe the newest source code, which can be ahead of the latest download.

## How it works

- **Original files:** `src/Original/` reads the pictures, palettes and font while the game runs.
  A missing or damaged file falls back to Scifilization's art.
- **Music:** the game runs the sound driver from your copy in a small emulation of the 8086 processor
  and the AdLib card.
- **New art:** the drawings are made by scripts in `tools/new_art/` and `tools/unit_art/`.
- **Tests:** they use made-up files. Tests that need the original game are skipped without it.
- **Written with help:** the code and the drawings were made with the assistance of Claude (Anthropic). The 18 new leader portraits were generated with ChatGPT and Gemini.

## History

| When | Project | Who |
|---|---|---|
| 1991 | Sid Meier's Civilization for DOS | Sid Meier, Bruce Shelley and MicroProse |
| 2015 to 2020 | [CivOne](https://github.com/Solen1985/CivOne), a new engine in C# | Stefan Wouters and contributors |
| 2019 to 2022 | [fire-eggs/CivOne](https://github.com/fire-eggs/CivOne), a fork of CivOne | Kevin Routley |
| since 2025 | [CivOneX](https://github.com/ChrisWiGit/CivOne), continues the fire-eggs fork | Christian Wimmer |
| since 2026 | [Scifilization](https://github.com/mwerneburg/Scifilization), a fork of CivOne with a science-fiction story | Michael Werneburg |
| since December 2026 | This fork, with the look of 1991 | qwertz1988 |

[OpenCiv1](https://codeberg.org/rhorvat/OpenCivOne) is a separate rewrite. It was read to compare the
rules; none of its code is used here. More in [docs/history.md](docs/history.md).

## Contributing

Please read the [style guide](docs/style-guide.md) before adding a picture. The most important rule:
never add a file of the 1991 game or a picture cut from one.

## Legal

- **Licence:** GPL-3.0-or-later, like Scifilization. See [LICENSE](LICENSE), [NOTICE](NOTICE) and
  [AUTHORS](AUTHORS).
- **The 1991 game:** its art, music and texts belong to their owners and are not part of this project.
  The screenshots on this page show some of it, only to illustrate how the game looks.
- **Trademark:** "Civilization" belongs to its owner. This is an unofficial, non-commercial fan
  project, not affiliated with or endorsed by the owner, Sid Meier or MicroProse.

---

*Scifilization's own README, with macOS and Linux instructions, the decision logger and the project
layout, follows below this line.*

# Scifilization

A "Civilization I" remake in C#, forked from the original CivOne project and extended with a sci-fi storyline, improved AI, procedural map generation, and a machine-learning decision logger.

Licensed under [GPL-3.0-or-later](LICENSE). Forked from the CC0 original — see
[NOTICE](NOTICE) for how the two fit together, [AUTHORS](AUTHORS) for who wrote
what, and [PROVENANCE.md](PROVENANCE.md) for where the art and map data came
from. No original Civilization I assets are included, and none are required.

---

## Installing

### macOS (Apple silicon)

Download `Scifilization-<version>-macos-arm64.dmg` from the
[latest release](https://github.com/mwerneburg/Scifilization/releases/latest), open it, and
drag **Scifilization** to Applications. Nothing else needs installing: the .NET runtime and
SDL2 are inside the app.

The app is not notarized, so the first launch is refused with a warning that Apple cannot
check it. Open **System Settings → Privacy & Security**, scroll down, and click **Open
Anyway**. (On macOS 14 and earlier you can instead right-click the app and choose **Open**.)
After that it opens normally.

### Intel Macs and Linux

Build from source (below). Linux builds have not been tested yet.

---

## Building from source

| Tool | Version | Notes |
|------|---------|-------|
| .NET SDK | 10.0+ | `runtime/sdl` targets net10.0 |
| SDL2 | 2.x | the only native library the game loads |
| Python 3 | 3.10+ | optional — only for the analysis notebook and the website |

```bash
# macOS
brew install dotnet sdl2
# Debian / Ubuntu: install the .NET 10 SDK, then
sudo apt install libsdl2-2.0-0
```

```bash
# Debug build + run (macOS; on Linux use -c DebugLinux / ReleaseLinux)
dotnet build runtime/sdl/CivOne.SDL.csproj -c DebugMacOS
runtime/sdl/bin/Debug/net10.0/CivOne.SDL

# Release build + run
dotnet build runtime/sdl/CivOne.SDL.csproj -c ReleaseMacOS
runtime/sdl/bin/Release/net10.0/CivOne.SDL
```

The `build.sh` script at the repo root does both builds and launches the release binary.
`CivOne.SDL --version` prints the version, which lives in `shared/Properties/AssemblyInfo.cs`.

To build the Mac app and DMG yourself, run `tools/package_mac.sh`; the DMG lands in `bin/`.

Game data (saves, assets, logs) is stored in `~/Library/Application Support/CivOne/` on macOS.
The game copies its bundled defaults there on launch, skipping any file that is already
present.

---

## Save files

Save files live in `~/Library/Application Support/CivOne/saves/` and are not tracked by git. The format is `.cos` (a custom text serialisation). You can load them from the in-game menu.

---

## Decision logger and analysis notebook

The game logs AI decisions to `~/Library/Application Support/CivOne/data/decisions.jsonl` while it runs. Each line is a JSON record describing a settler action, city production choice, or game outcome. The file is append-only across sessions.

To analyse the log:

```bash
# Install Python dependencies (one-time)
pip3 install pandas scikit-learn matplotlib jupyter

# Open the notebook
jupyter notebook notebooks/decision_analysis.ipynb
```

The notebook fits decision trees to the logged data and shows feature importances, action distributions, and score correlations. It is intended to drive future improvements to the AI.

### Keeping the notebook clean in git

Jupyter embeds chart images and cell outputs in the `.ipynb` file after you run it. We use [nbstripout](https://github.com/kynan/nbstripout) to strip those automatically on `git add` so commits stay small and diffs stay readable.

After cloning, run this once:

```bash
pip3 install nbstripout
nbstripout --install
```

That's it. The `.gitattributes` file at the repo root wires the filter in; `nbstripout --install` registers the filter command with your local git config. You won't need to think about it again.

---

## Project layout

```
src/                    Core game library (netstandard2.0)
runtime/sdl/            SDL2 frontend (net10.0, the binary you run)
  src/Runtime.cs        Asset installation, window management
  Resources/defaults/   Bundled assets copied to Application Support on launch
design/                 Source artwork and design notes (not shipped)
notebooks/              Analysis tools
  decision_analysis.ipynb
.gitattributes          nbstripout filter for notebooks
```

---

## Game rules and features

See [`docs/README.md`](docs/README.md) for a full description of game rules, rule changes from the original, terrain generation, display configuration, the debug menu, and known issues.

---

## Contributing

The main branch is `master`. There are no automated tests; the game is the test. Build, play, and report bugs as issues or discuss in whatever channel you're using.

The `CLAUDE.md` file at the repo root contains coding guidelines used when working with Claude Code — keep changes surgical, match existing style, no speculative abstractions.

---

## Color codes

# ─── Cassette theme (runtime overrides, always safe) ────────────────────────
    0  transparent        (  0,  0,  0)  pass-through — does not paint
    1  BG0                ( 10,  8,  6)  deepest near-black background
    2  BG1                ( 18, 16,  9)  panel fill
    3  BG2                ( 27, 24, 16)  raised surface
    4  BG3                ( 38, 34, 26)  input well
    5  BORDER             ( 58, 49, 34)  dark brown — outlines / dividers
    6  INK_LOW            (106, 90, 60)  warm mid-brown — shadow / disabled
    7  INK_MID            (179,156,114)  warm tan — labels / mid tone
    8  INK_HIGH           (244,230,200)  cream — highlights / main text
    9  PHOS_GHOST         ( 32, 21,  8)  very faint amber
   10  PHOS_FAINT         ( 61, 42, 16)  faint amber
   11  PHOS_DIM           (192,120, 24)  dim amber — meter fill
   12  PHOS               (240,160, 48)  phosphor amber accent
   13  PHOS_GLOW          (248,192, 96)  bright amber / gold
   14  OK                 ( 93,181, 54)  green status
   15  WHITE              (248,244,236)  near-white
   16  ALERT              (196, 40, 32)  red alert
   17  CYAN               ( 58,172,204)  info blue
   18  OCEAN              ( 22, 80,128)  deep ocean blue

# ─── SP257 grays ─────────────────────────────────────────────────────────────
   19  (236,236,236)  near-white gray
   20  (216,216,216)  light gray
   21  (200,200,200)  light-mid gray
   22  (184,184,184)  mid-light gray
   23  (168,168,168)  mid gray
   24  (152,152,152)  mid-dark gray
   25  (132,132,132)  medium gray
   26  (116,116,116)  dark-mid gray
   27  (100,100,100)  dark gray
   28  ( 84, 84, 84)  darker gray
   29  ( 68, 68, 68)  very dark gray
   30  ( 52, 52, 52)  near-black gray
   31  ( 32, 32, 32)  almost black
   32  ( 16, 16, 16)  near-black

# ─── SP257 terrain greens ────────────────────────────────────────────────────
   33  (108,176, 84)  bright mid green (grassland)
   34  (108,164, 68)  mid green
   35  (108,152, 60)  medium olive green
   36  (108,144, 48)  olive green
   37  (112,144, 48)  olive / dark yellow-green (forest shadow)
   38  ( 88,112, 32)  dark olive green (forest canopy shadow)
   39  (156,188, 96)  yellow-green (forest canopy lit)
   40  ( 36,128,  0)  rich forest green
   41  ( 32, 88,  0)  dark forest green
   42  ( 56,120, 16)  deep green
   43  ( 92,152, 44)  medium green
   44  (132,184, 84)  light green
   45  (176,216,136)  pale mint green

# ─── SP257 earth / tan ───────────────────────────────────────────────────────
   46  (160,100, 48)  tan / leather brown
   47  (200,152, 96)  light tan / sand

# ─── SP257 dark reds ─────────────────────────────────────────────────────────
   48  ( 84,  0,  0)  dark red / maroon
   49  ( 64,  0,  0)  very dark red

# ─── SP257 miscellaneous ─────────────────────────────────────────────────────
   50  (252,232,216)  light peach / cream
   51  ( 84, 88,160)  slate blue-purple
   52  ( 24,144, 24)  vivid green
   53  (  0,168,168)  teal
   54  (252,168, 92)  warm orange
   55  (252,152, 64)  orange
   56  (188,180, 84)  yellow-tan / khaki
   57  (168,168,168)  mid gray (duplicate of 23)
   58  ( 84, 84, 84)  dark gray (duplicate of 28)
   59  (116,116,236)  periwinkle blue
   60  (164,244,164)  pale mint / light green
   61  (136,236,232)  pale cyan / light teal
   62  (132, 64,  0)  dark brown
   63  (112, 56,  0)  darker brown
   64  (236,232,168)  pale yellow / straw
   65  ( 64, 32,  0)  very dark brown

# ─── SP257 blues ─────────────────────────────────────────────────────────────
   66  ( 84, 72,160)  dark blue-purple
   67  ( 84, 76,168)  medium blue-purple
   68  ( 84, 84,180)  mid blue
   69  ( 88, 96,192)  blue
   70  ( 96,108,200)  medium-light blue
   71  (100,124,212)  light-mid blue
   72  (108,140,224)  light blue
   73  (116,156,236)  pale blue

# ─── SP257 gold / yellows ────────────────────────────────────────────────────
   74  (228,216,  0)  bright yellow-gold
   75  (204,196,  0)  gold
   76  (180,172,  0)  dark gold
   77  (156,152,  0)  olive gold
   78  (132,128,  0)  dark olive
   79  (112,108,  0)  very dark olive
   80  ( 88, 84,  0)  near-black olive
   81  ( 64, 64,  0)  darkest olive

# ─── SP257 plains / grassland gradient ──────────────────────────────────────
   82  (248,252,216)  near-white yellow-green
   83  (236,232,168)  pale straw (same as 64)
   84  (236,232,168)  pale straw
   85  (224,224,152)  light yellow-green
   86  (208,216,136)  light straw-green
   87  (192,204,120)  straw-green
   88  (172,196,108)  light olive-green
   89  (156,188, 96)  yellow-green (same as 39)
   90  (120,196, 92)  mid green (plains)
   91  (112,184, 80)  medium green
   92  (104,172, 68)  grass green
   93  (100,164, 56)  darker grass green
   94  ( 96,152, 48)  dark grass
   95  ( 92,144, 40)  dark olive grass

# ─── Wave cycling (animated) ────────────────────────────────────────────────
   96  (210,235,248)  WAVE_FOAM  — surf white
   97  (130,200,230)  WAVE_SURF  — light cyan-blue
   98  ( 58,172,204)  WAVE_MID   — mid-blue
   99  ( 28, 95,150)  WAVE_BASE  — dark wave
  100  ( 20, 70,120)  trough 1
  101  ( 15, 55, 98)  trough 2
  102  ( 12, 45, 80)  trough 3
  103  ( 10, 35, 65)  trough deepest

# ─── SP257 extra blues (unit flag / civ colours range) ───────────────────────
  104  ( 84, 72,160)  dark blue-purple
  105  ( 80, 80,176)  medium blue-purple
  106–113            medium blues (similar to 70–73)

# ─── 116–129: black (0,0,0)  ─────────────────────────────────────────────────
# ─── 130–225: magenta (252,84,252) — AVOID, chroma-key / unused ──────────────

# ─── SP257 skin / portrait tones ────────────────────────────────────────────
  226  (188,240,252)  pale blue-white
  227  (144,200,216)  light steel blue
  228  (108,160,184)  steel blue
  229  ( 76,124,152)  mid steel blue
  230  ( 48, 92,120)  dark steel blue
  231  ( 28, 60, 88)  very dark steel blue

# ─── SP257 earth browns ─────────────────────────────────────────────────────
  232  (204,180,128)  light sand
  233  (184,160,104)  sand
  234  (168,140, 80)  tan
  235  (148,120, 60)  mid brown
  236  (128,104, 44)  brown
  237  (112, 88, 28)  dark brown
  238  ( 92, 72, 16)  darker brown
  239  ( 76, 56,  4)  very dark brown
  240  ( 56, 40,  0)  near-black brown
  241  ( 40, 28,  0)  darkest brown

# ─── SP257 gold / orange ────────────────────────────────────────────────────
  242  (252,192, 88)  light gold
  243  (248,172, 56)  gold
  244  (244,156, 24)  deep gold / amber
  245  (244,140,  0)  saturated amber

# ─── SP257 reds ─────────────────────────────────────────────────────────────
  246  (220,152,152)  pink / pale red
  247  (188, 60, 60)  mid red
  248  (156,  0,  0)  deep red

# ─── SP257 skin tones ───────────────────────────────────────────────────────
  249  (248,204,156)  very light skin
  250  (224,176,128)  light skin
  251  (204,152,100)  medium skin
  252  (184,128, 80)  mid-dark skin
  253  (164,104, 60)  warm brown skin
  254  (144, 84, 40)  dark skin
  255  (124, 64, 28)  dark brown skin

  For drawing animals the most useful ranges are: 1–8 (cassette grays/tans for outlines and shading), 33–45 (greens, for
  forest creatures), 46–47, 62–65, 232–241 (earth browns/tans for fur), 54–55, 242–245 (orange/gold for warm-toned
  animals).
