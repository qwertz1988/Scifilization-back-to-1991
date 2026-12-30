// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Pikemen, Dragoons, Machine Gunners, Mobile SAM and Attack Helicopter (Dec 2026).

using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Original;
using CivOne.Units;
using Xunit;

namespace CivOne.Tests
{
	public class FiveUnitsTests
	{
		private static readonly UnitType[] Five = { UnitType.Pikemen, UnitType.Dragoons, UnitType.MachineGunners, UnitType.MobileSam, UnitType.AttackHelicopter };

		// Grass from 30 to 45, sea from 46 to 54. Neither side is the human, whose battles
		// wait for a screen.
		private static (Game g, Player us, Player them) AField(short seed = 1)
		{
			Sim.NewGame(width: 80, height: 50, seed: seed);
			Settings.Instance.Autopilot = false;
			Game g = Game.Instance;
			foreach (IUnit u in g.GetUnits().ToArray()) g.DisbandUnit(u);
			for (int y = 18; y <= 32; y++)
			for (int x = 28; x <= 56; x++)
				Map.Instance.ChangeTileType(x, y, x <= 45 ? Terrain.Grassland1 : Terrain.Ocean);
			Map.Instance.RecalculateContinentsIfDirty();
			Player[] ps = g.Players.Where(p => p is not null && g.PlayerNumber(p) != 0 && p != g.HumanPlayer).ToArray();
			foreach (Player p in ps.Take(2)) { p.Government = new Governments.Monarchy(); p.Explore(40, 25, range: 20); }
			ps[0].DeclareWar(ps[1]);
			Sim.ClearTasks();
			return (g, ps[0], ps[1]);
		}

		private static IUnit Put(Game g, Player p, UnitType type, int x, int y)
		{
			IUnit unit = g.CreateUnit(type, x, y, g.PlayerNumber(p))!;
			unit.MovesLeft = unit.Move;
			return unit;
		}

		private static int Call(string name, IUnit on, params object?[] args) =>
			(int)typeof(BaseUnit).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(on, args)!;
		private static int Attack(IUnit by, IUnit on) => Call("AttackStrength", by, on, false, null);
		private static int Defend(IUnit unit, IUnit against) => Call("DefendStrength", unit, unit, against);

		// Not Assert.Contains: when it fails, xunit prints the unit with its tile and pictures and dies.
		private static bool Alive(Game g, IUnit unit) => g.GetUnits().Contains(unit);

		private static void Move(IUnit unit, int dx, int dy) { unit.MoveTo(dx, dy); Sim.Settle(); }

		[Theory]
		[InlineData(UnitType.Pikemen, 1, 2, 1, 2, typeof(Feudalism), typeof(Gunpowder))]
		[InlineData(UnitType.Dragoons, 5, 2, 2, 5, typeof(Gunpowder), typeof(Automobile))]
		[InlineData(UnitType.MachineGunners, 2, 6, 1, 4, typeof(Steel), null)]
		[InlineData(UnitType.MobileSam, 6, 1, 2, 5, typeof(Rocketry), null)]
		[InlineData(UnitType.AttackHelicopter, 8, 3, 6, 8, typeof(Robotics), null)]
		public void TheNumbersAreTheOnesAgreedOn(UnitType type, int a, int d, int m, int price, System.Type needs, System.Type? ends)
		{
			Sim.EnsureRuntime();
			IUnit unit = Game.PeekUnit(type)!;
			Assert.Equal((a, d, m, price), (unit.Attack, unit.Defense, unit.Move, unit.Price));
			Assert.IsType(needs, unit.RequiredTech);
			Assert.Equal(ends, unit.ObsoleteTech?.GetType());
		}

