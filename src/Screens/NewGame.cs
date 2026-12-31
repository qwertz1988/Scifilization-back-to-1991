// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CivOne.Advances;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;
using CivOne.Tasks;
using CivOne.Units;
using CivOne.UserInterface;

namespace CivOne.Screens
{
	[Expand]
	internal class NewGame : BaseScreen
	{
		private ICivilization[] _tribesAvailable = null!;
		private string[] _menuItemsDifficulty = null!, _menuItemsCompetition = null!, _menuItemsTribes = null!;

		private readonly int _maxCompetition;
		private Picture _background = null!;

		private int OffsetX => ((Width - 320) / 2);
		private int OffsetY => ((Height - 200) / 2);

		private int _difficulty = -1, _competition = -1, _tribe = -1;
		private string? _leaderName = null, _tribeName = null, _tribeNamePlural = null;
		private bool _optionsChosen = false, _choosingVictories = false;
		private int _option = 0, _victory = 1;
		private bool _done = false, _showIntroText = false, _gameCreated = false;
		private int _borderStyle = -1;
		
		// The panel these menus sit in starts at y=29 (see Free.Difficulties /
		// DIFFS.PIC) and the menu starts 10px below that. Anything past the panel
		// bottom simply draws over its edge and off the screen — which is what the
		// 15-entry competition list and the 24-entry tribe list were doing.
		// The panel is both wider and taller than DIFFS.PIC's was, so it has more
		// room for the menu.
		private const int MenuSpaceHeight = 142;

		// The DefaultFont draws 7px glyphs one pixel down, so a row needs a full 8px or
		// each line bleeds into the next.
		private const int MinRowHeight = 8;

		// Wide enough for the two-column tribe list, whose longest name (Haudenosaunee)
		// is 66px. (The narrow 163/114 geometry fitted the DOS DIFFS.PIC, now gone.)
		private const int MenuLeft = 149;
		private const int MenuSpaceWidth = 140;

		private Menu CreateMenu(string title, MenuItemEventHandler<int> setChoice, params string[] menuTexts)
		{
			// Fit the list to the panel: use two columns once one column cannot
			// hold the list, then pick the tallest row height that still fits.
			// Rows below 7px overlap the 7px glyphs, so that is the floor.
			// Columns are driven by whether the list actually fits, not by a magic
			// item count: at 7px a 15-entry competition list fits one column, and
			// splitting it produced two half-width columns of overlapping text.
			int columns = ((menuTexts.Length + 1) * MinRowHeight <= MenuSpaceHeight) ? 1 : 2;
			int rows = ((menuTexts.Length + columns - 1) / columns) + 1;   // +1 for the title
			int rowHeight = MenuSpaceHeight / rows;
			if (rowHeight > 8) rowHeight = 8;
			if (rowHeight < MinRowHeight) rowHeight = MinRowHeight;

			Menu menu = new Menu("NewGameMenu", Palette)
			{
				Title = title,
				X = OffsetX + (_original ? 159 : MenuLeft),
				Y = OffsetY + 39,
				MenuWidth = _original ? 148 : MenuSpaceWidth,
				Indent = _original ? 3 : 8,
				TitleColour = 15,
				ActiveColour = CassetteTheme.PHOS_FAINT,
				TextColour = CassetteTheme.INK_HIGH,
				DisabledColour = CassetteTheme.INK_LOW,
				FontId = 6,
				IndentTitle = 2,
				RowHeight = rowHeight,
				Columns = columns,
				OnGreyPanel = _original
			};
			
			for (int i = 0; i < menuTexts.Length; i++)
			{
				menu.Items.Add(menuTexts[i], i).OnSelect(setChoice);
			}
			return menu;
		}
		
		private void MenuDifficulty()
		{
			AddMenu(CreateMenu("Difficulty Level...", SetDifficulty, _menuItemsDifficulty));
		}
		
		private void MenuCompetition()
		{
			AddMenu(CreateMenu("Level of Competition...", SetCompetition, _menuItemsCompetition));
		}
		
