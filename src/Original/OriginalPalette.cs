// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using CivOne.Graphics;

namespace CivOne.Original
{
	// A frame has one palette of 256 colours, and Scifilization's own art and interface need
	// theirs. The original sheets use 1-111 (and 255), Scifilization none of 112-225, so the
	// original colours move there and both kinds of art can be drawn side by side.
	internal static class OriginalPalette
	{
		internal const int First = 112, Used = 111, SlotOf255 = 224;

		// The water colours, 96-103 and 104-111, which the map screen turns round.
		public const int Water = First + 96, WaterLength = 8;

		public static bool Active => OriginalArt.Picture(OriginalArt.Units) is not null;

		// The original palette holds some colours twice. The second of each pair is drawn with the
		// first, and its place holds a colour 1991 did not have, for players beyond the seventh.
		private static readonly byte[] _twins = { 81, 82, 55, 56, 51, 87, 31 }, _first = { 62, 62, 21, 26, 3, 37, 29 };
		private const byte Extra = Used + 1;   // "original" numbers 112-118: our own colours
		private static readonly int[] _extra = { 0x9a30d8, 0x4c1478, 0x2038a0, 0x007a78, 0xff9aa8, 0xb4ff00, 0xc8a8ff };

		public static byte Slot(byte original)
		{
			if (original == 0) return 0;
			if (original >= Extra && original < Extra + _twins.Length) return (byte)(First + _twins[original - Extra]);
			int twin = Array.IndexOf(_twins, original);
			if (twin >= 0) original = _first[twin];
			return original <= Used ? (byte)(First + original) : (byte)SlotOf255;
		}

		public static bool IsWater(int slot) => slot >= Water && slot < Water + 2 * WaterLength && Active;

		// The original game drew every sheet with this palette, whatever the sheet's own says.
		public static void AddTo(Palette palette)
		{
			if (OriginalArt.Picture(OriginalArt.Units) is not OriginalPicture sheet)
			{
				// The places are free without the original art: the players' colours alone.
				for (int p = 0; p < Players; p++)
				{
					palette[First + 2 * p] = Rgb(_plain[2 * p]);
					palette[First + 2 * p + 1] = Rgb(_plain[2 * p + 1]);
				}
				return;
			}
			for (int i = 1; i <= Used; i++) palette[First + i] = sheet.Colours[i];
			palette[SlotOf255] = sheet.Colours[255];
			for (int i = 0; i < _twins.Length; i++) palette[First + _twins[i]] = Rgb(_extra[i]);
		}

		// A light and a dark colour for each player. 0-7 are the original's.
		//   8 orange, purple, dark green, brown, navy, maroon, teal, charcoal
		//  16 gold, tan, rose, lime, olive, lavender, mint, cream
		internal const int Players = 24;
		private static readonly byte[] _light =
		{
			12, 15, 10, 9, 14, 11, 13, 7,
			53, 112, 38, 60, 114, 4, 115, 27,
			72, 45, 116, 117, 75, 118, 58, 48
		};
		private static readonly byte[] _dark =
		{
			4, 7, 2, 1, 10, 3, 4, 8,
			60, 113, 79, 63, 29, 46, 29, 30,
			76, 6, 4, 76, 79, 66, 50, 6
		};
		// The same pairs for a game without the original art.
		private static readonly int[] _plain =
		{
			0xf65555, 0x812014, 0xeaeaea, 0x89898d, 0x61e265, 0x2c7900, 0x798dff, 0x304cb2,
			0xffff95, 0x61e265, 0x0ce2ea, 0x00aaaa, 0xff55ff, 0x812014, 0x89898d, 0x4c4c4c,
			0xff9940, 0x854000, 0x9a30d8, 0x4c1478, 0x248100, 0x404000, 0x854000, 0x402000,
			0x2038a0, 0x202020, 0x812014, 0x550000, 0x007a78, 0x202020, 0x444444, 0x101010,
			0xe6da00, 0x858100, 0xca9961, 0x8d5928, 0xff9aa8, 0x812014, 0xb4ff00, 0x858100,
			0x9d9900, 0x404000, 0xc8a8ff, 0x5555b6, 0xa5f6a5, 0x189118, 0xffeada, 0x8d5928
		};

		private static Colour Rgb(int rgb) => new Colour((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

		// The place in the frame's palette, with or without the original art.
		public static byte LightSlot(int player) => Active ? Slot(Light(player)) : (byte)(First + 2 * (player % Players));
		public static byte DarkSlot(int player) => Active ? Slot(Dark(player)) : (byte)(First + 2 * (player % Players) + 1);

		public static byte Light(int player) => _light[player % _light.Length];
		public static byte Dark(int player) => _dark[player % _dark.Length];
	}
}
