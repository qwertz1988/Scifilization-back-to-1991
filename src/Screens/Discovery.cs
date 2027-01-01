// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;
using System.Linq;
using CivOne.Advances;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	[Expand]
	internal class Discovery : BaseScreen
	{
		private const float FADE_STEP = 0.025f;

		private readonly IAdvance _advance;
		private readonly bool _modern;

		private float _fadeStep = 0.0f;

		private int OX => (Width - 320) / 2;
		private int OY => (Height - 200) / 2;

		private Colour FadeColour(Colour colour1, Colour colour2)
		{
			int r = (int)(((float)colour1.R * (1.0F - _fadeStep)) + ((float)colour2.R * _fadeStep));
			int g = (int)(((float)colour1.G * (1.0F - _fadeStep)) + ((float)colour2.G * _fadeStep));
			int b = (int)(((float)colour1.B * (1.0F - _fadeStep)) + ((float)colour2.B * _fadeStep));
			return new Colour(r, g, b);
		}

		private void FadeColours()
		{
			Palette palette = Palette;
			for (int i = 86; i < 256; i++)
				palette[i] = FadeColour(OriginalColours[i], _advance.OriginalColours[i]);
			this.SetPalette(palette);
		}

		// Whether there is a picture of the scholars, or only the Civilopedia's page.
		internal static bool HasOriginal => OriginalTheme.Active &&
			OriginalArt.Picture(OriginalFiles.Scholars) is not null && OriginalArt.Picture(OriginalFiles.Scientists) is not null;

		private readonly Picture? _scene;

		// As in 1991: the drawing is there from the start, in the white of the board, and its
		// colours come out of it in three seconds (TransformPalette(30), 300 steps of a hundredth).
		internal const int AppearMilliseconds = 3000;
		internal static Func<long> Clock = () => System.Diagnostics.Stopwatch.GetTimestamp() * 1000 / System.Diagnostics.Stopwatch.Frequency;
		private readonly (byte Slot, Colour Colour)[] _drawn = [];
		private readonly Colour _board;
		private long? _appearing;
		private bool _complete = true;

		private void Appear()
		{
			_appearing ??= Clock();
			_fadeStep = Math.Min(1.0F, (Clock() - _appearing.Value) / (float)AppearMilliseconds);
			if (_complete) _fadeStep = 1.0F;
			_complete = _fadeStep >= 1.0F;
			using Palette palette = Palette.Copy();
			foreach ((byte slot, Colour colour) in _drawn) palette[slot] = _complete ? colour : FadeColour(_board, colour);
			Palette = palette;
		}

		// The first key or click brings the whole drawing, the next one closes.
		private bool Finish()
		{
			if (_scene is null || _complete) return false;
			_complete = true;
			return true;
		}

		protected override bool HasUpdate(uint gameTick)
		{
			if (_scene is not null)
			{
				if (!_complete || _fadeStep < 1.0F) Appear();
				this.FillRectangle(0, 0, Width, Height, OriginalPalette.Slot(5)).AddLayer(_scene, OX, OY);
				return true;
			}
			if (_fadeStep < 1.0F)
			{
				_fadeStep += FADE_STEP;
				if (_fadeStep >= 1.0F)
				{
					_fadeStep = 1.0F;
				}
				FadeColours();
			}
			return true;
		}

		public override bool KeyDown(KeyboardEventArgs args)
		{
			if (Finish()) return true;
			if (_fadeStep >= 1.0F)
				Destroy();
			return true;
		}

		public override bool MouseDown(ScreenEventArgs args)
		{
			if (Finish()) return true;
			if (_fadeStep >= 1.0F)
				Destroy();
			return true;
		}

		public Discovery(IAdvance advance)
		{
			_advance = advance;
			Tune = OriginalTunes.Short(Human);
			_modern = Human.HasAdvance<Electricity>() && advance.Not<Electricity>();
			string scientistName = Human.HasAdvance<Invention>() && (advance.Not<Invention>()) ? "scientists" : "scholars";

			OriginalPicture? room = OriginalArt.Picture(_modern ? OriginalFiles.Scientists : OriginalFiles.Scholars);
			using Palette palette = Common.DefaultPalette;
			OriginalPedia.Illustration? picture = OriginalPedia.Picture(advance);
			OriginalPicture? board = picture is null ? null : OriginalPicture.Of(picture);
			if (board is not null && OriginalStage.OpenApart(palette, room, board) is (OriginalStage stage, OriginalStage drawn))
			{
				Palette = palette;
				_drawn = drawn.Places.Select(slot => (slot, palette[slot])).ToArray();
				_board = room!.Colours[86];
				_complete = !Game.Started || !Game.Animations;
				_fadeStep = _complete ? 1.0F : 0.0F;
				_scene = new Picture(stage.Whole(room!), palette);
				// Dark on the bright wall, white over the blue sky.
				string[] lines = { $"{Human.TribeName} {scientistName}", "discover the secret", $"of {advance.Name}!" };
				for (int i = 0; i < lines.Length; i++)
					if (_modern) OriginalText.Draw(_scene, 0, lines[i], OriginalPalette.Slot(5), 100, 28 + 8 * i);
					else OriginalText.Shadowed(_scene, 5, lines[i], 101, 6 + 15 * i, TextAlign.Left);
				(int left, int top, int width, int height) = _modern ? (80, 53, 182, 66) : (119, 61, 125, 68);
				using Bytemap drawing = drawn.Cut(board, 0, 0, board.Width, board.Height, 0);
				_scene.AddLayer(drawing, left + (width - board.Width) / 2, top + (height - board.Height) / 2);
				return;
			}

			// A blank stand-in, as it always was without the DOS files (gone Nov 2026).
			Picture background = new Picture(320, 200, Common.GetPalette256);
			background.FillRectangle(0, 0, 320, 200, 1);

			Palette = background.Palette;
			this.Clear(32)
				.AddLayer(background, OX, OY);

			string[] text = new string[]
			{
				$"{Human.TribeName} {scientistName}",
				"discover the secret",
				$"of {advance.Name}!"
			};

			for (int i = 0; i < text.Length; i++)
			{
				if (_modern)
				{
					this.DrawText(text[i], 0, 3, OX + 101, OY + 30 + (8 * i));
				}
				else
				{
					this.DrawText(text[i], 5, 32, OX + 101, OY + 7 + (15 * i))
						.DrawText(text[i], 5, 15, OX + 101, OY + 6 + (15 * i));
				}
			}

			this.AddLayer(advance.Icon, OX + 119, OY + (_modern ? 53 : 61));
		}
	}
}
