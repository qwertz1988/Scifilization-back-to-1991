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
	// The answer to riders: BaseUnit.Defence gives them half again against a mounted attacker.
	internal class Pikemen : BaseUnitLand
	{
		public override UnitType? UpgradesTo => UnitType.Musketeers;

		internal static bool Mounted(IUnit unit) => unit is Cavalry or Chariot or Knights or Dragoons;

		private static readonly string[] _page1 =
		{
			"PIKEMEN stand in close order",
			"behind a hedge of long spears that",
			"no horse will charge.",
		};

		private static readonly string[] _page2 =
		{
			"Requires FEUDALISM.",
			"Made obsolete by GUNPOWDER.",
			"",
			"Half again as strong in defence",
			"against CAVALRY, CHARIOTS, KNIGHTS",
			"and DRAGOONS. Against anything on",
			"foot they are a PHALANX, but need",
			"no copper.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public Pikemen() : base(2, 1, 2, 1)
		{
			Type = UnitType.Pikemen;
			Name = "Pikemen";
			RequiredTech = new Feudalism();
			ObsoleteTech = new Gunpowder();
			SetIcon('E', 0, 0);
		}
	}
}
