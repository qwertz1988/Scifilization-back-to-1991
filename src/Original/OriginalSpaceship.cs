// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
// Where the parts of the ship stand is CivOneX's SpaceShipSlotBlueprint (MIT), see AUTHORS.

using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// The spaceship in its dock as the 1991 game showed it.
	internal sealed class OriginalSpaceship
	{
		private const int Cell = 16, Left = 40, Top = 8, Cells = 12, ShipWidth = 240;
		internal const int PanelWidth = 80, Bar = 8;

		private const string Order = "123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";

		private static readonly string[] _frame =
		{
			"............", "........UXY.", "........T...", "SRKJIHBA9...", "........256.", "........1...",
			"........3...", "........478.", "WVPNGFEDC...", "........L...", "........MOQ.", "............",
		};

		// The look of each piece of the frame: along, upright, or a joint.
		private static readonly string[] _pieces =
		{
			"............", "........#==.", "........|...", "========#...", "........#==.", "........|...",
			"........|...", "........#==.", "========#...", "........|...", "........#==.", "............",
		};

		private static readonly (int X, int Y)[] _structure = Order
			.SelectMany(c => _frame.SelectMany((row, y) => row.Select((mark, x) => (mark, x, y))).Where(p => p.mark == c))
			.Select(p => (p.x, p.y)).ToArray();

		// A pod and the engine behind it stand in one row; the same goes for the modules' places.
		private static readonly int[] _engineRows = { 5, 6, 8, 3, 9, 2, 11, 0 };
		private static readonly (int X, int Y)[]
			_homes = { (6, 6), (4, 4), (2, 6), (0, 4) },
			_support = { (6, 4), (4, 6), (2, 4), (0, 6) },
			_solar = { (5, 1), (5, 9), (1, 9), (1, 1) };

		internal static int StructurePlaces => _structure.Length;

		private readonly OriginalStage _stage;
		private readonly OriginalPicture _sheet;

		private OriginalSpaceship(OriginalStage stage, OriginalPicture sheet) => (_stage, _sheet) = (stage, sheet);

		// Null when the picture is missing.
		internal static OriginalSpaceship? Open(Palette palette) =>
			OriginalArt.Picture(OriginalFiles.Dock) is OriginalPicture sheet && OriginalStage.Open(palette, true, sheet) is OriginalStage stage
				? new OriginalSpaceship(stage, sheet) : null;

		private void Part(IBitmap target, int ox, int oy, (int X, int Y) place, int left, int top, int width, int height)
		{
			using Bytemap part = _stage.Cut(_sheet, left, top, width, height, 0);
			target.AddLayer(part, ox + place.X * Cell, oy + place.Y * Cell);
		}

		// The same sky every time, so the stars do not jump when the screen is drawn again.
		internal static void Stars(IBitmap target, int top, int width, int height)
		{
			var dice = new System.Random(1969);
			byte[] colours = { 8, 7, 9, 15 };
			for (int i = 0; i < width * height / 900; i++)
				target.FillRectangle(dice.Next(width), dice.Next(top, height), 1, 1, OriginalPalette.Slot(colours[dice.Next(colours.Length)]));
		}

		internal void Draw(IBitmap target, int width, int height, byte player, string title, string[] lines,
			int structures, int pods, int engines, int homes, int support, int solar)
		{
			byte colour = OriginalPalette.Slot(OriginalPalette.Light(player)), black = OriginalPalette.Slot(5);
			target.FillRectangle(0, 0, width, height, 0);

			Stars(target, Bar, width, height);

			int ox = Left + (width - PanelWidth - ShipWidth) / 2, oy = Top + (height - Bar - Cells * Cell) / 2;
			for (int i = 0; i < structures && i < _structure.Length; i++)
			{
				(int x, int y) = _structure[i];
				Part(target, ox, oy, (x, y), _pieces[y][x] switch { '=' => 0, '|' => 16, _ => 32 }, 16, 16, 16);
			}
			for (int i = 0; i < pods && i < _engineRows.Length; i++) Part(target, ox, oy, (9, _engineRows[i]), 0, 80, 16, 16);
			for (int i = 0; i < engines && i < _engineRows.Length; i++) Part(target, ox, oy, (10, _engineRows[i]), 148, 111, 29, 16);
			for (int i = 0; i < homes && i < _homes.Length; i++) Part(target, ox, oy, _homes[i], 224, 96, 32, 32);
			for (int i = 0; i < support && i < _support.Length; i++) Part(target, ox, oy, _support[i], 288, 96, 32, 32);
			for (int i = 0; i < solar && i < _solar.Length; i++) Part(target, ox, oy, _solar[i], 0, 96, 32, 32);
			// The bridge comes with the first modules, as in 1991.
			if (homes + support + solar >= 3) Part(target, ox, oy, (7, 5), 191, 96, 32, 32);

			target.FillRectangle(0, 0, width, Bar, colour);
			target.FillRectangle(width - PanelWidth, Bar, PanelWidth, height - Bar, colour);
			target.FillRectangle(0, Bar, 1, height - Bar, colour);
			target.FillRectangle(0, height - 1, width, 1, colour);
			OriginalText.Draw(target, 0, title, black, width / 2, 1, TextAlign.Center);
			for (int i = 0; i < lines.Length; i++) OriginalText.Draw(target, 0, lines[i], black, width - PanelWidth + 2, 16 + i * 8);
		}
	}
}
