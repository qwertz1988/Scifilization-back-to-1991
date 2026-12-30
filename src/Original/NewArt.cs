// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Our own pictures in the style of 1991, for what the original game did not have. They are drawn
// by tools/new_art (python pack.py) into resources/new_art.png; new_art.txt says where each is.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CivOne.Graphics;
using CivOne.Graphics.ImageFormats;
using CivOne.IO;

namespace CivOne.Original
{
	internal static class NewArt
	{
		private sealed class Sheet
		{
			public byte[] Rgba = null!;
			public int Width;
			public Dictionary<string, (int x, int y, int width, int height)> Places = new();
		}

		private static readonly Lazy<Sheet?> _sheet = new(Load);
		private static readonly Dictionary<string, Bytemap> _sprites = new();

		private static Sheet? Load()
		{
			using Stream? picture = typeof(NewArt).Assembly.GetManifestResourceStream("CivOne.new_art.png");
			using Stream? list = typeof(NewArt).Assembly.GetManifestResourceStream("CivOne.new_art.txt");
			if (picture is null || list is null) return null;
			using var bytes = new MemoryStream();
			picture.CopyTo(bytes);
			var sheet = new Sheet { Rgba = PngFile.ReadRgba(bytes.ToArray(), out int width, out _) };
			if (sheet.Rgba is null) return null;
			sheet.Width = width;
			using var reader = new StreamReader(list);
			while (reader.ReadLine() is string line)
			{
				string[] part = line.Split(' ');
				if (part.Length == 6) sheet.Places[$"{part[0]} {part[1]}"] = (int.Parse(part[2]), int.Parse(part[3]), int.Parse(part[4]), int.Parse(part[5]));
			}
			return sheet;
		}

		// The events and the leaders have a file each (tools/new_art/pack_scenes.py).
		private static readonly Dictionary<string, OriginalPicture?> _pictures = new();

		public static OriginalPicture? Scene(string? name) => Whole("scenes", name);

		// The faces of a leader side by side; the visitors have only one.
		public static OriginalPicture? Person(string? name) => Whole("people", name);

		private static OriginalPicture? Whole(string kind, string? name)
		{
			string key = $"CivOne.{kind}.{name}.png";
			if (_pictures.TryGetValue(key, out OriginalPicture? known)) return known;
			using Stream? file = typeof(NewArt).Assembly.GetManifestResourceStream(key);
			if (file is null) return _pictures[key] = null;
			using var bytes = new MemoryStream();
			file.CopyTo(bytes);
			byte[] rgba = PngFile.ReadRgba(bytes.ToArray(), out int width, out int height);
			if (rgba is null) return _pictures[key] = null;
			var colours = new List<Colour> { new Colour(0, 0, 0) };   // 0 is transparent
			var indices = new Dictionary<int, byte>();
			var pixels = new byte[width * height];
			for (int i = 0; i < pixels.Length; i++)
			{
				if (rgba[i * 4 + 3] < 128) continue;
				int rgb = rgba[i * 4] << 16 | rgba[i * 4 + 1] << 8 | rgba[i * 4 + 2];
				if (!indices.TryGetValue(rgb, out byte index))
				{
					index = indices[rgb] = (byte)colours.Count;
					colours.Add(new Colour(rgba[i * 4], rgba[i * 4 + 1], rgba[i * 4 + 2]));
				}
				pixels[i] = index;
			}
			return _pictures[key] = new OriginalPicture(width, height, pixels, colours.ToArray());
		}

		public static bool Has(string kind, string name) => _sheet.Value?.Places.ContainsKey($"{kind} {name}") == true;

		// With its own colours, for the Civilopedia. The name is that of the class.
		public static OriginalPedia.Illustration? Picture(string name)
		{
			var colours = new List<Colour> { new Colour(0, 0, 0) };   // 0 is transparent
			var known = new Dictionary<int, byte>();
			Bytemap? pixels = Read("book", name, rgb =>
			{
				if (known.TryGetValue(rgb, out byte index)) return index;
				colours.Add(new Colour((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
				return known[rgb] = (byte)(colours.Count - 1);
			});
			return pixels is null ? null : new OriginalPedia.Illustration { Pixels = pixels, Colours = colours.ToArray() };
		}

		public static Bytemap? Icon(string name) => Sprite("icon", name);
		public static Bytemap? Map(string name) => Sprite("map", name);

		// In the nearest colours of the original palette, already in their slots.
		private static Bytemap? Sprite(string kind, string name)
		{
			if (!OriginalPalette.Active || OriginalArt.Picture(OriginalArt.Units) is not OriginalPicture units) return null;
			string key = $"{kind} {name}";
			if (!_sprites.TryGetValue(key, out Bytemap? sprite))
			{
				if (Read(kind, name, rgb => Nearest(units.Colours, rgb)) is not Bytemap drawn) return null;
				_sprites[key] = sprite = drawn;
			}
			// A copy: callers dispose of what they draw.
			return new Bytemap(sprite.Width, sprite.Height).AddLayer(sprite);
		}

		private static byte Nearest(Colour[] colours, int rgb)
		{
			int Distance(Colour c)
			{
				int r = c.R - (rgb >> 16 & 255), g = c.G - (rgb >> 8 & 255), b = c.B - (rgb & 255);
				return r * r + g * g + b * b;
			}
			return OriginalPalette.Slot((byte)Enumerable.Range(1, OriginalPalette.Used)
				.Where(i => !OriginalPalette.IsWater(OriginalPalette.Slot((byte)i)))   // would shimmer
				.OrderBy(i => Distance(colours[i])).First());
		}

		private static Bytemap? Read(string kind, string name, Func<int, byte> colour)
		{
			if (_sheet.Value is not Sheet sheet || !sheet.Places.TryGetValue($"{kind} {name}", out var at)) return null;
			Bytemap output = new Bytemap(at.width, at.height);
			for (int y = 0; y < at.height; y++)
			for (int x = 0; x < at.width; x++)
			{
				int i = ((at.y + y) * sheet.Width + at.x + x) * 4;
				if (sheet.Rgba[i + 3] >= 128) output[x, y] = colour(sheet.Rgba[i] << 16 | sheet.Rgba[i + 1] << 8 | sheet.Rgba[i + 2]);
			}
			return output;
		}
	}
}
