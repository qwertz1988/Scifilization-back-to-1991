// The balance of terror (the user, Jan 2027): large arsenals, seen by everybody; nobody attacks a
// nation that would fire back from its submarines; and the use of the bomb is answered with two
// missiles by everyone who has them, without the answer being a new crime.

using System.Linq;
using CivOne;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Units;
using Xunit;

namespace CivOne.Tests
{
	public class NuclearBalanceTests
	{
		private static Game _g = null!;

		private static Player[] AWorld(Choices choices = Choices.Default)
		{
			Sim.NewGame(width: 80, height: 50);
			_g = Game.Instance;
			_g.Choices = choices;
			Common.Random = new CivOne.Random(5);
			Settings.Instance.Autopilot = true;
			for (int x = 20; x < 62; x++) for (int y = 15; y < 35; y++) Map.Instance.ChangeTileType(x, y, x == 41 ? Terrain.Ocean : Terrain.Grassland1);
			Map.Instance.RecalculateContinentsIfDirty();
			foreach (IUnit u in _g.GetUnits().Where(u => u is not Settlers).ToArray()) _g.DisbandUnit(u);
			return _g.Players.Where(p => p is not null && _g.PlayerNumber(p) != 0).Take(4).ToArray();
		}

		private static City ACity(Player owner, int x, int y)
		{
			foreach (Player p in _g.Players) p.Explore(x, y, range: 3);
			City c = _g.AddCity(owner, x + y, x, y)!;
			c.Size = 8;
			return c;
		}

		private static IUnit[] Arm(Player owner, int x, int y, int count) =>
			Enumerable.Range(0, count).Select(_ => _g.CreateUnit(UnitType.Nuclear, x, y, _g.PlayerNumber(owner))!).ToArray();

		[Fact]
		public void ACityShortOfShieldsKeepsTheBoatWithMissilesAboard()
		{
			Player[] p = AWorld();
			City port = ACity(p[1], 30, 25);
			port.Size = 1;
			IUnit boat = _g.CreateUnit(UnitType.Submarine, 41, 25, _g.PlayerNumber(p[1]))!;   // the farthest of all
			boat.SetHome(port);
			foreach (IUnit m in Arm(p[1], 41, 25, 3)) m.SetHome(port);
			for (int i = 0; i < 12; i++) _g.CreateUnit(UnitType.Musketeers, 30, 25, _g.PlayerNumber(p[1]))!.SetHome(port);
			Assert.True(port.ShieldIncome < 0);
			int units = _g.GetUnits().Length;
			port.NewTurn();
			Assert.True(_g.GetUnits().Length < units);
			Assert.True(_g.GetUnits().Contains(boat), "the boat was scrapped");
		}

		[Fact]
		public void AStrikeIsAnsweredWithTwoMissilesByEveryNationAndTheAnswerIsNoCrime()
		{
			Player[] p = AWorld();
			City struck = ACity(p[1], 30, 25);
			City[] his = { ACity(p[0], 24, 18), ACity(p[0], 24, 25), ACity(p[0], 24, 32), ACity(p[0], 28, 32), ACity(p[0], 28, 18) };
			ACity(p[2], 36, 25);
			Arm(p[1], 30, 25, 3);   // burnt in their silo, but for these three...
			Arm(p[2], 36, 25, 5);

			_g.ApplyNuclearStrike(30, 25, p[0]);
			Sim.Settle();
			Assert.Equal((2, 2), (_g.Owed(p[1], p[0]), _g.Owed(p[2], p[0])));

			Assert.Empty(_g.Missiles(p[1]));
			AI.Instance(p[1]).ConsiderRevenge();
			AI.Instance(p[2]).ConsiderRevenge();
			Sim.Settle();

			Assert.Equal(3, _g.Missiles(p[2]).Count());
			Assert.Equal(2, his.Count(c => c.Size == 4));
			Assert.Equal(0, _g.Owed(p[2], p[0]));
			Assert.False(_g.IsNuclearPariah(p[2]));
			Assert.Equal(0, _g.Owed(p[0], p[2]));
			Assert.True(_g.IsNuclearPariah(p[0]));
			Assert.Equal(4, struck.Size);
		}

		[Fact]
		public void WhatIsOwedIsSavedWithTheGame()
		{
			Player[] p = AWorld();
			ACity(p[1], 30, 25); ACity(p[0], 24, 25); ACity(p[2], 36, 25);
			_g.ApplyNuclearStrike(30, 25, p[0]);
			Sim.Settle();
			(byte avenger, byte striker) = (_g.PlayerNumber(p[2]), _g.PlayerNumber(p[0]));
			string path = System.IO.Path.Combine(Settings.Instance.SavesDirectory, "revenge.cos");
			_g.SaveCos(path);
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Game g = Game.Instance;
			Assert.Equal(2, g.Owed(g.GetPlayer(avenger), g.GetPlayer(striker)));
			Assert.Equal(0, g.Owed(g.GetPlayer(striker), g.GetPlayer(avenger)));
		}

