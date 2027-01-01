// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The sheets of the leaders and advisors, and the places of the faces on them, are known from
// CivOneX's BaseLeader, King and Icons (CC0, the CivOne contributors).

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Enums;
using CivOne.Governments;
using CivOne.Graphics;
using CivOne.Graphics.ImageFormats;
using CivOne.Leaders;

namespace CivOne.Original
{
	internal static class OriginalPeople
	{
		public const int PortraitWidth = 139, PortraitHeight = 133;

		// The leaders both games have: the sheet, and where a changed face goes.
		private static (int Sheet, int X, int Y)? Place(ILeader leader) => leader switch
		{
			Elizabeth => (0, 43, 29), Ramesses => (1, 49, 29), Gandhi => (2, 43, 33), Shaka => (3, 41, 29),
			Lincoln => (4, 38, 20), Genghis => (5, 40, 46), Mao => (6, 37, 32), Hammurabi => (7, 38, 37), Stalin => (8, 40, 26), Montezuma => (9, 34, 35),
			Caesar => (10, 40, 22), Napoleon => (11, 34, 42), Frederick => (12, 38, 22), Alexander => (13, 41, 19),
			_ => null
		};

		public static OriginalPicture? Sheet(ILeader leader) =>
			Place(leader) is (int sheet, _, _) ? OriginalArt.Picture($"KING{sheet:00}.PIC") : null;

		// Our own portrait of a leader the original did not have, with the face for the mood.
		public static OriginalPicture? Painted(ILeader leader, FaceState face = FaceState.Neutral)
		{
			if (Place(leader) is not null || !OriginalTheme.Active || NewArt.Person(BaseLeader.ArtName(leader.Name)) is not OriginalPicture faces) return null;
			int place = face == FaceState.Smiling ? 1 : face == FaceState.Angry ? 2 : 0;
			return faces.Crop(faces.Width > PortraitWidth ? place * PortraitWidth : 0, 0, PortraitWidth, PortraitHeight);
		}

		// The portrait for the wall of the defeated.
		public static OriginalPicture? Small(ILeader leader) => Place(leader) is (int sheet, _, _)
			? OriginalArt.Picture("SLAM2.PIC")?.Crop(28 * (sheet % 7) + 1, 34 * (sheet / 7), 27, 33) : null;

		// The leader before the empty room, and the changed face with its place.
		public static IO.Bytemap Portrait(OriginalStage stage, ILeader leader, FaceState face)
		{
			OriginalPicture sheet = Sheet(leader)!;
			(_, int x, int y) = Place(leader)!.Value;
			var portrait = stage.Cut(sheet, 181, 67, PortraitWidth, PortraitHeight, 0);
			if (face == FaceState.Neutral) return portrait;
			using var changed = stage.Cut(sheet, 1, face == FaceState.Smiling ? 51 : 151, 59, 49, 0);
			for (int yy = 0; yy < 49; yy++)
			for (int xx = 0; xx < 59; xx++)
				if (changed[xx, yy] != 0) portrait[x + xx, y + yy] = changed[xx, yy];
			return portrait;
		}

		private static int Kind(IGovernment government) => government switch
		{
			Monarchy => 1, Republic or Governments.Democracy => 2, Governments.Communism => 3, _ => 0
		};

		private static string Room(IGovernment government, bool modern) =>
			Kind(government) == 3 ? "3A" : $"{Kind(government)}{(modern ? "M" : "A")}";

		public static OriginalPicture? ThroneRoom(IGovernment government, bool modern) =>
			OriginalArt.Picture($"BACK{Room(government, modern)}.PIC");

		public static OriginalPicture? Advisors(IGovernment government, bool modern) =>
			OriginalArt.Picture($"GOVT{Room(government, modern)}.PIC");

		// The minister's portrait, with its colours added to the palette. Null without the files.
		public const int AdvisorWidth = 40, AdvisorHeight = 60;

		public static IO.Bytemap? Advisor(Palette palette, Advisor advisor, int top = 0, int height = AdvisorHeight)
		{
			if (Game.Instance?.HumanPlayer is not Player human) return null;
			OriginalPicture? portrait = Advisors(human.Government, human.HasAdvance<Advances.Invention>())
				?.Crop((int)advisor * AdvisorWidth, top, AdvisorWidth, height);
			return OriginalStage.Open(palette, false, portrait)?.Whole(portrait!);
		}

