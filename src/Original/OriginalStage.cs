// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// Puts pieces of original pictures, each with colours of its own, on one screen. The
	// colours get slots of the screen's palette that nothing else on it uses.
	internal sealed class OriginalStage
	{
		private readonly Dictionary<int, byte> _slots = new();

		private static int Rgb(Colour c) => c.R << 16 | c.G << 8 | c.B;

		private static int Distance(Colour a, Colour b)
		{
			int r = a.R - b.R, g = a.G - b.G, u = a.B - b.B;
			return r * r + g * g + u * u;
		}

		// Never the theme's colours, those of the stone panels, the 16 base colours that text and frames use, or the
		// ones that are cycled for the water. A popup also leaves the map's colours alone.
		private static IEnumerable<int> Free(bool wholeScreen)
		{
			HashSet<byte> stone = OriginalTheme.StoneSlots();
			for (int i = 19; i < 256; i++)
			{
				if (stone.Contains((byte)i)) continue;
				if (i >= 96 && i < 104) continue;
				if (i >= OriginalPalette.First && i <= OriginalPalette.SlotOf255 &&
				    (!wholeScreen || i < OriginalPalette.First + 16 || i >= OriginalPalette.Water)) continue;
				yield return i;
			}
		}

		// Null when a picture is missing.
		public static OriginalStage? Open(Palette palette, bool wholeScreen, params OriginalPicture?[] pictures)
		{
			if (!OriginalTheme.Active || pictures.Any(p => p is null)) return null;
			return new OriginalStage(palette, wholeScreen, pictures!);
		}

		private OriginalStage(Palette palette, bool wholeScreen, OriginalPicture[] pictures)
		{
			var count = new Dictionary<int, (Colour Colour, int Pixels)>();
			foreach (OriginalPicture picture in pictures.Distinct())
			for (int y = 0; y < picture.Height; y++)
			for (int x = 0; x < picture.Width; x++)
			{
				Colour c = picture.Colours[picture[x, y]];
				int rgb = Rgb(c);
				count[rgb] = (c, count.TryGetValue(rgb, out var have) ? have.Pixels + 1 : 1);
			}
			(Colour Colour, int Pixels)[] wanted = count.Values.OrderByDescending(c => c.Pixels).ThenBy(c => Rgb(c.Colour)).ToArray();

			int[] free = Free(wholeScreen).ToArray();
			var stays = new List<(Colour Colour, byte Slot)>();
			for (int i = 1; i < 16; i++) stays.Add((palette[OriginalPalette.Slot((byte)i)], OriginalPalette.Slot((byte)i)));

			// All colours exactly if there is room, or else the closest ones share a slot.
			for (int apart = 0; ; apart++)
			{
				var used = new List<(Colour Colour, byte Slot)>(stays);
				_slots.Clear();
				int taken = 0;
				bool fits = true;
				foreach ((Colour colour, _) in wanted)
				{
					int best = -1, bestDistance = int.MaxValue;
					for (int i = 0; i < used.Count; i++)
					{
						int d = Distance(colour, used[i].Colour);
						if (d < bestDistance) (best, bestDistance) = (i, d);
					}
					if (bestDistance <= apart * apart) { _slots[Rgb(colour)] = used[best].Slot; continue; }
					if (taken == free.Length) { fits = false; break; }
					byte slot = (byte)free[taken++];
					used.Add((colour, slot));
					_slots[Rgb(colour)] = slot;
				}
				if (!fits) continue;
				foreach ((Colour colour, byte slot) in used.Skip(stays.Count)) palette[slot] = colour;
				return;
			}
		}

		// The pixels of the clear colours stay transparent.
		public Bytemap Cut(OriginalPicture picture, int left, int top, int width, int height, params int[] clear)
		{
			Bytemap output = new Bytemap(width, height);
			for (int y = 0; y < height && top + y < picture.Height; y++)
			for (int x = 0; x < width && left + x < picture.Width; x++)
			{
				byte pixel = picture[left + x, top + y];
				if (Array.IndexOf(clear, pixel) < 0) output[x, y] = _slots[Rgb(picture.Colours[pixel])];
			}
			return output;
		}

		public Bytemap Whole(OriginalPicture picture) => Cut(picture, 0, 0, picture.Width, picture.Height);
	}
}