		[Fact]
		public void EachHasItsPictureAndItsAdvanceNamesIt()
		{
			Sim.EnsureRuntime();
			foreach (IUnit unit in Five.Select(t => Game.PeekUnit(t)!))
			{
				Assert.True(NewArt.Has("book", unit.GetType().Name), unit.Name);
				Assert.True(NewUnitArt.Has(unit.Type), unit.Name);
				var advance = (BaseAdvance)unit.RequiredTech!;
				Assert.Contains(unit.Name.ToUpperInvariant(), string.Join(" ", advance.GetPageText(1)));
			}
		}

		[Fact]
		public void PikesHoldRidersAndNobodyElse()
		{
			(Game g, Player us, Player them) = AField();
			IUnit pikes = Put(g, us, UnitType.Pikemen, 40, 25);
			int plain = Defend(pikes, Put(g, them, UnitType.Legion, 41, 25));
			foreach (UnitType rider in new[] { UnitType.Cavalry, UnitType.Chariot, UnitType.Knights, UnitType.Dragoons })
				Assert.Equal(plain * 3 / 2, Defend(pikes, Put(g, them, rider, 41, 25)));
			Assert.Equal(plain, Defend(pikes, Put(g, them, UnitType.Armor, 41, 25)));
		}

		[Fact]
		public void TheSamIsStrongAgainstAircraftAndWeakAgainstTheRest()
		{
			(Game g, Player us, Player them) = AField();
			IUnit sam = Put(g, us, UnitType.MobileSam, 40, 25);
			foreach (UnitType flyer in new[] { UnitType.Bomber, UnitType.Fighter, UnitType.AttackHelicopter, UnitType.ReaperDrone })
				Assert.Equal(80, Defend(sam, Put(g, them, flyer, 41, 25)));
			Assert.Equal(Defend(Put(g, us, UnitType.Militia, 40, 26), Put(g, them, UnitType.Riflemen, 41, 26)), Defend(sam, Put(g, them, UnitType.Riflemen, 41, 26)));
		}

		[Fact]
		public void TheSamAttacksAParkedBomberAndNothingOnTheGround()
		{
			(Game g, Player us, Player them) = AField();
			IUnit sam = Put(g, us, UnitType.MobileSam, 40, 25);
			IUnit foot = Put(g, them, UnitType.Militia, 41, 25);
			Move(sam, 1, 0);
			Assert.True(Alive(g, foot), "foot is gone");
			Assert.True(Alive(g, sam), "sam is gone");
			Assert.Equal(2, sam.MovesLeft);

			IUnit bomber = Put(g, them, UnitType.Bomber, 39, 25);
			Move(sam, -1, 0);
			Assert.True(!Alive(g, bomber) || !Alive(g, sam), "they did not fight");
			// Others still cannot.
			IUnit armor = Put(g, us, UnitType.Armor, 35, 25), parked = Put(g, them, UnitType.Bomber, 34, 25);
			Move(armor, -1, 0);
			Assert.True(Alive(g, parked), "parked is gone");
			Assert.True(Alive(g, armor), "armor is gone");
		}

		[Theory]
		[InlineData(UnitType.MobileSam)]
		[InlineData(UnitType.AttackHelicopter)]
		public void NeitherTakesAnEmptyCity(UnitType type)
		{
			(Game g, Player us, Player them) = AField();
			City city = g.AddCity(them, 0, 41, 25)!;
			city.Size = 3;
			foreach (IUnit u in city.Tile.Units) g.DisbandUnit(u);
			IUnit unit = Put(g, us, type, 40, 25);
			Move(unit, 1, 0);
			Assert.Equal(g.PlayerNumber(them), city.Owner);
			Assert.Equal((40, 25), (unit.X, unit.Y));
		}

		[Fact]
		public void TheHelicopterFightsLikeAGroundUnitAndHuntsTanks()
		{
			(Game g, Player us, Player them) = AField();
			IUnit heli = Put(g, us, UnitType.AttackHelicopter, 40, 25);
			IUnit foot = Put(g, them, UnitType.Riflemen, 41, 25), tank = Put(g, us, UnitType.Armor, 40, 26);
			Assert.Equal(Defend(foot, tank), Defend(foot, heli));
			Assert.Equal(64, Attack(heli, foot));
			foreach (UnitType armoured in new[] { UnitType.Armor, UnitType.MechInf, UnitType.HoverTank })
				Assert.Equal(96, Attack(heli, Put(g, them, armoured, 42, 25)));
		}

