# Changelog

Changes of "Scifilization - back to 1991" (branch `original-graphics`) against
[Scifilization](https://github.com/mwerneburg/Scifilization) 2.5.0.

## Unreleased

### Changed after beta 2

- Nuclear revenge: only the victim and its allies fire back, two missiles each, no longer every nation in range. Computer
  players know it, so a nation without missiles and without an armed ally is no longer safe.
- Full retaliation: more than two bombs on the same nation in one turn, and the victim and its allies fire all they have
  within ten turns, up to one missile at each city of the striker together. Missiles that are shot down do not count as a bomb.
- The first bomb of a game and a full retaliation are headlines in the newspaper, with a picture each in the graphics
  of 1991. The other strikes of a full retaliation make news only where they hit the player.

### Added

- The levels of difficulty are explained: content citizens, price of research, the rivals, barbarians.
- Small maps allow as many nations as large ones. A "!" and a warning show when it gets crowded.
- The page "Ways to win" explains each way in full, with its numbers.
- No year ends the game any more: the ending by score in 2100 is gone, and play goes on until somebody wins or you lose.
  Only the aliens' story has an end, 200 turns after their signal (more on wider maps) instead of the year 2200.
- Moving units and explosions are a quarter shorter.
- Explosions are seen everywhere on the map. In a larger window only those at the top left were.
- Units on the city screen are drawn smaller, at three quarters of their size.
- The mouse wheel zooms the map. With Shift, or sideways, it moves the map.
  It zooms to the square under the mouse, and now also in, up to three times the normal size. The map glides from
  one size to the next, in small steps, instead of jumping.
- In the graphics of 1991 the picture of a discovery comes slowly out of the white board, as it did then. The first
  key shows it whole, the next one goes on. Without "Animations" it is there at once.
- Zoomed out, the map keeps its look: terrain, units and cities no longer lose every other line, and
  the cities' names stay readable.
- Vesta's portrait keeps its colours beside another advisor's window.
- In the graphics of 1991 Vesta is an advisor with a portrait of her own, in the same place as the others.
  She explains research before the Science Advisor asks, not on top of his question.
- A right click on a building or wonder in the city, or on anything in the production menu, opens its page in the Civilopedia.
- W is Wait, as in 1991, and goes only through units that still have moves and no orders. It used to wake the next
  fortified or sentried unit, which is now Shift+W. Z still waits too.
- The Haudenosaunee are called Iroquois.
- Started without a shortcut on the Windows desktop, the game offers to make one: yes, not now, or do
  not ask again. Setup, Settings has it too. A shortcut to any copy of the game counts, whatever its name.
- The history playback shows plain land with small cities in the colours of their nations. A city covered five by five
  squares before, sea included, and the land of a blue nation looked like water. Epic maps fit a small window.
- The score at the end of a game lists the destroyed nations too, each with its best score and its line up to its fall.
- Nuclear deterrence, a new choice on the Rules page (on by default, never in "Only 1991", and off in games saved
  before it): computer players build the Manhattan Project and then up to one missile for every enemy city, and keep
  some of them on submarines. Nobody starts a war against a nation that could answer with enough missiles, and peace
  holds better with it: those at sea count in full, those in cities by half, and an ally's count as well. This protects
  the player too. Who uses the bomb on people gets two missiles back from the victim and from every other nation in
  range, and these answers are no crime of their own. A nation that has lost half its cities fears nothing any more.
- The Atomic Agency (menu "Advisors") shows everybody's missiles, in cities and at sea, and how many would come back
  after a first strike.
- A beaten Bomber is shot down in only 20% of cases, or 80% where a SAM Battery, a Mobile SAM or a Fighter stands.
  Otherwise it flies home. Not in "Only 1991".
- Fixed: who was given or stole the very technology they were researching went on with it, paid for it once
  more and held it twice, which also made every later one dearer. Now the work goes into the next one.
- Fixed: in "Only 1991" barbarians who held a city built Pikemen and other new units there, and a nation that retook
  the city got them.
- Fixed: a computer player's city that was short of shields scrapped a submarine at sea and lost the missiles aboard.
- New technology: Stealth (Superconductor and Robotics). It allows the Stealth Bomber.
- Stealth Bomber (16/2/12, 240 shields, fuel for two turns): SAM Batteries do not triple the defence
  against it, it is shot down half as often, and others see it only from the next square.
- The Fusion Infantry has a new map picture, and the Fighter is a jet of our own instead of the sprite of 1991. Gozira and the Leviathan are gray.
- From Industrialization on, computer players sign alliances with nations they know, two at most, without
  a common giant to fear. Who attacks one of them meets the other. They do not attack their own ally,
  an ally of both sides stays out, and a war between two allies ends the alliance. Not in "Only 1991".
- Scifilization's commits up to 224f63c6: its new icons for Knights and Cavalry, the Senate meets on every
  third act of sabotage, and the reports count Research Grants.
- Fixed: who chose the graphics of 1991 at the very first start still saw Scifilization's amber picture once.
- "New Game (as last)" in the main menu starts another game with the same kind of world, or the same
  Earth, and the same difficulty and answers, and only asks for the tribe and the name. "Customize
  World" asks everything, and the very first new game begins there too. The Earth maps are fixed, so
  they ask everything but the world. Escape in "Customize World" leads back to the menu instead of an
  empty screen.
- On wider maps the years pass more slowly, because the ways are longer: 2100 comes after 975 turns on a large
  map, 1300 on a huge one and 2600 on an epic one. Normal and smaller maps keep their 650. Research, building
  and growth take as many turns as before, and older saves keep their calendar.
- A new game asks its questions one page after the other, each with a picture and a help text: the
  style, the nations and their number, units and technologies, land, story, rules, ways to win and the
  palace. The style, "Scifilization by Werneburg" or "Scifilization 1991", is only the look and changes
  at once; it has no say in the other answers. They start from those of the last new game. The last
  page sums them up and leads back to each, and every game saves its own.
- New choices: only the 14 nations of 1991, only the units, buildings and wonders of 1991 (before, only
  the technologies could be left out), and with or without the resources, the wooded hills, the new
  improvements, war until a treaty, and civil war. Without the resources the oases and the gold in the
  mountains are back.
- "Only 1991" now brings the rules of 1991 along, not only its units and buildings; "Everything" keeps
  Scifilization's. Cities grow to 10 without an Aqueduct, Despotism takes one off every yield above 2,
  a Mfg. Plant replaces the Factory's bonus, three trade routes pay and only the sender, elected
  cities in the mood grow every turn, units cost shields under every government but Despotism, a riot
  topples a Democracy but burns nothing, and corruption, science, happiness and the Barracks' upkeep
  count as then. Computer players get the head start of 1991: cheaper production and growth with each
  level, no upkeep, no pollution; on the two easiest levels they attack the player at half strength.
  Prices, moves, prerequisites and expiry dates follow 1991 as well, and the SETI Program is back.
- "Graphics of 1991" in the in-game options changes the look in the middle of a game. The first start
  asks which graphics to use; afterwards the game starts the way it was left.
- Without the aliens the race to space is that of 1991: the Apollo Program and the spaceship parts are
  enough, the voyage takes 6 to 45 years, the first ship to land wins, and a ship is lost when its
  capital falls. The computer players race too.
- Stalin and Mao lead their nations again in the graphics of 1991.
- Emissaries as in 1991: when units of two civilizations stand side by side, the rival asks for an
  audience, which you may refuse. The leaders receive in the layout of 1991.
- Diplomacy: exchange embassies, buy or sell an advance, give gold, have them join your war, withdraw
  their troops or make peace with another, and sign a treaty of 20, 50 or 100 turns. A treaty now
  binds the player too: an attack on a partner asks first and is remembered.
- More diplomacy: buy, sell or swap a city, tribute every turn in either direction, an alliance against
  the strongest civilization, a trade embargo, and threats: gold, an advance or a city, or it is war.
  A rival who turns down a request hears no other for 8 turns.
- Rules of 1991: civilizations that meet are at war until they sign a treaty (new games only; the
  computer players mostly sign at once), an empire with four or more other cities splits in a civil
  war when its capital falls, a barbarian leader caught alone pays 100 gold, and the SDI Defense
  (Superconductor) shoots down nuclear weapons over one city and the squares beside it.
- "Ways to win" for a new game: the colony in space, the Dome, the world economy
  and culture can each be left out. Conquest always counts. The choice is saved with the game.
- The Germans, French, Americans and Inca are back beside the nations that had replaced them. Up to
  14 rivals on every map size, each with a nation and a colour of its own.
- "Credits" in the start menu: the people behind this game, from 1991 over CivOne, CivOneX and
  Scifilization to this fork.
- The Science Advisor asks which advance to research, in a window over the map as in 1991. The Domestic Advisor reports disorder, an emptying treasury
  and buildings sold for debt, instead of the newspaper.
- Five units, for the human and the computer players, with map icons, encyclopedia pages and pictures:
  Pikemen (Feudalism; half again as strong against riders), Dragoons (Gunpowder), Machine Gunners
  (Steel), the Mobile SAM (Rocketry; attacks aircraft only, strong against them, helpless against
  ground units) and the Attack Helicopter (Robotics; lands on any ground, two attacks a turn, half
  again as strong against tanks). Fighters and Reaper Drones are twice as strong against helicopters.
  Their map icons exist in both looks, 1991 and Scifilization.
- Combat Analysis, on by default (in-game options): after each of your battles a window
  shows both units with every bonus, the strengths, the chance, and the two numbers that were
  rolled. Any key closes it, then the explosion plays.
- The palace of 1991, with the original pictures: as the score grows, the player adds sections in
  three styles and gardens. A new game asks whether you want it; the World menu shows it.
  A tiny one stands in the side bar.
- The music and sounds of 1991: the title, the story, each nation's tunes for its leader, its
  discoveries, wonders, conquests and the palace, riots, celebrations, the endings, new
  buildings, battles won and lost, air raids and nuclear blasts. They come from the player's
  1991 sound driver (ASOUND.CVL), which the game runs in a small 8086 and AdLib emulation.
  They play with either graphics; "Music and Sound" in the in-game options turns them off.
- The in-game options stand in two columns, so the longer list still fits the small screen.
- With those files, the city view is the one of 1991: houses that follow the age, all its
  buildings and wonders, the people, and the walks for a founding, a riot, a celebration
  and a conquest. What the original had no picture for appears as its encyclopedia picture
  when it is built.
- With those files, the title reads Back to 1991 - Werneburg's SCIFILIZATION in the letters of the 1991 logo, put
  together while the game runs; the S and the F are drawn for it (tools/new_art/title.py).
- With those files, the intro and title, new game, Customize World, discoveries, newspaper,
  nuclear blast, conquest and defeat are the screens of 1991. The intro plays at each start
  (any key skips it, `--skip-credits` turns it off).
- With those files, 53 event pictures have the colours and grain of 1991, coloured from
  Scifilization's own plates, with long captions on several lines. The 18 leaders the
  original did not have are new, generated with ChatGPT and Gemini after descriptions of
  the real people, each with a neutral, a smiling and an angry face
  (tools/new_art/take_leader.py), and the five visitors are in colour (tools/new_art/pack_scenes.py).
- The files of the 1991 game are found by themselves in a folder beside the program (`Civ1` in the
  download), also inside further folders. Without them the first start asks once.
- tools/package_windows.ps1 builds a download for Windows that is only unpacked and started.
- Setup > Original Civ 1 files: choose the folder of your own copy of the 1991
  game (Shift+F1 on the title screen, or start with `--setup`). The files are read
  there and never copied.
- With those files, the map is drawn in the original graphics: terrain, coasts,
  rivers, specials, roads, improvements, fog, the 28 original units, cities and
  the players' colours. Forested hills are the original hills with original trees
  on top, and join up with bare hills. Salt flats are the original desert, bleached.
  Lakes look like sea, as in 1991. City squares
  no longer show the three marks for wonders, capital and blocked growth.
- With those files, city squares have the original numbers and names, and a rioting
  city shows the unhappy citizen. Starving, celebrating and cursed cities are not
  marked on the map, as in 1991.
- With those files, the game's text is in the original font, menus, dialogs and the
  side bar are the grey panels of 1991, and the reports and other screens are blue
  instead of amber. The small map, the world map and the science lamp follow.
- With those files, the city screen is the one of 1991, with the Info, Happy, Map
  and View pages. It grows with the canvas. Scifilization's additions are fitted in:
  the production queue and a missing material under the shields, and growth,
  treasury, corruption, output, culture and the governor in a Data panel (a page of
  its own at 320x200). Sell a building with the red mark beside it.
- With those files, the 12 leaders that both games have receive you in the throne room of
  their government, with their changing faces. The other leaders stand
  there too, in portraits of our own. The ministers of 1991 bring their
  messages, and stand in the title bar of their reports.
- With those files, everything that the 1991 game did not have is drawn in its style:
  the added buildings and wonders (city screen and Civilopedia), inventions, units,
  salt flats and forested hills in the Civilopedia, and on the map iron, copper, salt,
  terraces, moisture farms, transport tubes and the Olvir's improvements. 17 of the
  original wonders show their picture from the original sheets. The drawings are ours
  (tools/new_art).
- With those files, the Civilopedia has the white pages of 1991 with the original
  pictures of advances, units, buildings and terrain and the original stories. What a
  thing does follows in Scifilization's words, because its rules differ. A discovered
  advance shows its page too. The Marketplace has its small picture in the city screen.
- With those files, all units that Scifilization added have new drawings in the style
  of 1991 (src/Original/NewUnitArt.cs); the Sea Caravan has the original Sail. The
  versions they were chosen from are in tools/unit_art.
- With those files, a destroyed unit shows the original explosion, which lasts about a second.
- Submarines carry up to 16 nuclear missiles, and nothing else. The missiles
  rest aboard at the end of a turn. In port, put them on sentry to take them along.
  Computer players at war use one for nuclear missiles that cannot reach the enemy from
  their port.

### Changed

- Instant Advice, End of Turn, Animations, Enemy Moves and Civipedia Text stay as last switched, for new
  games and older saves too. Before, each saved game had its own.
- Colosseum, City Walls, SAM Battery, SDI Defense, Aqueduct and Sewer System can no longer be forbidden:
  the options Circuses, Barricades and Aqueducts are gone.
- Setup no longer offers "AutoSave", which did nothing: the game always saves by itself.
- Computer players no longer aim for a victory that the game leaves out.
- Cursed wonders, the palace and the loss of shields when production changes belong to each game and
  have left the in-game options. Older saves keep what was set.
- With the 1991 graphics on, the last screens that still had Scifilization's look have the
  original's: the spaceship is shown part by part in its dock, reports have their coloured pages,
  messages from space appear among the stars, transport tubes are glass pipes, and the game starts
  with its own title at once.
- A destroyed civilization is gone for good. Before 1 AD another one used to appear in its place,
  in the same colour.
- The Senate signs any peace under Republic too, not only under Democracy.
- Saves, settings and art are kept in `%LOCALAPPDATA%\MyScifilization`, so this
  fork and the official game no longer share the folder `CivOne`. Copy old saves
  from `CivOne\saves` to `MyScifilization\saves` to go on with them.

- Changing what a city builds keeps its shields, as in Civ 1. The old rule is
  back when a new game is started with "Changes lose shields".

### Fixed

- After switching "Graphics of 1991" in the options, the menus of the menu bar kept the background of the
  other look.
- "Only 1991" could not build Transports, Submarines, Carriers, Cruisers or Battleships: they asked
  for a Shipyard, which 1991 did not have.
- Without aliens, the technologies and buildings only the visitors could teach no longer show up in
  the Civilopedia as if they could be reached.
- Setup, Game Options: "Enemy Moves" and "Civipedia Text" lead back to their own row.
- Alien cities and their coastal farms are drawn in the style of 1991 too.
- The Combat Analysis window was cut off at window sizes above 320x200.
- The map screen no longer waits forever when another player's turn leaves a message.
- In a city or a fortress the unit that lost the battle dies. Before, it could be another one
  that had not fought.
- The trade report crashed while you had no city.
