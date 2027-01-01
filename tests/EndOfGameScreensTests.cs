// Reports of the user, Jan 2027: after a conquest the score showed the winner alone, and the
// playback hid the map under its cities.

using System;
using System.Drawing;
using System.Linq;
using System.Reflection;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Screens;
using CivOne.Screens.Reports;
using CivOne.Tiles;

namespace CivOne.Tests
{
	public class EndOfGameScreensTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			OriginalInterfaceTests.Canvas(320, 200);
			Settings.Instance.OriginalGraphics = true;
			Settings.Instance.OriginalFolder = "";
		}

		[Fact]
		public void TheFinalScoreKeepsTheFallen()
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			Player rival = g.Players.First(p => g.PlayerNumber(p) != 0 && p != g.HumanPlayer);
			for (int i = 0; i < 3; i++) g.RecordScoreSnapshot();
			typeof(Player).GetField("_destroyed", Any)!.SetValue(rival, true);
			Assert.True(rival.IsDestroyed());

			// Compared by number: a failed Assert on a Player prints half the game.
			bool Has(bool fallen) => CivilizationScore.Plotted(false, fallen).Any(p => g.PlayerNumber(p) == g.PlayerNumber(rival));
			Assert.False(Has(false));
			Assert.True(Has(true));

			byte colour = Common.ColourLight[g.PlayerNumber(rival)];
			int Drawn(bool final)
			{
				var screen = new CivilizationScore(final);
				screen.Update(0);
				return Enumerable.Range(52, 260).Sum(x => Enumerable.Range(30, 140).Count(y => screen.Bitmap[x, y] == colour));
			}
			Assert.Equal(0, Drawn(false));
			Assert.True(Drawn(true) > 20);
		}

		[OriginalFilesTheory]
		[InlineData(true, 80, 320, 200)]
		[InlineData(false, 80, 576, 360)]
		[InlineData(true, 320, 320, 200)]
		public void CitiesInThePlaybackStaySmallAndOffTheSea(bool original, int width, int w, int h)
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Settings.Instance.OriginalGraphics = original;
			OriginalInterfaceTests.Canvas(w, h);
			int height = width * 5 / 8;
			Sim.NewGame(width: width, height: height);
			for (int x = 20; x < 30; x++)
			for (int y = 15; y < 25; y++) Map.Instance.ChangeTileType(x, y, x < 25 ? Terrain.Grassland1 : Terrain.Ocean);
			Game g = Game.Instance;
			g.AddCity(g.HumanPlayer, 0, 24, 20);   // the sea begins right beside it
			Sim.ClearTasks();
			var replay = new GameReplay();
			for (uint i = 0; i < 100; i++) replay.Update(i);

			int Of(string name) => (int)typeof(GameReplay).GetProperty(name, Any)!.GetValue(replay)!;
			int mapW = Of("MapW"), mapH = Of("MapH");
			Assert.True(Of("OX") >= 0 && Of("OX") + mapW <= w - 130);
			Assert.True(Of("OY") + mapH <= h);
			byte At(int x, int y) => replay.Bitmap[Of("OX") + x * mapW / width, Of("OY") + y * mapH / height];
			if (width > 80) return;   // several squares share a pixel

			byte nation = Common.ColourLight[g.PlayerNumber(g.HumanPlayer)], sea = At(28, 20), land = At(21, 20);
			Assert.Equal(3, new[] { nation, sea, land }.Distinct().Count());
			var painted = from x in Enumerable.Range(20, 10) from y in Enumerable.Range(15, 10) where At(x, y) == nation select (x, y);
			Assert.Equal(new[] { (23, 20), (24, 19), (24, 21) }, painted.OrderBy(p => p));
			Assert.Equal(sea, At(25, 20));
		}
	}
}