		[Fact]
		public void FightersAreTwiceAsStrongAgainstItAndItCannotAnswer()
		{
			(Game g, Player us, Player them) = AField();
			IUnit heli = Put(g, us, UnitType.AttackHelicopter, 40, 25);
			foreach (UnitType hunter in new[] { UnitType.Fighter, UnitType.ReaperDrone })
			{
				IUnit h = Put(g, them, hunter, 41, 25);
				Assert.Equal(2 * Attack(h, Put(g, us, UnitType.Bomber, 39, 25)), Attack(h, heli));
				Move(heli, 1, 0);
				Assert.True(Alive(g, h), "h is gone");
				Assert.True(Alive(g, heli), "heli is gone");
				g.DisbandUnit(h);
			}
		}

		// Beats Militia with near certainty; a lost battle starts over.
		[Fact]
		public void ItAttacksTwiceAndFliesOn()
		{
			for (int attempt = 0; attempt < 20; attempt++)
			{
				(Game g, Player us, Player them) = AField((short)(attempt + 1));
				var heli = (AttackHelicopter)Put(g, us, UnitType.AttackHelicopter, 40, 25);
				for (int i = 0; i < 2; i++) { Put(g, them, UnitType.Militia, 41, 25); Move(heli, 1, 0); }
				if (!Alive(g, heli)) continue;
				Assert.Equal((2, 4), (heli.AttacksMade, (int)heli.MovesLeft));

				IUnit third = Put(g, them, UnitType.Militia, 41, 25);
				Move(heli, 1, 0);
				Assert.True(Alive(g, third), "third is gone");
				Assert.Equal(4, heli.MovesLeft);

				Move(heli, -1, 0);
				Assert.Equal((39, 3), (heli.X, (int)heli.MovesLeft));
				heli.NewTurn();
				Assert.Equal((0, 6), (heli.AttacksMade, (int)heli.MovesLeft));
				return;
			}
			Assert.Fail("it never won two battles running");
		}