		// Aliens and technologies belong to this game; the graphics and the curses are settings
		// for every game.
		private void MenuOptions()
		{
			if (_choosingVictories) { MenuVictories(); return; }
			int ways = VictoryNames.Count(v => Settings.Victories.HasFlag(v.Way));
			Menu menu = CreateMenu("Options...", SetOption,
				$"Graphics: {(OriginalTheme.Active ? "Original 1991" : "Scifilization")}",
				$"Aliens: {Settings.Aliens.YesNo()}",
				$"New technologies: {Settings.NewAdvances.YesNo()}",
				$"Cursed wonders: {Settings.CursedWonders.YesNo()}",
				$"Ways to win: {(ways == VictoryNames.Length ? "all" : $"{ways + 1} of {VictoryNames.Length + 1}")}",
				"Continue");
			menu.Items[0].Enabled = Settings.OriginalFolder.Length > 0;
			menu.ActiveItem = _option;
			AddMenu(menu);
		}

		private static readonly (Victories Way, string Name)[] VictoryNames =
		{
			(Victories.Diaspora, "Colony in space"),
			(Victories.Dome, "The Dome"),
			(Victories.Economy, "World economy"),
			(Victories.Culture, "Culture"),
			(Victories.Score, "Score in 2100")
		};

		private void MenuVictories()
		{
			Menu menu = CreateMenu("Ways to win...", SetVictory,
				new[] { "Conquest: Always" }
					.Concat(VictoryNames.Select(v => $"{v.Name}: {Settings.Victories.HasFlag(v.Way).YesNo()}"))
					.Append("Back").ToArray());
			menu.Items[0].Enabled = false;
			menu.ActiveItem = _victory;
			AddMenu(menu);
		}

		private void SetVictory(object sender, MenuItemEventArgs<int> args)
		{
			_victory = args.Value;
			CloseMenus();
			if (args.Value >= 1 && args.Value <= VictoryNames.Length) Settings.Victories ^= VictoryNames[args.Value - 1].Way;
			else if (args.Value > VictoryNames.Length) (_choosingVictories, _victory) = (false, 1);
		}

		private void SetOption(object sender, MenuItemEventArgs<int> args)
		{
			_option = args.Value;
			CloseMenus();
			switch (args.Value)
			{
				case 0:
					Settings.OriginalGraphics = !Settings.OriginalGraphics;
					LoadBackground();
					break;
				case 1: Settings.Aliens = !Settings.Aliens; break;
				case 2: Settings.NewAdvances = !Settings.NewAdvances; break;
				case 3: Settings.CursedWonders = !Settings.CursedWonders; break;
				case 4: _choosingVictories = true; break;
				default: _optionsChosen = true; break;
			}
		}

		private void MenuTribe()
		{
			Menu menu = CreateMenu("Pick your tribe...", SetTribe, _menuItemsTribes);
			menu.Cancel += SetTribe_Cancel;
			AddMenu(menu);
		}
		
		private void InputLeaderName()
		{
			if (Common.HasScreenType<Input>()) return;
			
			ICivilization civ = _tribesAvailable[_tribe];
			Input input = new Input(Palette, civ.Leader.Name, 6, InputInk, InputCursor, OffsetX + 168, OffsetY + 105, 109, 10, 13);
			input.Accept += LeaderName_Accept;
			input.Cancel += LeaderName_Accept;
			Common.AddScreen(input);
		}
		
		private void SetDifficulty(object sender, MenuItemEventArgs<int> args)
		{
			_difficulty = args.Value;
			CloseMenus();
			Log("Difficulty: {0}", _menuItemsDifficulty[_difficulty]);
		}
		
		private void SetCompetition(object sender, MenuItemEventArgs<int> args)
		{
			_competition = (_maxCompetition - args.Value);
			CloseMenus();
			Log("Competition: {0} Civilizations", _competition);
			
			// Alphabetical: the canonical Civ order is meaningless to a player hunting
			// for one tribe among two dozen. _tribe indexes _tribesAvailable, so both
			// are sorted together.
			// Withheld on the Earth maps for the same reason the AI never draws them
			// there (Game.NewGame.EarthMapExcluded): the real homeland cannot support a
			// playable start under this generator, and offering it to the player is just
			// a trap. Still offered on random maps.
			// Every tribe, whatever the game's size: one whose own seat is beyond it takes
			// the last seat (Game.NewGame). Only the first tribes were offered before, so a
			// three-civ game had no tribe from Asia or North America (the user, Nov 2026).
			_tribesAvailable = Common.Civilizations
				.Where(c => c.PreferredPlayerNumber > 0)
				.Where(c => !Game.EarthMapExcludes(c))
				.OrderBy(c => c.Name, System.StringComparer.OrdinalIgnoreCase)
				.ToArray();
			_menuItemsTribes = _tribesAvailable.Select(c => c.Name).ToArray();
		}
		