		// Vesta, the guide, painted by us in the size of the ministers. Null in the other look.
		public static OriginalPicture? Vesta => OriginalTheme.Active ? NewArt.Person("vesta") : null;

		// A portrait of Scifilization's, for a leader the original did not have: an old
		// photograph or painting in a gold frame instead of an amber one.
		public static OriginalPicture? Framed(string? path, bool inColour)
		{
			if (path is null || PngFile.ReadRgba(path, out int w, out int h) is not byte[] rgba) return null;
			int Light(int x, int y)
			{
				int i = (y * w + x) * 4;
				return (rgba[i] * 30 + rgba[i + 1] * 59 + rgba[i + 2] * 11) / 100;
			}
			// The pictures stand between dark bars.
			bool Empty(IEnumerable<int> light) { int[] all = light.ToArray(); return all.Max() - all.Min() < 14 && all.Max() < 40; }
			int left = 0, right = w - 1, top = 0, bottom = h - 1;
			while (left < right && Empty(Enumerable.Range(0, h).Select(y => Light(left, y)))) left++;
			while (right > left && Empty(Enumerable.Range(0, h).Select(y => Light(right, y)))) right--;
			while (top < bottom && Empty(Enumerable.Range(left, right - left + 1).Select(x => Light(x, top)))) top++;
			while (bottom > top && Empty(Enumerable.Range(left, right - left + 1).Select(x => Light(x, bottom)))) bottom--;

			var levels = new List<int>();
			for (int y = top; y <= bottom; y++) for (int x = left; x <= right; x++) levels.Add(Light(x, y));
			levels.Sort();
			int dark = levels[levels.Count / 50], bright = Math.Max(dark + 1, levels[levels.Count - 1 - levels.Count / 50]);

			const int Shades = 40, Frame = 4;
			var colours = new Colour[256];
			for (int i = 0; i < Shades; i++)
			{
				float f = i / (Shades - 1f);
				colours[1 + i] = new Colour((int)(24 + 220 * f), (int)(18 + 208 * f), (int)(14 + 178 * f));
			}
			if (inColour)   // the visitors' pictures: 6 x 6 x 6 colours
				for (int i = 0; i < 216; i++) colours[1 + i] = new Colour(i / 36 * 51, i / 6 % 6 * 51, i % 6 * 51);
			colours[252] = new Colour(92, 56, 12);
			colours[253] = new Colour(236, 200, 96);
			colours[254] = new Colour(180, 132, 40);

			int width = Math.Min(w, right - left + 1 + 2 * Frame), height = Math.Min(h, bottom - top + 1 + 2 * Frame);
			int ox = (w - width) / 2, oy = h - height;
			var pixels = new byte[w * h];
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++)
			{
				int edge = Math.Min(Math.Min(x, width - 1 - x), Math.Min(y, height - 1 - y));
				byte pixel;
				if (edge < Frame) pixel = (byte)(edge is 0 or 3 ? 252 : edge == 1 ? 253 : 254);
				else
				{
					int sx = left + (x - Frame) * (right - left) / Math.Max(1, width - 2 * Frame - 1);
					int sy = top + (y - Frame) * (bottom - top) / Math.Max(1, height - 2 * Frame - 1);
					if (inColour)
					{
						int i = (sy * w + sx) * 4, dither = (x + y) % 2 * 24;
						pixel = (byte)(1 + Math.Min(5, (rgba[i] + dither) / 51) * 36 + Math.Min(5, (rgba[i + 1] + dither) / 51) * 6 + Math.Min(5, (rgba[i + 2] + dither) / 51));
					}
					else pixel = (byte)(1 + Math.Max(0, Math.Min(Shades - 1, (Light(sx, sy) - dark) * Shades / (bright - dark))));
				}
				pixels[(oy + y) * w + ox + x] = pixel;
			}
			return new OriginalPicture(w, h, pixels, colours);
		}
	}
}
