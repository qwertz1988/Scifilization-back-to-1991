// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// Text in any of the original's faces. The game's own font numbers know only some of them.
	internal static class OriginalText
	{
		private static Bytemap Letter(int face, char c, byte colour) => OriginalArt.Fonts![face].GetLetter(c, colour);

		public static int Width(int face, string text)
		{
			int width = 0;
			foreach (char c in text) { using Bytemap letter = Letter(face, c, 1); width += letter.Width + 1; }
			return width;
		}

		public static void Draw(IBitmap target, int face, string text, byte colour, int x, int y, TextAlign align = TextAlign.Left)
		{
			if (align == TextAlign.Center) x -= Width(face, text) / 2;
			if (align == TextAlign.Right) x -= Width(face, text);
			foreach (char c in text)
			{
				using Bytemap letter = Letter(face, c, colour);
				target.AddLayer(letter, x, y);
				x += letter.Width + 1;
			}
		}

		// White with a black shadow, as over the 1991 pictures.
		public static void Shadowed(IBitmap target, int face, string text, int x, int y, TextAlign align = TextAlign.Center)
		{
			Draw(target, face, text, OriginalPalette.Slot(5), x + 1, y + 1, align);
			Draw(target, face, text, OriginalPalette.Slot(15), x, y, align);
		}

		// The grey stone panel with some lines on it.
		public static Picture Panel(params string[] lines)
		{
			const int Face = 5, Row = 15;
			int width = 12;
			foreach (string line in lines) width = System.Math.Max(width, Width(Face, line) + 12);
			var panel = new Picture(width, lines.Length * Row + 9);
			panel.FillRectangle(0, 0, panel.Width, panel.Height, CassetteTheme.BG1);
			OriginalTheme.ToGreyPanel(panel.Bitmap);
			OriginalTheme.MenuFrame(panel);
			for (int i = 0; i < lines.Length; i++) Shadowed(panel, Face, lines[i], 6, 5 + i * Row, TextAlign.Left);
			return panel;
		}
	}
}