		private void SetTribe(object sender, MenuItemEventArgs<int> args)
		{
			_tribe = args.Value;
			
			ICivilization civ = _tribesAvailable[_tribe];
			_tribeName = civ.Name;
			_tribeNamePlural = civ.NamePlural;
			CloseMenus();
			Log("Tribe: {0}", _menuItemsTribes[_tribe]);
		}
		
		private void SetTribe_Cancel(object sender, EventArgs args)
		{
			if (sender.GetType() != typeof(Menu)) return;
			
			_tribe = Common.Random.Next(_tribesAvailable.Length);
			this.AddLayer((Menu)sender);
			CloseMenus();
			
			ICivilization civ = _tribesAvailable[_tribe];
			Input input = new Input(Palette, civ.NamePlural, 6, InputInk, InputCursor, OffsetX + 168, OffsetY + 105, 109, 10, 11);
			input.Accept += TribeName_Accept;
			input.Cancel += TribeName_Accept;
			Common.AddScreen(input);
		}
		
		private void LeaderName_Accept(object sender, EventArgs args)
		{
			if (sender.GetType() != typeof(Input)) return;
			
			_leaderName = ((Input)sender).Text;
			((Input)sender).Close();
		}
		
		private void TribeName_Accept(object sender, EventArgs args)
		{
			if (sender.GetType() != typeof(Input)) return;
			
			_tribeNamePlural = ((Input)sender).Text;
			_tribeName = ((Input)sender).Text;
			((Input)sender).Close();
		}
		
		private Picture DifficultyPicture
		{
			get
			{
				int pictureId = _difficulty;
				if (pictureId > 4) pictureId = 4;

				int x = (pictureId % 2) == 0 ? 21 : 80;
				int y = 6 + (35 * pictureId);
				return _background[x, y, 53, 47];
			}
		}
		
		// Clockwise positions on a radius-4 circle (screen y-down)
		private static readonly (int dx, int dy)[] _spinDots =
		{
			(0, -4), (3, -3), (4, 0), (3, 3), (0, 4), (-3, 3), (-4, 0), (-3, -3)
		};

		private void DrawSpinner(uint gameTick)
		{
			int cx = OffsetX + 308, cy = OffsetY + 190;
			int frame = (int)(gameTick / 3) % 8;
			this.FillRectangle(cx - 6, cy - 6, 13, 13, 11)
				.DrawRectangle3D(cx - 6, cy - 6, 13, 13);
			for (int i = 0; i < 8; i++)
			{
				(int dx, int dy) = _spinDots[i];
				this.FillRectangle(cx + dx, cy + dy, 1, 1, i == frame ? (byte)0 : (byte)8);
			}
		}

		// What the tribe starts out knowing, as one sentence. Roads goes last and is always
		// there because it is not an advance — it is the one thing every tribe can do from
		// the first turn.
		//
		// This used to be inline: "{name}, " per advance and then a hard-coded "and Roads.",
		// which only reads as English at three or more starting advances. At one it gave
		// "Alphabet, and Roads." and at none it opened a sentence with "and".
		internal static string KnownSentence(IEnumerable<string> advanceNames)
		{
			List<string> known = advanceNames.ToList();
			known.Add("Roads");
			return known.Count == 1
				? $"{known[0]}."
				: $"{string.Join(", ", known.Take(known.Count - 1))} and {known[known.Count - 1]}.";
		}

		// Greedy word wrap against the measured font, for the starting-advances sentence.
		// Its length is not knowable up front: a tribe can start with none, and Advanced
		// Flight is four times the width of Code. Always yields at least one line so an
		// empty sentence cannot silently draw nothing.
		internal static string[] WrapToWidth(string sentence, int width)
		{
			List<string> lines = new();
			string line = "";
			foreach (string word in sentence.Split(' '))
			{
				string candidate = line.Length == 0 ? word : $"{line} {word}";
				if (line.Length > 0 && Resources.GetTextSize(0, candidate).Width > width)
				{
					lines.Add(line);
					line = word;
				}
				else line = candidate;
			}
			lines.Add(line);
			return lines.ToArray();
		}

		private byte InputInk => _original ? OriginalPalette.Slot(5) : (byte)5;
		private byte InputCursor => _original ? OriginalPalette.Slot(11) : (byte)11;

