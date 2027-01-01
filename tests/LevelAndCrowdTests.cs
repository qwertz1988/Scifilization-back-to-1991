// SPDX-License-Identifier: GPL-3.0-or-later
//
// The difficulty page says what each level changes, and the number of civilizations is free on
// every map, with a warning where it gets crowded. CIVONE_RENDER writes the pages.

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Screens;
using CivOne.Units;

namespace CivOne.Tests
{
	public class LevelAndCrowdTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

		public LevelAndCrowdTests() => Sim.EnsureRuntime();

		public void Dispose()
		{
			foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
			Settings s1 = Settings.Instance;
			(s1.NewAdvances, s1.DeityEnabled, s1.Difficulty, s1.Competition, s1.Choices) = (true, false, -1, 7, Choices.Default);
			s1.OriginalGraphics = true;
			s1.OriginalFolder = "";
			Sim.ResetState();
		}

		private static void Render(IScreen[] layers, string name)
		{
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is not string folder) return;
			using var f = new BinaryWriter(File.Create(Path.Combine(folder, name + ".ppm")));
			int w = layers[0].Bitmap.Width, h = layers[0].Bitmap.Height;
			f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {w} {h} 255\n"));
			for (int y = 0; y < h; y++)
			for (int x = 0; x < w; x++)
			{
				byte c = layers.Select(l => l.Bitmap[x, y]).LastOrDefault(b => b != 0);
				var rgb = layers[0].Palette[c];
				f.Write(new[] { rgb.R, rgb.G, rgb.B });
			}
		}

		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void EveryMarkedLevelIsExplainedOnThePage(bool of1991)
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder ?? "";
			Settings.Instance.OriginalGraphics = of1991;
			Settings.Instance.DeityEnabled = true;
			var page = new NewGame();
			Common.AddScreen(page);
			page.Update(0);
			var menu = (Menu)Common.TopScreen;
			Assert.Equal(6, menu.Items.Count);
			byte[] before = [];
			for (int level = 0; level < 6; level++)
			{
				// The mouse over a row marks it, without a click.
				menu.MouseMove(new ScreenEventArgs(menu.X + 20, menu.Y + (level + 1) * 8 + 3, MouseButton.None));
				Assert.Equal(level, menu.ActiveItem);
				Assert.True(page.Update(1));
				Assert.False(page.Update(2));
				menu.Update(1);
				byte[] now = page.Bitmap.ToByteArray();
				Assert.NotEqual(before, now);
				before = now;
				foreach (string line in NewGame.Explain(level))
					Assert.True(Resources.Instance.GetTextSize(0, line).Width <= menu.MenuWidth - 4, line);
				Render([page, menu], $"level_{(of1991 ? 1991 : 2026)}_{level}");
			}
			menu.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None));
			page.Update(3);
			Assert.IsType<GameChoices>(Common.TopScreen);
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheExplanationsAreTheRules(bool only1991)
		{
			Settings.Instance.NewAdvances = !only1991;
			int first = 0;
			for (int level = 0; level < 6; level++)
			{
				Settings.Instance.Choices = Choices.None;   // salt would please one more
				Sim.NewGame(difficulty: level);
				Game g = Game.Instance;
				string text = string.Join("|", NewGame.Explain(level));
				for (int y = 20; y <= 30; y++)
				for (int x = 35; x <= 45; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
				g.HumanPlayer.Explore(40, 25, range: 4);
				City city = g.AddCity(g.HumanPlayer, 0, 40, 25)!;
				g.HumanPlayer.LuxuriesRate = 0;
				foreach (var b in city.Buildings.ToArray()) city.RemoveBuilding(b);
				int Unhappy(byte size) { city.Size = size; city.ResetResourceTiles(); city.InvalidateCache(); return city.Citizens.Count(c => c is Citizen.UnhappyMale or Citizen.UnhappyFemale); }
				Assert.Equal(0, Unhappy((byte)(6 - level)));
				Assert.Equal(1, Unhappy((byte)(7 - level)));
				Assert.StartsWith($"Content in a city: {6 - level}|", text);

				foreach (var a in Common.Advances.Take(20)) g.HumanPlayer.AddAdvance(a, false);
				if (level == 0) first = g.HumanPlayer.ScienceCost;
				else Assert.Contains($"Research: {100 * g.HumanPlayer.ScienceCost / first - 100}% dearer", text);

				int raids = Enumerable.Range(0, 200).First(t => { g.GameTurn = (ushort)t; return Barbarian.IsLandSpawnTurn; });
				Assert.Contains($"from turn {raids}|", text);

				// Armor, so that the eighths do not vanish in the rounding.
				IUnit raider = g.CreateUnit(UnitType.Armor, 50, 25, 0)!, mine = g.CreateUnit(UnitType.Armor, 51, 25, g.PlayerNumber(g.HumanPlayer))!;
				int full = raider.Attack * 8, strength = Strength(raider, mine);
				Assert.Equal(new[] { 1, 2, 6, 8, 10, 12 }[level] * full / 8, strength);
				Assert.Equal(level == 0 ? 2 * full : full, Strength(mine, raider));
				Assert.Equal(level == 0, text.Contains("doubled"));
			}
		}

		private static void Open(GameChoices screen, string title)
		{
			var pages = (Array)typeof(GameChoices).GetField("_pages", Any)!.GetValue(screen)!;
			int page = Enumerable.Range(0, pages.Length).First(i => (string)pages.GetValue(i)!.GetType().GetField("Title", Any)!.GetValue(pages.GetValue(i))! == title);
			typeof(GameChoices).GetMethod("Open", Any)!.Invoke(screen, [page]);
		}

		private static int Strength(IUnit attacker, IUnit defender)
		{
			MethodInfo method = typeof(BaseUnit).GetMethods(Any).Single(m => m.Name == "AttackStrength");
			return (int)method.Invoke(attacker, method.GetParameters().Length == 1 ? [defender] : [defender, false, null])!;
		}

		[Theory]
		[InlineData(3, 3)]
		[InlineData(9, 7)]
		public void AnyNumberCanJoinAndACrowdIsWarnedOf(int room, int preset)
		{
			int chosen = 0;
			var screen = new GameChoices(room, n => chosen = n, () => { });
			Common.AddScreen(screen);
			object Field(string name) => typeof(GameChoices).GetField(name, Any)!.GetValue(screen)!;
			Assert.Equal(preset, (int)Field("_civilizations"));
			Open(screen, "Civilizations");
			screen.Update(0);
			var rows = (Array)Field("_rows");
			string Of(object row, string what) => (string)row.GetType().GetField(what, Any)!.GetValue(row)!;
			Assert.Equal(13, rows.Length);
			foreach (object row in rows)
			{
				int n = int.Parse(Of(row, "Text").Split(' ')[0]);
				Assert.Equal(n > room, Of(row, "Help").StartsWith("Warning"));
				Assert.Equal(n > room, Of(row, "Text").EndsWith('!'));
				Assert.True(NewGame.WrapToWidth(Of(row, "Help"), 296).Length <= 4);
			}
			for (int i = preset; i < 15; i++) screen.KeyDown(new KeyboardEventArgs(Key.Up, KeyModifier.None));
			screen.Update(1);
			Render([screen], $"crowd_{room}");
			for (int i = 0; Common.TopScreen == screen && i < 20; i++) screen.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None));
			Assert.Equal(15, chosen);
		}

		[OriginalFilesTheory]
		[InlineData(true, true)]
		[InlineData(true, false)]
		[InlineData(false, true)]
		public void EveryWayToWinIsExplainedInFull(bool of1991, bool aliens)
		{
			Settings s = Settings.Instance;
			s.OriginalFolder = OriginalFilesFactAttribute.Folder ?? "";
			(s.OriginalGraphics, s.Aliens, s.Difficulty) = (of1991, aliens, 3);
			Sim.NewGame();
			var screen = new GameChoices(15, _ => { }, () => { });
			Common.AddScreen(screen);
			Open(screen, "Ways to win");
			var rows = (Array)typeof(GameChoices).GetField("_rows", Any)!.GetValue(screen)!;
			Assert.Equal(5, rows.Length);
			for (int i = 0; i < rows.Length; i++)
			{
				string help = (string)rows.GetValue(i)!.GetType().GetField("Help", Any)!.GetValue(rows.GetValue(i))!;
				int lines = NewGame.WrapToWidth(help, 296).Length;
				Assert.True(lines <= 6, $"{lines} lines: {help}");
				if (help.Contains("in a row at your level")) Assert.Contains("90 turns", help);   // King
				screen.Update((uint)i);
				Render([screen], $"win_{(of1991 ? 1991 : 2026)}_{aliens}_{i}");
				screen.KeyDown(new KeyboardEventArgs(Key.Down, KeyModifier.None));
			}
		}

		[Theory]
		[InlineData(40, 25, 14)]
		[InlineData(40, 25, 15)]
		[InlineData(60, 40, 15)]
		public void EverybodyGetsAPlaceOnASmallMap(int width, int height, int civilizations)
		{
			for (short seed = 1; seed <= 6; seed++)
			{
				Sim.NewGame(width: width, height: height, competition: civilizations, seed: seed);
				IUnit[] starts = Game.Instance.GetUnits().Where(u => u is Settlers).GroupBy(u => u.Owner).Select(o => o.First()).ToArray();
				Assert.Equal(civilizations, starts.Length);
				Assert.All(starts, a => Assert.DoesNotContain(starts, b => b != a && Common.DistanceToTile(a.X, a.Y, b.X, b.Y) < 2));
			}
		}
	}
}
