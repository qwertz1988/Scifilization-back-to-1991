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
			internal Func<int> Current = () => 0;
			internal Func<string> Answer = () => "";
		}

		private readonly int _maxCivilizations;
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

		private int MostCivilizations => Math.Min(_maxCivilizations,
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

		private static readonly (Victories Way, string Name, string Help)[] Ways =
		{
			(Victories.Score, "Score in 2100", "The game ends in 2100, and the highest score wins. Once the aliens have been heard, their story decides the ending instead."),
			(Victories.Economy, "World economy", "Lead the world's markets for many turns and bind your rivals by trade or tribute."),
			(Victories.Culture, "Culture", "Let your culture reach far beyond your borders and outshine every neighbour for many turns."),
			(Victories.Diaspora, "Colony in space", "Build the Apollo Program and a spaceship. As in 1991, the first to land wins. With aliens the ship needs their fuel, and the colony must hold for 20 turns."),
			(Victories.Dome, "The Dome", "The nations build the Dome together against the visitors. This needs aliens.")
		};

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
					Answer = () => $"{_civilizations}",
					Rows = () => Enumerable.Range(3, MostCivilizations - 2).Reverse().Select(n => Answer($"{n} civilizations",
						(n == 7 ? "The most there could be in 1991." : n > 7 ? "More than in 1991: the world fills up early, and turns take longer." : "Much room for everyone.") + " Your own is counted.",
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
					Title = "Ways to win", Question = "How can the game be won?",
					Answer = () => Ways.Count(w => CanWin(w.Way) && _victories.HasFlag(w.Way)) is int n && n == 0 ? "conquest only" : $"conquest and {n} more",
					Rows = () => new[]
						{
							Continue("Go on with what is marked. Conquest always wins: be the last one standing.", Conquest)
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

		public GameChoices(int maxCivilizations, Action<int> done, Action back) : base(MouseCursor.Pointer)
		{
			(_maxCivilizations, _done, _back) = (maxCivilizations, done, back);
			_look = Settings.OriginalGraphics;
			(_choices, _aliens, _newAdvances, _victories) = (Settings.Choices, Settings.Aliens, Settings.NewAdvances, Settings.Victories);
			_civilizations = Math.Min(Settings.Competition, MostCivilizations);
			Dress();
			OnResize += (s, a) => _update = true;
			_pages = MakePages();
			Open(0);
		}
	}
}
