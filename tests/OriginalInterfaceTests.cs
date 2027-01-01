// Original-graphics fork tests: the font, colours, menus, dialogs and side bar of 1991, drawn
// from the player's own files. CIVONE_RENDER writes the pictures, see OriginalGraphicsTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Screens.Dialogs;
using CivOne.Screens.Reports;
using CivOne.Units;

namespace CivOne.Tests
{
	public class OriginalInterfaceTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		public OriginalInterfaceTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Canvas(320, 200);
			Settings.Instance.OriginalFolder = "";
			typeof(BaseUnit).GetMethod("LoadUnitTiles", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, null);
		}

		internal static void Canvas(int width, int height)
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			runtime.CanvasWidth = width;
			runtime.CanvasHeight = height;
		}

		private static string Root
		{
			get
			{
				string at = AppContext.BaseDirectory;
				while (!File.Exists(Path.Combine(at, "CivOne.csproj"))) at = Path.GetDirectoryName(at)!;
				return at;
			}
		}

		internal static City ACity()
		{
			Sim.NewGame(width: 80, height: 50);
			// The game's own tiles for its new units, as the installed game has them.
			string tiles = Path.Combine(Settings.Instance.StorageDirectory, "unit_tiles");
			Directory.CreateDirectory(tiles);
			File.Copy(Path.Combine(Root, "runtime", "sdl", "Resources", "defaults", "unit_tiles", "unit_tiles.txt"), Path.Combine(tiles, "unit_tiles.txt"), true);
			typeof(BaseUnit).GetMethod("LoadUnitTiles", BindingFlags.Static | BindingFlags.NonPublic)!.Invoke(null, null);
			Directory.Delete(tiles, true);
			Game g = Game.Instance;
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);
			for (int x = 20; x < 46; x++)
			for (int y = 10; y < 28; y++) Map.Instance.ChangeTileType(x, y, ((x / 3 + y / 2) % 6) switch
			{
				0 => Terrain.Hills, 1 => Terrain.Forest, 2 => Terrain.Plains, 3 => Terrain.Ocean, _ => Terrain.Grassland1
			});
			Map.Instance.ChangeTileType(30, 18, Terrain.Grassland1);
			Player me = g.HumanPlayer;
			typeof(Game).GetField("_currentPlayer", Any)!.SetValue(g, g.PlayerNumber(me));
			me.Explore(30, 18, range: 9);
			me.Gold = 250;
			City city = g.AddCity(me, 0, 30, 18)!;
			city.Size = 5;
			city.AddBuilding(new Barracks());
			city.AddBuilding(new Temple());
			byte owner = g.PlayerNumber(me);
			foreach (UnitType type in new[] { UnitType.Militia, UnitType.Settlers, UnitType.Explorer, UnitType.Longboat }) g.CreateUnit(type, 30, 18, owner)!.SetHome(city);
			Sim.ClearTasks();
			return city;
		}

		// All open screens on top of each other, as the window shows them.
		private static Bytemap Write(string name)
		{
			for (uint tick = 0; tick < 4; tick++)
				foreach (IScreen screen in Common.Screens.ToArray()) screen.Update(tick);
			IScreen top = Common.TopScreen;
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			Bytemap all = new Bytemap(runtime.CanvasWidth, runtime.CanvasHeight);
			foreach (IScreen screen in Common.Screens) all.AddLayer(screen.Bitmap, 0, 0);
			string folder = Environment.GetEnvironmentVariable("CIVONE_RENDER");
			if (!string.IsNullOrEmpty(folder))
			{
				using FileStream f = File.Create(Path.Combine(folder, $"ui{runtime.CanvasWidth}_{name}.ppm"));
				f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {all.Width} {all.Height} 255\n"));
				f.Write(all.ToByteArray().SelectMany(i => new[] { top.Palette[i].R, top.Palette[i].G, top.Palette[i].B }).ToArray());
			}
			return all;
		}

		private static void CloseTop()
		{
			while (Common.Screens.Length > 1) Common.DestroyScreen(Common.Screens.Last());
		}

		[OriginalFilesFact]
		public void TheScreensAreDrawnInTheColoursOf1991() => DrawAll(576, 360);

		[OriginalFilesFact]
		public void TheyAlsoFitTheOriginalSize() => DrawAll(320, 200);

		internal static Dictionary<string, Func<IScreen>> Dialogs() => new Dictionary<string, Func<IScreen>>
		{
			["message"] = () => new MessageBox("Cost to complete", "Temple: 120$ (#3)"),
			["advisor"] = () => new AdvisorMessage(Advisor.Foreign, new[] { "The Romans have", "declared war on us!" }, false),
			["revolution"] = () => new Revolution(),
			["government"] = () => new ChooseGovernment(),
			["rate"] = () => SetRate.Taxes,
			["quit"] = () => new ConfirmQuit(),
			["buy"] = () => new ConfirmBuy("Temple", 120, 250),
			["sell"] = () => new ConfirmSell(new Temple()),
			["options"] = () => new GameOptions(),
			["search"] = () => new Search(),
			["name"] = () => new CityName(0, "Rome"),
			["cities"] = () => new CityStatus(),
			["trade"] = () => new TradeReport(),
			["world"] = () => new WorldMap(),
			["save"] = () => new SaveGame(),
			["score"] = () => new CivilizationScore(),
			["military"] = () => new MilitaryStatus(),
			["agency"] = () => new AtomicAgency(),
			["battles"] = () => new MilitaryLosses(),
			["spies"] = () => new IntelligenceReport(),
			["mood"] = () => new AttitudeSurvey(),
			["science"] = () => new ScienceReport(),
			["demographics"] = () => new Demographics(),
			["top"] = () => new TopCities(),
			["wonders"] = () => new WorldWonders(),
			["nature"] = () => new EnvironmentalAdvisor(),
			["research"] = () => new ChooseTech(),
			["emissary"] = () => new EmissaryDialog(Game.Instance.Players.Last(), null),
			["treaty"] = () => new BreakTreaty(Game.Instance.Players.Last()),
			["popup"] = () => new PopupMessage(4, "Civil disorder", new[] { "Riots in Rome", "The mayor flees" }),
			["king"] = () => new King(Game.Instance.Players.First(p => p != Game.Instance.HumanPlayer && !(p.Civilization is CivOne.Civilizations.Barbarian))),
			["setup"] = () => new Setup(),
			["shortcut"] = () => new ShortcutQuestion(),
			["pedia"] = () => new Civilopedia(new Temple()),
			["sdi"] = () => new Civilopedia(new SdiDefense()),
			["civilwar"] = () => new Civilopedia(new CivOne.Concepts.CivilWar()),
		};

		private static void DrawAll(int width, int height)
		{
			Canvas(width, height);
			City city = ACity();
			var map = new GamePlay();
			Common.AddScreen(map);
			Write("map");

			foreach (char menu in "GOAWC")
			{
				map.KeyDown(new KeyboardEventArgs(menu, KeyModifier.Alt));
				Write("menu_" + menu);
				map.KeyDown(new KeyboardEventArgs(Key.Escape));
			}

			var dialogs = Dialogs();
			string[] grey = { "message", "advisor", "revolution", "government", "rate", "quit", "buy", "sell", "options", "search", "name", "popup", "research", "emissary", "treaty" };
			foreach (var (name, open) in dialogs)
			{
				IScreen screen = open();
				Common.AddScreen(screen);
				Write(name);
				// Nothing of the amber theme is left on a grey panel, nor on the menu over it.
				if (grey.Contains(name))
					foreach (IScreen part in Common.Screens.Skip(1))
						Assert.True(part.Bitmap.ToByteArray().All(i => i == 0 || i > 18), name);
				CloseTop();
			}

			Common.AddScreen(new CityManager(city));
			Write("city");
			Common.AddScreen(new CityChooseProduction(city));
			Write("production");
		}

		// A city and two units of every player colour.
		[OriginalFilesFact]
		public void EveryColourOnTheMap()
		{
			Canvas(576, 360);
			ACity();
			Sim.NewGame(width: 80, height: 50, competition: 23);
			Game g = Game.Instance;
			for (int x = 0; x < 80; x++)
			for (int y = 1; y < 49; y++) Map.Instance.ChangeTileType(x, y, x < 40 ? Terrain.Grassland1 : Terrain.Plains);
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);
			g.HumanPlayer.Explore(40, 25, range: 40);
			for (byte p = 0; p < 24; p++)
			{
				(int x, int y) = (26 + 4 * (p % 7), 17 + 4 * (p / 7));
				if (p > 0) g.AddCity(g.GetPlayer(p), 0, x, y)!.Size = 4;
				g.CreateUnit(UnitType.Legion, x + 1, y, p);
				g.CreateUnit(UnitType.Armor, x + 1, y + 1, p);
			}
			Sim.ClearTasks();
			var map = new GamePlay();
			Common.AddScreen(map);
			map.CenterOnPoint(38, 24);
			Write("colours");
		}

		[OriginalFilesTheory]
		[InlineData(320, 200)]
		[InlineData(576, 360)]
		public void FifteenCivilizationsAndEveryTribeFitTheirMenus(int w, int h)
		{
			Canvas(w, h);
			Sim.NewGame(width: 80, height: 50);
			var screen = new NewGame();
			Common.AddScreen(screen);
			Write("difficulty");
			string Texts() => string.Join("|", Common.Screens.OfType<CivOne.Screens.Menu>().Last().Items.Select(i => i.Text));
			void Choose(string method, int value)
			{
				typeof(NewGame).GetMethod(method, Any)!.Invoke(screen, new object[] { screen, new CivOne.Events.MenuItemEventArgs<int>(value) });
			}
			Settings.Instance.Choices = Choices.Default;   // all nations
			Choose("SetDifficulty", 0);
			typeof(NewGame).GetMethod("SetCompetition", Any)!.Invoke(screen, new object[] { 15 });
			Write("tribes");
			foreach (string tribe in new[] { "American", "French", "German", "Incan", "Frank", "Haida" }) Assert.Contains(tribe, Texts());
			CivOne.Screens.Menu menu = Common.Screens.OfType<CivOne.Screens.Menu>().Last();
			Assert.Equal(28, menu.Items.Count);
			foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
		}

		[OriginalFilesFact]
		public void TheStartScreensAreDrawnToo()
		{
			foreach ((int w, int h) in new[] { (320, 200), (576, 360) })
			{
				Canvas(w, h);
				Common.AddScreen(new CreditsPage());
				Write("credits");
				Common.DestroyScreen(Common.TopScreen);
				Common.AddScreen(new CustomizeWorld());
				Write("customize");
				Common.DestroyScreen(Common.TopScreen);
				Common.AddScreen(new Setup());
				Write("setup_start");
				foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			}
		}

		// The original has a coin where the dollar sign belongs, and so on: signs stay signs, and
		// the game's icon letters are the original's.
		[OriginalFilesFact]
		public void LettersAreTheOriginalsButSignsStaySigns()
		{
			byte[] Drawn(string text) => Resources.Instance.GetText(text, 0, 15).Bitmap.ToByteArray();
			byte[] A = Drawn("A"), dollar = Drawn("$"), coin = Drawn(IconGlyphs.Gold.ToString());
			Assert.NotEqual(coin, dollar);
			Assert.Equal(15, Resources.Instance.GetFontHeight(5));

			Settings.Instance.OriginalFolder = "";
			Assert.NotEqual(Drawn("A"), A);
			Assert.Equal(Drawn("$"), dollar);
		}

		// Without the files every colour is Scifilization's.
		[Fact]
		public void WithoutTheFilesTheThemeIsUnchanged()
		{
			Settings.Instance.OriginalFolder = "";
			using Palette amber = CassetteTheme.CreatePalette();
			Assert.Equal(new Colour(240, 160, 48), amber[CassetteTheme.PHOS]);
			Assert.Null(OriginalTheme.Letter(0, 'A', 15));
			Assert.Null(OriginalTheme.FontHeight(0));
			Bytemap map = new Bytemap(1, 1);
			map[0, 0] = CassetteTheme.BG1;
			OriginalTheme.ToGreyPanel(map);
			Assert.Equal(CassetteTheme.BG1, map[0, 0]);
		}
	}
}