		[Fact]
		public void WithoutTheChoiceNobodyAnswers()
		{
			Player[] p = AWorld(Choices.Default & ~Choices.NuclearBalance);
			ACity(p[1], 30, 25); ACity(p[0], 24, 25); ACity(p[2], 36, 25);
			Arm(p[2], 36, 25, 5);
			_g.ApplyNuclearStrike(30, 25, p[0]);
			Sim.Settle();
			AI.Instance(p[2]).ConsiderRevenge();
			Assert.Equal((0, 5), (_g.Owed(p[2], p[0]), _g.Missiles(p[2]).Count()));
			Assert.True(_g.IsNuclearPariah(p[0]));
		}

		[Fact]
		public void TheAnswerWaitsForSomebodyInReachAndThenLapses()
		{
			Player[] p = AWorld();
			ACity(p[1], 30, 25); ACity(p[0], 22, 25); ACity(p[2], 58, 25);
			Arm(p[2], 58, 25, 2);
			_g.ApplyNuclearStrike(30, 25, p[0]);
			Sim.Settle();
			AI.Instance(p[2]).ConsiderRevenge();
			Assert.Equal((2, 2), (_g.Owed(p[2], p[0]), _g.Missiles(p[2]).Count()));
			_g.GameTurn += Game.RevengeTurns + 1;
			Assert.Equal(0, _g.Owed(p[2], p[0]));
		}

		[Fact]
		public void MissilesAtSeaCountInFullAndThoseInCitiesByHalf()
		{
			Player[] p = AWorld();
			ACity(p[0], 30, 25); ACity(p[1], 39, 25);
			Arm(p[1], 39, 25, 4);
			Assert.Equal(2, _g.SecondStrike(p[1], p[0]));
			_g.CreateUnit(UnitType.Submarine, 41, 20, _g.PlayerNumber(p[1]));
			Arm(p[1], 41, 20, 4);
			Assert.Equal(6, _g.SecondStrike(p[1], p[0]));
		}

		[Fact]
		public void NobodyAttacksANationWithMissilesOnItsSubmarines()
		{
			Player[] p = AWorld();
			for (int i = 0; i < 4; i++) ACity(p[0], 24 + 4 * i, 20);
			ACity(p[1], 30, 30);
			AI ai = AI.Instance(p[0]);
			Assert.False(ai.Deterred(p[1]));
			_g.CreateUnit(UnitType.Submarine, 41, 20, _g.PlayerNumber(p[1]));
			Arm(p[1], 41, 20, 4);
			Assert.True(ai.Deterred(p[1]));
			_g.Choices &= ~Choices.NuclearBalance;
			Assert.False(ai.Deterred(p[1]));
		}

		[Theory]
		[InlineData(false, 0)]
		[InlineData(true, 1)]
		public void AMissileStaysInItsSiloWhileOthersWouldAnswer(bool others, int left)
		{
			Player[] p = AWorld();
			ACity(p[0], 24, 25); City target = ACity(p[1], 32, 25); ACity(p[2], 24, 32);
			if (others) Arm(p[2], 24, 32, 4);
			p[0].DeclareWar(p[1]);
			_g.CreateUnit(UnitType.Militia, target.X, target.Y, _g.PlayerNumber(p[1]));
			IUnit missile = Arm(p[0], 24, 25, 1)[0];
			AI ai = AI.Instance(p[0]);
			Assert.Equal(others, ai.Restrained(p[1]));
			typeof(AI).GetField("_attackTarget", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(ai, target);
			for (int i = 0; i < 20 && _g.GetUnits().Contains(missile) && missile.MovesLeft > 0; i++) { ai.Move(missile); Sim.Settle(); }
			Assert.Equal(left, _g.Missiles(p[0]).Count());
		}

		[Fact]
		public void TheArsenalHasAMissileForEveryCityOfTheEnemy()
		{
			Player[] p = AWorld();
			for (int i = 0; i < 6; i++) ACity(p[0], 22 + 3 * i, 18);
			for (int i = 0; i < 5; i++) ACity(p[1], 22 + 3 * i, 30);
			foreach (var a in Common.Advances) if (!p[0].HasAdvance(a)) p[0].AddAdvance(a, setOrigin: false);
			AI ai = AI.Instance(p[0]);
			Assert.Equal(0, ai.ArsenalWanted());   // nobody has built the Manhattan Project
			p[0].Cities[0].AddWonder(new Wonders.ManhattanProject());
			Assert.Equal(5, ai.ArsenalWanted());
		}

		[Fact]
		public void TheAgencyCountsForEverybody()
		{
			Player[] p = AWorld();
			ACity(p[0], 24, 25); ACity(p[1], 30, 25);
			Arm(p[1], 30, 25, 3);
			_g.CreateUnit(UnitType.Submarine, 41, 20, _g.PlayerNumber(p[1]));
			Arm(p[1], 41, 20, 2);
			var row = Screens.Reports.AtomicAgency.Count().First(r => r.Nation == p[1]);
			Assert.Equal((3, 2), (row.Silos, row.AtSea));
			if (p[1] != _g.HumanPlayer) Assert.Equal(2, row.Answer);
			_ = new Screens.Reports.AtomicAgency();
		}
	}
}
