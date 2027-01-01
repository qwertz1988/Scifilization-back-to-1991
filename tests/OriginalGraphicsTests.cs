// Original-graphics fork tests: map, units, cities and explosion drawn from the player's own
// copy of the 1991 game (see OriginalArtTests). CIVONE_RENDER names a folder outside the
// repo to which the drawn scenes are written as PPM pictures, for looking at them.

using System;
using System.IO;
using System.Linq;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Tiles;
using CivOne.Units;

namespace CivOne.Tests
{
	public class OriginalGraphicsTests : IDisposable
	{
		public OriginalGraphicsTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose() => Settings.Instance.OriginalFolder = "";

		private static void Write(string name, Bytemap map, Palette palette)
		{
			string folder = Environment.GetEnvironmentVariable("CIVONE_RENDER");
			if (string.IsNullOrEmpty(folder)) return;
			using FileStream f = File.Create(Path.Combine(folder, name + ".ppm"));
			f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {map.Width} {map.Height} 255\n"));
			f.Write(map.ToByteArray().SelectMany(i => new[] { palette[i].R, palette[i].G, palette[i].B }).ToArray());
		}

		private static bool IsOriginal(byte pixel) => pixel == 0 || pixel >= 112 && pixel <= 224;

		private static void Paint(int x, int y, int w, int h, Terrain type)
		{
			for (int yy = y; yy < y + h; yy++)
			for (int xx = x; xx < x + w; xx++) Map.Instance.ChangeTileType(xx, yy, type);
		}

		private static City Scene()
		{
			Sim.NewGame(width: 80, height: 50);
			// The new units' own art, as the runtime installs it.
			string tiles = Path.Combine(Settings.Instance.StorageDirectory, "unit_tiles");
			Directory.CreateDirectory(tiles);
			foreach (string file in Directory.GetFiles(Path.Combine(Sim.RepoRoot(), "runtime/sdl/Resources/defaults/unit_tiles")))
				File.Copy(file, Path.Combine(tiles, Path.GetFileName(file)), true);
			BaseUnit.LoadModifications();
			Unit.ClearCaches();
			Game g = Game.Instance;
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);
			Paint(18, 8, 30, 24, Terrain.Ocean);
			Paint(20, 10, 24, 18, Terrain.Grassland1);
			Terrain[] kinds = { Terrain.Desert, Terrain.Plains, Terrain.Forest, Terrain.Hills, Terrain.Mountains, Terrain.Tundra,
			                    Terrain.Arctic, Terrain.Swamp, Terrain.Jungle, Terrain.ForestedHills, Terrain.SaltFlat };
			ITile T(int x, int y) => Map.Instance[x, y]!;
			for (int i = 0; i < kinds.Length; i++) Paint(20 + i * 2, 11, 2, 3, kinds[i]);
			Paint(37, 15, 2, 3, Terrain.Hills);                      // a mixed ridge
			Paint(39, 15, 2, 2, Terrain.ForestedHills);
			T(39, 11).Mine = T(40, 13).Road = T(39, 13).Road = true;
			foreach (int x in Enumerable.Range(20, 9)) Map.Instance.ChangeTileType(x, 16, Terrain.River);
			Paint(28, 17, 1, 3, Terrain.River);
			Paint(34, 16, 3, 2, Terrain.Ocean);                      // a lake
			Paint(41, 24, 3, 4, Terrain.Ocean);                      // a bay
			for (int x = 20; x < 30; x++) T(x, 20).Road = true;
			for (int y = 18; y < 23; y++) T(24, y).Road = true;
			for (int x = 24; x < 30; x++) T(x, 21).RailRoad = true;
			T(21, 15).Irrigation = T(22, 15).Irrigation = T(20, 12).Irrigation = T(23, 12).Irrigation = true;
			T(26, 12).Mine = T(28, 12).Mine = true;
			T(31, 20).Fortress = true;
			T(32, 20).Pollution = true;
			T(33, 20).Hut = true;

			for (int id = 0; id < 47; id++)
				g.CreateUnit((UnitType)id, 20 + id % 14, 23 + id / 14, id == (int)UnitType.StealthBomber ? g.PlayerNumber(g.HumanPlayer) : (byte)(id % 7));
			var land = g.GetUnits().Where(u => u.Y == 23).OrderBy(u => u.X).ToArray();
			land[1].Fortify = true;
			land[2].Sentry = true;

