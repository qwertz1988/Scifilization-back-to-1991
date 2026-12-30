// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The best defender fights for a city or a fortress, so it is the one that dies when it
// loses. The game rolled against the best defender but removed the first unit of the tile:
// here a fortified Catapult died for the Phalanx that had lost.

using System.Linq;
using CivOne;
using CivOne.Enums;
using CivOne.Units;

namespace CivOne.Tests
{
	public class BattleCasualtyTests
	{
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheDefenderThatLostIsTheOneThatDies(bool city)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			Player[] rivals = g.Players.Where(p => p is not null && p != g.HumanPlayer && g.PlayerNumber(p) != 0).ToArray();
			(Player us, Player them) = (rivals[0], rivals[1]);
			for (int y = 23; y <= 27; y++)
			for (int x = 38; x <= 43; x++)
				Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			us.DeclareWar(them);
			if (city) g.AddCity(them, 0, 41, 25)!.Size = 5; else Map.Instance[41, 25].Fortress = true;
			byte owner = g.PlayerNumber(them);
			IUnit catapult = g.CreateUnit(UnitType.Catapult, 41, 25, owner)!, phalanx = g.CreateUnit(UnitType.Phalanx, 41, 25, owner)!;
			catapult.Fortify = true;

			bool won = false;
			for (int i = 0; i < 40 && !won; i++)
			{
				var attacker = (BaseUnit)g.CreateUnit(UnitType.HoverTank, 40, 25, g.PlayerNumber(us))!;
				attacker.MovesLeft = attacker.Move;
				Assert.True(catapult == Map.Instance[41, 25].Units.First());
				Assert.True(phalanx == attacker.Defender(Map.Instance[41, 25]));
				Sim.ClearTasks();
				attacker.MoveTo(1, 0);
				Sim.Settle();
				won = !g.GetUnits().Contains(phalanx) || !g.GetUnits().Contains(catapult);
				if (g.GetUnits().Contains(attacker)) g.DisbandUnit(attacker);
			}

			Assert.True(won, "no attack was won");
			// Plain checks: xUnit runs out of stack when it prints a unit.
			Assert.True(g.GetUnits().Contains(catapult), "the Catapult died, which had not fought");
			Assert.False(g.GetUnits().Contains(phalanx), "the Phalanx lost and is still there");
		}
	}
}
