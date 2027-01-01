// The wheel's zoom steps (the user, Jan 2027: "zooming messes up the graphics"): further in every
// pixel is a whole square, further out a tile keeps its look instead of losing every other line.

using System;
using System.Linq;
using CivOne;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Screens.GamePlayPanels;

namespace CivOne.Tests
{
	public class MapZoomTests : IDisposable
	{
		private readonly string _folder;
		public MapZoomTests()
		{
			Sim.EnsureRuntime();
			_folder = Settings.Instance.OriginalFolder;
		}
		public void Dispose() => Settings.Instance.OriginalFolder = _folder;

		// "Not so fast" (the user, Jan 2027): near the normal size a turn of the wheel changes it by a quarter at most.
		[Fact]
		public void TheStepsAreSmallAndWholePixels()
		{
			int[] pixels = MapZoomSettings.Presets.Select(p => (16 * p + 500) / 1000).ToArray();
			Assert.Equal(pixels.Distinct().OrderByDescending(p => p), pixels);
			Assert.Equal((48, 2), (pixels.First(), pixels.Last()));
			Assert.Contains(1000, MapZoomSettings.Presets);
			for (int i = 1; i < pixels.Length; i++)
				if (pixels[i] >= 8) Assert.True(pixels[i - 1] <= 1.25 * pixels[i], $"{pixels[i - 1]} -> {pixels[i]}");
		}

		private static byte[] Glass(GameMap map) => map.Bitmap.ToByteArray();

		// The picture glides: the first frame is where the map was, the last where it will rest, and
		// in between the square under the mouse does not move. A second turn goes on from there.
		[Theory]
		[InlineData(1000, 1)]
		[InlineData(1000, -1)]
		[InlineData(500, 1)]
		[InlineData(250, -1)]
		public void TheMapGlidesToTheNextLevel(int zoom, int turn)
		{
			var clock = GameMap.Clock;
			long now = 1000;
			bool reveal = Settings.Instance.RevealWorld;
			try
			{
				GameMap.Clock = () => now;
				Settings.Instance.RevealWorld = true;
				Sim.NewGame(width: 80, height: 50);
				foreach (var unit in Game.Instance.GetUnits()) Game.Instance.DisbandUnit(unit);
				Game.Instance.HumanPlayer.MapZoomBasisPoints = zoom;
				var map = new GameMap();
				map.Resize(496, 352);
				map.CenterOnPoint(40, 25);
				map.Update(2);
				byte[] before = Glass(map);
				map.MouseWheel(new ScreenEventArgs(301, 187, MouseButton.None, KeyModifier.None, turn, 0));
				Assert.True(GameMap.Gliding);
				map.Update(2);
				int Differ(byte[] a, byte[] b) => a.Zip(b, (x, y) => x == y ? 0 : 1).Sum();
				// Shrunk, a level at rest picks its pixels with more care than the glide.
				if (zoom == 1000) Assert.Equal(0, Differ(before, Glass(map)));
				var seen = new System.Collections.Generic.HashSet<string>();
				for (int i = 0; i < 10; i++)
				{
					now += GameMap.GlideMilliseconds / 12;
					map.Update(2);
					seen.Add(Convert.ToBase64String(System.Security.Cryptography.SHA256.HashData(Glass(map))));
					if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is string folder && i % 3 == 0)
					{
						using var f = new System.IO.BinaryWriter(System.IO.File.Create(System.IO.Path.Combine(folder, $"glide_{zoom}_{turn}_{i}.ppm")));
						f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {map.Bitmap.Width} {map.Bitmap.Height} 255\n"));
						using Palette p = Common.GetPalette256.Copy();
						f.Write(Glass(map).SelectMany(c => new[] { p[c].R, p[c].G, p[c].B }).ToArray());
					}
				}
				Assert.True(seen.Count >= 9, $"{seen.Count} different pictures");
				now += GameMap.GlideMilliseconds + 200;
				map.Update(2);
				Assert.False(GameMap.Gliding);
				byte[] rest = Glass(map);
				map.ForceRefresh();
				map.Update(4);
				Assert.Equal(0, Differ(rest, Glass(map)));
			}
			finally { (GameMap.Clock, Settings.Instance.RevealWorld) = (clock, reveal); }
		}

		// Saves hold the steps of before.
		[Theory]
		[InlineData(0, 1000)]
		[InlineData(900, 875)]
		[InlineData(600, 625)]
		[InlineData(99999, 3000)]
		public void AnOldZoomBecomesTheNearestStep(int saved, int step) => Assert.Equal(step, MapZoomSettings.NormalizeBasisPoints(saved));

		[Fact]
		public void LargerRepeatsEveryPixel()
		{
			using Bytemap tile = MapTile.OceanBase.Bitmap;
			using Bytemap big = GameMap.ScaleBitmap(tile, 48, 48);
			for (int y = 0; y < 48; y++) for (int x = 0; x < 48; x++) Assert.Equal(tile[x / 3, y / 3], big[x, y]);
		}

		// A single odd pixel in the corner that was always picked no longer stands for its block.
		[Fact]
		public void SmallerShowsWhatMostOfTheBlockLooksLike()
		{
			using Bytemap tile = new Bytemap(16, 16);
			for (int y = 0; y < 16; y++) for (int x = 0; x < 16; x++) tile[x, y] = (byte)(x % 2 == 0 && y % 2 == 0 ? 15 : 9);
			using Bytemap small = GameMap.ScaleBitmap(tile, 8, 8);
			Assert.All(small.ToByteArray(), p => Assert.Equal(9, p));
		}

