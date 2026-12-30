// CivOne tests
//
// Submarines carry nuclear missiles, up to 16 and nothing else (the user, Dec 2026). A cruise
// missile rests on any ship, as before, and stays behind when that ship sails.

using System.Linq;
using CivOne.Enums;
using CivOne.Units;

namespace CivOne.Tests
{
	public class SubmarineMissileTests : System.IDisposable
	{
		private readonly bool _auto;
		public SubmarineMissileTests() { Sim.EnsureRuntime(); _auto = Settings.Instance.Autopilot; }
		public void Dispose() => Settings.Instance.Autopilot = _auto;

		private static Game AnOpenSea()
		{
			Sim.NewGame(width: 80, height: 50);
			Settings.Instance.Autopilot = false;
			for (int y = 15; y <= 35; y++)
			for (int x = 15; x <= 45; x++)
				Map.Instance.ChangeTileType(x, y, Terrain.Ocean);
			Map.Instance.RecalculateContinentsIfDirty();
			Map.Instance.RecalculateWaterBodies();
			Sim.ClearTasks();
			return Game.Instance;
		}

		private static IUnit Make(Game g, UnitType type) => g.CreateUnit(type, 30, 25, g.PlayerNumber(g.HumanPlayer), false)!;

		// A turn begins with an empty tank: what is not at a base is lost.
		private static bool Survives(Game g, IUnit unit)
		{
			((BaseUnitAir)unit).FuelLeft = 0;
			unit.MovesLeft = 0;
			unit.NewTurn();
			return g.GetUnits().Contains(unit);
		}

		[Theory]
		[InlineData(UnitType.Nuclear, true)]
		[InlineData(UnitType.CruiseMissile, true)]   // CruiseMissile.NewTurn, on any ship
		[InlineData(UnitType.ReaperDrone, false)]
		[InlineData(UnitType.Fighter, false)]
		[InlineData(UnitType.Bomber, false)]
		public void OnlyMissilesRestOnASubmarine(UnitType type, bool rests)
		{
			Game g = AnOpenSea();
			Make(g, UnitType.Submarine);
			Assert.Equal(rests, Survives(g, Make(g, type)));
		}

		[Fact]
		public void TheSeventeenthMissileFindsNoTube()
		{
			Game g = AnOpenSea();
			Make(g, UnitType.Submarine);
			IUnit[] nukes = Enumerable.Range(0, 17).Select(_ => Make(g, UnitType.Nuclear)).ToArray();
			Assert.Equal(16, nukes.Count(Submarine.Holds));
			Make(g, UnitType.Submarine);
			Assert.Equal(17, nukes.Count(Submarine.Holds));
		}

		[Fact]
		public void SixteenMissilesSailWithIt()
		{
			Game g = AnOpenSea();
			IUnit boat = Make(g, UnitType.Submarine), drone = Make(g, UnitType.ReaperDrone), cruise = Make(g, UnitType.CruiseMissile);
			IUnit[] missiles = Enumerable.Range(0, 18).Select(i => Make(g, UnitType.Nuclear)).ToArray();
			Assert.True(boat.MoveTo(1, 0));
			Sim.Settle();
			Assert.Equal(31, boat.X);
			Assert.Equal(16, missiles.Count(m => m.X == 31));
			Assert.Equal((30, 30), (drone.X, cruise.X));
		}

		[Fact]
		public void OutOfAPortOnlySleepingMissilesSail()
		{
			Game g = AnOpenSea();
			Map.Instance.ChangeTileType(30, 25, Terrain.Grassland1);
			Map.Instance.RecalculateContinentsIfDirty();
			Assert.NotNull(g.AddCity(g.HumanPlayer, 0, 30, 25));
			IUnit boat = Make(g, UnitType.Submarine), awake = Make(g, UnitType.Nuclear), asleep = Make(g, UnitType.Nuclear);
			asleep.Sentry = true;
			Assert.True(boat.MoveTo(1, 0));
			Sim.Settle();
			Assert.Equal((31, 31, 30), (boat.X, asleep.X, awake.X));
			Assert.True(Survives(g, asleep));
		}
	}
}
