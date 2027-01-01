// SPDX-License-Identifier: GPL-3.0-or-later
//
// A start without a shortcut on the desktop offers one. Real .lnk files, but in a folder of
// the test, never on the desktop.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Screens;

namespace CivOne.Tests
{
	public class DesktopShortcutTests : IDisposable
	{
		private readonly string _root = Path.Combine(Path.GetTempPath(), "civone-lnk-" + Guid.NewGuid().ToString("N"));
		private static TestRuntime Runtime => (TestRuntime)RuntimeHandler.Runtime;

		public DesktopShortcutTests()
		{
			Sim.EnsureRuntime();
			Directory.CreateDirectory(_root);
			Runtime.Profile = new Dictionary<string, string>();
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Settings.Instance.NoShortcut = false;
			Settings.Instance.OriginalAsked = false;
			Runtime.Profile = null;
			(Runtime.DesktopShortcut, Runtime.ShortcutFails) = (null, false);
			Directory.Delete(_root, true);
		}

		private string Exe(string folder)
		{
			string path = Path.Combine(_root, folder, "Scifilization.exe");
			Directory.CreateDirectory(Path.GetDirectoryName(path)!);
			File.WriteAllText(path, "x");
			return path;
		}

		[Fact]
		public void AShortcutIsMadeFoundAndFoundAgainUnderAnotherName()
		{
			if (!OperatingSystem.IsWindows()) return;
			string exe = Exe("Spiele für mich"), desktop = Directory.CreateDirectory(Path.Combine(_root, "desktop")).FullName;
			File.WriteAllText(Path.Combine(desktop, "broken.lnk"), "no shortcut");
			Assert.False(DesktopShortcut.PointsTo(exe, desktop, Path.Combine(_root, "nowhere")));
			Assert.True(DesktopShortcut.Create(exe, desktop));
			string link = Path.Combine(desktop, "Scifilization - back to 1991.lnk");
			Assert.Equal(exe, DesktopShortcut.Target(link), ignoreCase: true);
			File.Move(link, Path.Combine(desktop, "My game.lnk"));
			Assert.True(DesktopShortcut.PointsTo(exe, desktop));
		}

		[Fact]
		public void AnotherCopysShortcutStaysAndADeadOneIsReplaced()
		{
			if (!OperatingSystem.IsWindows()) return;
			string old = Exe("old"), now = Exe("new"), desktop = Directory.CreateDirectory(Path.Combine(_root, "desktop")).FullName;
			Assert.True(DesktopShortcut.Create(old, desktop));
			Assert.False(DesktopShortcut.PointsTo(now, desktop));
			Assert.True(DesktopShortcut.Create(now, desktop));
			Assert.True(DesktopShortcut.PointsTo(old, desktop) && DesktopShortcut.PointsTo(now, desktop));

			File.Delete(Path.Combine(desktop, "Scifilization - back to 1991 (2).lnk"));
			File.Delete(old);
			Assert.True(DesktopShortcut.Create(now, desktop));
			Assert.Single(Directory.GetFiles(desktop));
			Assert.True(DesktopShortcut.PointsTo(now, desktop));
		}

		[Fact]
		public void AShortcutToAnyCopyCountsUnlessItIsDead()
		{
			if (!OperatingSystem.IsWindows()) return;
			string old = Exe("old"), now = Exe("new"), desktop = Directory.CreateDirectory(Path.Combine(_root, "desktop")).FullName;
			string other = Path.Combine(_root, "old", "Other.exe");
			File.WriteAllText(other, "x");
			Assert.True(DesktopShortcut.Create(other, desktop));
			Assert.False(DesktopShortcut.LeadsToTheGame(now, desktop));
			Assert.True(DesktopShortcut.Create(old, desktop));
			Assert.True(DesktopShortcut.LeadsToTheGame(now, desktop));
			File.Delete(old);
			Assert.False(DesktopShortcut.LeadsToTheGame(now, desktop));
		}

		private static bool Asked() =>
			((IEnumerable<Type>)typeof(RuntimeHandler).GetProperty("StartupScreens", BindingFlags.NonPublic | BindingFlags.Instance)!
				.GetValue(typeof(RuntimeHandler).GetField("_instance", BindingFlags.NonPublic | BindingFlags.Static)!.GetValue(null))!)
			.Contains(typeof(ShortcutQuestion));

		private static void Answer(int row)
		{
			var screen = new ShortcutQuestion();
			Common.AddScreen(screen);
			screen.Update(0);
			for (int i = 0; i < row; i++) Press(Key.Down);
			Press(Key.Enter);
		}

		private static void Press(Key key)
		{
			Common.TopScreen.KeyDown(new KeyboardEventArgs(key, KeyModifier.None));
			Common.TopScreen?.Update(1);
		}

		[Theory]
		[InlineData(0, true, false)]    // yes
		[InlineData(1, false, true)]    // not now
		[InlineData(2, false, false)]   // do not ask again
		public void TheQuestionComesUntilItIsAnswered(int row, bool made, bool again)
		{
			Assert.False(Asked());   // no desktop
			Runtime.DesktopShortcut = true;
			Assert.False(Asked());
			Runtime.DesktopShortcut = false;
			Assert.True(Asked());
			Answer(row);
			Assert.Equal(made, Runtime.DesktopShortcut);
			Assert.Equal(again, Asked());
			Assert.Empty(Common.Screens.OfType<ShortcutQuestion>());
			Assert.Equal(row == 2 ? "1" : null, Runtime.GetSetting("NoShortcut"));
		}

		[Fact]
		public void AFailureIsSaidAndTheGameGoesOn()
		{
			(Runtime.DesktopShortcut, Runtime.ShortcutFails) = (false, true);
			Answer(0);
			Assert.Single(Common.Screens.OfType<ShortcutQuestion>());
			Press(Key.Enter);
			Assert.Empty(Common.Screens.OfType<ShortcutQuestion>());
		}

		[Fact]
		public void SetupMakesOneToo()
		{
			Settings.Instance.NoShortcut = true;
			Runtime.DesktopShortcut = false;
			var setup = new Setup();
			Common.AddScreen(setup);
			setup.Update(0);
			Press(Key.Enter);
			for (int i = 0; i < 3; i++) Press(Key.Down);
			Press(Key.Enter);
			Assert.True(Runtime.DesktopShortcut);
			Assert.Equal("Back", Common.Screens.OfType<Menu>().Last().Items[Common.Screens.OfType<Menu>().Last().ActiveItem].Text);
		}
	}
}
