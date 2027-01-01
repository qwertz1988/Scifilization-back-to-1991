// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The front page of 1991, laid out as in CivOneX's Newspaper (CC0, the CivOne contributors).

using System;
using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	internal partial class Newspaper
	{
		private string _title = "", _flash = "", _shout = "";
		private OriginalStage? _stage;
		private OriginalPicture? _ministers, _photo;

		private void OpenPress(City? city, bool showGovernment, string? picture)
		{
			if (!OriginalTheme.Active || OriginalArt.Fonts!.Length < 6) return;
			var dice = new Random();   // the screen's own dice; see ScreenDiceTests
			string place = city?.Name ?? Human.Cities.FirstOrDefault(c => c.HasBuilding<Buildings.Palace>())?.Name ?? Human.TribeName;
			_title = dice.Next(3) switch { 0 => $"The {place} Times", 1 => $"The {place} Tribune", _ => $"{place} Weekly" };
			_shout = dice.Next(2) == 0 ? "FLASH" : "EXTRA!";
			if (OriginalArt.Texts(OriginalFiles.KingTexts) is { } texts && texts.TryGetValue($"NEWS{(char)dice.Next('A', 'O')}", out string flash)) _flash = flash.Trim('^', ' ');

			if (picture is not null && (_photo = NewArt.Scene(picture)) is not null)
			{
				using Palette colours = Palette.Copy();
				_stage = OriginalStage.Open(colours, true, _photo);
				if (_stage is not null) Palette = colours;
				return;
			}
			if (!showGovernment) return;
			_ministers = OriginalPeople.Advisors(Human.Government, Human.HasAdvance<Advances.Invention>());
			using Palette palette = Palette.Copy();
			_stage = OriginalStage.Open(palette, true, _ministers);
			if (_stage is not null) Palette = palette;
		}

		private bool RenderOriginal()
		{
			if (_title.Length == 0 || !OriginalTheme.Active) return false;
			byte ink = OriginalPalette.Slot(5), paper = OriginalPalette.Slot(15);
			int x = (Width - 320) / 2, y = (Height - 200) / 2;
			void Text(int face, string text, int left, int top, TextAlign align = TextAlign.Left) => OriginalText.Draw(this, face, text, ink, x + left, y + top, align);

			this.FillRectangle(0, 0, Width, Height, CassetteTheme.BG0)
				.FillRectangle(x, y, 320, 200, paper)
				.DrawRectangle(x + 1, y + 1, 318, 34, ink)
				.FillRectangle(x, y + 97, 320, 1, ink);
			Text(2, _shout, 6, 3);
			Text(2, _shout, 314, 3, TextAlign.Right);
			if (OriginalText.Width(1, _flash) < 230) Text(1, _flash, 158, 3, TextAlign.Center);
			Text(4, ",-.", 8, 11);
			Text(4, ",-.", 268, 11);
			Text(OriginalText.Width(4, _title) < 235 ? 4 : 5, _title, 160, 11, TextAlign.Center);
			Text(0, _date, 8, 27);
			Text(0, "10 cents", 312, 27, TextAlign.Right);

			// Scifilization's news can be longer than the original's three short lines.
			int widest = _message.Length == 0 ? 0 : _message.Max(l => OriginalText.Width(3, l));
			bool large = _message.Length <= 3 && widest <= 296;
			int step = large ? 17 : Math.Min(10, 54 / Math.Max(1, _message.Length));
			for (int i = 0; i < _message.Length; i++) Text(large ? 3 : 0, _message[i], 16, 41 + i * step);

			using Picture hint = OriginalText.Panel("Press any key.");
			if (_stage is not null && _photo is not null)
			{
				using Bytemap photo = _stage.Cut(_photo, 8, 61, 304, 84);
				this.AddLayer(photo, x + 8, y + 101);
				this.AddLayer(hint, x + (320 - hint.Width) / 2, y + 199 - hint.Height);
				return true;
			}

			if (_stage is not null)
			{
				Text(5, "New Cabinet:", 160, 102, TextAlign.Center);
				string[] names = { "Defense Minister", "Domestic Advisor", "Foreign Minister", "Science Advisor" };
				for (int i = 0; i < 4; i++)
				{
					using Bytemap portrait = _stage.Cut(_ministers!, i * 40, 0, 40, 60);
					this.AddLayer(portrait, x + 20 + 80 * i, y + 118);
					Text(1, names[i], 40 + 80 * i, i % 2 == 0 ? 180 : 188, TextAlign.Center);
				}
				return true;
			}

			if (OriginalArt.Picture(OriginalArt.Units) is OriginalPicture sheet)
			{
				using Bytemap print = sheet.Slice(176, 128, 32, 16);
				for (int yy = 0; yy < 100; yy++)
				for (int xx = 0; xx < 320; xx++)
					if (yy < 16) Bitmap[x + xx, y + 100 + yy] = OriginalPalette.Slot(print[xx % 32, yy]);
			}
			this.AddLayer(hint, x + (320 - hint.Width) / 2, y + 140);
			return true;
		}
	}
}
