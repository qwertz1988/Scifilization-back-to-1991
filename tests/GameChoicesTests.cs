// CivOne tests
//
// What a new game contains (the user, Dec 2026): asked on one page after the other, kept with
// the game, and each choice does what its help text says.
// CIVONE_RENDER writes the pages, see OriginalGraphicsTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics.Sprites;
using CivOne.Leaders;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Tests
{
	public class GameChoicesTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
		private const Choices Of1991 = Choices.Palace | Choices.WarUntilTreaty | Choices.CivilWar;

		public GameChoicesTests()
		{
			Sim.EnsureRuntime();
			Defaults();
		}

		private static void Defaults()
		{
			Settings s = Settings.Instance;
			s.Aliens = s.NewAdvances = s.OriginalGraphics = true;
			s.Victories = Victories.All;
			s.Choices = Choices.Default;
			s.Competition = 7;
			s.OriginalFolder = "";
			s.Autopilot = false;
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Defaults();
		}

		private static Game AGame(Choices choices = Of1991, bool aliens = false, bool advances = false, int competition = 7)
		{
			Settings s = Settings.Instance;
			(s.Choices, s.Aliens, s.NewAdvances) = (choices, aliens, advances);
			Sim.NewGame(width: 80, height: 50, competition: competition);
			return Game.Instance;
		}

		private static void KnowsAll(Player p)
		{
			foreach (IAdvance a in Common.Advances.Where(a => a is not FutureTech && !p.Advances.Contains(a))) p.AddAdvance(a, false);
		}

		// ── the pages ────────────────────────────────────────────────────────

		private sealed class Pages
		{
			internal readonly GameChoices Screen;
			internal int Civilizations;
			internal bool WentBack;
			internal Pages(int most = 15)
			{
				Sim.ResetState();
				Map.Instance.Generate(width: 80, height: 50);
				Screen = new GameChoices(most, n => Civilizations = n, () => WentBack = true);
				Common.AddScreen(Screen);
			}
			private object Field(string name) => typeof(GameChoices).GetField(name, Any)!.GetValue(Screen)!;
			private object Page => ((Array)Field("_pages")).GetValue((int)Field("_page"))!;
			private static object Get(object of, string name) => of.GetType().GetField(name, Any)!.GetValue(of)!;
			internal string Title => (string)Get(Page, "Title");
			internal string[] Rows => ((Array)Field("_rows")).Cast<object>().Select(r => (string)Get(r, "Text")).ToArray();
			internal bool Enabled(string row) => (bool)Get(((Array)Field("_rows")).GetValue(Array.IndexOf(Rows, row))!, "Enabled");
			internal string Marked => Rows[(int)Field("_cursor")];
			internal void Press(Key key) { Screen.KeyDown(new KeyboardEventArgs(key, KeyModifier.None)); if (Common.Screens.Contains(Screen)) Screen.Update(0); }
			internal void Choose(string start)
			{
				int steps = 0;
				while (!Marked.StartsWith(start)) { Press(Key.Down); Assert.True(steps++ < 30, $"no '{start}' on {Title}: {string.Join("|", Rows)}"); }
				Press(Key.Enter);
			}
			internal string Go(string answer) { Choose(answer); return Title; }
		}

		[Fact]
		public void EveryQuestionIsAskedOnItsOwnPage()
		{
			var p = new Pages();
			Assert.Equal("Nations", p.Title);               // no style without the files of 1991
			Assert.Equal("All nations", p.Marked);
			Assert.Equal("Civilizations", p.Go("The 14"));
			Assert.Equal(("14 civilizations", "7 civilizations"), (p.Rows[0], p.Marked));
			Assert.Equal("Units and wonders", p.Go("9 civ"));
			Assert.Equal(new[] { "Only 1991", "Everything" }, p.Rows);
			Assert.Equal("Everything", p.Marked);
			Assert.Equal("Land", p.Go("Only 1991"));
			Assert.Equal("Land", p.Go("Resources"));        // switched off, and the page stays
			Assert.Equal("Story", p.Go("Continue"));
			Assert.Equal("Story", p.Go("Aliens"));
			Assert.Equal("Rules", p.Go("Continue"));
			Assert.Equal("Ways to win", p.Go("Continue"));
			Assert.False(p.Enabled("The Dome"));
			Assert.True(p.Enabled("Culture") && p.Enabled("Colony in space"));
			Assert.Equal("Your game", p.Go("Continue"));    // no palace without the pictures of 1991
			p.Choose("Yes");

			Assert.Equal(9, p.Civilizations);
			Settings s = Settings.Instance;
			Assert.Equal((Choices.Default & ~(Choices.AllNations | Choices.Resources), false, false, Victories.All, 9), (s.Choices, s.Aliens, s.NewAdvances, s.Victories, s.Competition));
			Assert.DoesNotContain(p.Screen, Common.Screens);
		}

		[Fact]
		public void TheSummaryLeadsBackToAnAnswer()
		{
			var p = new Pages();
			p.Choose("All nations");
			Assert.Equal("15 civilizations", p.Rows[0]);
			p.Choose("15");
			p.Choose("Everything");
			for (int i = 0; i < 4; i++) p.Choose("Continue");
			Assert.Equal("Your game", p.Title);
			Assert.Equal("Nations", p.Go("Nations"));
			Assert.Equal("Your game", p.Go("The 14"));
			Assert.Contains("Civilizations: 14", p.Rows);    // no fifteenth nation any more
			p.Choose("Story");
			p.Press(Key.Escape);
			Assert.Equal("Your game", p.Title);
			for (int i = 0; i < 8; i++) p.Press(Key.Escape);
			Assert.True(p.WentBack);
			Assert.Equal(Choices.Default, Settings.Instance.Choices);   // nothing kept
		}

		// The style is only the look (the user, 2026-12-31): it changes as soon as it is marked, and
		// no other answer changes with it, whichever way round.
		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheStyleIsOnlyTheLook(bool was1991)
		{
			Settings s = Settings.Instance;
			s.OriginalFolder = OriginalFilesFactAttribute.Folder;
			s.OriginalGraphics = was1991;
			(s.Choices, s.Aliens, s.NewAdvances, s.Victories, s.Competition) = (Of1991 | Choices.NewTerrains, true, false, Victories.Culture, 5);
			string[] looks = { "Scifilization by Werneburg", "Scifilization 1991" };
			var p = new Pages();
			Assert.Equal(("Style", looks[was1991 ? 1 : 0]), (p.Title, p.Marked));
			Assert.Equal(looks, p.Rows);
			p.Press(Key.Down);
			Assert.Equal(!was1991, OriginalTheme.Active);
			p.Press(Key.Escape);                              // only tried
			Assert.True(p.WentBack);
			Assert.Equal(was1991, OriginalTheme.Active);

			p = new Pages();
			Assert.Equal("Nations", p.Go(looks[was1991 ? 0 : 1]));
			Assert.Equal("The 14 of 1991", p.Marked);
			for (int i = 0; p.Title != "Your game" && i < 20; i++) { if (p.Rows[0] == "Continue") p.Choose("Continue"); else p.Press(Key.Enter); }
			Assert.Equal(!was1991, p.Rows.Any(r => r.StartsWith("Palace")));
			Assert.Equal("Style", p.Go("Style"));
			Assert.Equal("Your game", p.Go(looks[was1991 ? 0 : 1]));   // the other answers stay
			p.Choose("Yes");
			Assert.Equal((Of1991 | Choices.NewTerrains, true, false, Victories.Culture, 5), (s.Choices, s.Aliens, s.NewAdvances, s.Victories, s.Competition));
			Assert.Equal(!was1991, OriginalTheme.Active);
		}

		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void EveryPageFitsTheSmallScreen(bool original)
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Settings.Instance.OriginalGraphics = original;
			var p = new Pages();
			int shots = 0;
			while (true)
			{
				string first = p.Marked;
				do
				{
					p.Screen.Update(0);
					Render(p.Screen, $"choices_{(original ? "1991" : "his")}_{shots++:00}");
					string help = (string)Help(p);
					Assert.True(NewGame.WrapToWidth(help, 296).Length <= (p.Title == "Ways to win" ? 6 : 4), $"{p.Title}: {help}");
					foreach (string row in p.Rows) Assert.True(Graphics.Resources.Instance.GetTextSize(0, row).Width <= 182, $"{row}: {Graphics.Resources.Instance.GetTextSize(0, row).Width}");
					p.Press(Key.Down);
				} while (p.Marked != first);
				Assert.Equal(original, OriginalTheme.Active);
				if (p.Title == "Your game") break;
				if (p.Rows[0] == "Continue") p.Choose("Continue"); else p.Press(Key.Enter);
			}
			Assert.True(shots > 40);
			Assert.Equal(original, p.Rows.Any(r => r.StartsWith("Palace")));
		}

		private static string Help(Pages p)
		{
			object screen = p.Screen;
			var rows = (Array)typeof(GameChoices).GetField("_rows", Any)!.GetValue(screen)!;
			object row = rows.GetValue((int)typeof(GameChoices).GetField("_cursor", Any)!.GetValue(screen)!)!;
			return (string)row.GetType().GetField("Help", Any)!.GetValue(row)!;
		}

		private static void Render(IScreen screen, string name)
		{
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is not string folder) return;
			using var file = File.Create(Path.Combine(folder, name + ".ppm"));
			int w = screen.Bitmap.Width, h = screen.Bitmap.Height;
			file.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {w} {h} 255\n"));
			for (int y = 0; y < h; y++)
			for (int x = 0; x < w; x++)
			{
				var c = screen.Palette[screen.Bitmap[x, y]];
				file.Write(new[] { c.R, c.G, c.B });
			}
		}

		// From the difficulty to the first turn, by the keyboard as a player does it.
		[Fact]
		public void ANewGameTakesTheAnswers()
		{
			Sim.ResetState();
			Map.Instance.Generate(width: 80, height: 50);
			(Settings.Instance.Choices, Settings.Instance.Aliens, Settings.Instance.NewAdvances, Settings.Instance.Victories) = (Of1991, false, false, Victories.Economy | Victories.Diaspora);
			Sim.ClearTasks();
			var screen = new NewGame();
			Common.AddScreen(screen);
			uint tick = 0;
			void Until(Func<bool> done, string what)
			{
				for (int i = 0; !done(); i++)
				{
					Assert.True(i < 3000, $"never reached {what}");
					foreach (IScreen s in Common.Screens.ToArray()) s.Update(tick++);
					if (!Map.Instance.Ready) System.Threading.Thread.Sleep(5);
				}
			}
			void Enter() => Common.TopScreen.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None));

			Until(() => Common.TopScreen is Menu, "the difficulty");
			Enter();
			Until(() => Common.TopScreen is GameChoices, "the choices");
			var choices = (GameChoices)Common.TopScreen;
			choices.KeyDown(new KeyboardEventArgs(Key.Escape, KeyModifier.None));   // back to the difficulty
			Until(() => Common.TopScreen is Menu, "the difficulty again");
			Enter();
			Until(() => Common.TopScreen is GameChoices, "the choices again");
			for (int i = 0; Common.TopScreen is GameChoices && i < 20; i++) Enter();
			Until(() => Common.TopScreen is Menu, "the tribes");
			Assert.Equal(14, ((Menu)Common.TopScreen).Items.Count);
			Enter();
			Until(() => Common.TopScreen is Input, "the name");
			Enter();
			Until(() => Game.Started, "the game");
			Game g = Game.Instance;
			Assert.Equal((Of1991, false, false, Victories.Economy | Victories.Diaspora), (g.Choices, g.Aliens, g.NewAdvances, g.Victories));
			Assert.True(g.WarUntilTreaty);
			Assert.Equal(7, g.Players.Count(p => g.PlayerNumber(p) != 0));
			Assert.DoesNotContain(Map.Instance.AllTiles(), t => t is ForestedHills);
		}

		// The screens behind the questions take on a look that was changed there.
		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheTribesAreShownInTheNewLook(bool was1991)
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Settings.Instance.OriginalGraphics = was1991;
			Sim.ResetState();
			Map.Instance.Generate(width: 80, height: 50);
			Sim.ClearTasks();
			var screen = new NewGame();
			Common.AddScreen(screen);
			uint tick = 0;
			void Until(Func<bool> done)
			{
				for (int i = 0; !done(); i++)
				{
					Assert.True(i < 3000, "stuck");
					foreach (IScreen s in Common.Screens.ToArray()) s.Update(tick++);
					if (!Map.Instance.Ready) System.Threading.Thread.Sleep(5);
				}
			}
			void Press(Key key) => Common.TopScreen.KeyDown(new KeyboardEventArgs(key, KeyModifier.None));
			Until(() => Common.TopScreen is Menu);
			Press(Key.Enter);
			Until(() => Common.TopScreen is GameChoices);
			Press(Key.Down);
			for (int i = 0; Common.TopScreen is GameChoices && i < 20; i++) Press(Key.Enter);
			Until(() => Common.TopScreen is Menu);
			for (int i = 0; i < 4; i++) foreach (IScreen s in Common.Screens.ToArray()) s.Update(tick++);
			Render(screen, $"tribes_{!was1991}");
			Render(Common.TopScreen, $"tribes_menu_{!was1991}");
			Assert.Equal(!was1991, OriginalTheme.Active);
			Assert.Equal(!was1991, (bool)typeof(NewGame).GetField("_original", Any)!.GetValue(screen)!);
		}

		// ── what they do ─────────────────────────────────────────────────────

		[Fact]
		public void TheChoicesAreSavedWithTheGame()
		{
			Game g = AGame(Of1991 | Choices.NewTerrains);
			g.Choices |= Choices.WarUntilTreaty;
			Choices before = g.Choices;
			string path = Path.Combine(Settings.Instance.SavesDirectory, "choices.cos");
			g.SaveCos(path);
			Settings.Instance.Choices = Choices.All;
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal(before, Game.Instance.Choices);

			// A save from before: everything that was always there, and the three old settings.
			File.WriteAllText(path, System.Text.RegularExpressions.Regex.Replace(File.ReadAllText(path), @"(?im)^\s*choices:.*\n", ""));
			Settings.Instance.Choices = Choices.Palace;
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal(Choices.All & ~(Choices.CursedWonders | Choices.ProductionPenalty | Choices.NuclearBalance), Game.Instance.Choices | Choices.WarUntilTreaty);
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void OnlyWhat1991HadCanBeBuilt(bool everything)
		{
			Game g = AGame(advances: everything);
			Player p = g.HumanPlayer;
			KnowsAll(p);
			string[] can = Reflect.GetProduction().Where(p.ProductionAvailable).Select(x => x.GetType().Name).ToArray();
			foreach (string name in new[] { nameof(Pikemen), nameof(Explorer), nameof(HoverTank), nameof(Harbour), nameof(Stonehenge), nameof(SewerSystem) })
			{
				IProduction it = Reflect.GetProduction().First(x => x.GetType().Name == name);
				Assert.Equal(everything, Game.Allows(it, p.Civilization));
				if (!everything) Assert.DoesNotContain(name, can);
			}
			foreach (string name in new[] { nameof(MechInf), nameof(Fighter), nameof(Temple), nameof(CureForCancer), nameof(UnitedNations) })
				if (!everything) Assert.Contains(name, can);
			City city = g.AddCity(p, 0, 40, 25) ?? p.Cities.First();
			city.Size = 12;
			city.AddBuilding(new Aqueduct());
			Assert.Equal(everything, city.GrowthBlocked);
		}

		[Fact]
		public void TheAliensBringTheirBuildingsIntoAGameOf1991()
		{
			AGame(aliens: true);
			Assert.True(Game.Allows(new Observatory()) && Game.Allows(new DomeCommandHub()));
			Assert.False(Game.Allows(new Stonehenge()));
			AGame(aliens: false);
			Assert.False(Game.Allows(new Observatory()));
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void WithoutResourcesTheBonusesAreThoseOf1991(bool resources)
		{
			Game g = AGame(resources ? Choices.Resources : Choices.None, advances: true);
			ITile Put(Terrain type)
			{
				(int x, int y) = (from yy in Enumerable.Range(5, 40) from xx in Enumerable.Range(0, 80) where Map.Instance.TileIsSpecial(xx, yy) && !BaseTile.SecondSeam(xx, yy) select (xx, yy)).First();
				Map.Instance.ChangeTileType(x, y, type);
				return Map.Instance[x, y];
			}
			ITile mountain = Put(Terrain.Mountains);
			Assert.Equal(resources ? StrategicResource.Iron : StrategicResource.None, Game.ResourceAt(mountain));
			Assert.Equal(resources ? 0 : 6, mountain.Trade);
			Assert.Same(resources ? MapTile.Iron : MapTile.RiverGold, MapTile.TileSpecial(mountain));
			Assert.Equal(resources ? "Iron" : "Gold", Overlay.TerrainLabel(mountain));
			ITile desert = Put(Terrain.Desert);
			Assert.Equal(resources ? 0 : 3, desert.Food);
			Assert.Equal(resources ? 4 : 1, desert.Shield);
			Assert.NotNull(MapTile.TileSpecial(desert)!.Bitmap);
			var river = (River)Put(Terrain.River);
			Assert.Equal(resources, river.Gold);
			Assert.Equal(resources, Game.RequiredResource(new Cannon()) != StrategicResource.None);
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void WoodedHillsBecomeHills(bool terrains)
		{
			AGame(terrains ? Choices.NewTerrains : Choices.None);
			Assert.Equal(terrains, Map.Instance.AllTiles().Any(t => t is ForestedHills));
			Assert.Contains(Map.Instance.AllTiles(), t => t is Hills && t.Special == Map.Instance.TileIsSpecial(t.X, t.Y));
		}

		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void NobodyBuildsTheNewImprovements(bool improvements)
		{
			Game g = AGame(improvements ? Choices.NewImprovements : Choices.None, advances: true);
			Player p = g.CurrentPlayer;
			KnowsAll(p);
			ITile land = Map.Instance.AllTiles().First(t => t is Plains && t.Units.Length == 0 && !t.Hut);
			var settlers = (Settlers)g.CreateUnit(UnitType.Settlers, land.X, land.Y, g.PlayerNumber(p))!;
			Map.Instance.ChangeTileType(settlers.X, settlers.Y, Terrain.Hills);
			Assert.Equal(improvements, settlers.BuildTerrace());
		}

		[Theory]
		[InlineData(false, 14)]
		[InlineData(true, 15)]
		public void TheNationsOf1991AreAmongThemselves(bool all, int competition)
		{
			Game g = AGame(all ? Choices.AllNations : Choices.None, competition: competition);
			ICivilization[] nations = g.Players.Where(p => g.PlayerNumber(p) != 0).Select(p => p.Civilization).ToArray();
			Assert.Equal(competition, nations.Length);
			Assert.Equal(nations.Length, nations.Select(n => n.Id).Distinct().Count());
			Assert.Equal(!all, nations.All(Game.IsNationOf1991));
			Assert.Equal(14, Common.Civilizations.Count(Game.IsNationOf1991));
		}

		// Computer players live through a whole game in which nothing new may appear.
		[Theory]
		[InlineData(false)]
		[InlineData(true)]
		public void AWholeGameOf1991HasNothingNew(bool everything)
		{
			Game g = everything ? AGame(Choices.Default, true, true) : AGame();
			Settings.Instance.Autopilot = true;
			Player[] rivals = g.Players.Where(p => g.PlayerNumber(p) != 0).ToArray();
			foreach (Player p in rivals)
				foreach (IAdvance a in Common.Advances.Where(a => a.Id % 3 != 0 && a is not FutureTech && !p.Advances.Contains(a)).ToArray()) p.AddAdvance(a, false);
			var seen = new HashSet<string>();
			Sim.RunTurns(120, _ =>
			{
				foreach (Player p in rivals) p.Gold = 2000;
				foreach (IUnit u in g.GetUnits().Where(u => u.Owner != 0 && !Game.IsOf1991(u))) seen.Add(u.GetType().Name);
				foreach (City c in g.GetCities())
				{
					foreach (IBuilding b in c.Buildings.Where(b => !Game.IsOf1991(b))) seen.Add(b.GetType().Name);
					foreach (IWonder w in c.Wonders.Where(w => !Game.IsOf1991(w))) seen.Add(w.GetType().Name);
				}
				foreach (ITile t in Map.Instance.AllTiles())
					if (t is ForestedHills || t.Terrace || t.MoistureFarm || t.TransportTube) seen.Add(t.GetType().Name + " improved");
			});
			Assert.True(g.GetCities().Length > 3 && g.GetCities().Sum(c => c.Buildings.Length) > 10, $"{g.GetCities().Length} cities, {g.GetCities().Sum(c => c.Buildings.Length)} buildings in turn {g.GameTurn}");
			Assert.Equal(everything, seen.Count > 0);
		}

		// ── the graphics ─────────────────────────────────────────────────────

		[OriginalFilesFact]
		public void TheLeadersFollowTheGraphics()
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			ICivilization russians = Common.Civilizations.First(c => c is Russian), chinese = Common.Civilizations.First(c => c is Chinese);
			var player = new Player(russians, "Leon Trotsky");   // as a save from the other look has it
			Assert.IsType<Stalin>(russians.Leader);
			Assert.IsType<Mao>(chinese.Leader);
			Assert.Equal("Stalin", player.LeaderName);
			Assert.NotNull(OriginalPeople.Sheet(russians.Leader));
			Settings.Instance.OriginalGraphics = false;
			Assert.IsType<Trotsky>(russians.Leader);
			Assert.IsType<Deng>(chinese.Leader);
			Assert.Equal("Leon Trotsky", player.LeaderName);
			Assert.Equal("Nobody", new Player(russians, "Nobody").LeaderName);
		}

		// The switch in the options: the map looks as if the game had been started that way.
		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheGraphicsChangeInTheMiddleOfAGame(bool startsWith1991)
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Settings.Instance.OriginalGraphics = startsWith1991;
			Game g = AGame(Choices.Default, true, true);
			g.AddCity(g.HumanPlayer, 0, g.HumanPlayer.StartX > 0 ? g.HumanPlayer.StartX : 40, 25);
			IUnit unit = g.GetUnits().First(u => u.Owner == g.PlayerNumber(g.HumanPlayer));
			g.HumanPlayer.Explore(unit.X, unit.Y, 6);
			Sim.ClearTasks();
			var map = new GamePlay();
			Common.AddScreen(map);
			map.CenterOnPoint(unit.X, unit.Y);
			for (uint i = 0; i < 4; i++) map.Update(i);
			var options = new GameOptions();
			Common.AddScreen(options);
			options.Update(0);
			Render(options, $"options_before_{startsWith1991}");

			options.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None));
			options.Update(1);
			for (uint i = 0; i < 4; i++) map.Update(i);
			Assert.Equal(!startsWith1991, OriginalTheme.Active);
			Render(options, $"options_after_{startsWith1991}");
			Render(map, $"map_switched_{startsWith1991}");

			var switched = new (byte, byte, byte)[map.Bitmap.Width, map.Bitmap.Height];
			for (int y = 0; y < map.Bitmap.Height; y++)
			for (int x = 0; x < map.Bitmap.Width; x++)
			{
				var c = map.Palette[map.Bitmap[x, y]];
				switched[x, y] = (c.R, c.G, c.B);
			}
			Common.DestroyScreen(options);
			Common.DestroyScreen(map);
			var fresh = new GamePlay();
			Common.AddScreen(fresh);
			fresh.CenterOnPoint(unit.X, unit.Y);
			for (uint i = 0; i < 4; i++) fresh.Update(i);
			Render(fresh, $"map_fresh_{startsWith1991}");
			int differ = 0;
			for (int y = 0; y < fresh.Bitmap.Height; y++)
			for (int x = 0; x < fresh.Bitmap.Width; x++)
			{
				var c = fresh.Palette[fresh.Bitmap[x, y]];
				if (switched[x, y] != (c.R, c.G, c.B)) differ++;
			}
			Assert.True(switched.Cast<(byte, byte, byte)>().Distinct().Count() > 20, "no map");
			Assert.True(differ < 700, $"{differ} pixels differ");   // the blinking unit and the town on the side bar
		}
	}
}
