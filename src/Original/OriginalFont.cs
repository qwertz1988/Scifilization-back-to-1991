// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The file format is known from CivOne's Fontset (CC0, Stefan Wouters and contributors).

using System.Collections.Generic;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// One face of the 1991 game's FONTS.CV.
	internal sealed class OriginalFont : IFont
	{
		private readonly byte[] _file;
		private readonly int _offset, _bytesPerLetter, _letters;

		public int FontHeight { get; }
		public byte FirstChar { get; }
		public byte LastChar { get; }

		private OriginalFont(byte[] file, int offset)
		{
			_file = file;
			_offset = offset;
			FirstChar = file[offset - 8];
			LastChar = file[offset - 7];
			_bytesPerLetter = file[offset - 6];
			FontHeight = 1 + file[offset - 4] - file[offset - 5];
			_letters = 1 + LastChar - FirstChar;
		}

		private bool Complete => _letters > 0 && FontHeight > 0 && _bytesPerLetter > 0
			&& _offset - 8 - _letters >= 0
			&& _offset + FontHeight * _bytesPerLetter * _letters <= _file.Length;

		public Bytemap GetLetter(char character, byte colour)
		{
			if (character < FirstChar || character > LastChar) return new Bytemap(8, FontHeight);

			int index = character - FirstChar;
			int width = System.Math.Min(_file[_offset - 8 - _letters + index], _bytesPerLetter * 8);
			Bytemap output = new Bytemap(width, FontHeight);
			for (int y = 0; y < FontHeight; y++)
			for (int x = 0; x < width; x++)
			{
				int row = _offset + (y * _letters + index) * _bytesPerLetter;
				if ((_file[row + x / 8] & 0x80 >> x % 8) != 0) output[x, y] = colour;
			}
			return output;
		}

		// Null when any face is cut off.
		public static OriginalFont[]? Decode(byte[] file)
		{
			if (file.Length < 2) return null;
			int count = file[0] | file[1] << 8;
			if (count == 0 || 2 + count * 2 > file.Length) return null;

			var fonts = new List<OriginalFont>();
			for (int i = 0; i < count; i++)
			{
				int offset = file[2 + i * 2] | file[3 + i * 2] << 8;
				if (offset < 8 || offset > file.Length) return null;
				var font = new OriginalFont(file, offset);
				if (!font.Complete) return null;
				fonts.Add(font);
			}
			return fonts.ToArray();
		}
	}
}
