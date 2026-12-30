// The interface in the look of 1991: Scifilization's colour tokens (CassetteTheme, palette
// slots 1-18) get blue panels and light text, and popups, menus and the side bar are turned
// into the grey stone panels with dark text. Its drawing code stays as it is.

using System;
using System.Collections.Generic;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// A screen drawn on the original's grey panel. Menus opened by it follow.
	[AttributeUsage(AttributeTargets.Class)]
	internal sealed class GreyPanel : Attribute { }

	internal static class OriginalTheme
	{
		public static bool Active => OriginalPalette.Active && OriginalArt.Picture(OriginalArt.Coast) is not null;

		// Tokens 1-18. Shades of the 1991 palette; the in-between ones keep small text readable.
		private static readonly Colour[] _blue =
		{
			new(  0,   0,   0), new( 48,  76, 178), new( 58,  88, 194), new( 34,  54, 134),  // BG0-BG3
			new(121, 141, 255), new(170, 180, 220), new(208, 214, 238), new(234, 234, 234),  // BORDER, INK_LOW, MID, HIGH
			new( 34,  54, 134), new( 80, 106, 214), new(214, 200, 110), new(255, 255, 149),  // PHOS_GHOST, FAINT, DIM, PHOS
			new(255, 255, 149), new( 97, 226, 101), new(234, 234, 234), new(246,  85,  85),  // PHOS_GLOW, OK, WHITE, ALERT
			new( 12, 226, 234), new( 48,  76, 178),                                          // CYAN, OCEAN
		};

		public static void AddTo(Palette palette)
		{
			if (!Active) return;
			for (int i = 0; i < _blue.Length; i++) palette[i + 1] = _blue[i];
		}

		// Each report has the page colour it had in 1991, darker so that the small text stays readable.
		public static void ReportPage(Palette palette, byte original)
		{
			if (!Active) return;
			Colour page = palette[OriginalPalette.Slot(original)];
			Colour Shade(int percent) => new((byte)(page.R * percent / 100), (byte)(page.G * percent / 100), (byte)(page.B * percent / 100));
			palette[CassetteTheme.BG0] = Shade(50);
			palette[CassetteTheme.BG1] = Shade(65);
			palette[CassetteTheme.BG2] = Shade(80);
			palette[CassetteTheme.BG3] = Shade(32);
		}

		private const byte Stone = 255;   // the panel's pattern

		// The original colour for each token on a grey panel.
		private static readonly byte[] _grey =
		{
			0, Stone, Stone, Stone, 15,   // BG0-BG3
			8, 8, 5, 5,                   // BORDER, INK_LOW, INK_MID, INK_HIGH
			Stone, 11, 1, 1,              // PHOS_GHOST, PHOS_FAINT (the chosen row), PHOS_DIM, PHOS
			5, 2, 5, 4,                   // PHOS_GLOW, OK, WHITE (the dialogs' text), ALERT
			1, 1,                         // CYAN, OCEAN
		};

		// The original colour nearest to each amber token, for Scifilization's own unit tiles.
		private static readonly byte[] _fixed = { 0, 5, 5, 8, 8, 8, 6, 7, 15, 5, 8, 6, 14, 14, 10, 15, 12, 11, 1 };

		public static HashSet<byte> StoneSlots()
		{
			var slots = new HashSet<byte>();
			if (OriginalArt.Picture(OriginalArt.Coast) is not OriginalPicture sheet) return slots;
			for (int y = 0; y < 16; y++)
			for (int x = 0; x < 32; x++) slots.Add(OriginalPalette.Slot(sheet[288 + x, 120 + y]));
			return slots;
		}

		public static void ToGreyPanel(Bytemap map) => ToGreyPanel(map, 0, 0, map.Width, map.Height);

		public static void ToGreyPanel(Bytemap map, int left, int top, int width, int height)
		{
			if (!Active || OriginalArt.Picture(OriginalArt.Coast) is not OriginalPicture sheet) return;
			using Bytemap stone = sheet.Slice(288, 120, 32, 16);
			for (int y = top; y < top + height; y++)
			for (int x = left; x < left + width; x++)
			{
				byte token = map[x, y];
				if (token == 0 || token >= _grey.Length) continue;
				byte colour = _grey[token];
				map[x, y] = OriginalPalette.Slot(colour == Stone ? stone[x % 32, y % 16] : colour);
			}
		}

		// The raised frame of a menu.
		public static void MenuFrame(IBitmap map)
		{
			if (!Active) return;
			map.DrawRectangle(colour: OriginalPalette.Slot(5));
			map.DrawRectangle3D(1, 1, map.Width() - 2, map.Height() - 2, OriginalPalette.Slot(15), OriginalPalette.Slot(8));
		}

		public static Bytemap FixColours(Bytemap sprite)
		{
			if (!Active) return sprite;
			for (int y = 0; y < sprite.Height; y++)
			for (int x = 0; x < sprite.Width; x++)
				if (sprite[x, y] is byte token and > 0 && token < _fixed.Length) sprite[x, y] = OriginalPalette.Slot(_fixed[token]);
			return sprite;
		}

		// The capitals of the 1991 city screen, for a line the wider original letters do not fit.
		// Without the files it is the usual text.
		public const int SmallFont = 9;

		// The letters of the 1991 Civilopedia.
		public const int BookFont = 10;

		// Scifilization sets everything but its headlines, 4 and 5, in one size.
		private static int Face(int font) => font switch
		{
			4 or 5 => font, SmallFont => 1, BookFont when OriginalArt.Fonts!.Length > 6 => 6, _ => 0
		};

		// The original's letters, or null to keep Scifilization's: without the files, for a letter
		// the original lacks, and for the signs whose places hold the original's icons.
		public static Bytemap? Letter(int font, char c, byte colour)
		{
			if (!Active || OriginalArt.Fonts is not { Length: > 5 } fonts) return null;
			char icon = c switch
			{
				IconGlyphs.Person => '#', IconGlyphs.Gold => '$', IconGlyphs.Luxuries => '\\',
				IconGlyphs.Food => '{', IconGlyphs.Shield => '|', IconGlyphs.Trade => '}', IconGlyphs.Science => '~',
				_ => '\0'
			};
			if (icon != '\0') return font is 4 or 5 or SmallFont ? null : fonts[0].GetLetter(icon, colour);
			if (c < ' ' || c > 'z' || "#$\\`".IndexOf(c) >= 0) return null;
			return fonts[Face(font)].GetLetter(c, colour);
		}

		// The small maps: land and sea on the side bar, and each terrain on the world map.
		public static byte Land(bool ocean) => OriginalPalette.Slot(ocean ? (byte)1 : (byte)2);

		public static byte Terrain(Terrain type) => OriginalPalette.Slot(type switch
		{
			Enums.Terrain.Ocean => 1, Enums.Terrain.River => 9,
			Enums.Terrain.Forest or Enums.Terrain.Jungle => 2,
			Enums.Terrain.Grassland1 or Enums.Terrain.Grassland2 => 10,
			Enums.Terrain.Plains or Enums.Terrain.Desert => 14,
			Enums.Terrain.Hills or Enums.Terrain.ForestedHills => 6,
			Enums.Terrain.Mountains => 8, Enums.Terrain.Swamp => 3, Enums.Terrain.Tundra => 7,
			Enums.Terrain.Arctic or Enums.Terrain.SaltFlat => 15,
			_ => 5
		});

		public static int? FontHeight(int font) =>
			Active && OriginalArt.Fonts is { Length: > 5 } fonts ? fonts[Face(font)].FontHeight : null;
	}
}
