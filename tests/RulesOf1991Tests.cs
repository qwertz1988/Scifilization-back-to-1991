// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Rules of 1991 that came back in Dec 2026: war until a treaty, civil war, the barbarian
// leader's ransom, the SDI Defense. And a colour and a nation for each of fifteen civilizations.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Screens;
using CivOne.Tasks;
using CivOne.Units;
using Xunit;

namespace CivOne.Tests
{
	public class RulesOf1991Tests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

		private Game _game = null!;
		private Player _me = null!, _them = null!, _third = null!;

		private void World(int competition = 5)
		{
			Sim.NewGame(width: 80, height: 50, competition: competition);
			_game = Game.Instance;
			_game.WarUntilTreaty = true;
			_me = _game.HumanPlayer;
			Player[] others = _game.Players.Where(p => p is not null && p != _me && _game.PlayerNumber(p) != 0).ToArray();
			(_them, _third) = (others[0], others[1]);
			for (int x = 8; x < 72; x++)
			for (int y = 10; y < 36; y++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			Map.Instance.RecalculateContinentsIfDirty();
			_game.AddCity(_me, 0, 12, 20);
			Found(_them, 30, 20).AddBuilding(new Palace());
			Found(_third, 60, 30).AddBuilding(new Palace());
			// The rest live too, in a game of fifteen.
			if (competition > 5) foreach (Player p in others.Skip(2)) Found(p, 8 + 4 * _game.PlayerNumber(p), 34);
			foreach (IUnit u in _game.GetUnits()) _game.DisbandUnit(u);
			Close();
		}

		private City Found(Player p, int x, int y)
		{
			City c = _game.AddCity(p, _game.GetCities().Length, x, y)!;
			c.Size = 3;
			return c;
		}

		public void Dispose()
		{
			Settings.Instance.Autopilot = false;
			Close();
		}

		private static void Close()
		{
			Sim.ClearTasks();
			foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
		}

		private IUnit Unit(Player owner, UnitType type, int x, int y) => _game.CreateUnit(type, x, y, _game.PlayerNumber(owner))!;

		private static bool Nation(Player p) => p is not null && BaseCivilization.IsNation(p.Civilization.Id);

		private void Step(IUnit unit, int dx, int dy)
		{
			typeof(Game).GetField("_currentPlayer", Any)!.SetValue(_game, unit.Owner);
			unit.MovesLeft = 1;
			unit.MoveTo(dx, dy);
		}

		// ── war until a treaty ───────────────────────────────────────────────

		[Fact]
		public void MeetingARivalIsWarUntilATreatyAndBringsAnEmissary()
		{
			World();
			Assert.False(_me.IsAtWar(_them));   // unmet
			IUnit mine = Unit(_me, UnitType.Militia, 20, 20);
			Unit(_them, UnitType.Militia, 21, 20);
			Sim.ClearTasks();
			Emissary.UnitMoved(mine);

			Assert.True(_me.IsAtWar(_them) && _them.IsAtWar(_me));
			Assert.True(_me.WithoutTreaty(_them));
			Assert.False(_game.StartedWarWith(_game.PlayerNumber(_me), _game.PlayerNumber(_them)));
			Assert.False(_game.StartedWarWith(_game.PlayerNumber(_them), _game.PlayerNumber(_me)));
			Assert.Single(Sim.PendingTaskTypes().Where(t => t.Contains("Show")));

			_me.MakePeace(_them);
			Assert.False(_me.WithoutTreaty(_them));
			Emissary.UnitMoved(mine);
			Assert.False(_me.IsAtWar(_them), "a second meeting began the war again");
		}

		[Fact]
		public void ACityMeetsToo()
		{
			World();
			Emissary.UnitMoved(Unit(_me, UnitType.Militia, 29, 20));
			Assert.True(_me.IsAtWar(_them));
		}

		[Fact]
		public void AnOldGameStaysInItsPeace()
		{
			World();
			_game.WarUntilTreaty = false;
			Unit(_them, UnitType.Militia, 21, 20);
			Emissary.UnitMoved(Unit(_me, UnitType.Militia, 20, 20));
			Assert.False(_me.IsAtWar(_them));
		}

		[Fact]
		public void AnAttackMakesADeclaredWarOfIt()
		{
			World();
			_me.MeetAtWar(_them);
			_me.DeclareWar(_them);
			Assert.False(_me.WithoutTreaty(_them));
			Assert.True(_game.StartedWarWith(_game.PlayerNumber(_me), _game.PlayerNumber(_them)));
		}

		[Fact]
		public void RivalsMostlySignATreatyWhenTheyMeet()
		{
			World();
			Emissary.FirstContact(_them, _third);   // equals: nobody is clearly the stronger
			Assert.True(_them.HasMet(_third));
			Assert.False(_them.IsAtWar(_third));
			Assert.True(_them.HasPeaceTreaty(_third) && _third.HasPeaceTreaty(_them));
		}

		[Fact]
		public void MeetingsWarsAndEmbargoesSurviveASave()
		{
			World();
			_me.MeetAtWar(_them);
			_them.SetEmbargo(_third, 7);
			byte them = _game.PlayerNumber(_them), third = _game.PlayerNumber(_third);
			string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"rules1991_{Guid.NewGuid():N}.cos");
			try
			{
				_game.SaveCos(path);
				Sim.ResetState();
				Assert.True(Game.LoadCos(path));
				Game g = Game.Instance;
				Assert.True(g.WarUntilTreaty);
				Assert.True(g.HumanPlayer.HasMet(g.GetPlayer(them)) && g.HumanPlayer.WithoutTreaty(g.GetPlayer(them)));
				Assert.False(g.HumanPlayer.HasMet(g.GetPlayer(third)));
				Assert.Equal(7, g.GetPlayer(them).EmbargoEntries.Single(e => e.Key == third).Value);
				Assert.True(g.GetPlayer(third).TradeSuspended(g.GetPlayer(them)));
			}
			finally { System.IO.File.Delete(path); }
		}

