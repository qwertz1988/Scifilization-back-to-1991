// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Diagnostics;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Tiles;

namespace CivOne.Screens.GamePlayPanels
{
	// The map glides from one zoom level to the next (the user, Jan 2027: "not in steps, but
	// smooth", "and not so fast"). The level itself changes at once, so clicks and the next turn of
	// the wheel count from there; only the picture takes its time. It comes from a copy of the map
	// at 16 pixels a tile that is drawn once and completed when the view needs more of it.
	internal partial class GameMap
	{
		// The stretch of map in the window: its corner in tiles, not wrapped, and the pixels a tile takes.
		private readonly struct View
		{
			public readonly double X, Y, Px;
			public View(double x, double y, double px) => (X, Y, Px) = (x, y, px);
		}

		internal const int GlideMilliseconds = 350;

		// For the tests, which cannot wait.
		internal static Func<long> Clock = () => Stopwatch.GetTimestamp() * 1000 / Stopwatch.Frequency;

		private static long _glideUntil;
		internal static bool Gliding => _glideUntil > 0 && Clock() < _glideUntil + 100;

		private View? _from;
		private View _to;
		private long _started;

		private byte[] _base = [];
		private int _baseX, _baseY, _baseWidth, _baseHeight;   // in tiles; no width, no copy

		// What is on the glass now: in the middle of a glide, or at rest.
		private View Shown => _from is View from ? Between(from, _to, Progress) : new View(_x, _y, _tilePixelSize);

		private double Progress => Math.Min(1, Math.Max(0, (Clock() - _started) / (double)GlideMilliseconds));

		// The size changes by the same factor in the same time, slowing down at the end. The corner
		// follows the width of the view, which holds the square under the mouse in its place.
		private static View Between(View from, View to, double progress)
		{
			double eased = 1 - (1 - progress) * (1 - progress);
			double px = from.Px * Math.Pow(to.Px / from.Px, eased);
			double span = 1 / to.Px - 1 / from.Px;
			double share = Math.Abs(span) < 1e-9 ? eased : (1 / px - 1 / from.Px) / span;
			return new View(from.X + (to.X - from.X) * share, from.Y + (to.Y - from.Y) * share, px);
		}

		private void StopGlide()
		{
			if (_from is null) return;
			_from = null;
			_glideUntil = 0;
			_baseWidth = 0;
			_base = [];
			_fullRedraw = true;
			_reframeRequired = true;
			_update = true;
		}

		private void GlideFrom(View from)
		{
			if (_tilePixelSize == from.Px) return;
			// The shortest way round the world.
			double x = _x;
			while (x - from.X > Map.WIDTH / 2.0) x -= Map.WIDTH;
			while (from.X - x > Map.WIDTH / 2.0) x += Map.WIDTH;
			_to = new View(x, _y, _tilePixelSize);
			_from = from;
			_started = Clock();
			_glideUntil = _started + GlideMilliseconds;
		}

		private static int FloorDiv(int a, int b) => (int)Math.Floor(a / (double)b);