			g.HumanPlayer.Explore(32, 19, range: 14);
			City city = g.AddCity(g.HumanPlayer, 0, 30, 18)!;
			city.Size = 7;                                          // riots
			city.AddBuilding(new CityWalls());
			g.AddCity(g.HumanPlayer, 2, 33, 18)!.Size = 3;
			g.AddCity(g.HumanPlayer, 3, 30, 21)!.Size = 2;
			g.CreateUnit(UnitType.Militia, 30, 21, g.PlayerNumber(g.HumanPlayer));
			for (byte p = 2; p < 7; p++)
				if (g.Players.Count() > p && g.GetPlayer(p) is Player owner)
					g.AddCity(owner, 20 + p, 33 + p, 21)!.Size = (byte)(p * 3);
			City other = g.AddCity(g.Players.First(p => p != g.HumanPlayer && g.PlayerNumber(p) > 1), 1, 38, 20)!;
			other.Size = 12;
			Sim.ClearTasks();
			return city;
		}

		[OriginalFilesFact]
		public void TheMapIsDrawnFromTheOriginalSheets()
		{
			Scene();
			using IBitmap map = Map.Instance[17, 7, 32, 26].ToBitmap(player: Game.Instance.HumanPlayer);
			using Palette palette = Common.GetPalette256.Copy();
			CassetteTheme.ApplyTo(palette);
			Write("scene", map.Bitmap, palette);
			for (Terrain t = Terrain.Desert; t <= Terrain.Ocean; t++)
			{
				if (t == Terrain.Ocean) continue;
				Bytemap tile = OriginalSprites.Land(t, Direction.None);
				Assert.Contains(tile.ToByteArray(), p => p != 0);
				Assert.All(tile.ToByteArray(), p => Assert.True(IsOriginal(p)));
			}
		}

		[OriginalFilesFact]
		public void ForestedHillsAreOriginalHillsWithOriginalTrees()
		{
			for (int d = 0; d < 16; d++)
			{
				byte[] hills = OriginalSprites.Land(Terrain.Hills, (Direction)d).ToByteArray();
				byte[] forest = OriginalSprites.Land(Terrain.Forest, (Direction)d).ToByteArray();
				byte[] both = OriginalSprites.Land(Terrain.ForestedHills, (Direction)d).ToByteArray();
				Assert.All(Enumerable.Range(0, 256), i => Assert.True(both[i] == hills[i] || both[i] == forest[i]));
				Assert.True(Enumerable.Range(0, 256).Count(i => both[i] != hills[i]) > 20);
				Assert.True(Enumerable.Range(0, 256).Count(i => hills[i] != 0 && both[i] == hills[i]) * 2 >= hills.Count(p => p != 0));
			}
		}

		[OriginalFilesFact]
		public void ACityShowsItsSizeOrARioterInOriginalColours()
		{
			City riot = Scene();
			City calm = Game.Instance.GetCities().First(c => c.Size == 3);
			Assert.True(riot.IsInDisorder);
			Assert.False(calm.IsInDisorder);
			byte[] square = Icons.City(calm).Bitmap.ToByteArray();
			Assert.All(square.Concat(Icons.City(riot).Bitmap.ToByteArray()), p => Assert.True(IsOriginal(p)));
			calm.Size = 2;
			Assert.False(calm.IsInDisorder);
			Assert.NotEqual(square, Icons.City(calm).Bitmap.ToByteArray());
			byte[] before = Icons.City(riot).Bitmap.ToByteArray();
			riot.Size = 8;
			Assert.True(riot.IsInDisorder);
			Assert.Equal(before, Icons.City(riot).Bitmap.ToByteArray());
			Assert.NotNull(OriginalSprites.CityName("Rome"));
			Assert.Null(OriginalSprites.CityName("Pozna\u0144"));   // his font draws it
		}

		[OriginalFilesFact]
		public void HillsAndForestedHillsJoinIntoOneRidge()
		{
			Scene();
			Paint(24, 25, 3, 3, Terrain.Grassland1);
			Map.Instance.ChangeTileType(25, 26, Terrain.Hills);
			Map.Instance.ChangeTileType(26, 26, Terrain.ForestedHills);
			Assert.Equal(OriginalSprites.Land(Terrain.Hills, Direction.East).ToByteArray(),
				MapTile.TileLayer(Map.Instance[25, 26]!).Bitmap.ToByteArray());
			Assert.Equal(OriginalSprites.Land(Terrain.ForestedHills, Direction.West).ToByteArray(),
				MapTile.TileLayer(Map.Instance[26, 26]!).Bitmap.ToByteArray());
		}

