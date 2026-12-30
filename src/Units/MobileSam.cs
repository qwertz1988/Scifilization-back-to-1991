// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System.Linq;
using CivOne.Advances;
using CivOne.Enums;
using CivOne.Tiles;

namespace CivOne.Units
{
	// Air defence that marches. Against aircraft it defends at a strength of its own
	// (BaseUnit.Defence); it attacks nothing else and takes no city (Refusal).
	internal class MobileSam : BaseUnitLand
	{
		// Defence points against aircraft: 80 to a Bomber's 96, where a Fighter has 32.
		internal const int AirDefense = 10;

		// Not LandAttack, which would march it against cities, nor Defense, which would count
		// it as somebody's garrison.
		public override UnitRole Role => UnitRole.AirAttack;

		protected override string[]? Refusal(ITile target) =>
			target.Units.Any(u => u.Owner != Owner) && target.Units.All(u => u.Class == UnitClass.Air)
				? null : new[] { "A Mobile SAM can only", "attack aircraft." };

		private static readonly string[] _page1 =
		{
			"A MOBILE SAM brings its missiles",
			"and its radar along with the army.",
			"",
			"It fights AIRCRAFT and nothing",
			"else: in the open it may attack",
			"BOMBERS, FIGHTERS and HELICOPTERS,",
			"which no other land unit can.",
		};

		private static readonly string[] _page2 =
		{
			"Requires ROCKETRY.",
			"",
			"Very strong in defence against",
			"anything that flies, and it shields",
			"the whole stack it stands in.",
			"",
			"Against ground units it is nearly",
			"helpless. Never leave it without",
			"an escort. It cannot take a city.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public MobileSam() : base(5, 6, 1, 2)
		{
			Type = UnitType.MobileSam;
			Name = "Mobile SAM";
			RequiredTech = new Rocketry();
			ObsoleteTech = null;
			SetIcon('D', 0, 1);
		}
	}
}
