// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The options in the game and Setup before it: each row changes its own setting and no other,
// shows it, and is still there after a restart or in the saved game.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Screens;

namespace CivOne.Tests
{
	public class SettingsMenuTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
		private static TestRuntime Runtime => (TestRuntime)RuntimeHandler.Runtime;

		public SettingsMenuTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder ?? "";
			Sim.NewGame(width: 80, height: 50);
			Runtime.Profile = new Dictionary<string, string>();
		}

		public void Dispose()
		{
			ForgetHeldOptions();
			Runtime.Profile = null;
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Settings.Instance.OriginalGraphics = true;
			Settings.Instance.OriginalFolder = "";
		}

		private static (Func<string> Label, Func<bool> Get, Action Toggle)[] Rows(GameOptions screen) =>
			((Func<string>, Func<bool>, Action)[])typeof(GameOptions).GetField("_options", Any)!.GetValue(screen)!;

		private static void ForgetHeldOptions()
		{
			Settings s = Settings.Instance;
			s.InstantAdvice = s.EndOfTurn = s.Animations = s.EnemyMoves = s.CivilopediaText = GameOption.Default;
		}

		private static void Press(IScreen screen, Key key) => screen.KeyDown(new KeyboardEventArgs(key, KeyModifier.None));

		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void EveryRowChangesItselfAndNothingElse(bool of1991)
		{
			Settings.Instance.OriginalGraphics = of1991;
			Common.AddScreen(new GamePlay());
			var screen = new GameOptions();
			Common.AddScreen(screen);
			var rows = Rows(screen);
			Assert.Equal(14, rows.Length);
			Assert.Equal(rows.Length, rows.Select(r => r.Label()).Distinct().Count());
			screen.Update(0);
			for (int i = 0; i < rows.Length; i++, Press(screen, Key.Down))
			{
				bool[] before = rows.Select(r => r.Get()).ToArray();
				byte[] drawn = screen.Bitmap.ToByteArray();
				Press(screen, Key.Space);
				screen.Update(1);
				bool[] after = rows.Select(r => r.Get()).ToArray();
				Assert.Equal(new[] { rows[i].Label() }, rows.Where((_, n) => before[n] != after[n]).Select(r => r.Label()));
				Assert.NotEqual(drawn, screen.Bitmap.ToByteArray());
				Press(screen, Key.Enter);
				screen.Update(2);
				Assert.Equal(before, rows.Select(r => r.Get()));
			}
		}

		[OriginalFilesFact]
		public void TheOptionsSurviveARestartOrStayInTheSavedGame()
		{
			Common.AddScreen(new GamePlay());
			var screen = new GameOptions();
			Common.AddScreen(screen);
			var rows = Rows(screen);
			string path = Path.Combine(Settings.Instance.SavesDirectory, "options_test.cos");
			FieldInfo instance = typeof(Settings).GetField("_instance", BindingFlags.Static | BindingFlags.NonPublic)!;
			Settings running = Settings.Instance;
			running.OriginalFolder = running.OriginalFolder;   // into the profile
			var lost = new List<string>();
			try
			{
				foreach (var row in rows)
				{
					row.Toggle();
					bool wanted = row.Get();
					Game.Instance.SaveCos(path);
					Sim.ResetState();
					instance.SetValue(null, Activator.CreateInstance(typeof(Settings), true));
					CivOne.Original.OriginalArt.Reload();
					Assert.True(Game.LoadCos(path));
					var later = new GameOptions();
					if (Rows(later).First(r => r.Label() == row.Label()).Get() != wanted) lost.Add(row.Label());
					later.Dispose();
					instance.SetValue(null, running);
					CivOne.Original.OriginalArt.Reload();
				}
			}
			finally
			{
				instance.SetValue(null, running);
				File.Delete(path);
			}
			// These two are for one session only, on purpose (Settings.Autopilot).
			Assert.Equal(new[] { "Autopilot", "Watch Mode" }, lost);
		}

		// Whatever the player switched last holds in the next new game, and in an older saved one.
		[Theory]
		[InlineData("Instant Advice")]
		[InlineData("End of Turn")]
		[InlineData("Animations")]
		[InlineData("Enemy Moves")]
		[InlineData("Civipedia Text")]
		public void TheNextGameKeepsTheOption(string name)
		{
			bool Now()
			{
				using var screen = new GameOptions();
				return Rows(screen).Single(r => r.Label() == name).Get();
			}
			string path = Path.Combine(Settings.Instance.SavesDirectory, "held_test.cos");
			bool first = Now();
			Game.Instance.SaveCos(path);
			try
			{
				foreach (bool wanted in new[] { !first, first })
				{
					using (var screen = new GameOptions()) Rows(screen).Single(r => r.Label() == name).Toggle();
					Assert.Equal(wanted, Now());
					Sim.NewGame(width: 80, height: 50);
					Assert.Equal(wanted, Now());
					Sim.ResetState();
					Assert.True(Game.LoadCos(path));
					Assert.Equal(wanted, Now());
				}
			}
			finally { File.Delete(path); }
		}

		[Fact]
		public void SetupComesBackToTheRowItLeft()
		{
			var setup = new Setup();
			Common.AddScreen(setup);
			setup.Update(0);
			Menu Open() => Common.Screens.OfType<Menu>().Last();
			foreach (string menu in new[] { "SettingsMenu", "PatchesMenu", "GameOptionsMenu" })
			{
				int count = 0;
				for (int row = 0; row < 8; row++)
				{
					typeof(BaseScreen).GetMethod("CloseMenus", Any)!.Invoke(setup, new object?[] { null });
					typeof(Setup).GetMethod(menu, Any)!.Invoke(setup, new object[] { row });
					if (row >= Open().Items.Count - 1) break;            // Back
					string text = Open().Items[row].Text, name = text.Split(':')[0];
					if (name is "Window Title" or "Desktop shortcut") continue;   // a screen of its own, and DesktopShortcutTests
					Assert.Equal(row, Open().ActiveItem);
					Press(Open(), Key.Enter);
					Assert.NotEqual(text, Open().Items[0].Text);
					Menu choices = Open();
					choices.ActiveItem = choices.Items.Count - 1;
					Press(choices, Key.Enter);
					Assert.Equal((menu, name, row), (menu, Open().Items[Open().ActiveItem].Text.Split(':')[0], Open().ActiveItem));
					count++;
				}
				Assert.True(count > 1, menu);
			}
		}
	}
}