		[Fact]
		public void ItLandsInTheOpenAndFliesOnNextTurn()
		{
			(Game g, Player us, Player _) = AField();
			IUnit heli = Put(g, us, UnitType.AttackHelicopter, 40, 25);
			for (int turn = 0; turn < 3; turn++)
			{
				for (int i = 0; i < 6; i++) Move(heli, turn % 2 == 0 ? -1 : 1, 0);
				Assert.True(Alive(g, heli), "heli is gone");
				Assert.Equal(0, heli.MovesLeft);
				heli.NewTurn();
				Assert.Equal(6, heli.MovesLeft);
			}
			heli.SkipTurn();
			Assert.True(Alive(g, heli), "heli is gone");
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void OverTheSeaItNeedsADeck(bool deck)
		{
			(Game g, Player us, Player _) = AField();
			IUnit heli = Put(g, us, UnitType.AttackHelicopter, 45, 25);
			if (deck) Put(g, us, UnitType.Carrier, 48, 25);
			for (int i = 0; i < 3; i++) Move(heli, 1, 0);
			Assert.True(Alive(g, heli), "heli is gone");
			heli.SkipTurn();
			Assert.Equal(deck, Alive(g, heli));
		}

		[Fact]
		public void ALandedOneCanBeAttackedFromTheGround()
		{
			(Game g, Player us, Player them) = AField();
			IUnit heli = Put(g, us, UnitType.AttackHelicopter, 40, 25), tank = Put(g, them, UnitType.Armor, 41, 25);
			Move(tank, -1, 0);
			Assert.True(!Alive(g, heli) || !Alive(g, tank), "they did not fight");
		}

		// ─── the computer players ────────────────────────────────────────────────

		private static void Assign(Player p, string method, IUnit unit) =>
			typeof(AI).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(AI.Instance(p), new object[] { unit });

		[Fact]
		public void TheComputersHelicopterHuntsTheTankAndNotFromTheSea()
		{
			(Game g, Player us, Player them) = AField();
			g.AddCity(us, 0, 36, 25)!.Size = 3;
			IUnit heli = Put(g, us, UnitType.AttackHelicopter, 36, 25);
			Put(g, them, UnitType.Militia, 37, 27);
			Put(g, them, UnitType.Armor, 40, 25);
			Assign(us, "FlyHelicopter", heli);
			Assert.Equal(new Point(40, 25), heli.Goto);

			// A ship six tiles out would leave it over water with nothing left.
			(g, us, them) = AField();
			g.AddCity(us, 0, 43, 25)!.Size = 3;
			heli = Put(g, us, UnitType.AttackHelicopter, 43, 25);
			Put(g, them, UnitType.Trireme, 49, 25);
			Assign(us, "FlyHelicopter", heli);
			Assert.True(heli.Goto.IsEmpty, $"sent to {heli.Goto}");
		}

		[Fact]
		public void TheComputersSamShootsWhatLandedBesideItAndElseGoesToACity()
		{
			(Game g, Player us, Player them) = AField();
			g.AddCity(us, 0, 36, 25)!.Size = 3;
			IUnit sam = Put(g, us, UnitType.MobileSam, 40, 25);
			Assign(us, "MoveSam", sam);
			Assert.Equal(new Point(36, 25), sam.Goto);
			sam.Goto = Point.Empty;
			Put(g, them, UnitType.Bomber, 41, 26);
			Assign(us, "MoveSam", sam);
			Assert.Equal(new Point(41, 26), sam.Goto);
		}

		// Four cities allow one helicopter and one SAM, and the SAM only when somebody flies.
		[Fact]
		public void AComputerAtWarPlansAHelicopterAndASamAgainstAircraft()
		{
			(Game g, Player p, City[] cities) = BomberTests.AnAirPowerAtWar();
			bool Plans<T>() => AI.Instance(p).ProductionPlan(cities[3]).Any(x => x is T);
			Assert.True(Plans<AttackHelicopter>(), "no helicopter");
			Assert.False(Plans<MobileSam>(), "a SAM against nobody");

			(g, p, cities) = BomberTests.AnAirPowerAtWar();   // who flies is asked once a turn
			Put(g, g.Players.First(x => x is not null && x != p && p.IsAtWar(x)), UnitType.Bomber, 38, 25);
			Assert.True(Plans<MobileSam>(), "no SAM");
			Put(g, p, UnitType.AttackHelicopter, 14, 25);
			Put(g, p, UnitType.MobileSam, 14, 25);
			Assert.False(Plans<AttackHelicopter>(), "a second helicopter");
			Assert.False(Plans<MobileSam>(), "a second SAM");
		}

		private static T Best<T>(Player p, string method) =>
			(T)typeof(AI).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(AI.Instance(p), null)!;

		[Fact]
		public void TheComputerChoosesTheNewFootAndHorse()
		{
			(Game _, Player p, Player _) = AField();
			foreach (IAdvance a in p.Advances.ToArray()) p.DeleteAdvance(a);
			p.AddAdvance(new BronzeWorking(), false);
			Assert.IsType<Phalanx>(Best<IUnit>(p, "BestDefender"));
			p.AddAdvance(new Feudalism(), false);
			Assert.IsType<Pikemen>(Best<IUnit>(p, "BestDefender"));
			p.AddAdvance(new Gunpowder(), false);
			Assert.IsType<Musketeers>(Best<IUnit>(p, "BestDefender"));
			Assert.IsType<Dragoons>(Best<IUnit>(p, "BestAttacker"));
			p.AddAdvance(new Conscription(), false);
			p.AddAdvance(new Steel(), false);
			Assert.IsType<MachineGunners>(Best<IUnit>(p, "BestDefender"));
		}
	}
}
