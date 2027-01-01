// Original-graphics fork tests: the 1991 city screen, drawn from the player's own files at the
// original size and at the game's default canvas, and used by mouse and keyboard.
// CIVONE_RENDER writes the pictures, see OriginalGraphicsTests.

using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Screens.Dialogs;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Tests
{
	public class OriginalCityScreenTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		public OriginalCityScreenTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Canvas(320, 200);
			Settings.Instance.OriginalFolder = "";
		}

		private static void Canvas(int width, int height)
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			runtime.CanvasWidth = width;
			runtime.CanvasHeight = height;
		}

		private static City ACity(byte size, bool rich)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);
			for (int x = 24; x < 40; x++)
			for (int y = 12; y < 26; y++) Map.Instance.ChangeTileType(x, y, ((x * 3 + y * 5) % 7) switch
			{
				0 => Terrain.Hills, 1 => Terrain.Forest, 2 => Terrain.Plains, 3 => Terrain.Ocean, 4 => Terrain.ForestedHills, _ => Terrain.Grassland1
			});
			Map.Instance.ChangeTileType(30, 18, Terrain.Grassland1);
			Player me = g.HumanPlayer;
			// The city screen is used in the player's own turn.
			typeof(Game).GetField("_currentPlayer", Any)!.SetValue(g, g.PlayerNumber(me));
			me.Explore(30, 18, range: 9);
			byte owner = g.PlayerNumber(me);
			City city = g.AddCity(me, 0, 30, 18)!;
			city.Size = size;
			city.AddBuilding(new Barracks());
			city.AddBuilding(new Temple());
			city.AddBuilding(new Granary());
			g.CreateUnit(UnitType.Militia, 30, 18, owner)!.SetHome(city);
			g.CreateUnit(UnitType.Settlers, 32, 18, owner)!.SetHome(city);
			city.Food = 23;
			city.Shields = 17;
			if (rich)
			{
				foreach (IBuilding b in Common.Buildings.Where(b => b is not Palace && !city.HasBuilding(b))) city.AddBuilding(b);
				foreach (IWonder w in Common.Wonders.Take(6)) city.AddWonder(w);
				for (int i = 0; i < 10; i++) g.CreateUnit(UnitType.Musketeers, 30, 18, owner)!.SetHome(city);
				for (int i = 0; i < 5; i++) city.AddTradeRoute(g.AddCity(me, (byte)(i + 1), 4 + i * 4, 6)!, "Silk");
				foreach (IProduction p in new IProduction[] { new Settlers(), new Musketeers(), new Caravan(), new Militia() }) city.EnqueueProduction(p);
				city.SetProduction(new Battleship());
				city.Shields = 90;
			}
			Sim.ClearTasks();
			return city;
		}

		private static CityManager Open(City city, string picture = null)
		{
			var screen = new CityManager(city);
			Common.AddScreen(screen);
			screen.Update(0);
			Write(screen, picture);
			return screen;
		}

		private static void Write(IScreen screen, string picture)
		{
			string folder = Environment.GetEnvironmentVariable("CIVONE_RENDER");
			if (string.IsNullOrEmpty(folder) || picture is null) return;
			using FileStream f = File.Create(Path.Combine(folder, picture + ".ppm"));
			f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {screen.Bitmap.Width} {screen.Bitmap.Height} 255\n"));
			f.Write(screen.Bitmap.ToByteArray().SelectMany(i => new[] { screen.Palette[i].R, screen.Palette[i].G, screen.Palette[i].B }).ToArray());
		}

		private static Rectangle Area(CityManager screen, string name) => (Rectangle)typeof(CityManager).GetProperty(name, Any)!.GetValue(screen)!;

		private static void Click(CityManager screen, int x, int y)
		{
			screen.MouseDown(new ScreenEventArgs(x, y, MouseButton.Left));
			if (Common.TopScreen == screen) screen.MouseUp(new ScreenEventArgs(x, y, MouseButton.Left));
		}

		private static void Click(CityManager screen, string area)
		{
			Rectangle r = Area(screen, area);
			Click(screen, r.X + r.Width / 2, r.Y + r.Height / 2);
		}

		private static object PageOnTop()
		{
			var page = Assert.IsType<Civilopedia>(Common.TopScreen);
			object shown = typeof(Civilopedia).GetField("_singlePage", Any)!.GetValue(page)!;
			// The release that follows does not close it, a click does.
			page.MouseUp(new ScreenEventArgs(1, 1, MouseButton.Right));
			Assert.Same(page, Common.TopScreen);
			Common.DestroyScreen(page);
			return shown;
		}

		// Every row opens its own page, the mark to sell included, and nothing is sold by it.
		[OriginalFilesTheory]
		[InlineData(true, 320, 200)]
		[InlineData(true, 640, 400)]
		[InlineData(false, 640, 400)]
		public void ARightClickOnABuildingOpensItsPage(bool original, int width, int height)
		{
			bool was = Settings.Instance.OriginalGraphics;
			try
			{
				Settings.Instance.OriginalGraphics = original;
				Canvas(width, height);
				City city = ACity(5, true);
				CityManager screen = Open(city);
				var items = (IProduction[])typeof(CityManager).GetProperty("Improvements", Any)!.GetValue(screen)!;
				Rectangle box = Area(screen, original ? "BuildingBox" : "BuildingsRect");
				int rows = (int)typeof(CityManager).GetProperty(original ? "BuildingRows" : "BuildingPageSize", Any)!.GetValue(screen)!;
				int top = box.Y + (original ? 2 : 8), high = original ? 6 : 9;
				Assert.True(rows > 3);
				for (int i = 0; i < Math.Min(rows, items.Length); i++)
				foreach (int x in new[] { box.X + 30, box.Right - 6 })
				{
					screen.MouseDown(new ScreenEventArgs(x, top + i * high + 3, MouseButton.Right));
					Assert.Same(items[i], PageOnTop());
				}
				Assert.Same(screen, Common.TopScreen);
			}
			finally { Settings.Instance.OriginalGraphics = was; }
		}

		[OriginalFilesFact]
		public void ARightClickInTheProductionMenuOpensThePageAndChoosesNothing()
		{
			City city = ACity(5, false);
			var before = city.CurrentProduction;
			var menu = new CityChooseProduction(city);
			Common.AddScreen(menu);
			menu.Update(0);
			int Number(string name) => (int)typeof(CityChooseProduction).GetProperty(name, Any)!.GetValue(menu)!;
			var items = (IProduction[])typeof(CityChooseProduction).GetProperty("Filtered", Any)!.GetValue(menu)!;
			int top = Number("PanelY") + Number("HeaderH") + 2;
			// Twice on the same row: a second left click there would choose it.
			for (int i = 0; i < Math.Min(items.Length, Number("MaxVisible")); i++)
			for (int twice = 0; twice < 2; twice++)
			{
				menu.MouseDown(new ScreenEventArgs(Number("PanelX") + 20, top + i * Number("RowH") + 2, MouseButton.Right));
				Assert.Same(items[i], PageOnTop());
			}
			Assert.Same(menu, Common.TopScreen);
			Assert.Same(before, city.CurrentProduction);
		}

		[OriginalFilesFact]
		public void ThePanelsStandWhereTheOriginalHadThem()
		{
			CityManager screen = Open(ACity(5, false));
			Assert.Equal(new Rectangle(2, 1, 207, 21), Area(screen, "HeaderBox"));
			Assert.Equal(new Rectangle(2, 23, 123, 43), Area(screen, "ResourceBox"));
			Assert.Equal(new Rectangle(2, 67, 123, 38), Area(screen, "HomeUnitsBox"));
			Assert.Equal(new Rectangle(127, 23, 82, 82), Area(screen, "MapBox"));
			Assert.Equal(new Rectangle(2, 106, 91, 92), Area(screen, "FoodBox"));
			Assert.Equal(new Rectangle(95, 106, 133, 92), Area(screen, "InfoBox"));
			Assert.Equal(new Rectangle(230, 99, 90, 99), Area(screen, "ProductionBox"));
		}

		[OriginalFilesFact]
		public void EverySizeAndPageIsFullyDrawn()
		{
			foreach (var (w, h) in new[] { (320, 200), (480, 300), (576, 360), (960, 600) })
			foreach (bool rich in new[] { false, true })
			{
				Canvas(w, h);
				City city = ACity((byte)(rich ? 24 : 5), rich);
				CityManager screen = Open(city, $"city_{w}_{(rich ? "rich" : "poor")}");
				Assert.Equal(w, screen.Bitmap.Width);
				foreach (char page in "HMDI")
				{
					screen.KeyDown(new KeyboardEventArgs(page));
					if (Common.TopScreen != screen) { Assert.Equal('D', page); screen = Open(city); continue; }
					screen.Update(0);
					Write(screen, $"city_{w}_{(rich ? "rich" : "poor")}_{page}");
					// 0 is transparent: the map screen would show through.
					Assert.DoesNotContain(screen.Bitmap.ToByteArray(), p => p == 0);
				}
				Common.DestroyScreen(screen);
			}
		}

		[OriginalFilesFact]
		public void TheScreenIsWorkedWithTheMouse()
		{
			foreach (var (w, h) in new[] { (320, 200), (576, 360) })
			{
				Canvas(w, h);
				City city = ACity(8, false);
				CityManager screen = Open(city);

				// A worker off the land becomes a specialist, a click on it gives another trade.
				int working = city.ResourceTiles.Count();
				ITile taken = city.ResourceTiles.First(t => t.X != city.X || t.Y != city.Y);
				Rectangle map = Area(screen, "MapBox");
				int tile = (map.Width - 2) / 5;
				Click(screen, map.X + 1 + (taken.X - city.X + 2) * tile + 3, map.Y + 1 + (taken.Y - city.Y + 2) * tile + 3);
				Assert.Equal(working - 1, city.ResourceTiles.Count());
				Assert.DoesNotContain(taken, city.ResourceTiles);
				Citizen before = city.Citizens.Last();
				int[] places = (int[])typeof(CityManager).GetMethod("CitizenPlaces", Any)!.Invoke(screen, null)!;
				Click(screen, places.Last() + 4, 15);
				Assert.NotEqual(before, city.Citizens.Last());

				Click(screen, "ChangeButton");
				Assert.IsType<CityChooseProduction>(Common.TopScreen);
				Common.DestroyScreen(Common.TopScreen);

				Game.Instance.CurrentPlayer.Gold = 30000;
				city.Shields = 0;   // or the unit is finished next turn anyway
				Click(screen, "BuyButton");
				Assert.IsType<ConfirmBuy>(Common.TopScreen);
				Common.DestroyScreen(Common.TopScreen);

				screen.KeyDown(new KeyboardEventArgs('V'));
				Assert.IsType<CityView>(Common.TopScreen);
				Common.TopScreen.Update(1);
				Common.DestroyScreen(Common.TopScreen);

				Click(screen, "RenameButton");
				Assert.IsType<CityName>(Common.TopScreen);
				Common.DestroyScreen(Common.TopScreen);

				Rectangle buildings = Area(screen, "BuildingBox");
				Click(screen, buildings.Right - 6, buildings.Y + 4);
				Assert.IsType<ConfirmSell>(Common.TopScreen);
				Common.DestroyScreen(Common.TopScreen);

				if (w == 320) screen.KeyDown(new KeyboardEventArgs('D'));
				Click(screen, "GovernorLine");
				Assert.True(city.GovernorGrowth);

				Click(screen, "ExitButton");
				Assert.DoesNotContain(Common.Screens, s => s is CityManager);

				// A unit in the city is woken and gets the next order.
				screen = Open(city);
				IUnit guard = city.Tile.Units.First();
				guard.Fortify = true;
				Rectangle page = Area(screen, "InfoPage");
				Click(screen, page.X + 8, page.Y + 8);
				Assert.False(guard.Fortify);
				Assert.True(ReferenceEquals(guard, Game.Instance.ActiveUnit));   // Assert.Same would print both, and overflow
				Assert.DoesNotContain(Common.Screens, s => s is CityManager);
			}
		}

		[OriginalFilesFact]
		public void EveryBuildingCanBeReachedByPaging()
		{
			City city = ACity(12, true);
			CityManager screen = Open(city);
			int rows = (int)typeof(CityManager).GetProperty("BuildingRows", Any)!.GetValue(screen)!;
			int all = city.Buildings.Count() + city.Wonders.Count(), pages = (all + rows - 1) / rows;
			Assert.True(pages > 1);
			var seen = new System.Collections.Generic.HashSet<string>();
			for (int i = 0; i < pages; i++)
			{
				screen.Update((uint)i);
				Assert.True(seen.Add(Convert.ToBase64String(screen.Bitmap.ToByteArray())));
				Click(screen, "MoreButton");
			}
			screen.Update(9);
			Assert.False(seen.Add(Convert.ToBase64String(screen.Bitmap.ToByteArray())));   // the first page again
		}

		[OriginalFilesFact]
		public void ACityOnlyLookedAtCannotBeChanged()
		{
			City city = ACity(6, false);
			var screen = new CityManager(city, viewCity: true);
			Common.AddScreen(screen);
			screen.Update(0);
			ITile[] worked = city.ResourceTiles.ToArray();
			foreach (string area in new[] { "ChangeButton", "BuyButton", "RenameButton", "MapBox", "HeaderBox", "BuildingBox", "InfoPage" })
			{
				Click(screen, area);
				Assert.True(ReferenceEquals(screen, Common.TopScreen));
			}
			Assert.Equal(worked, city.ResourceTiles.ToArray());
		}

		[OriginalFilesFact]
		public void WithoutTheFilesHisScreenIsBack()
		{
			City city = ACity(5, false);
			byte[] original = Open(city).Bitmap.ToByteArray();
			Settings.Instance.OriginalFolder = "";
			Assert.NotEqual(original, Open(city).Bitmap.ToByteArray());
		}
	}
}
