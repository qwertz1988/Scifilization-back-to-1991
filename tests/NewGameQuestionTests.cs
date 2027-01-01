// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Linq;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Screens;
using CivOne.Wonders;

namespace CivOne.Tests
{
	// "New Game (as last)" repeats the last one, "Customize World" asks everything, and the Earth maps
	// ask everything but the world, which is fixed (the user, Dec 2026). By the keyboard from the main menu to the first turn.
	public class NewGameQuestionTests : IDisposable
	{
		private uint _tick;

		public NewGameQuestionTests()
		{
			Sim.EnsureRuntime();
			Close();
		}

		public void Dispose() => Close();

		private static void Close()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Sim.ResetState();
			Sim.ClearTasks();
			Settings s = Settings.Instance;
			(s.World, s.Difficulty, s.Competition, s.Aliens, s.NewAdvances, s.Victories, s.Choices, s.OriginalFolder) = ("", -1, 7, true, true, Victories.All, Choices.Default, "");
		}

		private void Until<T>(string what) where T : IScreen
		{
			for (int i = 0; Common.TopScreen is not T; i++)
			{
				Assert.True(i < 4000, $"never reached {what}, but {Common.TopScreen}");
				Step();
			}
		}

		private void Step()
		{
			foreach (IScreen s in Common.Screens.ToArray()) s.Update(_tick++);
			if (Common.HasScreenType<NewGame>() && !Map.Instance.Ready) System.Threading.Thread.Sleep(5);
		}

		private static void Press(Key key) => Common.TopScreen.KeyDown(new KeyboardEventArgs(key, KeyModifier.None));

		private string[] MainMenu()
		{
			Common.AddScreen(Credits.AtMenu());
			Until<Menu>("the main menu");
			return Items();
		}

		private static string[] Items() => ((Menu)Common.TopScreen).Items.Select(i => i.Text).ToArray();

		private void PlayFromTheTribes()
		{
			Until<Menu>("the tribes");
			Assert.Contains("Romans", string.Join(" ", Items()).Replace("Roman ", "Romans "));
			Press(Key.Enter);
			Until<Input>("the name");
			Press(Key.Enter);
			for (int i = 0; !Game.Started; i++) { Assert.True(i < 4000, "the game never began"); Step(); }
		}

		[Fact]
		public void TheLastGameIsRepeatedWithAllItsAnswers()
		{
			Settings s = Settings.Instance;
			(s.World, s.Difficulty, s.Competition, s.Aliens, s.Victories, s.Choices) = ("3,0,2,1,2", 3, 5, false, Victories.Culture, Choices.CivilWar);
			Assert.Equal(new[] { "New Game (as last)", "Load a Saved Game", "EARTH", "EARTH (EPIC)", "Customize World", "View Hall of Fame", "Credits" }, MainMenu());
			Press(Key.Enter);
			PlayFromTheTribes();
			Game g = Game.Instance;
			Assert.Equal((120, 75, 3, false, Victories.Culture, Choices.CivilWar), (Map.WIDTH, Map.HEIGHT, g.Difficulty, g.Aliens, g.Victories, g.Choices));
			Assert.Equal(975, g.Length);
			Assert.Equal(5, g.Players.Count(p => g.PlayerNumber(p) != 0));
		}

		private static int Width => Map.WIDTH;

		[Fact]
		public void TheFirstGameIsCreatedAndRemembered()
		{
			Assert.Equal("New Game", MainMenu()[0]);
			Press(Key.Enter);
			Until<CustomizeWorld>("the world");
			Press(Key.Up);                                   // small instead of normal
			for (int i = 0; i < 5; i++) Press(Key.Enter);
			Until<AurigaIntroScreen>("the story");
			for (int i = 0; Common.TopScreen is AurigaIntroScreen && i < 4000; i++) { Press(Key.Escape); Step(); }
			Until<Menu>("the difficulty");
			Press(Key.Down);
			Press(Key.Enter);
			Until<GameChoices>("the questions");
			for (int i = 0; Common.TopScreen is GameChoices && i < 20; i++) Press(Key.Enter);
			PlayFromTheTribes();
			Assert.Equal(("1,1,1,1,1", 1, 60, 1), (Settings.Instance.World, Settings.Instance.Difficulty, Width, Game.Instance.Difficulty));
		}

