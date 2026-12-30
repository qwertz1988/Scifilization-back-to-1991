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
	// Flies like an aircraft and fights like a ground unit: no terrain, walls or fortification
	// are stripped from its target (BaseUnit.Defence). It sets down on any land, where ground
	// units reach it (BaseUnit.Refusal); water without a deck at the end of the turn loses it.
	internal class AttackHelicopter : BaseUnitAir
	{
		internal const int AttacksPerTurn = 2;

		// Won this turn; a lost one leaves nobody to count it.
		internal int AttacksMade { get; set; }

		internal static bool Armoured(IUnit unit) => unit is Armor or MechInf or HoverTank;

		protected override bool Lands => !Tile.IsOcean;

		public override void NewTurn()
		{
			AttacksMade = 0;
			base.NewTurn();
		}

		// Slower than any aeroplane: in the open it can only catch another helicopter.
		protected override string[]? Refusal(ITile target)
		{
			if (AttacksMade >= AttacksPerTurn && target.Units.Any(u => u.Owner != Owner))
				return new[] { "Helicopters can attack", "only twice in a turn." };
			if (target.City is null && target.Units.All(u => u.Class == UnitClass.Air && u is not AttackHelicopter))
				return new[] { "Helicopters cannot", "attack aeroplanes." };
			return null;
		}

		internal bool MayAttack(ITile target) => Refusal(target) is null;

		private static readonly string[] _page1 =
		{
			"The ATTACK HELICOPTER hunts tanks.",
			"It flies over any ground and lands",
			"wherever there is land.",
			"",
			"Two attacks a turn; the moves left",
			"over may be used to fly on.",
			"",
			"At sea it must end the turn on a",
			"CARRIER, or it is lost.",
		};

		private static readonly string[] _page2 =
		{
			"Requires ROBOTICS.",
			"",
			"Half again as strong against ARMOR,",
			"MECH. INF. and HOVER TANKS. CITY",
			"WALLS stop it, unlike a BOMBER.",
			"",
			"FIGHTERS and DRONES are twice as",
			"strong against it, and a MOBILE SAM",
			"beats it. Landed in the open, any",
			"ground unit may attack it.",
			"It cannot take a city.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public AttackHelicopter() : base(8, 8, 3, 6)
		{
			Type = UnitType.AttackHelicopter;
			Name = "Attack Helicopter";
			RequiredTech = new Robotics();
			ObsoleteTech = null;
			SetIcon('A', 1, 1);
		}
	}
}
