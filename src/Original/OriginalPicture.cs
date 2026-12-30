// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The file format is known from CivOne's PicFile, RLE and LZW (CC0, Stefan Wouters and
// contributors). This is a new, smaller reader that never throws on a bad file.

using System;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// One 256-colour picture of the 1991 game, decoded from the bytes of a .PIC file.
	internal sealed class OriginalPicture
	{
		private const int PaletteChunk = 0x304D;   // "M0": 256 colours, 6 bits a channel
		private const int PictureChunk = 0x3058;   // "X0": 8-bit image, LZW over RLE
		private const int LzwEnd = 256, LzwMaxEntries = 1 << 11;
		private const byte RleMarker = 0x90;

		private readonly byte[] _pixels;

		public int Width { get; }
		public int Height { get; }
		public Colour[] Colours { get; }

		internal OriginalPicture(int width, int height, byte[] pixels, Colour[] colours)
		{
			Width = width;
			Height = height;
			_pixels = pixels;
			Colours = colours;
		}

		public byte this[int x, int y] => _pixels[y * Width + x];

		public Bytemap Slice(int left, int top, int width, int height)
		{
			Bytemap output = new Bytemap(width, height);
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++)
				if (left + x < Width && top + y < Height) output[x, y] = this[left + x, top + y];
			return output;
		}

		public OriginalPicture Crop(int left, int top, int width, int height)
		{
			var pixels = new byte[width * height];
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++)
				if (left + x < Width && top + y < Height) pixels[y * width + x] = this[left + x, top + y];
			return new OriginalPicture(width, height, pixels, Colours);
		}

		public static OriginalPicture Of(OriginalPedia.Illustration drawing)
		{
			int width = drawing.Pixels.Width, height = drawing.Pixels.Height;
			var pixels = new byte[width * height];
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++) pixels[y * width + x] = drawing.Pixels[x, y];
			var colours = new Colour[256];
			Array.Copy(drawing.Colours, colours, Math.Min(256, drawing.Colours.Length));
			return new OriginalPicture(width, height, pixels, colours);
		}

		public OriginalPicture Shrink(int width, int height)
		{
			var pixels = new byte[width * height];
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++) pixels[y * width + x] = this[x * Width / width, y * Height / height];
			return new OriginalPicture(width, height, pixels, Colours);
		}

		// Null when the bytes are not a complete picture with its palette.
		public static OriginalPicture? Decode(byte[] file)
		{
			Colour[]? colours = null;
			byte[]? pixels = null;
			int width = 0, height = 0;

			for (int i = 0; i + 4 <= file.Length;)
			{
				int chunk = Word(file, i), length = Word(file, i + 2), body = i + 4;
				if (body + length > file.Length) return null;

				if (chunk == PaletteChunk)
				{
					if (length < 2) return null;
					int first = file[body], last = file[body + 1];
					if (last < first || length < 2 + (last - first + 1) * 3) return null;
					colours = new Colour[256];
					for (int c = first, p = body + 2; c <= last; c++, p += 3)
						colours[c] = new Colour(file[p] * 4, file[p + 1] * 4, file[p + 2] * 4);
				}
				else if (chunk == PictureChunk)
				{
					if (length < 5) return null;
					width = Word(file, body);
					height = Word(file, body + 2);
					if (width < 1 || height < 1 || width > 1024 || height > 1024) return null;
					// body + 4 holds the LZW width, always 11.
					byte[]? packed = UnpackLzw(file, body + 5, length - 5);
					pixels = packed is null ? null : UnpackRle(packed, width * height);
					if (pixels is null) return null;
				}
				i = body + length;
			}
			return colours is null || pixels is null ? null : new OriginalPicture(width, height, pixels, colours);
		}

		private static int Word(byte[] b, int i) => b[i] | b[i + 1] << 8;

		private static byte[]? UnpackLzw(byte[] file, int start, int length)
		{
			// Each entry is an earlier entry plus one byte. The table is emptied when full.
			int[] parent = new int[LzwMaxEntries];
			byte[] tail = new byte[LzwMaxEntries];
			byte[] text = new byte[LzwMaxEntries];
			var output = new System.IO.MemoryStream();
			int count = LzwEnd + 1, previous = -1, value = 0, bits = 0;

			for (int i = start; i < start + length; i++)
			for (int bit = 0; bit < 8; bit++)
			{
				value |= (file[i] >> bit & 1) << bits++;
				if (count >> bits != 0) continue;   // codes are as wide as the table size needs

				int code = value;
				value = bits = 0;
				if (code == LzwEnd) return output.ToArray();
				if (code > count || code == count && previous < 0) return null;

				// A code one past the table is the previous text plus its own first byte.
				int n = LzwMaxEntries;
				if (code == count) text[--n] = First(previous, parent, tail);
				for (int c = code == count ? previous : code; c >= 0; c = c < 256 ? -1 : parent[c])
					text[--n] = c < 256 ? (byte)c : tail[c];
				output.Write(text, n, LzwMaxEntries - n);

				if (previous >= 0)
				{
					parent[count] = previous;
					tail[count] = text[n];
					count++;
				}
				previous = code;
				if (count < LzwMaxEntries) continue;
				count = LzwEnd + 1;
				previous = -1;
			}
			return output.ToArray();
		}

		private static byte First(int code, int[] parent, byte[] tail)
		{
			while (code >= 256) code = parent[code];
			return (byte)code;
		}

		private static byte[]? UnpackRle(byte[] packed, int size)
		{
			byte[] output = new byte[size];
			int n = 0;
			for (int i = 0; i < packed.Length && n < size; i++)
			{
				if (packed[i] != RleMarker) { output[n++] = packed[i]; continue; }
				if (++i == packed.Length) return null;
				if (packed[i] == 0) { output[n++] = RleMarker; continue; }
				if (n == 0) return null;
				byte value = output[n - 1];   // the count includes the byte already written
				for (int repeat = packed[i] - 1; repeat > 0 && n < size; repeat--) output[n++] = value;
			}
			return n == size ? output : null;
		}
	}
}
