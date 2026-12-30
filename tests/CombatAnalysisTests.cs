// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The COMBAT ANALYSIS window: its bonuses must multiply up to the strength that was rolled,
// it comes before the explosion, and only for the player's own battles when switched on.
// CIVONE_RENDER writes pictures, see OriginalGraphicsTests.

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Screens;
using CivOne.Screens.Dialogs;
using CivOne.Tasks;
using CivOne.Units;

namespace CivOne.Tests
{
	public class CombatAnalysisTests : IDisposable
	{
		private const int X = 40, Y = 25;

		public CombatAnalysisTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.CombatAnalysis = true;
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Sim.ClearTasks();
			Settings.Instance.CombatAnalysis = true;
			Settings.Instance.OriginalFolder = "";
			Canvas(320, 200);
		}

		private static void Canvas(int width, int height)
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			(runtime.CanvasWidth, runtime.CanvasHeight) = (width, height);
		}

		private static (Game g, Player us, Player them) Field(Terrain terrain = Terrain.Grassland1)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);   // or the map follows one of them
			for (int y = Y - 3; y <= Y + 3; y++)
			for (int x = X - 3; x <= X + 4; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			Map.Instance.ChangeTileType(X + 1, Y, terrain);
			Player us = g.HumanPlayer, them = g.Players.First(p => p is not null && p != us && g.PlayerNumber(p) != 0);
			us.Explore(X, Y, range: 6);
			us.DeclareWar(them);
			Sim.ClearTasks();
			return (g, us, them);
		}

		private static void Level(Game g, int level) =>
			typeof(Game).GetField("_difficulty", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(g, level);

		private static BaseUnit Put(Player p, UnitType type, int x)
		{
			var unit = (BaseUnit)Game.Instance.CreateUnit(type, x, Y, Game.Instance.PlayerNumber(p))!;
			unit.MovesLeft = unit.Move;
			return unit;
		}

		private static BattleReport Fight(BaseUnit attacker, IUnit defender)
		{
			BattleReport report = BattleReport.For(attacker, defender)!;
			Assert.True(report is not null);
			typeof(BaseUnit).GetMethods(BindingFlags.Instance | BindingFlags.NonPublic).Single(m => m.Name == "AttackOutcome")
				.Invoke(attacker, new object[] { attacker, defender, report! });
			return report!;
		}

		private static double Product(BattleReport.Side side) => side.Bonuses.Aggregate(side.Value * 8.0, (v, b) => v * (1 + b.Percent / 100.0));

		// attacker, defender, terrain; the defender's cover; both sides' lines.
		[Theory]
		[InlineData(UnitType.Cannon, UnitType.Musketeers, Terrain.Hills, "walls veteran", 64, 216, "Hills +100, City Walls +200, Veteran +50")]
		[InlineData(UnitType.Cannon, UnitType.Musketeers, Terrain.Grassland1, "fortify", 64, 36, "Grassland +0, Fortified +50")]
		[InlineData(UnitType.Cannon, UnitType.Musketeers, Terrain.Forest, "fortress", 64, 72, "Forest +50, Fortress +100")]
		[InlineData(UnitType.Artillery, UnitType.Musketeers, Terrain.Hills, "walls fortify", 96, 72, "Hills +100, Fortified +50")]
		[InlineData(UnitType.Bomber, UnitType.MechInf, Terrain.Hills, "city fortify", 96, 12, "Air attack -75")]
		[InlineData(UnitType.Bomber, UnitType.MechInf, Terrain.Hills, "sam fortify", 96, 54, "Air attack -75, Fortified +50, SAM Battery +200")]
		[InlineData(UnitType.Armor, UnitType.Bomber, Terrain.Grassland1, "walls", 80, 12, "City Walls +50")]
		[InlineData(UnitType.Armor, UnitType.Ironclad, Terrain.Grassland1, "city", 80, 32, "")]
		public void TheBonusesMakeTheStrengthThatWasRolled(UnitType attacker, UnitType defender, Terrain terrain, string cover, int attack, int defence, string lines)
		{
			(Game g, Player us, Player them) = Field(terrain);
			Level(g, 2);
			if (cover.Contains("fortress")) Map.Instance[X + 1, Y].Fortress = true;
			else if (cover.Contains("walls") || cover.Contains("sam") || cover.Contains("city"))
			{
				City city = g.AddCity(them, 0, X + 1, Y)!;
				if (cover.Contains("walls")) city.AddBuilding(new CityWalls());
				if (cover.Contains("sam")) city.AddBuilding(new SamBattery());
			}
			BaseUnit a = Put(us, attacker, X), d = Put(them, defender, X + 1);
			if (cover.Contains("fortify")) d.Fortify = true;
			if (cover.Contains("veteran")) d.Veteran = true;

			BattleReport r = Fight(a, d);
			Assert.Equal((attack, defence), (r.Attacker.Strength, r.Defender.Strength));
			Assert.Equal(lines, string.Join(", ", r.Defender.Bonuses.Select(b => $"{b.Text} {(b.Percent < 0 ? "" : "+")}{b.Percent}")));
			Assert.InRange(Product(r.Attacker), attack - 1, attack + 1);
			Assert.InRange(Product(r.Defender), defence - 1, defence + 1);
			(int own, int other) = Assert.Single(r.Rolls);
			Assert.Equal(r.AttackerWins, own > other);
			Assert.InRange(own, 0, attack - 1);
			Assert.InRange(other, 0, defence - 1);
		}

		[Fact]
		public void TheAttackersLinesAreThereToo()
		{
			(Game g, Player us, Player them) = Field();
			Level(g, 0);
			BaseUnit a = Put(us, UnitType.Cannon, X), d = Put(them, UnitType.Phalanx, X + 1);
			(a.Veteran, a.MovesLeft, a.PartMoves) = (true, 0, 2);
			BattleReport r = Fight(a, d);
			Assert.Equal("Veteran 50, Tired -33, Easy level 100", string.Join(", ", r.Attacker.Bonuses.Select(b => $"{b.Text} {b.Percent}")));
			Assert.Equal(128, r.Attacker.Strength);
		}

		[Fact]
		public void BarbariansInACityRollTwice()
		{
			(Game g, Player us, Player _) = Field();
			Level(g, 4);
			g.AddCity(us, 0, X + 1, Y);
			g.AddCity(us, 1, X + 1, Y + 3);
			BaseUnit d = Put(us, UnitType.Militia, X + 1);
			BattleReport r;
			do r = Fight(Put(g.GetPlayer(0), UnitType.Legion, X), d); while (r.Rolls.Count < 2);
			Assert.Equal(r.AttackerWins, r.Rolls[1].Attack >= r.Rolls[1].Defence);
			Assert.True(r.Twice);
		}

		[Fact]
		public void TheChanceIsWhatManyBattlesGive()
		{
			var dice = new Random(5);
			foreach ((int a, int d, bool twice) in new[] { (64, 72, false), (96, 24, false), (8, 96, false), (40, 24, true) })
			{
				int won = 0;
				for (int i = 0; i < 200000; i++)
					if (dice.Next(a) > dice.Next(d) && (!twice || dice.Next(a) >= dice.Next(d))) won++;
				Assert.InRange(BattleReport.Chance(a, d, twice) - won / 200000.0, -0.006, 0.006);
			}
		}

		private static string[] Waiting() => Sim.PendingTaskTypes().ToArray();

		// The whole way: an attack, the window, a key, the explosion, and only then the death.
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void AnyKeyClosesItAndTheExplosionFollows(bool weAttack)
		{
			(Game g, Player us, Player them) = Field();
			g.Animations = true;
			typeof(Game).GetField("_currentPlayer", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(g, g.PlayerNumber(weAttack ? us : them));
			var map = new GamePlay();
			Common.AddScreen(map);
			map.Update(0);   // the map learns its size with its first picture
			map.CenterOnPoint(X, Y);
			Assert.InRange(X, map.X, map.X + map.TilesX - 1);
			BaseUnit a = Put(weAttack ? us : them, UnitType.Armor, X), d = Put(weAttack ? them : us, UnitType.Militia, X + 1);
			Sim.ClearTasks();
			a.MoveTo(1, 0);
			for (int i = 0; i < 500 && Common.TopScreen is not CombatAnalysis; i++) GameTask.Update();
			Assert.True(Common.TopScreen is CombatAnalysis, "no window: " + string.Join(", ", Waiting()));
			Assert.True(g.GetUnits().Contains(a) && g.GetUnits().Contains(d), $"dead: {(g.GetUnits().Contains(a) ? "" : "attacker")} {(g.GetUnits().Contains(d) ? "" : "defender")}; animations {g.Animations}, visible {us.Visible(X + 1, Y)} {us.Visible(X, Y)}, map {Common.GamePlay?.X},{Common.GamePlay?.Y} {Common.GamePlay?.TilesX}x{Common.GamePlay?.TilesY}, waiting {string.Join(" ", Waiting())}");

			Common.TopScreen.KeyDown(new KeyboardEventArgs('x', KeyModifier.None));
			for (int i = 0; i < 20 && Common.TopScreen is not DestroyUnit; i++) GameTask.Update();
			Assert.True(Common.TopScreen is DestroyUnit, "no explosion: " + Common.TopScreen.GetType().Name);
			for (uint tick = 0; tick < 100 && Common.TopScreen is DestroyUnit; tick++) Common.TopScreen.Update(tick);
			Assert.True(g.GetUnits().Contains(a) != g.GetUnits().Contains(d), "one of the two dies");
		}

		[Fact]
		public void OnlyForOurOwnBattlesAndOnlyWhenSwitchedOn()
		{
			(Game g, Player us, Player them) = Field();
			Player other = g.Players.First(p => p is not null && p != us && p != them && g.PlayerNumber(p) != 0);
			BaseUnit a = Put(us, UnitType.Armor, X), d = Put(them, UnitType.Militia, X + 1), o = Put(other, UnitType.Militia, X + 2);
			Assert.True(BattleReport.For(a, d) is not null);
			Assert.True(BattleReport.For(d, a) is not null);
			Assert.True(BattleReport.For(o, d) is null);
			Settings.Instance.CombatAnalysis = false;
			Assert.True(BattleReport.For(a, d) is null);
		}

		[OriginalFilesFact]
		public void ItIsDrawnInTheColoursOf1991()
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Draw("1991");
		}

		[Fact]
		public void ItIsDrawnInHisColours() => Draw("his");

		private static void Draw(string name)
		{
			Canvas(320, 200);
			(Game g, Player us, Player them) = Field(Terrain.Hills);
			Level(g, 0);
			g.AddCity(them, 0, X + 1, Y)!.AddBuilding(new CityWalls());
			BaseUnit a = Put(us, UnitType.HydroEngineer, X), d = Put(them, UnitType.Musketeers, X + 1), c = Put(us, UnitType.Cannon, X);
			(c.Veteran, c.MovesLeft, c.PartMoves, d.Veteran) = (true, 0, 2, true);
			Save(Fight(c, d), name + "_most");
			Save(Fight(Put(g.GetPlayer(0), UnitType.Knights, X), Put(us, UnitType.Settlers, X - 1)), name + "_barbarian");
			// Every name must leave room for the number at the end of its column.
			foreach (IUnit u in Reflect.GetUnits())
				Assert.InRange(Resources.Instance.GetText(CombatAnalysis.Fit(((ICivilopedia)u).Name), 0, 15).Width, 1, 126 - 20 - 4 - Resources.Instance.GetText("99", 0, 15).Width);
		}

		[Theory]
		[InlineData(320, 200)]
		[InlineData(576, 360)]
		[InlineData(960, 600)]
		public void TheWholeWindowIsOnTheScreenAtEverySize(int width, int height)
		{
			(Game g, Player us, Player them) = Field(Terrain.Hills);
			BattleReport report = Fight(Put(us, UnitType.Cannon, X), Put(them, UnitType.Musketeers, X + 1));
			try
			{
				Canvas(width, height);
				var screen = new CombatAnalysis(report);
				screen.Update(0);
				Bytemap all = screen.Bitmap;
				var used = Enumerable.Range(0, all.Width * all.Height).Where(i => all[i % all.Width, i / all.Width] != 0).ToArray();
				int left = used.Min(i => i % all.Width), right = used.Max(i => i % all.Width);
				int top = used.First() / all.Width, bottom = used.Last() / all.Width;
				Assert.InRange(right - left, 300, 318);
				Assert.InRange(left - (width - 1 - right), -2, 2);
				Assert.InRange(top - (height - 1 - bottom), -2, 2);
			}
			finally { Canvas(320, 200); }
		}

		private static void Save(BattleReport report, string name)
		{
			var screen = new CombatAnalysis(report);
			screen.Update(0);
			Bytemap all = screen.Bitmap;
			int[] used = Enumerable.Range(0, all.Width * all.Height).Where(i => all[i % all.Width, i / all.Width] != 0).ToArray();
			Assert.True(used.First() / all.Width > 0 && used.Last() / all.Width < 199, "higher than the screen");
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is not string folder || folder == "") return;
			using FileStream f = File.Create(Path.Combine(folder, $"battle_{name}.ppm"));
			f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {all.Width} {all.Height} 255\n"));
			f.Write(all.ToByteArray().SelectMany(i => new[] { screen.Palette[i].R, screen.Palette[i].G, screen.Palette[i].B }).ToArray());
		}
	}
}