		// ── civil war ────────────────────────────────────────────────────────

		// They hold a capital and `more` other cities; the third civ's soldier walks into it.
		private Player[] CapitalFalls(int more)
		{
			for (int i = 0; i < more; i++) Found(_them, 34 + 4 * (i % 5), 14 + 5 * (i / 5));
			foreach (City c in _them.Cities) if (!c.HasBuilding<Palace>()) Unit(_them, UnitType.Militia, c.X, c.Y);
			_them.DeclareWar(_third);
			_them.Gold = 200;
			Sim.ClearTasks();
			City capital = _them.Cities.Single(c => c.HasBuilding<Palace>());
			Player[] before = _game.Players.ToArray();
			IUnit soldier = Unit(_third, UnitType.Legion, capital.X - 1, capital.Y);
			Settings.Instance.Autopilot = true;
			Step(soldier, 1, 0);
			for (int i = 0; i < 400 && capital.Owner != _game.PlayerNumber(_third); i++)
			{
				(soldier as BaseUnit)?.Movement?.GetType().GetMethod("Update", Any)?.Invoke(soldier.Movement, null);
				GameTask.Update();
			}
			Assert.Equal(_game.PlayerNumber(_third), capital.Owner);
			return _game.Players.Where(p => !before.Contains(p)).ToArray();
		}