		// Draws the tiles of the two views that the copy does not hold yet.
		private void CompleteBase(View from, View to)
		{
			int left = (int)Math.Floor(Math.Min(from.X, to.X)), top = Math.Max(0, (int)Math.Floor(Math.Min(from.Y, to.Y)));
			int right = (int)Math.Ceiling(Math.Max(from.X + Bitmap.Width / from.Px, to.X + Bitmap.Width / to.Px));
			int bottom = Math.Min(Map.HEIGHT, (int)Math.Ceiling(Math.Max(from.Y + Bitmap.Height / from.Px, to.Y + Bitmap.Height / to.Px)));
			if (_baseWidth > 0)
			{
				left = Math.Min(left, _baseX); top = Math.Min(top, _baseY);
				right = Math.Max(right, _baseX + _baseWidth); bottom = Math.Max(bottom, _baseY + _baseHeight);
			}
			// Once round the world is enough: DrawGlide finds every column in it.
			if (right - left >= Map.WIDTH)
			{
				left = _baseWidth == Map.WIDTH ? _baseX : (int)Math.Floor(to.X);
				right = left + Map.WIDTH;
			}
			int width = right - left, height = bottom - top;
			bool holds = _baseWidth > 0 && left <= _baseX && right >= _baseX + _baseWidth;
			if (holds && width == _baseWidth && height == _baseHeight) return;

			byte[] output = new byte[width * height * BaseTilePixelSize * BaseTilePixelSize];
			if (!holds) Stretch(left, top, width, height);
			else
			{
				for (int row = 0; row < _baseHeight * BaseTilePixelSize; row++)
					Buffer.BlockCopy(_base, row * _baseWidth * BaseTilePixelSize, output,
						((_baseY - top) * BaseTilePixelSize + row) * width * BaseTilePixelSize + (_baseX - left) * BaseTilePixelSize, _baseWidth * BaseTilePixelSize);
				Stretch(left, top, width, _baseY - top);
				Stretch(left, _baseY + _baseHeight, width, bottom - _baseY - _baseHeight);
				Stretch(left, _baseY, _baseX - left, _baseHeight);
				Stretch(_baseX + _baseWidth, _baseY, right - _baseX - _baseWidth, _baseHeight);
			}
			(_base, _baseX, _baseY, _baseWidth, _baseHeight) = (output, left, top, width, height);

			void Stretch(int x, int y, int w, int h)
			{
				if (w <= 0 || h <= 0) return;
				ITile[,] tiles = Map[x - FloorDiv(x, Map.WIDTH) * Map.WIDTH, y, w, h];
				using IBitmap drawn = tiles.ToBitmap(null, Settings.RevealWorld ? null : Human);
				byte[] pixels = drawn.Bitmap.ToByteArray();
				int line = w * BaseTilePixelSize;
				for (int row = 0; row < h * BaseTilePixelSize; row++)
					Buffer.BlockCopy(pixels, row * line, output, ((y - top) * BaseTilePixelSize + row) * width * BaseTilePixelSize + (x - left) * BaseTilePixelSize, line);
			}
		}

		// One picture of the glide. False when the map is at rest.
		private bool DrawGlide()
		{
			if (_from is not View from) return false;
			if (_baseWidth == 0 || _started != _baseFor)
			{
				CompleteBase(from, _to);
				// Drawing the copy took its time: the glide begins now, not in its middle.
				_started = _baseFor = Clock();
				_glideUntil = _started + GlideMilliseconds;
			}
			double progress = Progress;
			if (progress >= 1) { StopGlide(); return false; }

			View view = Between(from, _to, progress);
			int width = Bitmap.Width, height = Bitmap.Height, line = _baseWidth * BaseTilePixelSize;
			int[] columns = new int[width];
			for (int x = 0; x < width; x++)
			{
				double tile = view.X + x / view.Px;
				int column = (int)Math.Floor((tile - _baseX) * BaseTilePixelSize);
				if (_baseWidth == Map.WIDTH)
				{
					// A narrow world stands once in the window, with black beside it.
					bool seen = (tile >= from.X && tile < from.X + Map.WIDTH) || (tile >= _to.X && tile < _to.X + Map.WIDTH);
					column = seen ? column - FloorDiv(column, line) * line : -1;
				}
				columns[x] = column >= 0 && column < line ? column : -1;
			}
			byte[] row = new byte[width];
			byte unexplored = Unexplored;
			for (int y = 0; y < height; y++)
			{
				int source = (int)Math.Floor((view.Y + y / view.Px - _baseY) * BaseTilePixelSize);
				bool inside = source >= 0 && source < _baseHeight * BaseTilePixelSize;
				for (int x = 0; x < width; x++)
				{
					byte pixel = inside && columns[x] >= 0 ? _base[source * line + columns[x]] : unexplored;
					row[x] = pixel == 0 ? unexplored : pixel;
				}
				Bitmap.WriteRow(y, row);
			}
			_update = true;
			return true;
		}

		private long _baseFor = -1;
	}
}
