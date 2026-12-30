// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The options stand in two columns: arrows and mouse must reach the one that is drawn there.

using System;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Screens;

namespace CivOne.Tests
{
	public class GameOptionsColumnsTests : IDisposable
	{
		private readonly GameOptions _screen;

		public GameOptionsColumnsTests()
		{
			Sim.EnsureRuntime();
			Sim.NewGame(width: 80, height: 50);
			Common.AddScreen(new GamePlay());   // it takes its colours from the screen below
			_screen = new GameOptions();
			_screen.Update(0);
		}

		public void Dispose()
		{
			_screen.Dispose();
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
		}

		private T Get<T>(string name)
		{
			const BindingFlags any = BindingFlags.Instance | BindingFlags.NonPublic;
			return (T)(typeof(GameOptions).GetProperty(name, any)?.GetValue(_screen) ?? typeof(GameOptions).GetField(name, any)!.GetValue(_screen))!;
		}

		private int Cursor => Get<int>("_cursor");
		private int Rows => Get<int>("Rows");

		[Fact]
		public void TheWholeMenuFitsTheSmallScreen()
		{
			Assert.InRange(Get<int>("PanelY"), 8, 199);
			Assert.InRange(Get<int>("PanelX"), 0, 319);
			Assert.InRange(Get<int>("PanelY") + Get<int>("PanelH"), 1, 200);
		}

		[Fact]
		public void TheArrowsGoAcross()
		{
			_screen.KeyDown(new KeyboardEventArgs(Key.Down, KeyModifier.None));
			_screen.KeyDown(new KeyboardEventArgs(Key.Right, KeyModifier.None));
			Assert.Equal(Rows + 1, Cursor);
			_screen.KeyDown(new KeyboardEventArgs(Key.Right, KeyModifier.None));
			Assert.Equal(Rows + 1, Cursor);
			_screen.KeyDown(new KeyboardEventArgs(Key.Left, KeyModifier.None));
			Assert.Equal(1, Cursor);
		}

		[Theory]
		[InlineData(0, 2)]
		[InlineData(1, 3)]
		public void AClickReachesTheOptionUnderIt(int column, int row)
		{
			int x = Get<int>("PanelX") + 2 + column * 144 + 20, y = Get<int>("PanelY") + Get<int>("HeaderH") + 2 + row * Get<int>("RowH") + 3;
			_screen.MouseDown(new ScreenEventArgs(x, y, MouseButton.Left));
			Assert.Equal(column * Rows + row, Cursor);
		}
	}
}
