// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System.Drawing;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	// The landscapes of 1991 beside the questions: one row of the sheet for each question that
	// the original asked, one column for each answer.
	internal partial class CustomizeWorld
	{
		private OriginalStage? _stage;
		private OriginalPicture? _sheet;

		private void OpenStage()
		{
			_sheet = OriginalArt.Picture(OriginalFiles.Landscapes);
			using Palette palette = Palette.Copy();
			_stage = OriginalStage.Open(palette, true, _sheet);
			if (_stage is not null) Palette = palette;
		}

		private bool DrawOriginal()
		{
			if (_stage is null) return false;
			int left = (Width - 320) / 2, top = (Height - 200) / 2;
			byte black = OriginalPalette.Slot(5), white = OriginalPalette.Slot(15);
			this.FillRectangle(0, 0, Width, Height, OriginalPalette.Slot(3));

			// The chosen landscapes, and the one that is being chosen.
			for (int row = 0; row < 4; row++)
			{
				if (row + 1 > _step) break;
				int column = row + 1 == _step ? _cursor : _confirmed[row + 1];
				using Bytemap picture = _stage.Cut(_sheet!, 3 + column * 56, 2 + row * 49, 53, 47);
				this.AddLayer(picture, left + 12 + row % 2 * 58, top + 50 + row / 2 * 52);
			}

			(string question, string[] options) = Steps[_step];
			OriginalText.Shadowed(this, 5, "Customize World", left + 160, top + 12);

			int x = left + 140, y = top + 50, width = 168, line = Resources.GetFontHeight(0) + 3;
			int height = 26 + options.Length * line;
			this.FillRectangle(x, y, width, height, CassetteTheme.BG1);
			OriginalTheme.ToGreyPanel(Bitmap, x, y, width, height);
			this.DrawRectangle(x, y, width, height, black)
				.DrawRectangle3D(x + 1, y + 1, width - 2, height - 2, white, OriginalPalette.Slot(8));
			this.DrawText(question.Substring(0, 1) + question.Substring(1).ToLower() + "...", 0, white, x + 8, y + 7);
			_optionRects = new Rectangle[options.Length];
			for (int i = 0; i < options.Length; i++)
			{
				var row = new Rectangle(x + 4, y + 19 + i * line, width - 8, line);
				if (i == _cursor) this.FillRectangle(row.X, row.Y, row.Width, row.Height, OriginalPalette.Slot(11));
				this.DrawText(options[i], 0, black, row.X + 8, row.Y + 2);
				_optionRects[i] = row;
			}
			for (int s = 0; s < _step; s++)
				this.DrawText($"{Steps[s].Question.Substring(0, 1)}{Steps[s].Question.Substring(1).ToLower()}: {Steps[s].Options[_confirmed[s]]}",
					0, white, x + 4, y + height + 6 + s * line);
			return true;
		}
	}
}
