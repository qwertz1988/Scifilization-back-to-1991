using System.Linq;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Screens;
using CivOne.Screens.GamePlayPanels;
using CivOne.Units;
using Xunit;

namespace CivOne.Tests
{
	// W woke the next fortified or sentried unit instead of waiting (the user, Jan 2027).
	public class WaitKeyTests
	{
		private static (GameMap Map, IUnit[] Free, IUnit Fortified, IUnit Sentried, IUnit Spent) Scene()
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);
			byte me = g.PlayerNumber(g.HumanPlayer);
			typeof(Game).GetField("_currentPlayer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.SetValue(g, me);
			for (int x = 28; x < 38; x++) Map.Instance.ChangeTileType(x, 20, Terrain.Grassland1);
			IUnit New(int x) => g.CreateUnit(UnitType.Militia, x, 20, me)!;
			IUnit a = New(30), fortified = New(31), b = New(32), sentried = New(33), spent = New(34), c = New(35);
			fortified.Fortify = true;
			fortified.NewTurn();     // dug in since last turn, with its moves back
			sentried.Sentry = true;
			sentried.NewTurn();
			spent.SkipTurn();
			Sim.ClearTasks();
			g.ActiveUnit = a;
			return (new GameMap(), new[] { a, b, c }, fortified, sentried, spent);
		}

		[Theory]
		[InlineData('W')]
		[InlineData('Z')]
		public void WaitGoesRoundTheUnitsWithoutOrders(char key)
		{
			var (map, free, fortified, sentried, spent) = Scene();
			for (int i = 0; i < 7; i++)
			{
				Assert.True(free[i % 3] == Game.Instance.ActiveUnit, Game.Instance.ActiveUnit?.X.ToString());   // printing a unit overflows the stack
				Assert.True(map.KeyDown(new KeyboardEventArgs(key)));
			}
			Assert.True(fortified.Fortify);
			Assert.True(sentried.Sentry);
			Assert.Equal(0, spent.MovesLeft);
		}

		[Fact]
		public void WithShiftItWakesTheNextSleeper()
		{
			var (map, _, fortified, _, _) = Scene();
			Assert.True(map.KeyDown(new KeyboardEventArgs('W', KeyModifier.Shift)));
			Assert.False(fortified.Fortify);
			Assert.True(fortified == Game.Instance.ActiveUnit, Game.Instance.ActiveUnit?.X.ToString());   // printing a unit overflows the stack
		}

		[Fact]
		public void TheMenuNamesTheKeyAndNoOtherOrderHasIt()
		{
			Scene();
			foreach (IUnit u in Reflect.GetUnits())
				Assert.True(u.MenuItems.Count(m => m is not null && m.Shortcut == "w") <= 1, u.GetType().Name);
			Assert.Single(Game.Instance.ActiveUnit!.MenuItems.Where(m => m is not null && m.Shortcut == "w"));
		}
	}
}