		private void Choose(int row)
		{
			for (int i = 0; i < row; i++) Press(Key.Down);
			Press(Key.Enter);
		}

		[Fact]
		public void EscapeLeadsBackToTheMenu()
		{
			Settings.Instance.World = "2,1,1,1,1";
			Settings.Instance.Difficulty = 0;
			string[] main = MainMenu();
			Choose(4);
			Until<CustomizeWorld>("the world");
			Press(Key.Escape);
			Until<Menu>("the main menu once more");
			Assert.Equal(main, Items());
		}

		[Theory]
		[InlineData("")]
		[InlineData("earth")]
		[InlineData("6,1,1,1,1")]
		[InlineData("2,1,1,1")]
		[InlineData("2,1,x,1,1")]
		public void ADamagedSettingHoldsNoWorld(string world) => Assert.Null(CustomizeWorld.Answers(world));

		private static void Stage(string file) =>
			typeof(Sim).GetMethod("StageEarthBin", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!.Invoke(null, new object[] { file });

		[Theory]
		[InlineData(2, "earth_standard.bin", "earth", 80)]
		[InlineData(3, "earth_epic.bin", "epic", 320)]
		public void TheEarthAsksAboutTheGameAndIsRepeated(int row, string file, string world, int width)
		{
			Stage(file);
			(Settings.Instance.World, Settings.Instance.Difficulty) = ("3,1,1,1,1", 0);
			MainMenu();
			Choose(row);
			if (world == "epic")
			{
				Until<Menu>("the story");
				Assert.Equal(new[] { "Yes", "No" }, Items());
				Choose(1);
			}
			for (int i = 0; Common.TopScreen is not Menu || !Items().Contains("Prince"); i++) { Assert.True(i < 4000, "never reached the difficulty"); Step(); }
			Choose(2);
			Until<GameChoices>("the questions");
			for (int i = 0; Common.TopScreen is GameChoices && i < 20; i++) Press(Key.Enter);
			PlayFromTheTribes();
			Assert.Equal((world, 2, width), (Settings.Instance.World, Game.Instance.Difficulty, Width));

			// "New Game (as last)" is now the Earth, without the questions.
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Sim.ResetState();
			Sim.ClearTasks();
			Assert.Equal("New Game (as last)", MainMenu()[0]);
			Press(Key.Enter);
			PlayFromTheTribes();
			Assert.True(Map.Instance.FixedStartPositions);
			Assert.Equal((2, width), (Game.Instance.Difficulty, Width));
		}

		// The ice of the poles, the special resources and the huts are drawn anew, and now and then the
		// end of a river.
		[Fact]
		public void TheEarthIsAlwaysTheSameLand()
		{
			Terrain[] Load()
			{
				Sim.ResetState();
				Stage("earth_standard.bin");
				Map.Instance.LoadMap();
				return Enumerable.Range(0, Map.WIDTH * Map.HEIGHT).Select(i => Map.Instance[i % Map.WIDTH, i / Map.WIDTH].Type).ToArray();
			}
			var (one, two) = (Load(), Load());
			int[] differ = Enumerable.Range(0, one.Length).Where(i => one[i] != two[i] && i / Map.WIDTH >= 2 && i / Map.WIDTH < Map.HEIGHT - 2).ToArray();
			Assert.True(differ.Length < 20, $"{differ.Length} tiles differ");
			Assert.DoesNotContain(differ, i => one[i] == Terrain.Ocean || two[i] == Terrain.Ocean);
		}
	}
}
