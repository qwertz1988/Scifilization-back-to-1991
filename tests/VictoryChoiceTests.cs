// CivOne tests
//
// A new game may leave out ways to win (the user, Dec 2026: culture ended most games before
// the space age). Each is tested switched on and off in a world where it is about to be won.

using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Wonders;

namespace CivOne.Tests
{
	public class VictoryChoiceTests : System.IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		public void Dispose()
		{
			Settings.Instance.Victories = Victories.All;
			Sim.ClearTasks();
		}

		private static object? Check(Game g, string rule) => typeof(Game).GetMethod(rule, Any)!.Invoke(g, null);

		private static Victories Without(Victories way, bool on) => on ? Victories.All : Victories.All & ~way;

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void AColonyWinsOnlyWhenChosen(bool on)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Victories = Without(Victories.Diaspora, on);
			Player rival = g.Players.First(p => p is not null && p != g.HumanPlayer && g.PlayerNumber(p) != 0);
			City hq = g.AddCity(rival, 0, 40, 25)!;
			hq.Size = 4;
			hq.AddBuilding(new MissionControl());
			rival.Progress.ColonyFounded = true;
			rival.Progress.DiasporaStreak = Game.DiasporaStreakTarget - 1;

			Assert.Equal(on, Check(g, "CheckDiaspora"));
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheScoreDecidesIn2100OnlyWhenChosen(bool on)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Victories = Without(Victories.Score, on);
			ushort turn = 0;
			while (Common.TurnToYear(turn) < 2100) turn++;
			typeof(Game).GetField("_gameTurn", Any)!.SetValue(g, turn);

			Assert.Equal(on, Check(g, "CheckScoreEnding"));
		}

		// Finished either way, and either way the player hears of it; only the ending differs.
		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheDomeEndsTheGameOnlyWhenChosen(bool on)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Victories = Without(Victories.Dome, on);
			City city = g.AddCity(g.HumanPlayer, 0, 40, 25)!;
			city.Size = 5;
			foreach (IWonder part in (IWonder[])typeof(Game).GetField("DomeFiveComponents", Any | BindingFlags.Static)!.GetValue(null)!) city.AddWonder(part);
			Sim.ClearTasks();

			Check(g, "CheckDomeComplete");

			Assert.Equal(!on, Sim.PendingMessageLines().Contains("It guards all of Earth."));
		}

		[Fact]
		public void ANewGameTakesTheChoiceAndItsSaveKeepsIt()
		{
			Settings.Instance.Victories = Victories.Diaspora | Victories.Dome;
			Sim.NewGame(width: 80, height: 50);
			Assert.Equal(Victories.Diaspora | Victories.Dome, Game.Instance.Victories);
			string path = Path.Combine(Settings.Instance.SavesDirectory, "victories.cos");
			Game.Instance.SaveCos(path);
			Settings.Instance.Victories = Victories.All;   // the setting no longer matters
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal(Victories.Diaspora | Victories.Dome, Game.Instance.Victories);
		}

		// Nothing saved yet, as after installing; and a save from before the choice existed.
		[Fact]
		public void EverythingCountsUnlessLeftOut()
		{
			Assert.Equal(Victories.All, ((Settings)System.Activator.CreateInstance(typeof(Settings), true)!).Victories);
			Assert.Null(new CivOne.Persistence.CosGame().Victories);
		}

		[Fact]
		public void PicturesAreSpreadOverTheWholeGame()
		{
			int[] all = Enumerable.Range(0, 81).ToArray();
			int[] some = PlayedGameShots.Spread(all, PlayedGameShots.Pictures);
			Assert.Equal(PlayedGameShots.Pictures, some.Distinct().Count());
			Assert.Equal((0, 80), (some.First(), some.Last()));
			Assert.Equal(new[] { 1, 2, 3 }, PlayedGameShots.Spread(new[] { 1, 2, 3 }, 16));
		}
	}
}
