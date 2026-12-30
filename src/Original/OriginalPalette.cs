// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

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

		public static byte Slot(byte original) =>
			original == 0 ? (byte)0 : original <= Used ? (byte)(First + original) : (byte)SlotOf255;

		public static bool IsWater(int slot) => slot >= Water && slot < Water + 2 * WaterLength && Active;

		// The original game drew every sheet with this palette, whatever the sheet's own says.
		public static void AddTo(Palette palette)
		{
			if (OriginalArt.Picture(OriginalArt.Units) is not OriginalPicture sheet) return;
			for (int i = 1; i <= Used; i++) palette[First + i] = sheet.Colours[i];
			palette[SlotOf255] = sheet.Colours[255];
		}

		// A light and a dark colour for each player. 0-7 are the original's, the others are
		// CivOneX's, chosen so that every pair is different.
		private static readonly byte[] _light = { 12, 15, 10, 9, 14, 11, 13, 7 };
		private static readonly byte[] _dark =
		{
			4, 7, 2, 1, 10, 3, 4, 8,
			1, 4, 6, 5, 8, 4, 2, 1,
			8, 2, 1, 6, 4, 5, 8, 2,
			5, 6, 8, 4, 1, 6, 5, 6
		};

		public static byte Light(int player) => _light[player % _light.Length];
		public static byte Dark(int player) => _dark[player % _dark.Length];
	}
}
