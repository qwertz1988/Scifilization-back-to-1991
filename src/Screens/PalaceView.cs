// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.
//
// After CivOneX's PalaceView by ChrisWi, rewritten for Scifilization's original-graphics fork.

using System.Collections.Generic;
using System.Linq;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	// The palace of 1991: to look at, or for the player to add a section or a garden to.
	[Expand]
	internal class PalaceView : BaseScreen
	{
		private enum Stage { Message, Section, Style, Change, View }

		private const int Steps = 40;   // of the slow change from the old palace to the new one

		private readonly PalaceData _palace;
		private readonly OriginalPalace? _pictures;
		private readonly byte[] _order = new byte[320 * 200];
		private Picture? _before, _now;
		private Stage _stage;
		private int _section, _step;
		private uint _lastTick;
		private bool _update = true;
		private int _width, _height;

		private int OX => (Width - 320) / 2;
		private int OY => (Height - 200) / 2;

		internal static bool Available => Settings.Instance.Palace && OriginalPalace.Available;

		private static IEnumerable<string> Wrap(string text, int width)
		{
			string line = "";
			foreach (string word in text.Split(new[] { ' ', '^' }, System.StringSplitOptions.RemoveEmptyEntries))
			{
				if (line.Length > 0 && OriginalText.Width(0, line + " " + word) > width) { yield return line; line = ""; }
				line += (line.Length > 0 ? " " : "") + word;
			}
			yield return line;
		}

		private void Say(Picture target, int x, int y, params string[] lines)
		{
			const int Row = 9;
			using var panel = new Picture(lines.Max(l => OriginalText.Width(0, l)) + 11, lines.Length * Row + 7, Palette);
			panel.FillRectangle(0, 0, panel.Width, panel.Height, CassetteTheme.BG1);
			OriginalTheme.ToGreyPanel(panel.Bitmap);
			OriginalTheme.MenuFrame(panel);
			for (int i = 0; i < lines.Length; i++) OriginalText.Shadowed(panel, 0, lines[i], 6, 4 + i * Row, TextAlign.Left);
			target.AddLayer(panel, x, y);
		}

		private static void Mark(Picture target, string text, int x, int y)
		{
			OriginalText.Draw(target, 0, text, OriginalPalette.Slot(5), x + 1, y + 1);
			OriginalText.Draw(target, 0, text, OriginalPalette.Slot(14), x, y);
		}

		private void DrawStage(Picture target)
		{
			switch (_stage)
			{
				case Stage.Message:
					string text = "";
					if (OriginalArt.Texts(OriginalFiles.KingTexts)?.TryGetValue("PALACE", out string? found) == true) text = found!;
					if (text.Length == 0) text = "Your people wish to improve your palace.";
					Say(target, 20, 16, Wrap(text, 262).ToArray());
					break;
				case Stage.Section:
					Say(target, 50, 16, "Which section shall we improve?");
					foreach (int i in _pictures!.Buildable) Mark(target, $"{i + 1}", 12 + i * 48, 144);
					for (int i = 0; i < PalaceData.Gardens; i++)
						if (_palace.Garden(i) < PalaceData.TopGarden) Mark(target, $"{(char)('A' + i)}", 40 + i * 120, 160);
					break;
				case Stage.Style:
					target.FillRectangle(16, 2, 288, 112, OriginalPalette.Slot(9));
					OriginalText.Shadowed(target, 0, "Select section type", 160, 3);
					for (int i = 0; i < PalaceData.Styles; i++)
					{
						target.FillRectangle(20 + i * 100, 12, 80, 100, OriginalPalette.Slot(1));
						using var section = new Picture(80, 100, Palette);
						_pictures!.Preview(section, _section, i, 14);
						target.AddLayer(section, 20 + i * 100, 12);
						Mark(target, $"{i + 1}", 23 + i * 100, 14);
					}
					break;
			}
		}

		protected override bool HasUpdate(uint gameTick)
		{
			if (_stage == Stage.Change && gameTick != _lastTick)
			{
				_lastTick = gameTick;
				if (++_step >= Steps) _stage = Stage.View;
				_update = true;
			}
			if (Width != _width || Height != _height) (_update, _width, _height) = (true, Width, Height);
			if (!_update) return false;
			_update = false;
			StartMusic();

			using var picture = new Picture(320, 200, Palette);
			picture.AddLayer(_now!);
			if (_stage == Stage.Change)
				for (int y = 0; y < 200; y++)
				for (int x = 0; x < 320; x++)
					if (_order[y * 320 + x] >= _step) picture.Bitmap[x, y] = _before!.Bitmap[x, y];
			DrawStage(picture);
			this.FillRectangle(0, 0, Width, Height, OriginalPalette.Slot(5)).AddLayer(picture, OX, OY);
			return true;
		}

		private void Go(Stage stage)
		{
			_stage = stage;
			_update = true;
		}

		private void Change()
		{
			_before = _now;
			_now = _pictures!.Draw(Palette);
			Go(Stage.Change);
		}

		private void Choose(char choice)
		{
			if (choice is >= 'A' and <= 'C')
			{
				if (_palace.Garden(choice - 'A') >= PalaceData.TopGarden) return;
				_palace.Plant(choice - 'A');
				Change();
			}
			else if (_pictures!.Resolve(choice - '0') is int section)
			{
				_section = section;
				Go(Stage.Style);
			}
		}

		private void ChooseStyle(int style)
		{
			if (style < 0 || style >= PalaceData.Styles) return;
			_palace.Build(_section, style);
			Change();
		}

		// The first two pages end at any key or click; false when it was a choice.
		private bool Next()
		{
			if (_stage == Stage.Message) Go(Stage.Section);
			else if (_stage == Stage.Change) Go(Stage.View);
			else if (_stage == Stage.View) Destroy();
			else return false;
			return true;
		}

		public override bool KeyDown(KeyboardEventArgs args)
		{
			if (Next()) return true;
			char key = args.Key is >= Key.NumPad1 and <= Key.NumPad9 ? (char)('1' + (args.Key - Key.NumPad1)) : char.ToUpperInvariant(args.KeyChar);
			if (_stage == Stage.Section) Choose(key);
			else ChooseStyle(key - '1');
			return true;
		}

		public override bool MouseDown(ScreenEventArgs args)
		{
			if (Next()) return true;
			int x = args.X - OX, y = args.Y - OY;
			if (x < 0 || x >= 320 || y < 0 || y >= 200) return true;
			if (_stage == Stage.Style) ChooseStyle(x / 107);
			else if (y >= 154) Choose((char)('A' + x / 107));
			else Choose((char)('1' + System.Math.Min(6, (x + 12) / 48)));
			return true;
		}

		// The first picture starts the tune, not the constructor: the screen may wait in the queue.
		private bool _playing;

		private void StartMusic()
		{
			if (_playing) return;
			_playing = true;
			if (Settings.PalaceMusic) RuntimeHandler.Runtime.Music = OriginalMusic.ForNation(Human.Civilization.Name);
		}

		public override void Dispose()
		{
			if (_playing) RuntimeHandler.Runtime.Music = null;
			_playing = false;
			base.Dispose();
		}

		public PalaceView(PalaceData palace, bool build) : base(MouseCursor.Pointer)
		{
			_palace = palace;
			_stage = build ? Stage.Message : Stage.View;
			using Palette palette = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) palette.MergePalette(theme, 1, 17);
			_pictures = OriginalPalace.Open(palette, palace);
			Palette = palette;
			_now = _pictures?.Draw(Palette) ?? new Picture(320, 200, Palette);
			if (_pictures is null) _stage = Stage.View;

			// Not the game's own dice: the picture must not change what happens next.
			var dice = new System.Random();
			for (int i = 0; i < _order.Length; i++) _order[i] = (byte)dice.Next(1, Steps);
		}
	}
}
