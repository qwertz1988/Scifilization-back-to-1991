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
		public void AStrikeIsAnsweredWithTwoMissilesByTheVictimAndItsAlliesAndTheAnswerIsNoCrime()
		{
			Player[] p = AWorld();
			City struck = ACity(p[1], 30, 25);
			City[] his = { ACity(p[0], 24, 18), ACity(p[0], 24, 25), ACity(p[0], 24, 32), ACity(p[0], 28, 32), ACity(p[0], 28, 18) };
			ACity(p[2], 36, 25);
			Arm(p[1], 30, 25, 3);   // burnt in their silo, but for these three...
			Arm(p[2], 36, 25, 5);
			Ally(p[1], p[2]);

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

		private static void Ally(Player a, Player b) { a.SetDefensePact(b, 50); b.SetDefensePact(a, 50); }

		[Theory]
		[InlineData(2, false)]
		[InlineData(3, false)]
		[InlineData(3, true)]    // saved and loaded before the third
		public void MoreThanTwoInATurnAreAnsweredAtEveryCityOnce(int bombs, bool saved)
		{
			Player[] p = AWorld();
			City[] struck = { ACity(p[1], 46, 20), ACity(p[1], 50, 25), ACity(p[1], 46, 30) };
			for (int i = 0; i < 6; i++) ACity(p[0], 34 + 3 * (i % 2), 17 + 3 * i);
			ACity(p[1], 49, 33); ACity(p[2], 44, 25); ACity(p[3], 50, 18);
			Arm(p[1], 49, 33, 4); Arm(p[2], 44, 25, 9); Arm(p[3], 50, 18, 9);
			Ally(p[1], p[2]);
			for (int i = 0; i < bombs; i++)
			{
				if (saved && i == 2)
				{
					byte[] numbers = p.Select(q => _g.PlayerNumber(q)).ToArray();
					string path = System.IO.Path.Combine(Settings.Instance.SavesDirectory, "salvo.cos");
					_g.SaveCos(path);
					Sim.ResetState();
					Assert.True(Game.LoadCos(path));
					_g = Game.Instance;
					Settings.Instance.Autopilot = true;
					p = numbers.Select(n => _g.GetPlayer(n)).ToArray();
				}
				_g.ApplyNuclearStrike(struck[i].X, struck[i].Y, p[0]);
				Sim.Settle();
			}
			if (bombs == 2) { Assert.Equal((4, 4), (_g.Owed(p[1], p[0]), _g.Owed(p[2], p[0]))); return; }
			Assert.Equal((6, 6, 0), (_g.Owed(p[1], p[0]), _g.Owed(p[2], p[0]), _g.Owed(p[3], p[0])));

			AI.Instance(p[1]).ConsiderRevenge();
			Sim.Settle();
			Assert.Equal((0, 2), (_g.Missiles(p[1]).Count(), _g.Owed(p[2], p[0])));
			AI.Instance(p[2]).ConsiderRevenge();
			AI.Instance(p[3]).ConsiderRevenge();
			Sim.Settle();
			Assert.Equal((7, 9), (_g.Missiles(p[2]).Count(), _g.Missiles(p[3]).Count()));
			Assert.All(p[0].Cities, c => Assert.Equal(4, c.Size));   // each halved once
			Assert.Equal((0, 0), (_g.Owed(p[1], p[0]), _g.Owed(p[2], p[0])));
			Assert.False(_g.IsNuclearPariah(p[1]) || _g.IsNuclearPariah(p[2]));
		}

		private static string[][] News() => ((System.Collections.IEnumerable)typeof(GameTask)
				.GetField("_tasks", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.GetValue(null)!)
			.OfType<Tasks.Message>()
			.Select(m => typeof(Tasks.Message).GetFields(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
				.Select(f => f.GetValue(m)).OfType<Screens.Newspaper>().FirstOrDefault())
			.Where(n => n is not null)
			.Select(n => (string[])typeof(Screens.Newspaper).GetField("_message", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(n)!)
			.ToArray();

		[Fact]
		public void TheFirstBombAndAFullRetaliationAreHeadlines()
		{
			Player[] p = AWorld().OrderBy(q => q == _g.HumanPlayer).ToArray();   // the human is the last
			City first = ACity(p[1], 46, 20); ACity(p[1], 50, 25);
			ACity(p[0], 34, 17); ACity(p[0], 37, 20); ACity(p[0], 34, 23);
			bool Headline(string s) => News().Any(n => n[0] == s);
			for (int i = 0; i < 3; i++)
			{
				_g.ApplyNuclearStrike(46, 20, p[0]);
				Assert.Equal((i == 0, false), (Headline("FIRST NUCLEAR STRIKE!"), Headline("NUCLEAR WAR!")));
				if (i == 0) Assert.Contains(News(), n => n[2] == first.Name + ".");
				else Assert.Contains(News(), n => n[0].EndsWith("have fired"));
				Sim.Settle();
			}
			_g.ApplyNuclearStrike(34, 17, p[1]);
			Assert.Equal(new[] { "NUCLEAR WAR!", $"The {p[1].TribeNamePlural} strike back at", $"the {p[0].TribeNamePlural} with all they have." }, Assert.Single(News(), n => n[0] == "NUCLEAR WAR!"));
			Sim.Settle();
			int until = _g.NuclearWarUntil;
			string path = System.IO.Path.Combine(Settings.Instance.SavesDirectory, "war.cos");
			byte second = _g.PlayerNumber(p[1]);
			_g.SaveCos(path); Sim.ResetState(); Assert.True(Game.LoadCos(path));
			_g = Game.Instance;
			Assert.Equal(until, _g.NuclearWarUntil);
			_g.ApplyNuclearStrike(37, 20, _g.GetPlayer(second));
			Assert.DoesNotContain(News(), n => n[0] == "NUCLEAR WAR!" || n[0].EndsWith("have fired"));
			Sim.Settle();
		}

		[Fact]
		public void WhoIsNotAnAllyOfTheVictimDoesNotAnswer()
		{
			Player[] p = AWorld();
			ACity(p[1], 30, 25); ACity(p[0], 24, 25); ACity(p[2], 36, 25);
			Arm(p[2], 36, 25, 5);
			Ally(p[2], p[0]);
			Assert.Equal(0, _g.ExpectedRevenge(p[0], p[1]));
			_g.ApplyNuclearStrike(30, 25, p[0]);
			Sim.Settle();
			AI.Instance(p[2]).ConsiderRevenge();
			Assert.Equal((2, 0, 5), (_g.Owed(p[1], p[0]), _g.Owed(p[2], p[0]), _g.Missiles(p[2]).Count()));
		}

		[Fact]
		public void WhatIsOwedIsSavedWithTheGame()
		{
			Player[] p = AWorld();
			ACity(p[1], 30, 25); ACity(p[0], 24, 25); ACity(p[2], 36, 25);
			Ally(p[1], p[2]);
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
			Ally(p[1], p[2]);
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
			Ally(p[1], p[2]);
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
		public void AMissileStaysInItsSiloWhileAnAllyOfTheTargetWouldAnswer(bool allied, int left)
		{
			Player[] p = AWorld();
			ACity(p[0], 24, 25); City target = ACity(p[1], 32, 25); ACity(p[2], 24, 32);
			Arm(p[2], 24, 32, 4);
			if (allied) Ally(p[1], p[2]);
			p[0].DeclareWar(p[1]);
			_g.CreateUnit(UnitType.Militia, target.X, target.Y, _g.PlayerNumber(p[1]));
			IUnit missile = Arm(p[0], 24, 25, 1)[0];
			AI ai = AI.Instance(p[0]);
			Assert.Equal(allied, ai.Restrained(p[1]));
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
