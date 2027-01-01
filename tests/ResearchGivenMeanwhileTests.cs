// A technology that arrives from elsewhere while its owner is still researching it (Jan 2027).

using System.Linq;
using CivOne;
using CivOne.Advances;
using CivOne.Tasks;
using Xunit;

namespace CivOne.Tests
{
	public class ResearchGivenMeanwhileTests
	{
		private static Player AScholar(bool human)
		{
			Sim.NewGame(width: 80, height: 50);
			Settings.Instance.Autopilot = false;
			Game g = Game.Instance;
			Player p = human ? g.HumanPlayer : g.Players.First(x => x is not null && !x.IsHuman && g.PlayerNumber(x) != 0);
			p.CurrentResearch = new Pottery();
			return p;
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void IsNotPaidForAgain(bool human)
		{
			Player p = AScholar(human);
			p.AddAdvance(new Pottery(), false);
			p.Science = (short)p.ScienceCost;
			int science = p.Science;
			new ProcessScience(p).Run();
			Assert.Equal(science, p.Science);
			Assert.Single(p.Advances, a => a is Pottery);
			Assert.False(p.CurrentResearch is Pottery);
		}

		[Fact]
		public void IsNeverHeldTwice()
		{
			Player p = AScholar(false);
			p.AddAdvance(new Pottery(), false);
			p.AddAdvance(new Pottery(), false);
			Assert.Single(p.Advances, a => a is Pottery);
		}
	}
}
