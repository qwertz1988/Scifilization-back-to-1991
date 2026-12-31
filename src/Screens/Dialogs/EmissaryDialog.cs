// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Tasks;
using CivOne.UserInterface;

namespace CivOne.Screens.Dialogs
{
	// The Foreign Minister announces a rival's emissary, and the player receives them or not.
	internal class EmissaryDialog : BaseDialog
	{
		private const int BoxWidth = 204, BoxHeight = 62, TextLeft = 46;
		private static int BoxLeft => (RuntimeHandler.Runtime.CanvasWidth - BoxWidth) / 2;
		private static int BoxTop => (RuntimeHandler.Runtime.CanvasHeight - BoxHeight) / 2;

		private readonly Player _them;
		private readonly List<AIDemand>? _demands;

		private void Receive(object sender, EventArgs args)
		{
			GameTask.Insert(Show.MeetKing(_them, aiInitiated: true, demands: _demands));
			Cancel();
		}

		private void Refuse(object sender, EventArgs args) => Cancel();

		// Only an answer closes it.
		public override bool KeyDown(KeyboardEventArgs args) => true;
		public override bool MouseDown(ScreenEventArgs args) => true;

		protected override void FirstUpdate()
		{
			var menu = new Menu(Palette)
			{
				X = BoxLeft + TextLeft - 3,
				Y = BoxTop + 41,
				MenuWidth = BoxWidth - TextLeft - 2,
				ActiveColour = CassetteTheme.PHOS_FAINT,
				TextColour = CassetteTheme.INK_HIGH,
				DisabledColour = CassetteTheme.INK_LOW,
				FontId = 0
			};
			menu.Items.Add("Yes, show them in").OnSelect(Receive);
			menu.Items.Add("No, send them away").OnSelect(Refuse);
			AddMenu(menu);
		}

		internal EmissaryDialog(Player them, List<AIDemand>? demands) : base(BoxLeft, BoxTop, BoxWidth, BoxHeight)
		{
			_them = them;
			_demands = demands;

			using Palette palette = Palette.Copy();
			using Bytemap? portrait = Original.OriginalPeople.Advisor(palette, Advisor.Foreign);
			if (portrait is not null)
			{
				Palette = palette;
				DialogBox.AddLayer(portrait, 2, 2);
			}
			else if (Free.Instance.AdvisorBadge("foreign") is Bytemap badge) DialogBox.AddLayer(badge, 8, 4);

			DialogBox.DrawText("Foreign Minister:", 0, 15, TextLeft, 4);
			DialogBox.FillRectangle(TextLeft, 11, Resources.GetTextSize(0, "Foreign Minister:").Width + 1, 1, 11);
			DialogBox.DrawText("An emissary of the", 0, 15, TextLeft, 13);
			DialogBox.DrawText($"{them.TribeNamePlural} asks to speak", 0, 15, TextLeft, 21);
			DialogBox.DrawText("with you. Receive them?", 0, 15, TextLeft, 29);
		}
	}
}
