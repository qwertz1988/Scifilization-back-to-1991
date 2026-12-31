// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System.Linq;
using CivOne.Enums;

namespace CivOne.Buildings
{
	// The shield of 1991 against nuclear weapons, for one city and what stands beside it.
	internal class SdiDefense : BaseBuilding
	{
		private static readonly string[] _page1 =
		{
			"SDI DEFENSE watches the sky over",
			"one city with lasers and radar.",
			"",
			"A NUCLEAR strike on the city, or on",
			"any square beside it, is shot down",
			"before it goes off.",
		};

		private static readonly string[] _page2 =
		{
			"Requires SUPERCONDUCTOR.",
			"",
			"It guards against nothing else: a",
			"SAM BATTERY is the answer to",
			"aircraft.",
			"",
			"The FUSION CORE does the same for",
			"every city of the empire that holds",
			"it.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		// The city whose shield covers this square against that attacker.
		internal static City? Over(int x, int y, byte attacker) => Game.GetCities().FirstOrDefault(c => c.Owner != attacker
			&& c.Size > 0 && Common.DistanceToTile(c.X, c.Y, x, y) <= 1 && c.HasBuilding<SdiDefense>());

		public SdiDefense() : base(20, 4)
		{
			Name = "SDI Defense";
			RequiredTech = new Advances.SuperConductor();
			SetIcon(3, 3, false);
			SetSmallIcon(3, 1);
			Type = Building.SdiDefense;
		}
	}
}
