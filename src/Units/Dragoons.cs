// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using CivOne.Advances;
using CivOne.Enums;

namespace CivOne.Units
{
	internal class Dragoons : BaseUnitLand
	{
		public override UnitType? UpgradesTo => UnitType.Armor;

		private static readonly string[] _page1 =
		{
			"DRAGOONS ride to battle with a",
			"carbine and a sabre.",
			"",
			"Fast enough to raid, and strong",
			"enough to break MUSKETEERS caught",
			"outside their walls.",
		};

		private static readonly string[] _page2 =
		{
			"Requires GUNPOWDER.",
			"Made obsolete by THE AUTOMOBILE.",
			"",
			"CITY WALLS stop them: bring a",
			"CANNON for those. PIKEMEN and",
			"RIFLEMEN hold them too.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public Dragoons() : base(5, 5, 2, 2)
		{
			Type = UnitType.Dragoons;
			Name = "Dragoons";
			RequiredTech = new Gunpowder();
			ObsoleteTech = new Automobile();
			SetIcon('C', 1, 1);
		}
	}
}
