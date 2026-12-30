// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The palace of 1991: when a step is earned, that every step can be built with keys and mouse,
// that it is saved, and that it stays away when it should. CIVONE_RENDER writes pictures.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Original;
using CivOne.Persistence;
using CivOne.Screens;

namespace CivOne.Tests
{
	public class PalaceTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		public PalaceTests()
		{
			Sim.EnsureRuntime();
			Sim.NewGame(width: 80, height: 50);
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Sim.ClearTasks();
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Sim.ClearTasks();
			Canvas(320, 200);
			Settings.Instance.Palace = true;
			Settings.Instance.OriginalFolder = "";
		}

		private static void Canvas(int width, int height)
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			(runtime.CanvasWidth, runtime.CanvasHeight) = (width, height);
		}

		private static void Save(PalaceView screen, string name)
		{
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is not string folder || folder == "") return;
			using FileStream f = File.Create(Path.Combine(folder, $"palace_{name}.ppm"));
			f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {screen.Bitmap.Width} {screen.Bitmap.Height} 255\n"));
			f.Write(screen.Bitmap.ToByteArray().SelectMany(i => new[] { screen.Palette[i].R, screen.Palette[i].G, screen.Palette[i].B }).ToArray());
		}

		private static string StageOf(PalaceView screen) => typeof(PalaceView).GetField("_stage", Any)!.GetValue(screen)!.ToString()!;
		private static void Type(PalaceView screen, char key) => screen.KeyDown(new KeyboardEventArgs(key, KeyModifier.None));

		[Fact]
		public void TheScoresAreThoseOf1991()
		{
			// (1 + 2 + .. + n) * (7 - level) / 2 + 1
			Assert.Equal(new[] { 4, 11, 22, 36 }, Enumerable.Range(1, 4).Select(n => PalaceData.ScoreFor(n, 0)));
			Assert.Equal(new[] { 2, 5, 10, 16 }, Enumerable.Range(1, 4).Select(n => PalaceData.ScoreFor(n, 4)));
		}

		[Fact]
		public void AStepIsEarnedOnceAndOnlyWithTheScore()
		{
			var palace = new PalaceData();
			Assert.False(palace.Earn(3, 0));
			Assert.True(palace.Earn(4, 0));
			Assert.False(palace.Earn(4, 0));
			Assert.True(palace.Earn(11, 0));
			int more = 0;
			while (palace.Earn(100000, 0)) more++;
			Assert.Equal(PalaceData.MaxUpgrades - 2, more);
		}

		[OriginalFilesFact]
		public void EveryStepCanBeBuiltWithTheKeys()
		{
			var palace = new PalaceData();
			var dice = new Random(3);
			int steps = 0;
			while (!palace.Complete)
			{
				Assert.True(steps < PalaceData.MaxUpgrades, "more steps than upgrades");
				var screen = new PalaceView(palace, build: true);
				screen.Update(0);
				if (steps == 0) Save(screen, "message");
				Type(screen, ' ');
				Assert.Equal("Section", StageOf(screen));
				screen.Update(1);
				if (steps == 9) Save(screen, "section");
				int before = palace.Save().Skip(1).Take(7).Sum() + palace.Save().Skip(15).Sum();
				for (int tries = 0; StageOf(screen) == "Section"; tries++)
				{
					Assert.True(tries < 500, "nothing can be chosen");
					Type(screen, "1234567abc"[dice.Next(10)]);
				}
				screen.Update(2);
				if (StageOf(screen) == "Style")
				{
					if (steps is > 9 and < 16) Save(screen, "style");
					Type(screen, '9');
					Assert.Equal("Style", StageOf(screen));
					Type(screen, (char)('1' + dice.Next(3)));
				}
				Assert.Equal("Change", StageOf(screen));
				Assert.Equal(before + 1, palace.Save().Skip(1).Take(7).Sum() + palace.Save().Skip(15).Sum());
				for (uint t = 3; t < 60; t++)
				{
					screen.Update(t);
					if (steps == 16 && t == 22) Save(screen, "change");
				}
				Assert.Equal("View", StageOf(screen));
				if (steps % 6 == 5) Save(screen, $"step{steps + 1:00}");
				steps++;
				screen.Dispose();
			}
			Assert.Equal(PalaceData.MaxUpgrades, steps);
			using var done = new PalaceView(palace, build: false);
			done.Update(0);
			Save(done, "complete");
		}

		[OriginalFilesFact]
		public void EachStyleIsDrawnWhole()
		{
			for (int style = 0; style < 3; style++)
			for (int level = 1; level <= 4; level += 3)
			{
				var palace = PalaceData.Load(new[] { 9 }.Concat(Enumerable.Repeat(level, 7)).Concat(Enumerable.Repeat(style, 7)).Concat(new[] { 1, 2, 3 }).ToArray());
				using var screen = new PalaceView(palace, build: false);
				screen.Update(0);
				Save(screen, $"style{style}_{level}");
			}
		}

		[OriginalFilesFact]
		public void TheMouseChoosesToo()
		{
			Canvas(576, 360);
			var palace = new PalaceData();
			using var screen = new PalaceView(palace, build: true);
			screen.Update(0);
			Assert.Equal(576, screen.Bitmap.Width);
			void Click(int x, int y) => screen.MouseDown(new ScreenEventArgs(x + 128, y + 80, MouseButton.Left));
			Click(5, 5);
			Click(-20, 20);
			Assert.Equal("Section", StageOf(screen));
			Click(0, 100);            // number 1 is not there yet: the next one inwards is 3
			Assert.Equal("Style", StageOf(screen));
			Click(200, 50);
			Assert.Equal((1, 1), (palace.Level(2), palace.Style(2)));
			Click(1, 1);
			Click(1, 1);

			using var garden = new PalaceView(palace, build: true);
			garden.Update(0);
			garden.MouseDown(new ScreenEventArgs(0 + 128, 0 + 80, MouseButton.Left));
			garden.MouseDown(new ScreenEventArgs(310 + 128, 190 + 80, MouseButton.Left));
			Assert.Equal(1, palace.Garden(2));
		}

		private static void Offer() => typeof(Game).GetMethod("OfferPalaceUpgrade", Any)!.Invoke(Game.Instance, null);

		[OriginalFilesFact]
		public void ItIsOfferedToAPlayerWithACapitalOnly()
		{
			Game g = Game.Instance;
			Offer();
			Assert.True(g.Palace.Earned == 0 && Sim.PendingTaskTypes().Length == 0, "offered without a capital");

			City city = g.AddCity(g.HumanPlayer, 0, g.HumanPlayer.StartX > 0 ? g.HumanPlayer.StartX : 40, 25)!;
			city.Size = 5;
			if (!city.HasBuilding<Palace>()) city.AddBuilding(new Palace());
			Sim.ClearTasks();
			Settings.Instance.Palace = false;
			Offer();
			Assert.Equal(0, g.Palace.Earned);
			Settings.Instance.Palace = true;
			Settings.Instance.OriginalGraphics = false;
			try { Offer(); } finally { Settings.Instance.OriginalGraphics = true; }
			Assert.Equal(0, g.Palace.Earned);
			Offer();
			Assert.Equal(1, g.Palace.Earned);
			Assert.Single(Sim.PendingTaskTypes());
		}

		[OriginalFilesFact]
		public void TheEndOfARealTurnOffersIt()
		{
			Game g = Game.Instance;
			City city = g.AddCity(g.HumanPlayer, 0, 40, 25)!;
			city.Size = 5;
			if (!city.HasBuilding<Palace>()) city.AddBuilding(new Palace());
			Sim.ClearTasks();
			uint turn = g.GameTurn;
			for (int i = 0; i < 20 && g.GameTurn == turn; i++) g.EndTurn();
			Assert.True(g.GameTurn == turn + 1, "the turn did not end");
			Assert.Equal(1, g.Palace.Earned);
		}

		// In the tall side bar the tiny palace has a strip of its own; at 200 lines it stands
		// where the government was. The panels fill the column either way.
		[OriginalFilesTheory]
		[InlineData(192, 50)]
		[InlineData(352, 67)]
		public void TheSideBarShowsItSmall(int height, int panel)
		{
			OriginalArt.Reload();
			using Palette palette = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) palette.MergePalette(theme, 1, 17);
			var bar = new CivOne.Screens.GamePlayPanels.SideBar(palette);
			bar.Resize(height);
			int Panel(string name) => ((Picture)bar.GetType().GetField(name, Any)!.GetValue(bar)!).Height;
			void Shot(string name)
			{
				bar.Update(0);
				if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is not string folder || folder == "") return;
				using FileStream f = File.Create(Path.Combine(folder, $"palace_bar{height}_{name}.ppm"));
				f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 80 {height} 255\n"));
				f.Write(bar.Bitmap.ToByteArray().SelectMany(i => new[] { bar.Palette[i].R, bar.Palette[i].G, bar.Palette[i].B }).ToArray());
			}
			Shot("none");
			byte[] before = bar.Bitmap.ToByteArray();
			Assert.Equal(50, Panel("_demographics"));
			PalaceData palace = Game.Instance.Palace;
			foreach (int i in new[] { 3, 2, 4 }) palace.Build(i, i % 3);
			Shot("three");
			// The castle's grey stone, in the colour of the 1991 palette.
			Assert.Contains(OriginalPalette.Slot(7), OriginalPalace.Tiny(palace)!.Bitmap.ToByteArray());
			Assert.NotEqual(before, bar.Bitmap.ToByteArray());
			for (int l = 0; l < 4; l++) foreach (int i in new[] { 3, 2, 4, 1, 5, 0, 6 }) palace.Build(i, l < 2 ? 0 : i % 3);
			Shot("full");
			Assert.Equal((panel, height - 11 - 50 - panel), (Panel("_demographics"), Panel("_gameInfo")));
			Settings.Instance.Palace = false;
			Shot("off");
			Assert.Equal(50, Panel("_demographics"));
		}

		[OriginalFilesFact]
		public void TheNationsTunePlaysWhileItIsOpen()
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			void Watch(bool music)
			{
				Settings.Instance.PalaceMusic = music;
				var screen = new PalaceView(Game.Instance.Palace, build: false);
				Assert.Null(runtime.Music);
				Common.AddScreen(screen);
				screen.Update(0);
				Assert.Equal(music, runtime.Music is not null);
				screen.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None));
				Assert.Null(runtime.Music);
			}
			try { Watch(true); Watch(false); }
			finally { Settings.Instance.PalaceMusic = true; }
		}

		[Fact]
		public void ItIsSavedAndADamagedOneStartsAgain()
		{
			var palace = new PalaceData();
			palace.Earn(100, 0);
			palace.Build(3, 2);
			palace.Plant(1);
			Assert.Equal(palace.Save(), PalaceData.Load(palace.Save()).Save());
			Assert.Equal(new PalaceData().Save(), PalaceData.Load(null).Save());
			Assert.Equal(new PalaceData().Save(), PalaceData.Load(new[] { 1, 2 }).Save());
			Assert.InRange(PalaceData.Load(Enumerable.Repeat(99, 18).ToArray()).Level(0), 0, 4);
		}

		[Fact]
		public void TheGameFileKeepsIt()
		{
			Game.Instance.Palace.Earn(100, 0);
			Game.Instance.Palace.Build(4, 1);
			Game.Instance.Palace.Plant(2);
			int[] before = Game.Instance.Palace.Save();
			string path = Path.Combine(Path.GetTempPath(), $"palace_{Guid.NewGuid():N}.cos");
			try
			{
				Game.Instance.SaveCos(path);
				Sim.ResetState();
				Assert.True(Game.LoadCos(path), "the game does not load");
				Assert.Equal(before, Game.Instance.Palace.Save());

				// A game saved before there was a palace.
				string[] old = File.ReadAllLines(path);
				int at = Array.FindIndex(old, l => l.TrimStart().StartsWith("Palace:", StringComparison.OrdinalIgnoreCase));
				Assert.True(at >= 0, "no palace in the file");
				int end = at + 1;
				while (old[end].TrimStart().StartsWith("- ")) end++;
				File.WriteAllLines(path, old.Take(at).Concat(old.Skip(end)));
				Sim.ResetState();
				Assert.True(Game.LoadCos(path), "an old game does not load");
				Assert.Equal(new PalaceData().Save(), Game.Instance.Palace.Save());
			}
			finally { File.Delete(path); }
		}

		// Played by the computer, so nothing is offered; the scores tell when it would be.
		[OriginalFilesFact]
		public void ItComesNowAndThenInARealGame()
		{
			bool autopilot = Settings.Instance.Autopilot;
			Game g = Game.Instance;
			var wouldBe = new PalaceData();
			var turns = new List<string>();
			Settings.Instance.Autopilot = true;
			try
			{
				Sim.RunTurns(60, turn =>
				{
					int best = g.Players.Where(p => p is not null && g.PlayerNumber(p) != 0).Max(p => p.Score);
					if (wouldBe.Earn(best, g.Difficulty)) turns.Add($"{turn}:{best}");
				});
			}
			finally { Settings.Instance.Autopilot = autopilot; }
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is string folder && folder != "")
				File.WriteAllText(Path.Combine(folder, "palace_pace.txt"), $"level {g.Difficulty}, human score {g.HumanPlayer.Score}, earned {g.Palace.Earned}, best rival: {string.Join(" ", turns)}");
			Assert.InRange(wouldBe.Earned, 1, 59);
		}
	}
}
