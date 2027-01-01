// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	// What a new game contains, asked one question after the other between the difficulty and
	// the tribe. The style is only the look, and changes at once; it has no say in the other
	// answers, which start from those of the last new game. The last page shows them all.
	[Expand, OwnPalette]
	internal partial class GameChoices : BaseScreen
	{
		// A row either is an answer, or, with a State, switches something and stays on the page.
		private sealed class Row
		{
			internal string Text = "", Help = "";
			internal Action? Choose, Mark;   // Mark: as soon as the row is marked
			internal Func<bool>? State;
			internal bool Enabled = true;
			internal Func<Bytemap[]>? Picture;
		}

		private sealed class Page
		{
			internal string Title = "", Question = "";
			internal Func<Row[]> Rows = null!;
			internal int HelpLines = 4;   // more take their room from the answers
			internal Func<int> Current = () => 0;
			internal Func<string> Answer = () => "";
		}

		private readonly int _roomFor;   // civilizations that the map holds in comfort
		private readonly Action<int> _done;
		private readonly Action _back;
		private Page[] _pages;

		private Choices _choices;
		private bool _aliens, _newAdvances;
		private Victories _victories;
		private int _civilizations;
		private bool _look;   // the graphics of 1991, as last chosen

		private int _page, _cursor;
		private bool _fromSummary, _update = true;
		private Row[] _rows = null!;
		private Rectangle[] _rowRects = Array.Empty<Rectangle>();

		private const Victories WithAliens = Victories.Dome;

		private bool Has(Choices choice) => (_choices & choice) != 0;
		private void Set(Choices choice, bool on) => _choices = on ? _choices | choice : _choices & ~choice;

		private int MostCivilizations => Math.Min(Game.MostCivilizations,
			Common.Civilizations.Count(c => c.PreferredPlayerNumber > 0 && !Game.EarthMapExcludes(c) && Joins(_choices, c)));

		// Whether a tribe can be in the game that these choices make.
		internal static bool Joins(Choices choices, ICivilization civ) => (choices & Choices.AllNations) != 0 || Game.IsNationOf1991(civ);

		private void Show(bool of1991)
		{
			if (Settings.OriginalGraphics == of1991) return;
			Settings.OriginalGraphics = of1991;
			Dress();
			_pages = MakePages();   // the palace comes and goes with the pictures of 1991
			_update = true;
		}

		private Row Look(string text, string help, bool of1991) =>
			new() { Text = text, Help = help + " Only the look: units, technologies, aliens and rules are asked next.", Mark = () => Show(of1991), Choose = () => _look = of1991, Picture = Sights };

		private Row Answer(string text, string help, Action choose, Func<Bytemap[]> picture) =>
			new() { Text = text, Help = help, Choose = choose, Picture = picture };

		private Row Switch(string text, string help, Choices choice, Func<Bytemap[]> picture) =>
			new() { Text = text, Help = help, State = () => Has(choice), Choose = () => Set(choice, !Has(choice)), Picture = picture };

		private static Row Continue(string help, Func<Bytemap[]> picture) => new() { Text = "Continue", Help = help, Picture = picture };

		private string On(params (Choices Choice, string Name)[] all)
		{
			string[] on = all.Where(a => Has(a.Choice)).Select(a => a.Name).ToArray();
			return on.Length == 0 ? "none" : on.Length == all.Length ? "all" : string.Join(", ", on);
		}

		// Each says what to do and when it counts, for the level and the map just chosen; the
		// numbers are those of the rules (Game.CheckPaxMercatoria and its neighbours).
		private (Victories Way, string Name, string Help)[] Ways
		{
			get
			{
				uint hold = Game.HoldOfLevel(Settings.Difficulty);
				const string Standing = "Three rivals must still stand, or two in a game of up to five.";
				return new[]
				{
					(Victories.Economy, "World economy", $"Learn Banking and earn {Game.EconomicLeadMargin.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture)} times as much as the next largest economy, {hold} turns in a row at your level. Begin no war, and tie half of your rivals to you by trade routes, tribute or defense pacts. {Standing}"),
					(Victories.Culture, "Culture", $"Learn Philosophy and have the most culture per citizen, a tenth ahead of every rival, {hold} turns in a row at your level. It counts once half the world's people know Electronics. Half of your rivals must know you by trade, embassy or pact. Begin no war. Three rivals must still stand, two in a game of up to five."),
					(Victories.Diaspora, "Colony in space", _aliens
						? $"Build the Apollo Program and a spaceship; its fuel comes only through the aliens. After landing, supply the colony {Game.DiasporaStreakTarget} turns in a row from a city with Mission Control. If that city or building is lost, the count begins again. Landing alone does not win."
						: "Build the Apollo Program, then structurals, components and modules (Space Flight, Plastics, Robotics), and launch. The flight takes 6 to 45 years, less with more engines. The first to land wins. Whoever loses the capital loses the ship, even in flight."),
					(Victories.Dome, "The Dome", _aliens
						? "Five wonders together shield the Earth: Sensor Net, Kinetic Ring, Power Core, Emitter Array and Command Hub. It does not matter who builds them or where. Complete before the aliens' signal is heard, they win the game. After it they protect the Earth, and the story goes on."
						: "The nations build the Dome together against the visitors. This needs aliens.")
				};
			}
		}

		private bool CanWin(Victories way) => _aliens || (way & WithAliens) == 0;

		private Page[] MakePages()
		{
			var pages = new List<Page>();
			// Without the files of 1991 there is only one look.
			if (Settings.OriginalFolder.Length > 0)
				pages.Add(new()
				{
					Title = "Style", Question = "How should the game look?",
					Current = () => _look ? 1 : 0,
					Answer = () => _look ? "Scifilization 1991" : "Scifilization by Werneburg",
					Rows = () => new[]
					{
						Look("Scifilization by Werneburg", "The graphics by Michael Werneburg.", false),
						Look("Scifilization 1991", "The graphics of your copy of 1991.", true)
					}
				});
			pages.AddRange(new Page[]
			{
				new()
				{
					Title = "Nations", Question = "Which nations can take part?",
					Current = () => Has(Choices.AllNations) ? 1 : 0,
					Answer = () => Has(Choices.AllNations) ? "all" : "the 14 of 1991",
					Rows = () => new[]
					{
						Answer("The 14 of 1991", "Romans, Babylonians, Germans, Egyptians, Americans, Greeks, Indians, Russians, Zulus, French, Aztecs, Chinese, English and Mongols.", () => Set(Choices.AllNations, false), () => Units(0, 7)),
						Answer("All nations", "The 14 of 1991 and those that came later, such as the Japanese, Persians, Incas and Iroquois.", () => Set(Choices.AllNations, true), Peoples)
					}
				},
				new()
				{
					Title = "Civilizations", Question = "How many civilizations?",
					Current = () => MostCivilizations - _civilizations,
					Answer = () => _civilizations > _roomFor ? $"{_civilizations}, crowded" : $"{_civilizations}",
					Rows = () => Enumerable.Range(3, MostCivilizations - 2).Reverse().Select(n => Answer($"{n} civilizations{(n > _roomFor ? " !" : "")}",
						(n > _roomFor ? $"Warning, too crowded: this map has room for about {_roomFor}. Some will start only a few steps apart, with land for one or two cities each."
							: n == 7 ? "The most there could be in 1991." : n > 7 ? "More than in 1991: the world fills up early, and turns take longer." : "Much room for everyone.") + " Your own is counted.",
						() => _civilizations = n, () => Units(0, n))).ToArray()
				},
				new()
				{
					Title = "Units and wonders", Question = "What can be built and researched?",
					Current = () => _newAdvances ? 1 : 0,
					Answer = () => _newAdvances ? "everything" : "only 1991",
					Rows = () => new[]
					{
						Answer("Only 1991", "The units, technologies, city improvements and wonders of 1991, and its rules for growth, trade, upkeep and happiness. With aliens, what their story needs is there too.", () => _newAdvances = false, Army1991),
						Answer("Everything", "Also the new ones, for example Pikemen, Dragoons, Machine Gunners and Attack Helicopters, the Harbour, Stonehenge and the technologies after first contact.", () => _newAdvances = true, ArmyNew)
					}
				},
				new()
				{
					Title = "Land", Question = "What is new in the land?",
					Answer = () => On((Choices.Resources, "resources"), (Choices.NewTerrains, "terrains"), (Choices.NewImprovements, "works")),
					Rows = () => new[]
					{
						Continue("Go on with what is marked. Without any of these the land is that of 1991.", Land),
						Switch("Resources", "Iron, coal, copper, oil and salt. Whoever lacks one pays half again as much for what needs it. Without them the bonuses are those of 1991, with oases and gold.", Choices.Resources, Resources5),
						Switch("New terrains", "Wooded hills, which are both forest and hills. Without them they are plain hills.", Choices.NewTerrains, WoodedHills),
						Switch("New improvements", "Terraces, moisture farms and sea tubes, and later the raising, lowering and planting of land.", Choices.NewImprovements, Works)
					}
				},
				new()
				{
					Title = "Story", Question = "What may happen?",
					Answer = () => _aliens ? Has(Choices.CursedWonders) ? "aliens, curses" : "aliens" : Has(Choices.CursedWonders) ? "curses" : "none",
					Rows = () => new[]
					{
						Continue("Go on with what is marked.", Visitors),
						new Row { Text = "Aliens", Help = "A signal from the stars, visitors, and the struggle that follows. Without them there is no Dome, and the race to space is that of 1991.", State = () => _aliens, Choose = () => _aliens = !_aliens, Picture = Visitors },
						Switch("Cursed wonders", "Some wonders may bring something dark into the city that builds them.", Choices.CursedWonders, Curse)
					}
				},
				new()
				{
					Title = "Rules", Question = "Which rules?",
					Answer = () => On((Choices.WarUntilTreaty, "war"), (Choices.CivilWar, "civil war"), (Choices.NuclearBalance, "deterrence"), (Choices.ProductionPenalty, "lost shields")),
					Rows = () => new[]
					{
						Continue("Go on with what is marked.", War),
						Switch("War until a treaty", "As in 1991: nations that meet are at war until they sign a treaty. Without it they start in peace.", Choices.WarUntilTreaty, War),
						Switch("Civil war", "As in 1991: when a large empire loses its capital, half of its cities can break away as a new nation.", Choices.CivilWar, CivilWar),
						Switch("Nuclear deterrence", "Nations build large arsenals, and fear those of others. Whoever uses the bomb is answered with two missiles each by the victim and its allies, and three or more at once with all they have.", Choices.NuclearBalance, Arsenal),
						Switch("Changes lose shields", "A city that changes what it builds loses the shields collected so far. In 1991 it kept them.", Choices.ProductionPenalty, Workshop)
					}
				},
				new()
				{
					HelpLines = 6, Title = "Ways to win", Question = "How can the game be won?",
					Answer = () => Ways.Count(w => CanWin(w.Way) && _victories.HasFlag(w.Way)) is int n && n == 0 ? "conquest only" : $"conquest and {n} more",
					Rows = () => new[]
						{
							Continue("Go on with what is marked. Conquest always wins: be the last one standing. The first to reach any marked goal wins, you or a rival, and that ends the game. No year ends it. " + (_aliens ? $"Only the aliens' story does, {200 * Common.LengthFor(Map.WIDTH) / Common.NormalLength} turns after their signal is heard." : "With none marked, only conquest is left."), Conquest)
						}
						.Concat(Ways.Select(w => new Row
						{
							Text = w.Name, Help = w.Help, Enabled = CanWin(w.Way), State = () => CanWin(w.Way) && _victories.HasFlag(w.Way),
							Choose = () => _victories ^= w.Way, Picture = () => Victory(w.Way)
						})).ToArray()
				}
			});
			// It is made of the pictures of 1991.
			if (OriginalPalace.Available)
				pages.Add(new()
				{
					Title = "Palace", Question = "Do you want to build a palace?",
					Current = () => Has(Choices.Palace) ? 0 : 1,
					Answer = () => Has(Choices.Palace) ? "yes" : "no",
					Rows = () => new[]
					{
						Answer("Yes", "Your grateful people add to your palace whenever your score has grown enough, and you choose the part. It is only for show.", () => Set(Choices.Palace, true), Residence),
						Answer("No", "No palace. Nothing else changes.", () => Set(Choices.Palace, false), () => Array.Empty<Bytemap>())
					}
				});
			Page[] questions = pages.ToArray();
			pages.Add(new()
			{
				Title = "Your game", Question = "Is everything as you want it?",
				Rows = () => new[] { new Row { Text = "Yes, choose the tribe", Help = "These answers belong to this game and cannot be changed later. Graphics, music, animations and Combat Analysis are in the options at any time.", Picture = Peoples } }
					.Concat(questions.Select((p, i) => new Row { Text = $"{p.Title}: {p.Answer()}", Help = p.Title == "Style" ? "Change the look. The other answers stay." : "Change this answer.", Picture = Peoples })).ToArray()
			});
			return pages.ToArray();
		}

		private bool IsSummary => _page == _pages.Length - 1;

		private void Open(int page)
		{
			_page = page;
			_rows = _pages[page].Rows();
			_cursor = Math.Max(0, Math.Min(_rows.Length - 1, _pages[page].Current()));
			_update = true;
		}

		private void Choose(int index)
		{
			Row row = _rows[index];
			if (!row.Enabled) return;
			_cursor = index;
			_update = true;
			row.Choose?.Invoke();
			if (row.State is not null) return;
			_civilizations = Math.Min(_civilizations, MostCivilizations);
			Open(_fromSummary ? _pages.Length - 1 : _page + 1);
			_fromSummary = false;
		}

		private void ChooseInSummary(int index)
		{
			if (index == 0) { Finish(); return; }
			_fromSummary = true;
			Open(index - 1);
		}

		private void Finish()
		{
			Settings.Choices = _choices;
			Settings.Aliens = _aliens;
			Settings.NewAdvances = _newAdvances;
			Settings.Victories = _victories;   // without aliens nobody can build the Dome; the mark stays for the next game
			Settings.Competition = _civilizations;
			Destroy();
			_done(_civilizations);
		}

		private void GoBack()
		{
			Show(_look);   // a look that was only tried
			if (_fromSummary) { _fromSummary = false; Open(_pages.Length - 1); }
			else if (_page > 0) Open(_page - 1);
			else { Destroy(); _back(); }
		}

		public override bool KeyDown(KeyboardEventArgs args)
		{
			switch (args.Key)
			{
				case Key.Up:
				case Key.NumPad8:
					_cursor = (_cursor + _rows.Length - 1) % _rows.Length;
					break;
				case Key.Down:
				case Key.NumPad2:
					_cursor = (_cursor + 1) % _rows.Length;
					break;
				case Key.Enter:
				case Key.Space:
					Pick(_cursor);
					break;
				case Key.Escape:
					GoBack();
					break;
				default: return false;
			}
			if (args.Key is Key.Up or Key.NumPad8 or Key.Down or Key.NumPad2) _rows[_cursor].Mark?.Invoke();
			return _update = true;
		}

		private void Pick(int index)
		{
			if (IsSummary) ChooseInSummary(index);
			else Choose(index);
		}

		// A click on a row that is not marked yet only marks it, so that its help can be read.
		public override bool MouseDown(ScreenEventArgs args)
		{
			int index = Array.FindIndex(_rowRects, r => r.Contains(args.X, args.Y));
			if (index < 0) return false;
			if (index == _cursor) Pick(index);
			else _rows[_cursor = index].Mark?.Invoke();
			return _update = true;
		}

		private void Dress()
		{
			using Palette palette = Common.DefaultPalette;
			using (Palette cassette = CassetteTheme.CreatePalette())
			{
				palette.MergePalette(cassette, 1, 18);
				palette.MergePalette(cassette, 96, 8);
			}
			Palette = palette;
		}

		public GameChoices(int roomFor, Action<int> done, Action back) : base(MouseCursor.Pointer)
		{
			(_roomFor, _done, _back) = (roomFor, done, back);
			_look = Settings.OriginalGraphics;
			(_choices, _aliens, _newAdvances, _victories) = (Settings.Choices, Settings.Aliens, Settings.NewAdvances, Settings.Victories);
			_civilizations = Math.Min(Settings.Competition, Math.Min(_roomFor, MostCivilizations));
			Dress();
			OnResize += (s, a) => _update = true;
			_pages = MakePages();
			Open(0);
		}
	}
}
