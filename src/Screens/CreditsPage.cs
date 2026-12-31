// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Who made this game, from 1991 to this fork: the start menu's Credits. AUTHORS has the details.

using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;

namespace CivOne.Screens
{
	[Modal, OwnPalette, Expand]
	internal class CreditsPage : BaseScreen
	{
		// Oldest first. Each line of names must fit 312 pixels.
		internal static readonly (string Project, string When, string[] People)[] History =
		{
			("Civilization", "1991", new[] { "Sid Meier, Bruce Shelley and MicroProse" }),
			("CivOne", "2015-2020", new[] { "Stefan Wouters (SWY1985), Christoph Donges,", "Jake Brown, Jakob Mulvad Nielsen, Ilya Sosnovsky,", "uHappyLogic (Lukasz Kosiak), AlexFolland,", "Spiridonov Dmitry, axx" }),
			("CivOne, fire-eggs fork", "2019-2022", new[] { "Kevin Routley" }),
			("CivOneX", "since 2025", new[] { "Christian Wimmer (ChrisWiGit)" }),
			("Scifilization", "2026", new[] { "Michael Werneburg" }),
			("Scifilization - back to 1991", "December 2026", new[] { "qwertz1988" }),
		};

		private bool _drawn;

		protected override bool HasUpdate(uint gameTick)
		{
			if (_drawn) return false;
			_drawn = true;

			int left = (Width - 320) / 2, y = (Height - 200) / 2 + 20, row = 9;
			this.Clear(CassetteTheme.BG0)
				.FillRectangle(0, 0, Width, 14, CassetteTheme.BG3)
				.FillRectangle(0, 14, Width, 1, CassetteTheme.BORDER);
			this.DrawText("Credits", 0, CassetteTheme.PHOS_GLOW, Width / 2, 4, TextAlign.Center);
			foreach ((string project, string when, string[] people) in History)
			{
				this.DrawText(project, 0, CassetteTheme.PHOS_GLOW, left + 4, y);
				this.DrawText(when, 0, CassetteTheme.INK_LOW, left + 316, y, TextAlign.Right);
				foreach (string line in people) this.DrawText(line, 0, CassetteTheme.INK_HIGH, left + 8, y += row);
				y += row + 3;
			}
			this.DrawText("Press any key to continue", 0, CassetteTheme.INK_LOW, Width / 2, Height - 9, TextAlign.Center);
			return true;
		}

		public override bool KeyDown(KeyboardEventArgs args)
		{
			Destroy();
			return true;
		}

		public override bool MouseDown(ScreenEventArgs args)
		{
			Destroy();
			return true;
		}

		public CreditsPage() : base(MouseCursor.Pointer)
		{
			using Palette p = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) p.MergePalette(theme, 1, 17);
			Palette = p;
		}
	}
}
