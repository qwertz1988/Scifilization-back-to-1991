// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using CivOne.Graphics;
using CivOne.UserInterface;

namespace CivOne.Screens.Dialogs
{
	// The warning of 1991 before an attack on a treaty partner.
	internal class BreakTreaty : BaseDialog
	{
		private readonly Player _partner;

		private void Keep(object sender, EventArgs args) => Cancel();

		private void Break(object sender, EventArgs args)
		{
			Human.BreakTreaty(_partner);
			Cancel();
		}

		protected override void FirstUpdate()
		{
			Menu menu = new Menu(Palette)
			{
				X = 72,
				Y = 62 + 8 + (2 * Resources.GetFontHeight(0)) + 6,
				MenuWidth = 184,
				ActiveColour = CassetteTheme.PHOS_FAINT,
				TextColour = CassetteTheme.INK_HIGH,
				DisabledColour = CassetteTheme.INK_LOW,
				FontId = 0
			};
			menu.Items.Add("Keep the peace").OnSelect(Keep);
			menu.Items.Add("Break the treaty: WAR!").OnSelect(Break);
			AddMenu(menu);
		}

		internal BreakTreaty(Player partner) : base(64, 62, 200, 54)
		{
			_partner = partner;
			DialogBox.DrawText($"Our treaty with the {partner.TribeNamePlural}", 0, 15, 8, 6);
			DialogBox.DrawText($"holds for {Human.PeaceTreatyTurns(partner)} more turns.", 0, 15, 8, 6 + Resources.GetFontHeight(0));
		}
	}
}