		[Fact]
		public void TheFallOfACapitalSplitsALargeEmpire()
		{
			World();
			_them.AddAdvance(new Alphabet(), false);
			Player[] arrived = CapitalFalls(more: 8);

			Player rebels = Assert.Single(arrived);
			Assert.True(Nation(rebels));
			Assert.Equal(4, rebels.Cities.Length);
			Assert.Equal(4, _them.Cities.Length);
			Assert.True(rebels.HasAdvance<Alphabet>());
			Assert.Equal(1, rebels.Cities.Count(c => c.HasBuilding<Palace>()));
			Assert.True(rebels.IsAtWar(_them));
			Assert.True(rebels.Gold == 100 && _them.Gold == 100, $"{rebels.Gold} and {_them.Gold}");
			// The garrisons went over with their cities.
			Assert.True(rebels.Cities.All(c => c.Tile.Units.Length > 0 && c.Tile.Units.All(u => u.Owner == c.Owner)));
		}

		// More than four cities with the capital, as in 1991 (the user, Dec 2026; it was six others).
		[Fact]
		public void FourOtherCitiesAreEnough()
		{
			World();
			Player rebels = Assert.Single(CapitalFalls(more: 4));
			Assert.Equal((2, 2), (rebels.Cities.Length, _them.Cities.Length));
		}

		[Fact]
		public void ASmallEmpireStaysWhole()
		{
			World();
			Assert.Empty(CapitalFalls(more: 3));
		}

		[Fact]
		public void NoSixteenthCivilization()
		{
			World(competition: 15);
			Assert.Equal(Game.MostCivilizations, _game.Players.ToArray().Count(p => Nation(p) && !p.IsDestroyed()));
			Assert.Empty(CapitalFalls(more: 8));
		}

		// ── ransom ───────────────────────────────────────────────────────────

		private static void Kill(IUnit unit, Player? credit) =>
			typeof(DestroyUnit).GetMethod("Kill", Any)!.Invoke(null, new object?[] { unit, true, credit });

		[Fact]
		public void ABarbarianLeaderCaughtAlonePays100()
		{
			World();
			_me.Gold = 10;
			Kill(_game.CreateUnit(UnitType.Diplomat, 20, 20, 0)!, _me);
			Assert.Equal(110, _me.Gold);

			// In company it is a battle, a rival's diplomat is no leader, and one who simply
			// goes away pays nobody.
			IUnit leader = _game.CreateUnit(UnitType.Diplomat, 20, 20, 0)!;
			_game.CreateUnit(UnitType.Legion, 20, 20, 0);
			Kill(leader, _me);
			Kill(Unit(_them, UnitType.Diplomat, 22, 20), _me);
			Kill(_game.CreateUnit(UnitType.Diplomat, 20, 20, 0)!, null);
			Assert.Equal(110, _me.Gold);
		}

		// ── SDI Defense ──────────────────────────────────────────────────────

		[Theory]
		[InlineData(true, 30, 20, true)]     // the city itself
		[InlineData(true, 30, 21, true)]     // beside it
		[InlineData(true, 30, 22, false)]    // two squares off
		[InlineData(false, 30, 20, false)]   // a city without one
		public void AnSdiDefenseStopsTheBomb(bool shield, int x, int y, bool stopped)
		{
			World();
			_me.DeclareWar(_them);
			City city = _them.Cities.Single();
			if (shield) city.AddBuilding(new SdiDefense());
			Unit(_them, UnitType.Militia, x, y);
			IUnit bomb = Unit(_me, UnitType.Nuclear, x - 1, y);
			Sim.ClearTasks();
			Step(bomb, 1, 0);

			Assert.Equal(stopped, !_game.GetUnits().Any(u => u is Nuclear));
			Assert.Equal(stopped, !Sim.PendingTaskTypes().Any(t => t.Contains("Show")));
		}

		[Fact]
		public void SuperconductorAllowsTheSdiDefense()
		{
			World();
			Assert.False(_me.ProductionAvailable(new SdiDefense()));
			_me.AddAdvance(new SuperConductor(), false);
			Assert.True(_me.ProductionAvailable(new SdiDefense()));
		}

		// ── embargo ──────────────────────────────────────────────────────────

