// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using CivOne.Advances;
using CivOne.Enums;
using CivOne.Tiles;

namespace CivOne.Units
{
	// A Bomber (the same raids and the same way home) that radar does not see: no SAM meets it on
	// its own terms (BaseUnit.Defence), and in the air others see it only from the next square.
	internal class StealthBomber : Bomber
	{
		private static readonly string[] _page1 =
		{
			"The STEALTH BOMBER is a flying",
			"wing that radar does not see.",
			"",
			"In the open, others see it only",
			"from the NEXT SQUARE.",
			"",
			"SAM BATTERIES do not triple the",
			"defence against it, and a MOBILE",
			"SAM fights it like any other unit.",
			"",
			"It flies the raids of a BOMBER, 12",
			"squares a turn with fuel for TWO",
			"turns, at twice the price.",
		};

		private static readonly string[] _page2 =
		{
			"Requires SUPERCONDUCTOR.",
			"Needs OIL: +50% shields without.",
			"",
			"Beaten, it is shot down in 1 case",
			"of 10, and in 4 of 10 where there",
			"is air defence. Otherwise it flies",
			"home.",
			"",
			"It cannot take a city: send ARMOR",
			"behind it.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		internal override int LossChanceOver(ITile tile) => base.LossChanceOver(tile) / 2;

		internal static bool HiddenFrom(IUnit unit, Player? viewer)
		{
			if (viewer is null || unit is not StealthBomber || Game.PlayerNumber(viewer) == unit.Owner || Settings.RevealWorld) return false;
			if (unit.Tile?.City is not null) return false;
			byte own = Game.PlayerNumber(viewer);
			foreach (ITile tile in Map.QueryMapPart(unit.X - 1, unit.Y - 1, 3, 3))
			{
				if (tile is null) continue;
				if (tile.City?.Owner == own) return false;
				foreach (IUnit u in tile.Units) if (u.Owner == own) return false;
			}
			return true;
		}

		public StealthBomber() : base(24, 16, 2, 12)
		{
			Type = UnitType.StealthBomber;
			Name = "Stealth Bomber";
			RequiredTech = new SuperConductor();
			ObsoleteTech = null;
			SetIcon('A', 1, 2);
		}
	}
}
