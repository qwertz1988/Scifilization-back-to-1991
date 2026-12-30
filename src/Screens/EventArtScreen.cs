// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;
using System.IO;
using System.Linq;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Graphics.ImageFormats;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	[Modal, Expand]
	internal class EventArtScreen : BaseScreen
	{
		// The whole sentence under the art, e.g. "Rome has been induced to join the Romans."
		internal string Caption { get; }

		// Which event this art is for ("welovethekingday", "pollution", ...). The screen is
		// shared by a dozen unrelated events, so anything that wants to purge ONE kind from
		// the task queue needs to tell them apart — see Show.DropAllWeLovePresidentDay.
		internal string? ArtKey { get; }

		// Which picture it is; many callers give only its path.
		private readonly string? _name;

		// The 1991 picture of the same event, or ours in that style.
		private OriginalPicture? OriginalScene => !OriginalTheme.Active ? null
			: _name == "spaceshiparrived" ? OriginalArt.Picture(OriginalFiles.Arrival) : NewArt.Scene(_name);

		// The caption in as many lines as the picture is wide enough for.
		private void DrawCaption(int x, int y)
		{
			const int Space = 308;
			int face = OriginalText.Width(5, Caption) <= Space ? 5 : 0, row = OriginalArt.Fonts![face].FontHeight + 1;
			string line = "";
			foreach (string word in Caption.Split(' '))
			{
				string longer = line.Length == 0 ? word : $"{line} {word}";
				if (line.Length > 0 && OriginalText.Width(face, longer) > Space)
				{
					OriginalText.Shadowed(this, face, line, x, y);
					y += row;
					longer = word;
				}
				line = longer;
			}
			OriginalText.Shadowed(this, face, line, x, y);
		}

		private readonly byte[] _rawRgba = null!;
		private readonly int _rawW, _rawH;
		private byte[,] _indices = null!;
		private int _builtForW = -1, _builtForH = -1;
		private int _scaledW, _scaledH;
		private bool _update = true;

		internal static string? FindPath(string key)
		{
			if (string.IsNullOrEmpty(key)) return null;
			try
			{
				string path = Path.Combine(Settings.Instance.DataDirectory, "event_art", key + ".png");
				return File.Exists(path) ? path : null;
			}
			catch { return null; }
		}

		private static Palette BuildPalette()
		{
			Palette p = Common.DefaultPalette;
			CassetteTheme.ApplyTo(p);
			for (int i = 0; OriginalTheme.Active && i < Shades; i++)
			{
				float f = i / (Shades - 1f);
				p[FirstShade + i] = new Colour((int)(20 + 228 * f), (int)(16 + 218 * f), (int)(12 + 190 * f));
			}
			return p;
		}

		// Among the 1991 pictures the amber art is shown as an old photograph.
		private const int FirstShade = 19, Shades = 72;

		private static byte[,] Photograph(byte[] rgba, int width, int height)
		{
			var light = new int[width * height];
			for (int i = 0; i < light.Length; i++) light[i] = (rgba[i * 4] * 40 + rgba[i * 4 + 1] * 45 + rgba[i * 4 + 2] * 15) / 100;
			int[] sorted = light.OrderBy(l => l).ToArray();
			int dark = sorted[sorted.Length / 50], bright = Math.Max(dark + 1, sorted[sorted.Length - 1 - sorted.Length / 200]);
			var output = new byte[height, width];
			for (int i = 0; i < light.Length; i++)
			{
				double f = Math.Pow(Math.Max(0, Math.Min(1, (light[i] - dark) / (double)(bright - dark))), 0.7);
				output[i / width, i % width] = (byte)(FirstShade + (int)(f * (Shades - 1)));
			}
			return output;
		}

		private static byte[] ScaleRgba(byte[] src, int srcW, int srcH, int dstW, int dstH)
		{
			byte[] dst = new byte[dstW * dstH * 4];
			for (int dy = 0; dy < dstH; dy++)
			for (int dx = 0; dx < dstW; dx++)
			{
				int x0 = dx * srcW / dstW, x1 = (dx + 1) * srcW / dstW;
				int y0 = dy * srcH / dstH, y1 = (dy + 1) * srcH / dstH;
				if (x1 == x0) x1++;
				if (y1 == y0) y1++;
				long r = 0, g = 0, b = 0, a = 0, n = 0;
				for (int sy = y0; sy < y1; sy++)
				for (int sx = x0; sx < x1; sx++)
				{
					int i = (sy * srcW + sx) * 4;
					r += src[i]; g += src[i+1]; b += src[i+2]; a += src[i+3]; n++;
				}
				int oi = (dy * dstW + dx) * 4;
				dst[oi] = (byte)(r/n); dst[oi+1] = (byte)(g/n); dst[oi+2] = (byte)(b/n); dst[oi+3] = (byte)(a/n);
			}
			return dst;
		}

		private void RebuildIndices()
		{
			float scale = Math.Min((float)Width / _rawW, (float)Height / _rawH);
			_scaledW = Math.Max(1, (int)(_rawW * scale));
			_scaledH = Math.Max(1, (int)(_rawH * scale));
			byte[] scaled = ScaleRgba(_rawRgba, _rawW, _rawH, _scaledW, _scaledH);
			if (OriginalTheme.Active) _indices = Photograph(scaled, _scaledW, _scaledH);
			else using (Palette pal = BuildPalette())
				_indices = PngFile.ToIndices(scaled, _scaledW, _scaledH, pal);
			_builtForW = Width;
			_builtForH = Height;
		}

		protected override bool HasUpdate(uint gameTick)
		{
			if (!_update) return false;
			_update = false;

			if (_rawRgba is not null && (Width != _builtForW || Height != _builtForH))
				RebuildIndices();

			if (OriginalScene is OriginalPicture scene)
			{
				using Palette palette = BuildPalette();
				OriginalStage stage = OriginalStage.Open(palette, true, scene)!;
				Palette = palette;
				this.FillRectangle(0, 0, Width, Height, OriginalPalette.Slot(5));
				using Bytemap picture = stage.Whole(scene);
				this.AddLayer(picture, (Width - 320) / 2, (Height - 200) / 2);
				DrawCaption(Width / 2, (Height - 200) / 2 + 6);
				return true;
			}

			this.CassetteBackground();

			if (_indices is not null)
			{
				int ox = (Width  - _scaledW) / 2;
				int oy = (Height - _scaledH) / 2;
				for (int y = 0; y < _scaledH; y++)
				for (int x = 0; x < _scaledW; x++)
					Bitmap[ox + x, oy + y] = _indices[y, x];
			}

			if (OriginalTheme.Active)
			{
				using Picture caption = OriginalText.Panel(Caption);
				bool fits = caption.Width <= Width;
				if (fits) this.AddLayer(caption, (Width - caption.Width) / 2, Height - caption.Height - 4);
				else OriginalText.Shadowed(this, 0, Caption, Width / 2, Height - 10);
				return true;
			}

			this.AddScanlines();

			this.DrawText(Caption, 0, CassetteTheme.INK_HIGH, Width / 2, Height - 9, TextAlign.Center);

			return true;
		}

		public override bool KeyDown(KeyboardEventArgs args)  { Destroy(); return true; }
		public override bool MouseDown(ScreenEventArgs args) { Destroy(); return true; }

		internal EventArtScreen(string artPath, string caption, string? artKey = null)
		{
			Caption = caption;
			ArtKey = artKey;
			_name = artPath is null ? artKey : Path.GetFileNameWithoutExtension(artPath);
			OnResize += (s, e) => _update = true;
			Tune = Original.OriginalTunes.Event(artKey ?? _name);

			using Palette pal = BuildPalette();
			Palette = pal;
			if (artPath is not null)
				_rawRgba = PngFile.ReadRgba(artPath, out _rawW, out _rawH);
		}
	}
}