		[Fact]
		public void AnEmbargoSuspendsTradeAndEnds()
		{
			World();
			_them.SetEmbargo(_third, 2);
			Assert.True(_them.TradeSuspended(_third) && _third.TradeSuspended(_them));
			Assert.False(_them.TradeSuspended(_me));
			_them.NewTurn();
			_them.NewTurn();
			Assert.False(_third.TradeSuspended(_them));
		}

		// ── nations and colours ──────────────────────────────────────────────

		public static IEnumerable<object[]> Maps() => new[]
		{
			new object[] { "generated", (short)1 }, new object[] { "generated", (short)2 }, new object[] { "earth-standard", (short)3 },
			new object[] { "earth-standard", (short)4 }, new object[] { "earth-epic", (short)5 }, new object[] { "earth-epic", (short)6 }
		};

		[Theory]
		[MemberData(nameof(Maps))]
		public void FifteenCivilizationsEachWithANationAColourAndSettlers(string map, short seed)
		{
			Sim.NewGame(competition: 15, map: map, seed: seed);
			Game g = Game.Instance;
			Player[] civs = g.Players.Where(p => p is not null && g.PlayerNumber(p) != 0).ToArray();
			Assert.Equal(15, civs.Length);
			Assert.All(civs, p => Assert.True(Nation(p)));
			Assert.Equal(15, civs.Select(p => p.Civilization.Id).Distinct().Count());
			Assert.Equal(15, civs.Select(p => Common.ColourLight[g.PlayerNumber(p)]).Distinct().Count());
			Assert.All(civs, p => Assert.True(g.GetUnits().Any(u => u.Owner == g.PlayerNumber(p) && u is Settlers), $"{p.TribeName} has no settlers"));
			var starts = civs.Select(p => g.GetUnits().First(u => u.Owner == g.PlayerNumber(p))).Select(u => (u.X, u.Y)).ToArray();
			Assert.Equal(15, starts.Distinct().Count());
		}

		[Fact]
		public void TwentyFourPlayersTwentyFourFills()
		{
			Sim.EnsureRuntime();
			byte[] fills = Enumerable.Range(0, Common.ColourLight.Length).Select(i => Common.ColourLight[i]).ToArray();
			Assert.Equal(24, fills.Length);
			Assert.Equal(24, fills.Distinct().Count());
			using var palette = Common.DefaultPalette;
			var rgb = fills.Select(f => (palette[f].R, palette[f].G, palette[f].B)).ToArray();
			Assert.Equal(24, rgb.Distinct().Count());
			for (int i = 0; i < 24; i++)
			{
				var dark = palette[Common.ColourDark[i]];
				Assert.NotEqual(rgb[i], (dark.R, dark.G, dark.B));
			}
		}

		[Theory]
		[InlineData("German", 3)]
		[InlineData("French", 3)]
		[InlineData("American", 5)]
		[InlineData("Incan", 4)]
		public void TheNationsOf1991AreBack(string name, int seat)
		{
			Sim.EnsureRuntime();
			ICivilization civ = Common.Civilizations.Single(c => c.Name == name);
			Assert.Equal(seat, civ.PreferredPlayerNumber);
			Assert.Equal(40, civ.CityNames.Length);
			Assert.NotEqual((0, 0), Game.TestEarthCentroid((Civilization)civ.Id));
			Sim.NewGame(competition: 7, human: civ);
			Assert.Equal(name, Game.Instance.HumanPlayer.Civilization.Name);
			// The first city bears the nation's own first name: the name blocks still line up.
			City city = Game.Instance.AddCity(Game.Instance.HumanPlayer, Game.Instance.CityNameId(Game.Instance.HumanPlayer),
				Game.Instance.GetUnits().First(u => u.Owner == Game.Instance.PlayerNumber(Game.Instance.HumanPlayer)).X,
				Game.Instance.GetUnits().First(u => u.Owner == Game.Instance.PlayerNumber(Game.Instance.HumanPlayer)).Y)!;
			Assert.Equal(civ.CityNames[0], city.Name);
		}
	}
}