		private void DrawInputBox(string text)
		{
			if (_original)
			{
				this.FillRectangle(OffsetX + 158, OffsetY + 88, 161, 33, CassetteTheme.BG1);
				OriginalTheme.ToGreyPanel(Bitmap, OffsetX + 158, OffsetY + 88, 161, 33);
				this.DrawRectangle(OffsetX + 158, OffsetY + 88, 161, 33, OriginalPalette.Slot(5))
					.DrawRectangle3D(OffsetX + 159, OffsetY + 89, 159, 31, OriginalPalette.Slot(15), OriginalPalette.Slot(8))
					.DrawText(text, 6, OriginalPalette.Slot(15), OffsetX + 166, OffsetY + 91)
					.FillRectangle(OffsetX + 166, OffsetY + 103, 113, 14, OriginalPalette.Slot(5))
					.FillRectangle(OffsetX + 167, OffsetY + 104, 111, 12, OriginalPalette.Slot(15));
				return;
			}
			this.FillRectangle(OffsetX + 158, OffsetY + 88, 161, 33, 11)
				.FillRectangle(OffsetX + 159, OffsetY + 89, 159, 31, 15)
				.DrawText(text, 6, 5, OffsetX + 166, OffsetY + 90)
				.FillRectangle(OffsetX + 166, OffsetY + 103, 113, 14, 5)
				.FillRectangle(OffsetX + 167, OffsetY + 104, 111, 12, 15);
		}
		
		protected override bool HasUpdate(uint gameTick)
		{
			if (HasMenu) return false;

			if (_difficulty == -1) MenuDifficulty();
			else if (_competition == -1) MenuCompetition();
			else if (!_optionsChosen) MenuOptions();
			else if (_tribe == -1) MenuTribe();
			else if (_leaderName is null) InputLeaderName();
			else if (!_done)
			{
				if (_showIntroText) return false;
				if (!Map.Instance.Ready) { DrawSpinner(gameTick); return true; }

				if (!_gameCreated)
				{
					_gameCreated = true;
					ICivilization civ = _tribesAvailable[_tribe];
					Game.CreateGame(_difficulty, _competition, civ, _leaderName, _tribeName, _tribeNamePlural);
					Game.Instance.WarUntilTreaty = true;
				}

				if (_borderStyle < 0) _borderStyle = Common.Random.Next(2);
				this.Clear(15);
				DrawBorder(_borderStyle);

				this.AddLayer(DifficultyPicture, OffsetX + 134, OffsetY + 20);

				int yy = OffsetY + 81;
				foreach (string textLine in TextFile.Instance.GetGameText("KING/INIT"))
				{
					string line = textLine.Replace("$RPLC1", Human.LeaderName).Replace("$US", Human.TribeNamePlural).Replace("^", "");
					this.DrawText(line, 0, 5, OffsetX + 88, yy);
					yy += 8;
					Log(line);
				}
				// What the tribe starts out knowing, as one sentence. Roads goes last and is
				// always there because it is not an advance — it is the one thing every tribe
				// can do from the first turn.
				//
				// This used to append "{name}, " per advance and then a hard-coded "and Roads.",
				// which only reads correctly at three or more starting advances. At one it gave
				// "Alphabet, and Roads." and at none it opened a sentence with "and". It also
				// broke the line after every second advance regardless of how long the names
				// were, so the wrap is now on width.
				string sentence = KnownSentence(Human.Advances.OrderBy(a => a.Id).Select(a => a.Name));

				foreach (string line in WrapToWidth(sentence, Width - (OffsetX + 88) - 4))
				{
					this.DrawText(line, 0, 5, OffsetX + 88, yy);
					Log(line);
					yy += 8;
				}

				// Colour 6 (INK_LOW), not 8 (INK_HIGH): this screen's background is
				// cream, and INK_HIGH is a pale cream too — the prompt was near
				// invisible. INK_LOW is muted enough to stay secondary to the body
				// text above it (colour 5) while actually being readable.
				this.DrawText("[ CLICK OR PRESS ANY KEY TO CONTINUE ]", 0, 6, OffsetX + 160, OffsetY + 192, TextAlign.Center);

				_showIntroText = true;
				OriginalTunes.Play(OriginalTunes.Long(Human), this);
				return true;
			}
			else if (HandleScreenFadeOut())
			{
				return true;
			}
			else
			{
				Destroy();

				GamePlay gamePlay = new GamePlay();
				Common.AddScreen(gamePlay);
				IUnit startUnit = Game.GetUnits().First(x => Game.Human == x.Owner);
				gamePlay.CenterOnPoint(startUnit.X, startUnit.Y);
				
				if (Game.InstantAdvice)
					GameTask.Enqueue(Show.InterfaceHelp);
				// Vesta's welcome, in place of HELP/FIRSTMOVE: that text went with the DOS files
				// and left an empty box. Guide.Note checks the Instant Advice switch itself.
				Guide.Note(GuideNote.Welcome);
				return true;
			}
			
			if (_tribe != -1 && _tribeName is null)
			{
				DrawInputBox("Name of your Tribe...");
				return true;
			}
			
			// Draw background
			Bitmap = new Bytemap(Width, Height);
			if (_difficulty == -1)
			{
				this.AddLayer(_background, OffsetX, OffsetY);
			}
			else
			{
				if (_tribe == -1)
					this.AddLayer(_background[140, 0, 180, 200], OffsetX + 140, OffsetY);
				int pictureStack = (_competition <= 0) ? 1 : _competition;
				for (int i = pictureStack; i > 0; i--)
				{
					this.AddLayer(DifficultyPicture, OffsetX + 22 + (i * 2), OffsetY + 100 + (i * 3));
				}
				
				if (_tribe != -1 && _leaderName is null)
				{
					this.DrawText(_tribeNamePlural, 6, 15, OffsetX + 47, OffsetY + 92, TextAlign.Center);
					DrawInputBox("Your Name...");
				}
			}
			
			return true;
		}
		
