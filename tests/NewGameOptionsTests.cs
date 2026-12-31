// CivOne tests
//
// The choices when a game is created (the user, Dec 2026): Scifilization's graphics or those of
// 1991, with or without aliens, with or without the advances that the 1991 tree did not have.

using System;
using System.IO;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Screens;

namespace CivOne.Tests
{
	public class NewGameOptionsTests : IDisposable
	{
		public NewGameOptionsTests() => Sim.EnsureRuntime();

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Settings.Instance.Aliens = Settings.Instance.NewAdvances = Settings.Instance.OriginalGraphics = true;
			Settings.Instance.Victories = Victories.All;
			Settings.Instance.OriginalFolder = "";
			Settings.Instance.Autopilot = false;
		}

		private static Game AGame(bool aliens = true, bool advances = true)
		{
			Settings.Instance.Aliens = aliens;
			Settings.Instance.NewAdvances = advances;
			Sim.NewGame(width: 80, height: 50);
			return Game.Instance;
		}

		// Nothing saved yet, as after installing: everything is on.
		[Fact]
		public void AFreshInstallationHasAllThree()
		{
			var fresh = (Settings)Activator.CreateInstance(typeof(Settings), true)!;
			Assert.Equal((true, true, true), (fresh.OriginalGraphics, fresh.Aliens, fresh.NewAdvances));
			Assert.Equal((true, true, true), (fresh.Palace, fresh.Music, fresh.CombatAnalysis));
		}

		private static void KnowsAll(Player p)
		{
			foreach (IAdvance a in Common.Advances.Where(a => a is not FutureTech && !p.Advances.Contains(a))) p.AddAdvance(a, false);
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void OnlyAWorldWithAliensHearsTheSignal(bool aliens)
		{
			Game g = AGame(aliens: aliens);
			byte n = 0;
			foreach (Player p in g.Players.Where(p => g.PlayerNumber(p) != 0).ToArray())
			{
				City city = g.AddCity(p, n, 10 + 6 * n++, 25) ?? p.Cities.First();
				city.Size = 3;
				city.AddBuilding(new Observatory());
				p.Gold = 5000;   // or the building is sold for its upkeep
			}
			for (int turn = g.GameTurn; g.GameTurn < turn + 1;) { g.EndTurn(); Sim.Settle(); }
			Assert.Equal(aliens, g.SETISignalTurn > 0 || g.SETISignalReceived);
		}

		[Theory]
		[InlineData(true)]
		[InlineData(false)]
		public void TheTreeOf1991HasNoneOfTheNewAdvances(bool advances)
		{
			Game g = AGame(advances: advances);
			Player p = g.HumanPlayer;
			KnowsAll(p);
			Assert.Equal(advances, p.HasAdvance<Globalism>());
			Assert.Equal(advances, p.HasAdvance<MemeticProtocols>());
			Assert.Equal(advances ? Common.Advances.Count(a => a is not FutureTech) : 67, p.Advances.Length);
			Assert.IsType<FutureTech>(Assert.Single(p.AvailableResearch));
		}

		[Fact]
		public void NothingNewIsOfferedInTheTreeOf1991()
		{
			Player p = AGame(advances: false).HumanPlayer;
			KnowsAll(p);
			p.DeleteAdvance(p.Advances.First(a => a is Recycling));
			Assert.IsType<Recycling>(Assert.Single(p.AvailableResearch));
		}

		[Fact]
		public void CommunismAndTheUnitedNationsGoBackToTheirPlaces()
		{
			IAdvance communism = Common.Advances.First(a => a is Communism);
			Wonders.IWonder un = Common.Wonders.First(w => w is Wonders.UnitedNations);
			string[] Needs() => communism.RequiredTechs.Select(a => a.GetType().Name).OrderBy(x => x).ToArray();

			AGame(advances: false);
			Assert.Equal(new[] { "Industrialization", "Philosophy" }, Needs());
			Assert.IsType<Communism>(un.RequiredTech);
			AGame(advances: true);
			Assert.Equal(new[] { "CodeOfLaws", "Literacy" }, Needs());
			Assert.IsType<Globalism>(un.RequiredTech);
		}

		[Theory]
		[InlineData(true, false)]
		[InlineData(false, true)]
		public void TheChoiceIsSavedWithTheGame(bool aliens, bool advances)
		{
			Game g = AGame(aliens, advances);
			string path = Path.Combine(Settings.Instance.SavesDirectory, "options.cos");
			g.SaveCos(path);
			Settings.Instance.Aliens = Settings.Instance.NewAdvances = true;   // the settings no longer matter
			Sim.ResetState();
			Assert.True(Game.LoadCos(path));
			Assert.Equal((aliens, advances), (Game.Instance.Aliens, Game.Instance.NewAdvances));
		}

		// Computer players research, build and trade their way through a game without either.
		[Fact]
		public void AWholeGameRunsWithoutAliensAndNewAdvances()
		{
			Game g = AGame(aliens: false, advances: false);
			Settings.Instance.Autopilot = true;
			foreach (Player p in g.Players.Where(p => g.PlayerNumber(p) != 0 && !p.IsHuman))
				foreach (IAdvance a in Common.Advances.Where(a => a.Id % 3 != 0 && a is not FutureTech && !p.Advances.Contains(a)).ToArray()) p.AddAdvance(a, false);
			int before = g.Players.Sum(p => p.Advances.Length);
			Player[] rivals = g.Players.Where(p => g.PlayerNumber(p) != 0 && !p.IsHuman).ToArray();
			Sim.RunTurns(60, _ => { foreach (Player p in rivals) p.Science = 30000; });   // one advance after the other
			Assert.Equal(60, g.GameTurn);
			Assert.True(g.Players.Sum(p => p.Advances.Length) > before, "nobody learned anything");
			Assert.DoesNotContain(g.Players.SelectMany(p => p.Advances), a => a is Globalism or BasePostContactAdvance);
		}
	}
}
