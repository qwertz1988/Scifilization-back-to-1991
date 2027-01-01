// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// From Industrialization on, computer players sign alliances without a common giant to fear,
// stand by each other when attacked and do not attack their own ally.

using System.Linq;
using CivOne.Advances;
using Xunit;

namespace CivOne.Tests
{
	public class AllianceTests
	{
		// Two computer players who know each other, a third, and the human; no city and no army,
		// so the older pact against a stronger neighbour has no reason to come up.
		private static (Player a, Player b, Player c, Player human) AWorld(bool industrial = true)
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			Player[] ps = g.Players.Where(p => p is not null && g.PlayerNumber(p) != 0 && !p.IsHuman).ToArray();
			foreach (Player p in ps.Take(3))
			{
				p.Government = new Governments.Monarchy();
				if (industrial) p.AddAdvance(new Industrialization(), false);
			}
			int x = 10;
			foreach (Player p in ps.Take(3).Append(g.HumanPlayer))
			{
				Map.Instance.ChangeTileType(x, 25, Enums.Terrain.Grassland1);
				g.AddCity(p, x, x, 25)!.Size = 3;
				x += 20;
			}
			ps[0].EstablishEmbassy(ps[1]);
			Sim.ClearTasks();
			return (ps[0], ps[1], ps[2], g.HumanPlayer);
		}

		private static void Turns(Player p, int count) { for (int i = 0; i < count; i++) AI.Instance(p).ConsiderWar(); }

		[Fact]
		public void IndustrialNationsWhoKnowEachOtherBecomeAllies()
		{
			var (a, b, c, human) = AWorld();
			Turns(a, 150);
			Assert.True(a.HasDefensePact(b) && b.HasDefensePact(a));
			Assert.False(a.HasDefensePact(c), "no embassy");
			Assert.False(a.HasDefensePact(human), "a human is never signed up");
		}

		[Fact]
		public void NotBeforeIndustrialization()
		{
			var (a, b, _, _) = AWorld(industrial: false);
			Turns(a, 150);
			Assert.False(a.HasDefensePact(b));
		}

		[Fact]
		public void NotWithAnEnemyOrTheEnemyOfAnAlly()
		{
			var (a, b, c, _) = AWorld();
			a.EstablishEmbassy(c);
			a.SetDefensePact(c, 50); c.SetDefensePact(a, 50);
			b.SetAtWar(Game.Instance.PlayerNumber(c), true); c.SetAtWar(Game.Instance.PlayerNumber(b), true);
			Turns(a, 150);
			Assert.False(a.HasDefensePact(b));
		}

		[Fact]
		public void WhoAttacksOneFightsTheOtherToo()
		{
			var (a, b, c, human) = AWorld();
			Turns(a, 150);
			human.DeclareWar(b);
			Assert.True(a.IsAtWar(human));
			Assert.False(c.IsAtWar(human));
		}

		[Fact]
		public void AnAllyOfBothStaysOutAndWarEndsAnAlliance()
		{
			var (a, b, c, _) = AWorld();
			foreach (var (p, q) in new[] { (a, b), (a, c), (b, c) }) { p.SetDefensePact(q, 50); q.SetDefensePact(p, 50); }
			b.DeclareWar(c);
			Assert.False(b.HasDefensePact(c) || c.HasDefensePact(b));
			Assert.False(a.IsAtWar(b) || a.IsAtWar(c));
			Assert.True(a.HasDefensePact(b) && a.HasDefensePact(c));
		}
	}
}
