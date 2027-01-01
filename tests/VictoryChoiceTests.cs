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

		// Real rounds over both dates: only the aliens' story has a last year.
		[Theory]
		[InlineData(2100, false, false)]
		[InlineData(2100, true, false)]
		[InlineData(2200, false, false)]
		[InlineData(2200, true, true)]
		[InlineData(3000, false, false)]
		public void NoYearEndsTheGameButTheAliens(int year, bool heard, bool ends)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Victories = Victories.All;
			g.SETISignalReceived = heard;
			typeof(Game).GetField("_gameTurn", Any)!.SetValue(g, Common.YearToTurn(year));

			Assert.Equal(ends, Check(g, "VictoryChecks"));
		}

		// However late the signal comes, the story gets its time.
		[Theory]
		[InlineData(1900)]
		[InlineData(2300)]
		public void TheAliensStoryEndsSoManyTurnsAfterTheSignal(int year)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Victories = Victories.All;
			int heard = Common.YearToTurn(year);
			g.SETISignalReceived = true;
			g.SETIHeardTurn = (uint)heard;
			string path = Path.Combine(Settings.Instance.SavesDirectory, "heard.cos");
			g.SaveCos(path);
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			g = Game.Instance;
			foreach ((int after, bool ends) in new[] { (0, false), (199, false), (200, true) })
			{
				g.GameTurn = (ushort)(heard + after);
				Assert.Equal(ends, Check(g, "CheckCoexistenceEnding"));
			}
		}

		// The signal itself notes its turn.
		[Fact]
		public void TheSignalNotesWhenItWasHeard()
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Aliens = true;
			g.GameTurn = Common.YearToTurn(2300);
			g.SETISignalTurn = g.GameTurn;
			Sim.ClearTasks();
			for (int i = 0; i < 400 && !g.SETISignalReceived; i++) g.EndTurn();
			Assert.True(g.SETISignalReceived);
			Assert.InRange((int)g.SETIHeardTurn, Common.YearToTurn(2300), Common.YearToTurn(2300) + 2);
			Assert.False((bool)Check(g, "CheckCoexistenceEnding")!);
		}

		// 16 was the score in 2100. A game or a setting that still has it goes on without.
		[Fact]
		public void TheOldScoreEndingIsForgotten()
		{
			Sim.NewGame(width: 80, height: 50);
			Game.Instance.Victories = (Victories)16 | Victories.Dome;
			string path = Path.Combine(Settings.Instance.SavesDirectory, "oldscore.cos");
			Game.Instance.SaveCos(path);
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal(Victories.Dome, Game.Instance.Victories);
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
