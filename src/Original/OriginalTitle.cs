// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// SCIFILIZATION in the letters of the 1991 title. They are cut from the player's own copy
	// while the game runs; only the S and the F are ours. The line above the name and the
	// trade mark are left out, because this is not that game.
	internal static class OriginalTitle
	{
		private const int Top = 81, Height = 57;   // the rows of the letters
		private const int Gap = 1;

		// In the place, and in the letters, of the original's author.
		// The font has a flower for the dash.
		private const string Author = "Back to 1991 - Werneburg's";
		private const int AuthorFace = 4;

		// The columns of the letters in CIVILIZATION.
		private static readonly Dictionary<char, (int Left, int Right)> _letters = new()
		{
			['C'] = (11, 36), ['I'] = (39, 54), ['L'] = (103, 129), ['Z'] = (146, 169),
			['A'] = (171, 198), ['T'] = (195, 224), ['O'] = (242, 269), ['N'] = (272, 299),
		};

		public static OriginalPicture? Scifilization(OriginalPicture? logo, string authors = Author)
		{
			if (logo is null || logo.Width < 320 || logo.Height < Top + Height) return logo;

			var glyphs = "SCIFILIZATION".Select(c => c == 'S' ? Drawn(logo, TitleLetters.S) : c == 'F' ? Drawn(logo, TitleLetters.F) : Cut(logo, c)).Select(Level).ToArray();
			int width = glyphs.Sum(g => g.GetLength(0)) + Gap * (glyphs.Length - 1);
			int left = (320 - width) / 2, x = left;
			var pixels = new byte[320 * logo.Height];
			foreach (int[,] glyph in glyphs)
			{
				for (int gy = 0; gy < Height; gy++)
				for (int gx = 0; gx < glyph.GetLength(0); gx++)
				{
					int pixel = glyph[gx, gy];
					if (pixel != 0) pixels[(Top + gy) * 320 + x + gx] = pixel > 0 ? (byte)pixel : Shade(logo, x + gx, Top + gy, left, width);
				}
				x += glyph.GetLength(0) + Gap;
			}
			foreach (int y in new[] { 74, 76, 77 })
				for (int i = 0; i < width; i++) pixels[y * 320 + left + i] = Shade(logo, left + i, y, left, width);
			if (authors.Length > 0 && OriginalArt.Fonts is OriginalFont[] fonts) Sign(logo, pixels, authors, fonts[AuthorFace], left, width);
			return new OriginalPicture(320, logo.Height, pixels, logo.Colours);
		}

		// The names stand in a gap of the rule, where the original has its author's.
		private static void Sign(OriginalPicture logo, byte[] pixels, string authors, OriginalFont font, int left, int width)
		{
			using var line = new IO.Bytemap(320, font.FontHeight);
			int x = 0;
			int top = 80 - font.FontHeight;
			foreach (char c in authors)
			{
				using IO.Bytemap letter = font.GetLetter(c, 1);
				int first = 0, last = letter.Width - 1;
				if (char.IsDigit(c))   // all are as wide as the widest
				{
					bool Empty(int column) => Enumerable.Range(0, letter.Height).All(y => letter[column, y] == 0);
					while (first < last && Empty(first)) first++;
					while (last > first && Empty(last)) last--;
				}
				for (int i = first; i <= last; i++)
				for (int y = 0; y < letter.Height; y++)
					if (letter[i, y] != 0) line[x + i - first, y] = 1;
				x += last - first + 2;
			}
			if (x > width - 12) return;   // no room
			int start = (320 - x) / 2;
			for (int y = 74; y <= 77; y++) for (int i = Math.Max(0, start - 5); i < Math.Min(320, start + x + 4); i++) pixels[y * 320 + i] = 0;
			for (int y = 0; y < font.FontHeight; y++)
			for (int i = 0; i < Math.Min(x, 320 - Math.Max(0, start)); i++)
				if (line[i, y] != 0) pixels[(top + y) * 320 + start + i] = Shade(logo, start + i, top + y, left, width);
		}

		// The original lets round and pointed letters stand out by a row above and below. Here
		// all of them begin and end with the I: a row is taken out where the letter is plain.
		private static int[,] Level(int[,] glyph)
		{
			int width = glyph.GetLength(0);
			bool Used(int row) => Enumerable.Range(0, width).Any(x => glyph[x, row] != 0);
			void Take(int row, int step)
			{
				for (int y = row; y - step >= 0 && y - step < Height; y -= step)
					for (int x = 0; x < width; x++) glyph[x, y] = glyph[x, y - step];
				for (int x = 0; x < width; x++) glyph[x, step > 0 ? 0 : Height - 1] = 0;
			}
			if (Used(0)) Take(20, 1);
			if (Used(Height - 1)) Take(36, -1);
			return glyph;
		}

		private static bool IsEdge(Colour c) => c.B > c.R;
		private static int Light(Colour c) => c.R * 3 + c.G * 5 + c.B;

		// A glyph holds the edges' own colours, and -1 where the shine of the whole word goes.
		private static int[,] Cut(OriginalPicture logo, char letter)
		{
			(int left, int right) = _letters[letter];
			// A letter is one piece; what else reaches into its columns belongs to a neighbour.
			var glyph = new int[right - left + 1, Height];
			var seen = new bool[right - left + 1, Height];
			var best = new List<(int X, int Y)>();
			for (int sx = 0; sx <= right - left; sx++)
			for (int sy = 0; sy < Height; sy++)
			{
				if (seen[sx, sy] || logo[left + sx, Top + sy] == 0) continue;
				var piece = new List<(int X, int Y)> { (sx, sy) };
				seen[sx, sy] = true;
				for (int i = 0; i < piece.Count; i++)
					for (int dx = -1; dx <= 1; dx++)
					for (int dy = -1; dy <= 1; dy++)
					{
						int nx = piece[i].X + dx, ny = piece[i].Y + dy;
						if (nx < 0 || ny < 0 || nx > right - left || ny >= Height || seen[nx, ny] || logo[left + nx, Top + ny] == 0) continue;
						seen[nx, ny] = true;
						piece.Add((nx, ny));
					}
				if (piece.Count > best.Count) best = piece;
			}
			int first = best.Min(p => p.X), last = best.Max(p => p.X);
			glyph = new int[last - first + 1, Height];
			foreach ((int x, int y) in best)
			{
				byte pixel = logo[left + x, Top + y];
				glyph[x - first, y] = IsEdge(logo.Colours[pixel]) ? pixel : -1;
			}
			return glyph;
		}

		private static int[,] Drawn(OriginalPicture logo, string[] rows)
		{
			// The edges take the colours that the original's I has on its two sides.
			int Common(int from, int to) => Enumerable.Range(Top + 15, 25).SelectMany(y => Enumerable.Range(from, to - from).Select(x => logo[x, y]))
				.Where(p => p != 0 && IsEdge(logo.Colours[p])).GroupBy(p => p).OrderByDescending(g => g.Count()).Select(g => (int)g.Key).DefaultIfEmpty(-1).First();
			int lit = Common(39, 46), shaded = Common(47, 55);
			// The tones between an edge and the black, which soften the original's round letters.
			int[] used = Enumerable.Range(Top * 320, Height * 320).Select(i => (int)logo[i % 320, i / 320]).Distinct()
				.Where(p => p != 0 && IsEdge(logo.Colours[p]) && logo.Colours[p].R == logo.Colours[p].G).ToArray();
			int Between(int edge, int tenths) => edge < 0 ? 0 : used
				.OrderBy(p => Math.Abs(logo.Colours[p].R * 10 - logo.Colours[edge].R * tenths) + Math.Abs(logo.Colours[p].G * 10 - logo.Colours[edge].G * tenths)
					+ Math.Abs(logo.Colours[p].B * 10 - logo.Colours[edge].B * tenths)).DefaultIfEmpty(edge).First();
			int soft = Between(lit, 6), dim = Between(shaded, 6);
			var glyph = new int[rows[0].Length, Height];
			for (int y = 0; y < Height; y++)
			for (int x = 0; x < rows[y].Length; x++)
				glyph[x, y] = rows[y][x] switch { '#' => -1, 'o' => lit, 'x' => shaded, 'm' => soft, 'd' => dim, _ => 0 };
			return glyph;
		}

		private static readonly int[] _bayer = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };

		// Brown at the ends and bright in the middle, dithered with the colours that the
		// original word has at the same place.
		private static byte Shade(OriginalPicture logo, int x, int y, int left, int width)
		{
			int ox = 11 + (x - left) * 288 / Math.Max(1, width - 1), oy = Math.Max(Top + 4, Math.Min(Top + Height - 5, y));
			var near = new List<byte>();
			for (int reach = 5; near.Count < 24 && reach < 30; reach += 5)
			{
				near.Clear();
				for (int yy = Math.Max(Top, oy - reach); yy <= Math.Min(Top + Height - 1, oy + reach); yy++)
				for (int xx = Math.Max(11, ox - reach); xx <= Math.Min(299, ox + reach); xx++)
					if (logo[xx, yy] is byte p and not 0 && !IsEdge(logo.Colours[p])) near.Add(p);
			}
			if (near.Count == 0) return logo[ox, oy];
			near.Sort((a, b) => Light(logo.Colours[a]).CompareTo(Light(logo.Colours[b])));
			return near[(int)((_bayer[y % 4 * 4 + x % 4] + 0.5) / 16 * near.Count)];
		}
	}
}