		[OriginalFilesFact]
		public void EveryUnitWithArtInTheOriginalStyleIsInOriginalColours()
		{
			UnitType[] drawn = { UnitType.Explorer, UnitType.Longboat, UnitType.Dirigible, UnitType.HoverTank, UnitType.HengeGuardian,
				UnitType.Leviathan, UnitType.CruiseMissile, UnitType.FusionInf, UnitType.HydroEngineer,
				UnitType.Gozira, UnitType.Harvester, UnitType.ReaperDrone,
				UnitType.Pikemen, UnitType.Dragoons, UnitType.MachineGunners, UnitType.MobileSam, UnitType.AttackHelicopter, UnitType.StealthBomber };   // NewUnitArt
			for (int id = 0; id <= 46; id++)
			{
				byte[] pixels = Unit.Base((UnitType)id, 1).Bitmap.ToByteArray();
				bool original = id < 28 || (UnitType)id == UnitType.SeaCaravan || drawn.Contains((UnitType)id);
				Assert.Equal(original, OriginalSprites.HasUnit((UnitType)id));
				if (original) Assert.All(pixels, p => Assert.True(IsOriginal(p)));
				else Assert.DoesNotContain(pixels, p => p is > 0 and < 19);   // his drawing, in the colours of 1991
			}
			// Ours has a frame of its owner's colours, like the original ones: white below, dark on top.
			Bytemap tank = Unit.Base(UnitType.HoverTank, 1).Bitmap;
			Assert.Equal(OriginalPalette.Slot(OriginalPalette.Dark(1)), tank[8, 2]);
			Assert.Equal(OriginalPalette.Slot(OriginalPalette.Light(1)), tank[2, 3]);
			Assert.Equal(0, tank[8, 0]);
			// The owner decides the colour.
			Assert.NotEqual(Unit.Base(UnitType.Settlers, 1).Bitmap.ToByteArray(), Unit.Base(UnitType.Settlers, 2).Bitmap.ToByteArray());
		}

		[OriginalFilesFact]
		public void TheMapScreenTurnsTheOriginalWaterColours()
		{
			Scene();
			var screen = new GamePlay();
			Common.AddScreen(screen);
			try
			{
				screen.CenterOnPoint(30, 18);
				for (uint t = 1; t <= 4; t++) screen.Update(t);
				Write("gameplay", screen.Bitmap, screen.Palette);
				Colour first = screen.Palette[OriginalPalette.Water], last = screen.Palette[OriginalPalette.Water + 7];
				for (uint t = 5; t <= 6; t++) screen.Update(t);
				Assert.Equal(last, screen.Palette[OriginalPalette.Water]);
				Assert.NotEqual(first, last);
			}
			finally { Common.DestroyScreen(screen); }
		}

		[OriginalFilesFact]
		public void SetupAndOptionsShowTheNewEntries()
		{
			Scene();
			var game = new GamePlay();
			Common.AddScreen(game);
			var setup = new Setup();
			Common.AddScreen(setup);
			setup.Update(1);
			foreach (string menu in new[] { "MainMenu", "OriginalMenu" })
			{
				typeof(BaseScreen).GetMethod("CloseMenus", Any)!.Invoke(setup, new object[] { null });
				typeof(Setup).GetMethod(menu, Any)!.Invoke(setup, new object[] { 4 });
				for (uint t = 2; t < 6; t++) foreach (IScreen s in Common.Screens.Reverse().ToArray()) s.Update(t);
				using Bytemap all = new Bytemap(320, 200);
				foreach (IScreen s in Common.Screens.Where(s => s != game)) all.AddLayer(s.Bitmap);
				Write("setup_" + menu, all, setup.Palette);
				Assert.Contains(all.ToByteArray(), p => p != 0);
			}
			typeof(BaseScreen).GetMethod("CloseMenus", Any)!.Invoke(setup, new object[] { null });
			Common.DestroyScreen(setup);

			var options = new GameOptions();
			Common.AddScreen(options);
			options.Update(1);
			Write("options", options.Bitmap, options.Palette);
			Common.DestroyScreen(options);
			Common.DestroyScreen(game);
		}

		private const System.Reflection.BindingFlags Any = System.Reflection.BindingFlags.Instance
			| System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;

		// Scifilization's art classes keep the pictures they hand out: a cleared cache that is
		// collected must not take them along.
		[OriginalFilesFact]
		public void SwitchingTheArtDoesNotDestroySharedPictures()
		{
			for (int i = 0; i < 3; i++)
			{
				Settings.Instance.OriginalFolder = "";
				Assert.Equal(256, MapTile.OceanBase.Bitmap.ToByteArray().Length);
				Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
				Assert.Equal(256, MapTile.OceanBase.Bitmap.ToByteArray().Length);
				GC.Collect();
				GC.WaitForPendingFinalizers();
			}
		}