		public override bool KeyDown(KeyboardEventArgs args)
		{
			if (_tribe != -1 && _leaderName is null)
			{
				if (args.Key == Key.Enter)
				{
					ICivilization civ = _tribesAvailable[_tribe];
					_leaderName = civ.Leader.Name;
					return true;
				}
				return false;
			}
			if (_showIntroText && !_done)
				_done = true;
			return _done;
		}

		public override bool MouseDown(ScreenEventArgs args)
		{
			if (_showIntroText && !_done)
				_done = true;
			return _done;
		}

		private void Resize(object sender, ResizeEventArgs args)
		{
			this.FillRectangle(0, 0, args.Width, args.Height, 5);
			if (_leaderName is null)
			{
				CloseMenus();
			}
			foreach (Input input in Common.Screens.Where(x => x is Input))
			{
				input.X = OffsetX + 168;
				input.Y = OffsetY + 105;
			}
			_showIntroText = false;
		}
		
		private bool _original;

		private void LoadBackground()
		{
			OriginalPicture? panels = OriginalArt.Picture(OriginalFiles.Difficulties);
			using Palette palette = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) palette.MergePalette(theme, 1, 17);
			OriginalStage? stage = OriginalStage.Open(palette, true, panels);
			_original = stage is not null;
			_background = _original ? new Picture(stage!.Whole(panels!), palette) : new Picture(Free.Instance.Difficulties, Common.GetPalette256);

			if (_original)
			{
				// Scifilization's tribes need a wider box than the original's.
				const int Right = 275, Wider = 28;
				for (int y = 0; y < 200; y++)
				{
					for (int x = 11; x >= 0; x--) _background.Bitmap[Right + Wider + x, y] = _background.Bitmap[Right + x, y];
					for (int x = 0; x < Wider; x++) _background.Bitmap[Right + x, y] = _background.Bitmap[Right - 1, y];
				}
			}
			Palette = _background.Palette;
			this.AddLayer(_background);
		}

		public NewGame() : base(MouseCursor.Pointer)
		{
			OnResize += Resize;
			
			LoadBackground();
			_option = Settings.OriginalFolder.Length > 0 ? 0 : 1;
			
			if (Settings.Instance.DeityEnabled)
				_menuItemsDifficulty = ["Chieftain (easiest)", "Warlord", "Prince", "King", "Emperor", "Deity (toughest)"];
			else
				_menuItemsDifficulty = ["Chieftain (easiest)", "Warlord", "Prince", "King", "Emperor (toughest)"];
			// Up to fourteen rivals (the user, Dec 2026), on the standard map too.
			_maxCompetition = Math.Min(15, Math.Max(3, Map.WIDTH * Map.HEIGHT / 266));
		_menuItemsCompetition = Enumerable.Range(3, _maxCompetition - 2).Reverse().Select(i => $"{i} Civilizations").ToArray();
		}
	}
}