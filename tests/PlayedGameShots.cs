// CivOne tests
//
// Pictures of a game the computer played (AutoplayHarness, CIVONE_HARNESS_SHOTS=<folder>). The
// game leaves a save every few turns and is drawn from those after its end, so looking at it
// cannot change how it goes. With the player's own 1991 files (CIVONE_ORIGINAL) the pictures
// show original art: they belong outside the repository.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Civilizations;
using CivOne.Screens;
using CivOne.Units;

namespace CivOne.Tests
{
	internal static class PlayedGameShots
	{
		internal const int EveryTurns = 5, Pictures = 16;

		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

		// Spread over the whole game, its last save included.
		internal static T[] Spread<T>(IReadOnlyList<T> all, int wanted) => all.Count <= wanted ? all.ToArray()
			: Enumerable.Range(0, wanted).Select(i => all[(int)Math.Round(i * (all.Count - 1) / (double)(wanted - 1))]).ToArray();

		// Returns how many pictures were made. The current game is gone afterwards.
		internal static int Draw(string saves, string folder)
		{
			Directory.CreateDirectory(folder);
			string? repo = Environment.GetEnvironmentVariable("CIVONE_REPO");
			string tiles = Path.Combine(Settings.Instance.StorageDirectory, "unit_tiles");
			Directory.CreateDirectory(tiles);
			if (repo is not null)
				foreach (string file in Directory.GetFiles(Path.Combine(repo, "runtime", "sdl", "Resources", "defaults", "unit_tiles")))
					File.Copy(file, Path.Combine(tiles, Path.GetFileName(file)), true);
			string original = Settings.Instance.OriginalFolder;
			Settings.Instance.OriginalFolder = Environment.GetEnvironmentVariable("CIVONE_ORIGINAL") ?? "";
			BaseUnit.LoadModifications();
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			(int, int) canvas = (runtime.CanvasWidth, runtime.CanvasHeight);
			(runtime.CanvasWidth, runtime.CanvasHeight) = (576, 360);
			int made = 0;
			try
			{
				foreach (string save in Spread(Directory.GetFiles(saves, "*.cos").OrderBy(f => f, StringComparer.Ordinal).ToArray(), Pictures))
				{
					Sim.ResetState();
					if (!Game.LoadCos(save)) continue;
					Game g = Game.Instance;
					typeof(Game).GetField("_currentPlayer", Any)!.SetValue(g, g.PlayerNumber(g.HumanPlayer));
					City[] cities = g.GetCities().Where(c => c.Size > 0).ToArray();
					if (cities.Length == 0) continue;

					// In turn: the player's own land, the place where most nations meet, the visitors.
					City own = cities.Where(c => c.Owner == g.PlayerNumber(g.HumanPlayer)).OrderByDescending(c => c.Size).FirstOrDefault() ?? cities[0];
					City crowded = cities.OrderByDescending(c => cities.Where(o => Math.Abs(o.X - c.X) < 13 && Math.Abs(o.Y - c.Y) < 10).Select(o => o.Owner).Distinct().Count()).First();
					City? visitors = g.Players.FirstOrDefault(p => p?.Civilization is Olvir && p.Cities.Length > 0)?.Cities.OrderByDescending(c => c.Size).First();
					(string what, City at) = visitors is not null && made % 2 == 1 ? ("visitors", visitors) : made % 2 == 0 ? ("crowded", crowded) : ("own", own);

					g.HumanPlayer.Explore(at.X, at.Y, range: 18);
					Sim.ClearTasks();
					foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
					var map = new GamePlay();
					Common.AddScreen(map);
					map.CenterOnPoint(at.X, at.Y);
					for (uint t = 1; t <= 4; t++) map.Update(t);
					string year = Common.YearString(g.GameTurn).Replace(' ', '_');
					using FileStream f = File.Create(Path.Combine(folder, $"{g.GameTurn:0000}_{year}_{what}.ppm"));
					f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {map.Bitmap.Width} {map.Bitmap.Height} 255\n"));
					f.Write(map.Bitmap.ToByteArray().SelectMany(i => new[] { map.Palette[i].R, map.Palette[i].G, map.Palette[i].B }).ToArray());
					made++;
				}
			}
			finally
			{
				foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
				Settings.Instance.OriginalFolder = original;
				(runtime.CanvasWidth, runtime.CanvasHeight) = canvas;
			}
			return made;
		}
	}
}