		[OriginalFilesFact]
		public void TurningTheFolderOffBringsScifilizationsArtBack()
		{
			byte[] original = Unit.Base(UnitType.Settlers, 1).Bitmap.ToByteArray();
			byte primary = Common.ColourLight[1];
			Settings.Instance.OriginalFolder = "";
			Assert.NotEqual(original, Unit.Base(UnitType.Settlers, 1).Bitmap.ToByteArray());
			Assert.NotEqual(primary, Common.ColourLight[1]);
			Assert.All(MapTile.OceanBase.Bitmap.ToByteArray(), p => Assert.False(p is >= 113 and <= 223));
		}

		[OriginalFilesFact]
		public void TheExplosionShowsAllEightPicturesInTwelveUpdates()
		{
			Scene();
			var screen = new GamePlay();
			Common.AddScreen(screen);
			screen.CenterOnPoint(30, 18);
			IUnit victim = Game.Instance.CreateUnit(UnitType.Militia, 31, 19, 2)!;
			for (uint t = 1; t <= 4; t++) screen.Update(t);
			var boom = new DestroyUnit(victim, false);
			Common.AddScreen(boom);
			var seen = new System.Collections.Generic.List<byte[]>();
			uint tick = 100;
			while (Game.Instance.GetUnits().Contains(victim) && tick < 200)
			{
				boom.Update(tick++);
				if (!Game.Instance.GetUnits().Contains(victim)) break;
				seen.Add(boom.Bitmap.ToByteArray());
				using Bytemap both = Bytemap.Copy(screen.Bitmap);
				both.AddLayer(boom.Bitmap);
				Write($"boom{seen.Count}", both, screen.Palette);
			}
			Assert.Equal(12, seen.Count);   // at 15 updates a second
			Assert.Equal(8, seen.Select(Convert.ToBase64String).Distinct().Count());
			Common.DestroyScreen(boom);
			Common.DestroyScreen(screen);
		}

		// The user, Jan 2027: "I don't see any explosion". In a window larger than 320x200 only
		// battles at its top left were drawn.
		[OriginalFilesTheory]
		[InlineData(1000)]
		[InlineData(2000)]
		public void AnExplosionIsSeenEverywhereInALargeWindow(int zoom)
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			(int w, int h) = (runtime.CanvasWidth, runtime.CanvasHeight);
			OriginalInterfaceTests.Canvas(576, 360);
			try
			{
				Scene();
				Game.Instance.HumanPlayer.MapZoomBasisPoints = zoom;
				var screen = new GamePlay();
				Common.AddScreen(screen);
				screen.Update(2);
				screen.CenterOnPoint(30, 18);
				int tilesX = screen.TilesX - 2, tilesY = screen.TilesY - 2;
				IUnit victim = Game.Instance.CreateUnit(UnitType.Militia, screen.X + tilesX, screen.Y + tilesY, 2)!;
				var boom = new DestroyUnit(victim, false);
				Common.AddScreen(boom);
				boom.Update(100);
				boom.Update(104);
				int px = screen.TilePixelSize, left = (Settings.Instance.RightSideBar ? 0 : 80) + tilesX * px, top = 8 + tilesY * px;
				int drawn = 0;
				for (int y = top; y < Math.Min(top + px, boom.Bitmap.Height); y++)
				for (int x = left; x < Math.Min(left + px, boom.Bitmap.Width); x++) if (boom.Bitmap[x, y] != 0) drawn++;
				Assert.True(drawn > 20, $"{drawn} pixels");
				Common.DestroyScreen(boom);
				Common.DestroyScreen(screen);
			}
			finally { OriginalInterfaceTests.Canvas(w, h); }
		}

		[OriginalFilesFact]
		public void AnAlienCityStandsOnTheOriginalSquareWithADome()
		{
			Scene();
			Game g = Game.Instance;
			g.AddPlayer(new Player(Common.Civilizations.First(c => c is Civilizations.Olvir), "The Council"));
			Player aliens = g.Players.Last(p => p?.Civilization is Civilizations.Olvir);
			City city = g.AddCity(aliens, 0, 27, 18)!;
			city.Size = 5;
			byte owner = g.PlayerNumber(aliens);
			using IBitmap picture = Icons.City(city);
			byte[] seen = picture.Bitmap.ToByteArray();
			// The owner's colour in the corner of the square, as for every city, and the glass above it.
			Assert.Equal(OriginalSprites.City(owner, false)![2, 2], seen[2 * 16 + 2]);
			Assert.NotEqual(OriginalSprites.City(owner, false)!.ToByteArray(), OriginalSprites.DomeCity(owner, false)!.ToByteArray());
			Assert.Equal(OriginalSprites.DomeCity(owner, false)![7, 3], seen[3 * 16 + 7]);
		}
	}
}
