// A beaten bomber is not always shot down, and the Stealth Bomber (the user, Jan 2027).

using System.IO;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Units;
using Xunit;

namespace CivOne.Tests
{
	public class StealthBomberTests
	{
		private static (Game g, Player p, Player rival, City target) AWar()
		{
			(Game g, Player p, City[] _) = BomberTests.AnAirPowerAtWar();
			Common.Random = new CivOne.Random(7);
			Player rival = g.Players.First(x => x is not null && x != p && p.IsAtWar(x));
			return (g, p, rival, g.GetCities().First(c => c.Owner == g.PlayerNumber(rival)));
		}

		[Theory]
		[InlineData(UnitType.Bomber, false, 20)]
		[InlineData(UnitType.Bomber, true, 80)]
		[InlineData(UnitType.StealthBomber, false, 10)]
		[InlineData(UnitType.StealthBomber, true, 40)]
		public void AirDefenceDecidesWhetherABeatenBomberIsLost(UnitType type, bool battery, int percent)
		{
			(Game g, Player p, Player rival, City target) = AWar();
			if (battery) target.AddBuilding(new SamBattery());
			var bomber = (Bomber)g.CreateUnit(type, target.X - 1, target.Y, g.PlayerNumber(p))!;
			Assert.Equal(percent, bomber.LossChanceOver(target.Tile));
			g.CreateUnit(UnitType.MobileSam, target.X, target.Y, g.PlayerNumber(rival));
			Assert.Equal(type == UnitType.Bomber ? 80 : 40, bomber.LossChanceOver(target.Tile));
		}

		// A nation that retook a city from raiders got the Pikemen they had on order.
		[Fact]
		public void RaidersBuildWhatTheGameHasToo()
		{
			var raiders = Common.Civilizations.First(c => c is Civilizations.Barbarian);
			bool before = Settings.Instance.NewAdvances;
			try
			{
				Settings.Instance.NewAdvances = false;
				Sim.NewGame();
				Assert.False(Game.Allows(new Pikemen(), raiders));
				Assert.True(Game.Allows(new Phalanx(), raiders));
				Settings.Instance.NewAdvances = true;
				Sim.NewGame();
				Assert.True(Game.Allows(new Pikemen(), raiders));
			}
			finally { Settings.Instance.NewAdvances = before; }
		}

		[Fact]
		public void ABeatenBomberMostlyFliesHome()
		{
			(Game g, Player p, Player rival, City target) = AWar();
			int home = 0, fights = 0;
			while (fights < 40)
			{
				IUnit guard = g.CreateUnit(UnitType.MechInf, target.X, target.Y, g.PlayerNumber(rival))!;
				typeof(BaseUnit).GetProperty("Defense")!.SetValue(guard, (byte)200);
				var bomber = (Bomber)g.CreateUnit(UnitType.Bomber, target.X - 1, target.Y, g.PlayerNumber(p))!;
				bomber.MoveTo(1, 0);
				Sim.Settle();
				if (!g.GetUnits().Contains(guard)) continue;   // beaten after all
				fights++;
				g.DisbandUnit(guard);
				if (!g.GetUnits().Contains(bomber)) continue;
				home++;
				Assert.NotNull(bomber.Tile.City);
				Assert.Equal((g.PlayerNumber(p), 0), (bomber.Tile.City.Owner, bomber.MovesLeft));
			}
			Assert.InRange(home, 25, 38);   // 32 of 40
		}

		[Fact]
		public void RadarDoesNotSeeIt()
		{
			(Game g, Player p, Player rival, City target) = AWar();
			target.AddBuilding(new SamBattery());
			IUnit guard = g.CreateUnit(UnitType.MechInf, target.X, target.Y, g.PlayerNumber(rival))!;
			int Against(UnitType type) => (int)typeof(BaseUnit).GetMethod("DefendStrength", BindingFlags.NonPublic | BindingFlags.Instance)!
				.Invoke(g.CreateUnit(type, target.X - 1, target.Y, g.PlayerNumber(p))!, new object[] { guard, g.GetUnits().Last(u => u.Type == type) })!;
			Assert.Equal(3 * Against(UnitType.StealthBomber), Against(UnitType.Bomber));
		}

		[Fact]
		public void OthersSeeItOnlyFromTheNextSquare()
		{
			(Game g, Player p, Player rival, City target) = AWar();
			IUnit far = g.CreateUnit(UnitType.StealthBomber, target.X - 3, target.Y - 3, g.PlayerNumber(p))!;
			rival.Explore(far.X, far.Y, range: 3);
			Assert.True(StealthBomber.HiddenFrom(far, rival));
			Assert.False(StealthBomber.HiddenFrom(far, p));
			g.CreateUnit(UnitType.Militia, far.X + 1, far.Y, g.PlayerNumber(rival));
			Assert.False(StealthBomber.HiddenFrom(far, rival));
		}

		[Fact]
		public void ItComesWithStealthWhichNeedsSuperconductorAndRobotics()
		{
			(Game g, Player p, Player _, City _) = AWar();
			p.DeleteAdvance(new Stealth());   // he knows everything else
			Assert.False(p.ProductionAvailable(new StealthBomber()));
			Assert.Contains(p.AvailableResearch, a => a is Stealth);
			p.AddAdvance(new Stealth(), setOrigin: false);
			Assert.True(p.ProductionAvailable(new StealthBomber()));
			Assert.Equal(new[] { "Robotics", "SuperConductor" }, new Stealth().RequiredTechs.Select(a => a.Name).OrderBy(n => n));

			g.NewAdvances = false;
			Assert.False(Game.Allows(new Stealth()));
			Assert.False(p.ProductionAvailable(new StealthBomber()));
		}

		[Fact]
		public void TheTechnologyHasAPicture() =>
			Assert.Contains("book Stealth ", File.ReadAllText(Path.Combine(Sim.RepoRoot(), "resources", "new_art.txt")));

		[Fact]
		public void ItCostsTwoBombersAndHitsHarder()
		{
			var s = new StealthBomber();
			Assert.Equal((16, 2, 12), ((int)s.Attack, (int)s.Defense, (int)s.Move));
			Assert.Equal((24, 12), ((int)s.Price, (int)new Bomber().Price));
			Assert.Equal(new Bomber().TotalFuel / new Bomber().Move, s.TotalFuel / s.Move);   // two turns
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void AComputerPlayerBuysItAgainstSams(bool battery)
		{
			(Game _, Player p, Player _, City target) = AWar();
			foreach (var a in Common.Advances) if (!p.HasAdvance(a)) p.AddAdvance(a, setOrigin: false);
			if (battery) target.AddBuilding(new SamBattery());
			Assert.Equal(battery, AI.Instance(p).BestBomber() is StealthBomber);
		}

		// The user's pick over the sprite of 1991.
		[Fact]
		public void TheFighterIsAJetOfOurOwn() => Assert.True(Original.NewUnitArt.Has(UnitType.Fighter));

		[Fact]
		public void ItHasItsPictures()
		{
			Assert.True(Original.NewUnitArt.Has(UnitType.StealthBomber));
			Assert.Contains("book StealthBomber ", File.ReadAllText(Path.Combine(Sim.RepoRoot(), "resources", "new_art.txt")));
			Assert.Contains("[StealthBomber]", File.ReadAllText(Path.Combine(Sim.RepoRoot(), "runtime", "sdl", "Resources", "defaults", "unit_tiles", "unit_tiles.txt")));
		}
	}
}
