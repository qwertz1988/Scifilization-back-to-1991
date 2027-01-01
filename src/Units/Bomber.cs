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
	internal class Bomber : BaseUnitAir
	{
		private static readonly string[] _page1 =
		{
			"The BOMBER strikes ground and sea",
			"targets with heavy ordnance, far",
			"beyond your borders.",
			"",
			"Sent against a city, it flies a",
			"year of raids: it fights the",
			"defenders one by one, and each it",
			"beats takes a building and a",
			"citizen with it. WONDERS survive.",
			"It stops when it is beaten or the",
			"city is empty. Then it lands on",
			"the CARRIER it flew from, or at",
			"its HOME CITY (change it with H",
			"in any city).",
			"",
			"It carries fuel for TWO turns",
			"before it must land.",
		};

		private static readonly string[] _page2 =
		{
			"Requires ADVANCED FLIGHT.",
			"Needs OIL: +50% shields without.",
			"",
			"It cannot take a city. Beaten, it",
			"is shot down in 1 case of 5, and",
			"in 4 of 5 where a SAM BATTERY, a",
			"MOBILE SAM or a FIGHTER stands.",
			"",
			"A SAM BATTERY triples the city's",
			"defence. Only aircraft and the",
			"MOBILE SAM can attack a bomber in",
			"the open.",
			"",
			"Striking a unit in the open, it",
			"stays where it is. Caught far from",
			"any city or CARRIER at the end of",
			"its second turn, it is lost with",
			"its crew.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		// A heavy bomber attacks over the wall, not through it.
		public override bool IgnoresCityWalls => true;

		// Beaten is not shot down: without air defence most of them come home (the user, Jan 2027).
		// In a game of 1991 a beaten bomber is lost.
		internal const int LossChance = 20, LossChanceAirDefence = 80;

		internal static bool AirDefence(ITile tile) => tile.City?.HasBuilding<Buildings.SamBattery>() == true
			|| tile.Units.Any(u => u is MobileSam or Fighter);

		internal virtual int LossChanceOver(ITile tile) => Game.OriginalTree ? 100 : AirDefence(tile) ? LossChanceAirDefence : LossChance;

		protected Bomber(byte price, byte attack, byte defense, byte move) : base(price, attack, defense, move)
		{
			TotalFuel *= 2;
			FuelLeft = TotalFuel;
		}

		public Bomber() : this(12, 12, 1, 8)
		{
			Type = UnitType.Bomber;
			Name = "Bomber";
			RequiredTech = new AdvancedFlight();
			ObsoleteTech = null;
			SetIcon('A', 1, 2);
		}
	}
}