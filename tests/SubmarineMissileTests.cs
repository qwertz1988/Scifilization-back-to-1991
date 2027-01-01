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

		// ── computer players ─────────────────────────────────────────────────

		// Theirs at (20,25) and the enemy's at (60,25), forty tiles of open sea between them.
		private static (Game g, Player p, City port, City target) ARivalAcrossTheSea()
		{
			Sim.NewGame(width: 80, height: 50);
			Settings.Instance.Autopilot = false;
			Game g = Game.Instance;
			for (int y = 5; y <= 45; y++)
			for (int x = 12; x <= 68; x++)
				Map.Instance.ChangeTileType(x, y, Terrain.Ocean);
			Map.Instance.ChangeTileType(20, 25, Terrain.Grassland1);
			Map.Instance.ChangeTileType(60, 25, Terrain.Grassland1);
			Map.Instance.RecalculateContinentsIfDirty();
			Map.Instance.RecalculateWaterBodies();
			Player[] ps = g.Players.Where(p => g.PlayerNumber(p) != 0 && p != g.HumanPlayer).ToArray();
			City port = g.AddCity(ps[0], 0, 20, 25)!, target = g.AddCity(ps[1], 1, 60, 25)!;
			port.Size = target.Size = 6;
			ps[0].Explore(40, 25, range: 30);
			ps[0].DeclareWar(ps[1]);
			Sim.ClearTasks();
			return (g, ps[0], port, target);
		}

		private static void OneTurn(Player p, params IUnit[] units)
		{
			foreach (IUnit u in units)
			{
				u.NewTurn();
				for (int i = 0; i < 40 && Game.Instance.GetUnits().Contains(u) && u.MovesLeft > 0; i++) { AI.Instance(p).Move(u); Sim.Settle(); }
			}
		}

		[Fact]
		public void AComputerPlayerTakesItsWarheadWithinReachAndKeepsItThere()
		{
			(Game g, Player p, City port, City target) = ARivalAcrossTheSea();
			byte own = g.PlayerNumber(p);
			var boat = (Submarine)g.CreateUnit(UnitType.Submarine, port.X, port.Y, own)!;
			IUnit nuke = g.CreateUnit(UnitType.Nuclear, port.X, port.Y, own)!;
			for (int turn = 0; turn < 25 && Common.DistanceToTile(boat.X, boat.Y, target.X, target.Y) > AI.LaunchRange; turn++) OneTurn(p, boat);
			Assert.InRange(Common.DistanceToTile(boat.X, boat.Y, target.X, target.Y), 1, AI.LaunchRange);
			Assert.Equal((boat.X, boat.Y), (nuke.X, nuke.Y));

			(int x, int y) = (boat.X, boat.Y);
			OneTurn(p, boat);
			Assert.Equal((x, y), (boat.X, boat.Y));   // on station
			Assert.True(Survives(g, nuke));
		}

		[Fact]
		public void AnEmptyBoatFetchesTheWarheadFromAnotherPort()
		{
			(Game g, Player p, City port, _) = ARivalAcrossTheSea();
			byte own = g.PlayerNumber(p);
			IUnit nuke = g.CreateUnit(UnitType.Nuclear, port.X, port.Y, own)!;
			var boat = (Submarine)g.CreateUnit(UnitType.Submarine, 26, 25, own)!;
			for (int turn = 0; turn < 8 && nuke.X == port.X; turn++) OneTurn(p, boat);
			Assert.Equal((boat.X, boat.Y), (nuke.X, nuke.Y));
			Assert.NotEqual(port.X, nuke.X);
		}

		// As a deterrent it goes to sea in peace too: what lies there survives a first strike.
		[Fact]
		public void InABalanceOfTerrorTheBoatKeepsStationInPeace()
		{
			(Game g, Player p, City port, City target) = ARivalAcrossTheSea();
			p.MakePeace(target.Player);
			byte own = g.PlayerNumber(p);
			var boat = (Submarine)g.CreateUnit(UnitType.Submarine, port.X, port.Y, own)!;
			IUnit nuke = g.CreateUnit(UnitType.Nuclear, port.X, port.Y, own)!;
			for (int turn = 0; turn < 25 && Common.DistanceToTile(boat.X, boat.Y, target.X, target.Y) > AI.LaunchRange; turn++) OneTurn(p, boat);
			Assert.InRange(Common.DistanceToTile(boat.X, boat.Y, target.X, target.Y), 1, AI.LaunchRange);
			Assert.True(Game.AtSea(nuke));
			Assert.False(p.IsAtWar(target.Player));
		}

		[Fact]
		public void InPeaceTheWarheadStaysInItsSilo()
		{
			(Game g, Player p, City port, City target) = ARivalAcrossTheSea();
			g.Choices &= ~Choices.NuclearBalance;
			p.MakePeace(target.Player);
			byte own = g.PlayerNumber(p);
			var boat = (Submarine)g.CreateUnit(UnitType.Submarine, port.X, port.Y, own)!;
			IUnit nuke = g.CreateUnit(UnitType.Nuclear, port.X, port.Y, own)!;
			for (int turn = 0; turn < 5; turn++) OneTurn(p, boat);
			Assert.Equal((port.X, port.Y), (nuke.X, nuke.Y));
			Assert.False(AI.Instance(p).MissileBoatWanted(port));
		}

		[Fact]
		public void OneBoatIsWantedForAWarheadThatCannotReach()
		{
			(Game g, Player p, City port, _) = ARivalAcrossTheSea();
			Assert.False(AI.Instance(p).MissileBoatWanted(port));   // no warhead
			g.CreateUnit(UnitType.Nuclear, port.X, port.Y, g.PlayerNumber(p));
			Assert.True(AI.Instance(p).MissileBoatWanted(port));
			g.CreateUnit(UnitType.Submarine, port.X, port.Y, g.PlayerNumber(p));
			Assert.False(AI.Instance(p).MissileBoatWanted(port));
		}

		[Fact]
		public void FromTheBoatTheWarheadStrikesTheCityTheWarIsOver()
		{
			(Game g, Player p, City port, City target) = ARivalAcrossTheSea();
			byte own = g.PlayerNumber(p);
			g.CreateUnit(UnitType.Musketeers, target.X, target.Y, target.Owner);
			g.CreateUnit(UnitType.Submarine, 50, 25, own);
			IUnit nuke = g.CreateUnit(UnitType.Nuclear, 50, 25, own)!;
			typeof(AI).GetField("_attackTarget", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(AI.Instance(p), target);
			nuke.NewTurn();
			AI.Instance(p).Move(nuke);
			Assert.Equal((target.X, target.Y), (nuke.Goto.X, nuke.Goto.Y));
		}
	}
}
