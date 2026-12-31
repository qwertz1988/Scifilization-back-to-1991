// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// A game with only the units, technologies, buildings and wonders of 1991 also counts as in
// 1991 (src/City.Rules1991.cs); a game with everything does not. Expected numbers worked out by
// hand from the rules of OpenCiv1.

using System;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;
using Xunit;

namespace CivOne.Tests
{
	public class CityRulesOf1991Tests : IDisposable
	{
		public CityRulesOf1991Tests() => Sim.EnsureRuntime();

		public void Dispose()
		{
			Settings s = Settings.Instance;
			(s.Aliens, s.NewAdvances, s.Autopilot) = (true, true, false);
			Sim.ResetState();
		}

		// A lone city on plain grassland, far from anything else.
		private static City ACity(bool of1991, byte size = 8, int level = 2, bool computer = false)
		{
			Settings s = Settings.Instance;
			(s.Aliens, s.NewAdvances) = (false, !of1991);
			Sim.NewGame(width: 80, height: 50, difficulty: level);
			Game g = Game.Instance;
			for (int y = 20; y <= 30; y++)
			for (int x = 35; x <= 45; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			Player p = computer ? g.Players.First(q => q is not null && q != 0 && !q.IsHuman) : g.HumanPlayer;
			g.AddCity(p, 1, 38, 45);
			City city = g.AddCity(p, 0, 40, 25)!;
			city.Size = size;
			city.InvalidateCache();
			return city;
		}

		private static void Learn(Player p, params IAdvance[] advances) { foreach (IAdvance a in advances) p.AddAdvance(a, false); }

		[Theory]
		[InlineData(true, 10)]
		[InlineData(false, 7)]
		public void ACityGrowsToTenWithoutAnAqueduct(bool of1991, int limit)
		{
			City city = ACity(of1991, (byte)(limit - 1));
			Assert.False(city.GrowthBlocked);
			city.Size = (byte)limit;
			Assert.True(city.GrowthBlocked);
			city.AddBuilding(new Aqueduct());
			Assert.False(city.GrowthBlocked);
		}

		[Fact]
		public void DespotismTakesOneOfThree()
		{
			City city = ACity(true);
			ITile sea = Map.Instance[41, 25];
			Map.Instance.ChangeTileType(41, 25, Terrain.River);
			sea = Map.Instance[41, 25];
			sea.Irrigation = true;
			city.Player.Government = new Governments.Despotism();
			Assert.Equal(2, city.FoodValue(sea));
			city.Player.Government = new Governments.Monarchy();
			Assert.Equal(3, city.FoodValue(sea));
			Assert.Equal(1, city.TradeValue(sea));
			city.Player.Government = new Governments.Republic();
			Assert.Equal(2, city.TradeValue(sea));
		}

		[Fact]
		public void PowerNeedsWorksAndTheMfgPlantReplacesTheFactory()
		{
			City city = ACity(true);
			int plain = city.ShieldTotal;
			city.AddBuilding(new PowerPlant()); city.InvalidateCache();
			Assert.Equal(plain, city.ShieldTotal);
			city.AddBuilding(new Factory()); city.InvalidateCache();
			Assert.Equal(plain + 2 * plain / 4 + 2 * plain / 4, city.ShieldTotal);
			city.AddBuilding(new MfgPlant()); city.InvalidateCache();
			Assert.Equal(plain + plain + 2 * plain / 4, city.ShieldTotal);
		}

		[Theory]
		[InlineData(0, 16)]
		[InlineData(2, 12)]
		[InlineData(4, 8)]
		public void ComputerPlayersPayByLevel(int level, int factor)
		{
			City city = ACity(true, level: level, computer: true);
			Assert.Equal(factor * 4, city.ProductionCost(new Settlers()));
			Assert.Equal(factor * 9, city.FoodRequired);
			Assert.Equal(40, ACity(true, level: level).ProductionCost(new Settlers()));
			Assert.Equal(40, ACity(false, level: level, computer: true).ProductionCost(new Settlers()));
		}

		[Fact]
		public void OnlyThePlayerPaysAndABarracksCostsMoreWithTime()
		{
			City city = ACity(true, level: 4);
			foreach (IBuilding b in city.Buildings.ToArray()) city.RemoveBuilding(b);
			city.AddBuilding(new Barracks());
			Assert.Equal(2, city.TotalMaintenance);
			Learn(city.Player, new Gunpowder(), new Combustion());
			Assert.Equal(4, city.TotalMaintenance);
			City theirs = ACity(true, computer: true);
			theirs.AddBuilding(new Bank());
			Assert.Equal(0, theirs.TotalMaintenance);
		}

		[Fact]
		public void UnitsAreFreeOnlyForDespots()
		{
			City city = ACity(true, 3);
			for (int i = 0; i < 3; i++) Game.Instance.CreateUnit(UnitType.Militia, 40, 25, city.Owner)!.SetHome(city);
			city.Player.Government = new Governments.Despotism();
			Assert.Equal(0, city.ShieldCosts);
			city.Player.Government = new Governments.Monarchy();
			Assert.Equal(3, city.ShieldCosts);
		}

		[Fact]
		public void ACathedralIsNeededForMichelangelo()
		{
			City city = ACity(true, 10, level: 4);
			int Angry() { city.InvalidateCache(); return city.Citizens.Count(c => c is Citizen.UnhappyMale or Citizen.UnhappyFemale); }
			int before = Angry();
			city.AddWonder(new MichelangelosChapel());
			Assert.Equal(before, Angry());
			city.AddBuilding(new Cathedral());
			Assert.Equal(Math.Max(0, before - 6), Angry());
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void AFascistStateIsNotOf1991(bool of1991)
		{
			City city = ACity(of1991, computer: true);
			foreach (IAdvance a in Common.Advances.Where(a => a is not FutureTech)) Learn(city.Player, a);
			if (of1991) Assert.DoesNotContain(city.Player.AvailableGovernments, g => g is Governments.Fascism);
			Assert.Equal(of1991 ? 0 : 50, new Governments.Communism().ScienceBonus);
		}

		[Fact]
		public void ThreeRoutesPayAndOnlyTheSender()
		{
			City city = ACity(true);
			Player p = city.Player;
			City[] partners = Enumerable.Range(0, 4).Select(i => Game.Instance.AddCity(p, 2 + i, 10 + 5 * i, 25)!).ToArray();
			foreach (City partner in partners)
			{
				city.AddTradeRoute(partner, "Silk", initiated: true);
				partner.AddTradeRoute(city, "Silk", initiated: false);
			}
			Assert.Equal(3, city.PaidTradeRoutes.Length);
			Assert.Equal(0, partners[0].TradeRouteBonus);
			Assert.Equal(city.TradeTotal, city.BaseTrade + city.TradeRouteBonus);
		}

		[Theory]
		[InlineData(true, 2)]
		[InlineData(false, 0)]
		public void ACityInTheMoodGrowsEveryTurnInARepublic(bool republic, int grown)
		{
			City city = ACity(true, 4);
			city.Player.Government = republic ? new Governments.Republic() : new Governments.Monarchy();
			var celebrate = typeof(City).GetMethod("Celebrate1991", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
			for (int turn = 0; turn < 3; turn++) celebrate.Invoke(city, [4, 0, 1]);
			Assert.True(city.WasWeLoveKing);
			Assert.Equal(4 + grown, city.Size);
			celebrate.Invoke(city, [4, 1, 1]);
			Assert.False(city.WasWeLoveKing);
		}

		[Theory]
		[InlineData(true, 1)]
		[InlineData(true, 4)]
		[InlineData(false, 1)]
		public void ResearchOfComputerPlayersGetsCheaperByLevel(bool of1991, int level)
		{
			Player rival = ACity(of1991, level: level, computer: true).Player;
			int known = rival.Advances.Length;
			Assert.Equal(Math.Max(12, (of1991 ? 14 - level : 6) * (known + 1)), rival.ScienceCost);
		}
	}
}
