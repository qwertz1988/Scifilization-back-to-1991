// CivOne tests
//
// Changing production keeps the shields, as in Civ 1; the penalty is an option that is off
// by default (the user, Dec 2026). A city that changes hands still loses its box.

using System;
using System.Linq;
using CivOne.Graphics;

namespace CivOne.Tests
{
	public class ProductionChangePenaltyTests : IDisposable
	{
		public void Dispose() => Settings.Instance.ProductionChangePenalty = false;

		private static City ACity()
		{
			Sim.NewGame(width: 80, height: 50);
			City city = Game.Instance.AddCity(Game.Instance.HumanPlayer, 0, 36, 25)!;
			city.SetProduction(new Units.Militia());
			city.Shields = 37;
			return city;
		}

		private static IProduction[] Others => new IProduction[]
			{ new Buildings.Barracks(), new Units.Phalanx(), new Wonders.Pyramids(), new Buildings.Temple(), new Units.Militia() };

		[Fact]
		public void ChangingProductionKeepsTheShields()
		{
			City city = ACity();
			Assert.False(Settings.Instance.ProductionChangePenalty);

			foreach (IProduction next in Others)
			{
				city.SetProduction(next);
				Assert.Equal(37, city.Shields);
			}
		}

		[Fact]
		public void ThePenaltyCanBeSwitchedBackOn()
		{
			City city = ACity();
			Game.Instance.Choices |= CivOne.Enums.Choices.ProductionPenalty;

			city.SetProduction(new Buildings.Barracks());

			Assert.Equal(0, city.Shields);
		}

		[Fact]
		public void ACityThatChangesHandsLosesItsShields()
		{
			City city = ACity();
			city.WonderBank = 20;

			city.ForfeitShields();

			Assert.Equal(0, city.Shields);
			Assert.Equal(0, city.WonderBank);
		}

		// Every story event that seizes a city empties the box itself, now that SetProduction
		// does not. (Owner = 0 is a destroyed city.)
		[Fact]
		public void EverySeizureForfeitsTheShields()
		{
			string[] lines = System.IO.File.ReadAllLines(System.IO.Path.Combine(Sim.RepoRoot(), "src", "Game.cs"));
			int[] seized = Enumerable.Range(0, lines.Length).Where(i => lines[i].Contains("city.Owner = ") && !lines[i].Contains("= 0;")).ToArray();
			Assert.NotEmpty(seized);
			foreach (int i in seized)
				Assert.True(lines.Skip(i).Take(8).Any(l => l.Contains("city.ForfeitShields()")), $"Game.cs:{i + 1} keeps the shields");
		}

		// The options panel has a fixed width and the smallest canvas is 200 pixels high.
		[Fact]
		public void TheOptionFitsItsPanel()
		{
			Sim.EnsureRuntime();
			Assert.True(Resources.Instance.GetTextSize(0, "Change Penalty").Width <= 160 - 15);
			int fh = Resources.Instance.GetFontHeight(0);
			int panel = (fh + 8) + (16 * (fh + 2) + 4) + (fh + 6);
			Assert.True(panel <= 200, $"panel is {panel} high");
		}
	}
}