		[Fact]
		public void WhatIsClearStaysClear()
		{
			using Bytemap tile = new Bytemap(16, 16);
			for (int y = 0; y < 16; y++) for (int x = 8; x < 16; x++) tile[x, y] = 9;
			using Bytemap small = GameMap.ScaleBitmap(tile, 4, 4);
			for (int y = 0; y < 4; y++) for (int x = 0; x < 4; x++) Assert.Equal(x < 2 ? 0 : 9, small[x, y]);
		}

		// Through the game's own screen, which draws the map only when something asks for it. The
		// glide may end on a tick on which a resting map is not drawn.
		[Theory]
		[InlineData(5)]
		[InlineData(6)]
		public void TheGameScreenShowsTheGlideAndItsEnd(int lastTick)
		{
			var clock = GameMap.Clock;
			long now = 1000;
			Sim.NewGame(width: 80, height: 50);
			Sim.ClearTasks();   // while a task is up the screen hears no mouse
			GameMap.Clock = () => now;
			bool reveal = Settings.Instance.RevealWorld;
			Settings.Instance.RevealWorld = true;
			var screen = new GamePlay();
			Common.AddScreen(screen);
			try
			{
				screen.CenterOnPoint(40, 25);
				screen.Update(2);
				byte[] before = screen.Bitmap.ToByteArray();
				Sim.ClearTasks();
				Assert.True(screen.MouseWheel(new ScreenEventArgs(200, 100, MouseButton.None, KeyModifier.None, 1, 0)));
				Assert.True(GameMap.Gliding);
				screen.Update(3);
				now += 150;
				screen.Update(4);
				byte[] between = screen.Bitmap.ToByteArray();
				Assert.True(before.Zip(between, (a, b) => a == b ? 0 : 1).Sum() > 1000);
				now += 250;
				screen.Update((uint)lastTick);
				byte[] end = screen.Bitmap.ToByteArray();
				Assert.True(between.Zip(end, (a, b) => a == b ? 0 : 1).Sum() > 1000);
				screen.RefreshMap();
				screen.Update(8);
				int differ = end.Zip(screen.Bitmap.ToByteArray(), (a, b) => a == b ? 0 : 1).Sum();
				Assert.True(differ < 600, $"{differ}");   // a unit blinks
			}
			finally { (GameMap.Clock, Settings.Instance.RevealWorld) = (clock, reveal); Common.DestroyScreen(screen); }
		}

		[Theory]
		[InlineData(500, 8)]
		[InlineData(1000, 16)]
		[InlineData(2000, 32)]
		public void TheTileUnderTheMouseFollowsTheZoom(int zoom, int px)
		{
			Sim.NewGame(width: 80, height: 50);
			Game.Instance.HumanPlayer.MapZoomBasisPoints = zoom;
			var screen = new GamePlay();
			Common.AddScreen(screen);
			try
			{
				screen.Update(2);
				screen.CenterOnPoint(40, 25);
				int left = Settings.Instance.RightSideBar ? 0 : 80;
				var find = typeof(GamePlay).GetMethod("ResolveCursorTile", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!;
				var tile = ((int X, int Y)?)find.Invoke(screen, new object[] { left + 3 * px + 1, 8 + 2 * px + 1 });
				Assert.Equal(((screen.X + 3) % Map.WIDTH, screen.Y + 2), tile);
			}
			finally { Common.DestroyScreen(screen); }
		}

		// The square under the mouse stays there, all the way in and out again.
		[Fact]
		public void TheWheelZoomsToTheMouse()
		{
			Sim.NewGame(width: 80, height: 50);
			var map = new GameMap();
			map.Resize(496, 352);
			map.CenterOnPoint(40, 25);
			const int mouseX = 301, mouseY = 187;
			(int, int) Under() => ((map.X + mouseX / map.TilePixelSize) % Map.WIDTH, map.Y + mouseY / map.TilePixelSize);
			var tile = Under();
			foreach (int step in new[] { 1, 1, 1, 1, 1, 1, -1, -1, -1, -1, -1, -1 })
			{
				map.MouseWheel(new ScreenEventArgs(mouseX, mouseY, MouseButton.None, KeyModifier.None, step, 0));
				Assert.Equal(tile, Under());
				if (step == 1) Assert.True(map.TilePixelSize > 16);
			}
		}

		// Names shrunk with the map cannot be read: they keep their size, and far out they go.
		[OriginalFilesFact]
		public void ACitysNameKeepsItsSizeFurtherOut()
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Sim.NewGame(width: 80, height: 50);
			for (int y = 15; y < 36; y++) for (int x = 25; x < 56; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			foreach (var unit in Game.Instance.GetUnits()) Game.Instance.DisbandUnit(unit);
			Game.Instance.AddCity(Game.Instance.HumanPlayer, 1, 40, 25);
			Game.Instance.HumanPlayer.Explore(40, 25, range: 8);
			int Ink(int zoom)
			{
				Game.Instance.HumanPlayer.MapZoomBasisPoints = zoom;
				var map = new GameMap();
				map.Resize(240, 192);
				map.CenterOnPoint(40, 25);
				map.Update(2);
				return map.Bitmap.ToByteArray().Count(p => p == OriginalPalette.Slot(11));
			}
			int full = Ink(1000);
			Assert.True(full > 20, $"{full}");
			Assert.Equal(full, Ink(500));
			Assert.Equal(0, Ink(250));
		}
	}
}
