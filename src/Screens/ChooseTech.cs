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
using CivOne.Screens.Dialogs;
using CivOne.UserInterface;

namespace CivOne.Screens
{
	// The Science Advisor asks, as in 1991. The layout is CivOne's of 2015 (Stefan Wouters).
	internal class ChooseTech : BaseDialog
	{
		private const int BoxWidth = 204, TextLeft = 46, MenuTop = 38;

		private readonly IAdvance[] _availableAdvances;

		private static IAdvance[] Choice() => Human.AvailableResearch.Take(8).ToArray();
		private static int RowHeight => Resources.GetFontHeight(0);
		private static int BoxHeight => Math.Max(Original.OriginalPeople.AdvisorHeight + 2, MenuTop + Choice().Length * RowHeight + 12);
		private static int BoxLeft => (RuntimeHandler.Runtime.CanvasWidth - BoxWidth) / 2;
		private static int BoxTop => (RuntimeHandler.Runtime.CanvasHeight - BoxHeight) / 2;

		private void AdvanceChoice(object sender, MenuItemEventArgs<IAdvance> args)
		{
			Human.CurrentResearch = args.Value;
			Destroy();
		}

		private void AdvanceContext(object sender, MenuItemEventArgs<IAdvance> args) => Common.AddScreen(new Civilopedia(args.Value));

		// Only a choice closes it.
		public override bool KeyDown(KeyboardEventArgs args) => true;
		public override bool MouseDown(ScreenEventArgs args) => true;

		protected override void FirstUpdate()
		{
			var menu = new Menu<IAdvance>("ChooseTech", Palette)
			{
				X = BoxLeft + TextLeft - 3,
				Y = BoxTop + MenuTop - 1,
				MenuWidth = BoxWidth - TextLeft - 2,
				ActiveColour = CassetteTheme.PHOS_FAINT,
				TextColour = CassetteTheme.INK_HIGH,
				DisabledColour = CassetteTheme.INK_LOW,
				FontId = 0
			};
			foreach (IAdvance advance in _availableAdvances)
				menu.Items.Add(advance.Name, advance).OnSelect(AdvanceChoice).OnContext(AdvanceContext).OnHelp(AdvanceContext);
			AddMenu(menu);
		}

		public ChooseTech() : base(BoxLeft, BoxTop, BoxWidth, BoxHeight)
		{
			_availableAdvances = Choice();

			using Palette palette = Palette.Copy();
			using Bytemap? portrait = Original.OriginalPeople.Advisor(palette, Advisor.Science);
			if (portrait is not null)
			{
				Palette = palette;
				DialogBox.AddLayer(portrait, 2, 2);
			}
			else if (Free.Instance.AdvisorBadge("science") is Bytemap badge) DialogBox.AddLayer(badge, 8, 4);

			DialogBox.DrawText("Science Advisor:", 0, 15, TextLeft, 4);
			DialogBox.FillRectangle(TextLeft, 11, Resources.GetTextSize(0, "Science Advisor:").Width + 1, 1, 11);
			DialogBox.DrawText("Which discovery should our", 0, 15, TextLeft, 13);
			DialogBox.DrawText("wise men be pursuing, Sire?", 0, 15, TextLeft, 21);
			DialogBox.DrawText("Pick one...", 0, 15, TextLeft, 29);
			DialogBox.DrawText("Right-click for help", 0, CassetteTheme.INK_LOW, BoxWidth - 3, BoxHeight - 8, TextAlign.Right);
		}
	}
}
