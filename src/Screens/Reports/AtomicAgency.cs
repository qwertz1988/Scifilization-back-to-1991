// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;

namespace CivOne.Screens.Reports
{
	// What the inspectors count, for everybody to read: the missiles of every nation, and how many
	// would come back if we struck it first. Where the submarines are, they do not say.
	internal class AtomicAgency : BaseReport
	{
		private const int Top = 34;

		protected override Advisor? Minister => Advisor.Foreign;

		internal static (Player Nation, int Silos, int AtSea, int Answer)[] Count() => Game.Players
			.Where(p => p is not null && Game.IsNation(p))
			.Select(p =>
			{
				int all = Game.Missiles(p).Count(), atSea = Game.Missiles(p).Count(Game.AtSea);
				return (p, all - atSea, atSea, p == Human ? 0 : Game.ExpectedRevenge(Human, p));
			})
			.OrderByDescending(r => r.Item2 + r.Item3).ThenBy(r => Game.PlayerNumber(r.p)).ToArray();

		public AtomicAgency() : base("ATOMIC AGENCY", 1)
		{
			int fh = Resources.GetFontHeight(0), y = Top;
			int name = OX + 20, silos = OX + 152, sea = OX + 196, total = OX + 240, answer = OX + 300;
			void Line(int at, byte ink, string a, string b, string c, string d, string e)
			{
				this.DrawText(a, 0, ink, name, at)
					.DrawText(b, 0, ink, silos, at, TextAlign.Right).DrawText(c, 0, ink, sea, at, TextAlign.Right)
					.DrawText(d, 0, ink, total, at, TextAlign.Right).DrawText(e, 0, ink, answer, at, TextAlign.Right);
			}

			Line(y, CassetteTheme.INK_LOW, "NATION", "IN CITY", "AT SEA", "TOTAL", "ANSWER");
			y += fh + 2;
			this.FillRectangle(name, y, answer - name, 1, CassetteTheme.BORDER);
			y += 3;
			foreach (var row in Count())
			{
				bool us = row.Nation == Human;
				this.FillRectangle(OX + 8, y, 7, fh - 2, Common.ColourLight[Game.PlayerNumber(row.Nation)]);
				Line(y, us ? CassetteTheme.PHOS : CassetteTheme.INK_HIGH, row.Nation.TribeNamePlural, $"{row.Silos}", $"{row.AtSea}", $"{row.Silos + row.AtSea}", us ? "-" : $"{row.Answer}");
				y += fh + 1;
			}
			y += 4;
			foreach (string text in new[] { "ANSWER: the missiles that nation and its allies", "would fire back if we struck it first." })
			{
				this.DrawText(text, 0, CassetteTheme.INK_MID, name, y);
				y += fh;
			}
			foreach (Player p in Game.Players.Where(p => p is not null && p != Human && Game.Owed(Human, p) > 0))
			{
				this.DrawText($"We may fire {Game.Owed(Human, p)} at the {p.TribeNamePlural} without blame.", 0, CassetteTheme.ALERT, name, y += 2);
				y += fh;
			}
		}
	}
}
