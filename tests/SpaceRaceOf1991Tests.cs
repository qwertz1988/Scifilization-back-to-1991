// CivOne tests
//
// A game without the visitors has the space race of 1991 (the user, 2026-12-31): Apollo and the
// parts are enough, the first landing wins, and a ship is lost with its capital.

using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Tasks;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Tests
{
	public class SpaceRaceOf1991Tests : System.IDisposable
	{
		private readonly (Choices, bool, bool, bool) _was;

		public SpaceRaceOf1991Tests()
		{
			Sim.EnsureRuntime();
			_was = (Settings.Instance.Choices, Settings.Instance.Aliens, Settings.Instance.NewAdvances, Settings.Instance.Autopilot);
			Settings.Instance.Autopilot = true;
		}

		public void Dispose() => (Settings.Instance.Choices, Settings.Instance.Aliens, Settings.Instance.NewAdvances, Settings.Instance.Autopilot) = _was;

		private static (Game g, Player rival, City capital) Start(bool aliens, bool apollo = true, int cities = 1)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Aliens = aliens;
			g.NewAdvances = false;
			g.Victories = Victories.Score | Victories.Diaspora;
			for (int y = 15; y <= 35; y++)
			for (int x = 10; x <= 70; x++)
				Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			Map.Instance.RecalculateContinentsIfDirty();
			Player rival = g.Players.First(p => p is not null && p != g.HumanPlayer && g.PlayerNumber(p) != 0);
			rival.Explore(30, 25, range: 4);
			City? capital = null;
			for (int i = 0; i < cities; i++)
			{
				City c = g.AddCity(rival, i, 20 + 5 * i, 25)!;
				c.Size = 8;
				capital ??= c;
			}
			capital!.AddBuilding(new Palace());
			capital.AddBuilding(new Factory());
			foreach (IAdvance a in Common.Advances.Where(a => a is SpaceFlight or Plastics or Robotics)) rival.AddAdvance(a, false);
			if (apollo) capital.AddWonder(new ApolloProgram());
			Sim.ClearTasks();
			return (g, rival, capital);
		}

		private static void Ship(Player p, int arrival, int component = 2, int module = 3)
		{
			(p.Progress.SpaceshipStructural, p.Progress.SpaceshipComponent, p.Progress.SpaceshipModule) = (50, component, module);
			(p.Progress.SpaceshipLaunchTurn, p.Progress.SpaceshipArrivalTurn) = (400, arrival);
		}

		private static bool Check(Game g) =>
			(bool)typeof(Game).GetMethod("CheckSpaceRace", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(g, null)!;

		[Theory]
		[InlineData(false, true, true)]
		[InlineData(false, false, false)]   // Apollo comes first
		[InlineData(true, true, false)]     // the visitors' story keeps its signal and its fuel
		public void ApolloAndThePartsAreEnough(bool aliens, bool apollo, bool can)
		{
			(_, Player rival, _) = Start(aliens, apollo);
			Assert.Equal(can, rival.ProductionAvailable(new SSStructural()));
			Assert.Equal(can, rival.ProductionAvailable(new SSComponent()));
			Assert.Equal(can, rival.ProductionAvailable(new SSModule()));
		}

		[Theory]
		[InlineData(false, true, 450, true)]
		[InlineData(false, true, 451, false)]   // still in flight
		[InlineData(false, false, 450, false)]  // left out of the ways to win
		[InlineData(true, true, 450, false)]    // with the visitors the colony has to hold
		public void TheFirstLandingWins(bool aliens, bool way, int arrival, bool wins)
		{
			(Game g, Player rival, _) = Start(aliens);
			if (!way) g.Victories = Victories.Score;
			g.GameTurn = 450;
			Ship(rival, arrival);
			Assert.Equal(wins, Check(g));
			Assert.False(Check(g));   // only once
		}

		// Two real rounds: the ship lifts off by itself, lands after its flight and ends the game.
		[Fact]
		public void AComputerPlayerLaunchesLandsAndWins()
		{
			(Game g, Player rival, _) = Start(aliens: false);
			g.GameTurn = 450;
			(rival.Progress.SpaceshipStructural, rival.Progress.SpaceshipComponent, rival.Progress.SpaceshipModule) = (Game.SpaceshipStructuresNeeded(16, 12), 16, 12);
			bool Checks() => (bool)typeof(Game).GetMethod("VictoryChecks", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(g, null)!;
			Assert.False(Checks());
			int arrival = rival.Progress.SpaceshipArrivalTurn;
			Assert.Equal(456, arrival);   // six years for the largest ship
			g.GameTurn = (ushort)(arrival - 1);
			Assert.False(Checks());
			g.GameTurn = (ushort)arrival;
			Assert.True(Checks());
			Assert.False(rival.Progress.ColonyFounded);
		}

		[Fact]
		public void TheShipsAreFasterThanInTheVisitorsStory()
		{
			(Game g, _, _) = Start(aliens: false);
			Assert.Equal(45, Game.SpaceshipTravelTurns(15, 2, 3, true));
			g.Aliens = true;
			Assert.True(Game.SpaceshipTravelTurns(15, 2, 3, true) > 150);
		}

		[Theory]
		[InlineData(false, true)]
		[InlineData(true, false)]
		public void AShipIsLostWithItsCapital(bool aliens, bool lost)
		{
			(Game g, Player rival, City capital) = Start(aliens, cities: 2);
			Ship(rival, 480);
			Player taker = g.Players.First(p => p != rival && p != g.HumanPlayer && g.PlayerNumber(p) != 0);
			taker.DeclareWar(rival);
			IUnit soldier = g.CreateUnit(UnitType.Legion, capital.X - 1, capital.Y, g.PlayerNumber(taker))!;
			Sim.ClearTasks();
			soldier.MoveTo(1, 0);
			for (int i = 0; i < 400 && capital.Owner != g.PlayerNumber(taker); i++)
			{
				(soldier as BaseUnit)?.Movement?.GetType().GetMethod("Update", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)?.Invoke(soldier.Movement, null);
				GameTask.Update();
			}
			Assert.Equal(g.PlayerNumber(taker), capital.Owner);
			Assert.Equal(lost, rival.Progress.SpaceshipArrivalTurn == 0 && rival.Progress.SpaceshipStructural == 0);
		}

		[Theory]
		[InlineData(false, 400, true)]
		[InlineData(false, 640, false)]   // no ship would arrive before 2100
		[InlineData(true, 400, false)]
		public void TheBestCityStartsApollo(bool aliens, int turn, bool starts)
		{
			(Game g, Player rival, City capital) = Start(aliens, apollo: false, cities: 3);
			g.GameTurn = (ushort)turn;
			capital.Shields = 0;
			foreach (City c in rival.Cities.Where(c => c != capital)) c.Size = 1;
			for (int y = 24; y <= 26; y++)
			for (int x = 19; x <= 21; x++)
				if ((x, y) != (capital.X, capital.Y)) Map.Instance.ChangeTileType(x, y, Terrain.Forest);
			capital.Size = 5;
			foreach (IBuilding b in new IBuilding[] { new PowerPlant(), new Temple(), new Colosseum() }) capital.AddBuilding(b);
			rival.Explore(capital.X, capital.Y, range: 4);   // only seen land is worked
			capital.ResetResourceTiles();
			Assert.True(capital.ShieldIncome >= 6, $"fixture: {capital.ShieldIncome} shields");
			object? wonder = typeof(AI).GetMethod("SelectWonder", BindingFlags.NonPublic | BindingFlags.Instance)!
				.Invoke(AI.Instance(rival), new object[] { capital, System.Enum.Parse(typeof(AI).GetNestedType("StrategyStance", BindingFlags.NonPublic | BindingFlags.Public)!, "Expand") });
			Assert.Equal(starts, wonder is ApolloProgram);
		}

		// Russians and Greeks dream of space. They go for it once Apollo stands, and not before.
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheComputerPlayersRaceToo(bool apollo)
		{
			(Settings.Instance.Choices, Settings.Instance.Aliens, Settings.Instance.NewAdvances) = (Choices.WarUntilTreaty, false, false);
			Sim.NewGame(width: 80, height: 50, competition: 14);
			Game g = Game.Instance;
			g.GameTurn = 450;
			Player dreamer = g.Players.First(p => p != g.HumanPlayer && p.Civilization is Civilizations.Russian or Civilizations.Greek);
			City c = g.AddCity(dreamer, 0, 30, 25)!;
			c.Size = 8;
			if (apollo) c.AddWonder(new ApolloProgram());
			AI ai = AI.Instance(dreamer);
			string path = typeof(AI).GetMethod("ChoosePath", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(ai, null)!.ToString()!;
			Assert.Equal(apollo, path == "Diaspora");
			(int component, int module) = ai.SpaceshipTarget();
			Assert.True(component >= 2 && module >= 3);
		}
	}
}
