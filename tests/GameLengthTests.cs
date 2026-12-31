// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System.IO;
using System.Reflection;
using System.Text.RegularExpressions;
using CivOne.Enums;
using CivOne.Screens;
using Xunit;

namespace CivOne.Tests
{
	// A wider map has more turns until 2100, and nothing else gets faster or slower.
	public class GameLengthTests
	{
		[Theory]
		[InlineData(40, 650)]
		[InlineData(60, 650)]
		[InlineData(80, 650)]
		[InlineData(120, 975)]
		[InlineData(160, 1300)]
		[InlineData(320, 2600)]
		public void TheTurnsGrowWithTheWidth(int width, int turns)
		{
			Assert.Equal(turns, Common.LengthFor(width));
			Assert.Equal(-4000, Common.TurnToYear(0, turns));
			Assert.True(Common.TurnToYear((ushort)(turns - 1), turns) < 2100);
			Assert.Equal(2100, Common.TurnToYear((ushort)turns, turns));
			Assert.Equal(2200, Common.TurnToYear((ushort)((750 * turns + 649) / 650), turns));
		}

		[Fact]
		public void TheNormalCalendarIsUnchanged()
		{
			for (ushort turn = 0; turn < 800; turn++) Assert.Equal(Common.NormalYear(turn), Common.TurnToYear(turn, 650));
		}

		[Theory]
		[InlineData(975)]
		[InlineData(1300)]
		[InlineData(2600)]
		public void TheYearsNeverRunBackAndSkipZero(int length)
		{
			int last = -4001;
			for (ushort turn = 0; turn < length * 750 / 650; turn++)
			{
				int year = Common.TurnToYear(turn, length);
				Assert.True(year >= last, $"turn {turn}: {year} after {last}");
				Assert.NotEqual(0, year);
				last = year;
			}
		}

		[Fact]
		public void ASaveIsDatedByItsOwnCalendar()
		{
			Assert.Equal("2100 CE", LoadGame.Year(1300, 1300));
			Assert.Equal("2100 CE", LoadGame.Year(650, null));
			Assert.Equal("Prince", LoadGame.SaveLabel("Prince / 2100 CE", 1300, 1300));
		}

		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		private static bool ScoreEndsAt(int turn)
		{
			Game g = Game.Instance;
			g.Victories = Victories.All;
			typeof(Game).GetField("_gameTurn", Any)!.SetValue(g, (ushort)turn);
			return (bool)typeof(Game).GetMethod("CheckScoreEnding", Any)!.Invoke(g, null)!;
		}

		[Fact]
		public void ALargeMapPlaysLongerAndKeepsItWithTheSave()
		{
			Sim.NewGame(width: 120, height: 75);
			string path = Path.Combine(Settings.Instance.SavesDirectory, "length.cos");
			Game.Instance.SaveCos(path);
			Assert.Equal(1125, AI.EndOfGameTurn);
			Assert.False(ScoreEndsAt(974));
			Assert.True(ScoreEndsAt(975));

			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal(975, Game.Instance.Length);

			// A game begun before keeps the calendar it began with.
			string old = Regex.Replace(File.ReadAllText(path), @"(?im)^\s*length:.*\n", "");
			Assert.NotEqual(File.ReadAllText(path), old);
			File.WriteAllText(path, old);
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal(650, Game.Instance.Length);
			Assert.True(ScoreEndsAt(650));
			Sim.ResetState();
		}

		// The price of an advance doubles on the same turn as before, whatever year it is by then.
		[Fact]
		public void AdvancesCostTheSameOnTheSameTurn()
		{
			Sim.NewGame(width: 120, height: 75);
			Game g = Game.Instance;
			foreach (int turn in new[] { 0, 150, 199, 200, 250, 400, 650 })
			{
				typeof(Game).GetField("_gameTurn", Any)!.SetValue(g, (ushort)turn);
				g.Length = 975;
				int cost = g.HumanPlayer.ScienceCost;
				g.Length = 650;
				Assert.Equal(g.HumanPlayer.ScienceCost, cost);
			}
			Sim.ResetState();
		}
	}
}
