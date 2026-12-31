// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The tunes of 1991 at their moments: what starts with which screen, what ends with it, and
// the sounds of a battle. The numbers are those of the driver.

using System;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Screens.Reports;
using CivOne.Tasks;
using CivOne.Units;
using CivOne.Wonders;
using Xunit;

namespace CivOne.Tests
{
	public class OriginalTunesTests : IDisposable
	{
		public OriginalTunesTests()
		{
			Sim.EnsureRuntime();
			(Settings.Instance.OriginalFolder, Settings.Instance.OriginalGraphics) = (OriginalFilesFactAttribute.Folder, true);
			(Settings.Instance.Music, Settings.Instance.CombatAnalysis) = (true, false);
			OriginalArt.Reload();
			OriginalTunes.Stop();
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Sim.ClearTasks();
			OriginalTunes.Stop();
			(Settings.Instance.Music, Settings.Instance.CombatAnalysis) = (true, true);
			(Settings.Instance.OriginalFolder, Settings.Instance.OriginalGraphics) = ("", true);
			OriginalArt.Reload();
		}

		private static IMusic? Heard => ((TestRuntime)RuntimeHandler.Runtime).Music;

		private static void Plays(int tune, IScreen screen, bool untilClosed = true)
		{
			OriginalTunes.Stop();
			Common.AddScreen(screen);
			Assert.True(tune == OriginalTunes.Playing, $"{screen.GetType().Name}: {OriginalTunes.Playing} instead of {tune}");
			Assert.NotNull(Heard);
			Common.DestroyScreen(screen);
			Assert.Equal(untilClosed, Heard is null);
		}

		// The graphics have no say in it.
		[OriginalFilesTheory]
		[InlineData(true)]
		[InlineData(false)]
		public void EveryScreenHasItsTune(bool of1991)
		{
			Settings.Instance.OriginalGraphics = of1991;
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			Player us = g.HumanPlayer, them = g.Players.First(p => p is not null && p != us && g.PlayerNumber(p) != 0);
			for (int y = 23; y <= 27; y++)
			for (int x = 38; x <= 42; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			City city = g.AddCity(us, 0, 40, 25)!;
			Sim.ClearTasks();
			int own = OriginalMusic.LongTune(us.Civilization.Name);

			Plays(3, new Credits());
			Plays(4, new AurigaIntroScreen());
			Plays(OriginalMusic.LongTune(them.Civilization.Name), new King(them));
			Plays(34, new HallOfFameScreen());
			Plays(35, new GameOver());
			Plays(own, new Conquest());
			if (of1991) Plays(own + 14, new Discovery(new Advances.Alphabet()));
			Plays(44, new CityView(city, production: new Barracks()));
			Plays(own + 14, new CityView(city, production: new Colossus()));
			Plays(36, CityView.Disorder(city));
			Plays(34, CityView.WeLovePresidentDay(city));
			Plays(OriginalMusic.LongTune(g.CurrentPlayer.Civilization.Name) + 14, CityView.Capture(city));
			Plays(36, new EventArtScreen(null!, "", "famine"));
			Plays(3, new EventArtScreen(null!, "", "spaceshiparrived"));

			var silent = new CityView(city, viewOnly: true);
			Common.AddScreen(silent);
			Assert.Null(Heard);
			Settings.Instance.Music = false;
			Common.AddScreen(new GameOver());
			Assert.Null(Heard);
		}

		// Scifilization shows other screens for some of the moments.
		[OriginalFilesFact]
		public void ScifilizationsOwnScreensHaveTheTunesToo()
		{
			Settings.Instance.OriginalGraphics = false;
			string repo = System.IO.Path.Combine(Sim.RepoRoot(), "runtime", "sdl", "Resources", "defaults", "data"), data = Settings.Instance.DataDirectory;
			string[] art = { "improvement_art/barracks.png", "improvement_art/colossus.png", "event_art/citycaptured.png", "event_art/cityconquered.png", "event_art/cityliberated.png" };
			string[] files = art.Select(a => System.IO.Path.Combine(new[] { data }.Concat(a.Split('/')).ToArray())).Where(f => !System.IO.File.Exists(f)).ToArray();
			try
			{
				foreach (string file in files)
				{
					System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(file)!);
					System.IO.File.Copy(file.Replace(data, repo), file);
				}
				Sim.NewGame(width: 80, height: 50);
				Game g = Game.Instance;
				Player us = g.HumanPlayer;
				g.Animations = true;
				for (int y = 23; y <= 27; y++)
				for (int x = 38; x <= 42; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
				City city = g.AddCity(us, 0, 40, 25)!;
				int own = OriginalMusic.LongTune(us.Civilization.Name) + 14, now = OriginalMusic.LongTune(g.CurrentPlayer.Civilization.Name) + 14;
				us.CurrentResearch = us.AvailableResearch.First();
				us.Science = us.ScienceCost;
				foreach ((GameTask task, Type screen, int tune) in new (GameTask, Type, int)[]
				{
					(new ImprovementBuilt(city, new Barracks()), typeof(ImprovementArtScreen), 44),
					(new ImprovementBuilt(city, new Colossus()), typeof(ImprovementArtScreen), own),
					(new ProcessScience(us), typeof(Civilopedia), own),
					(Show.CityEvent(city, "cityconquered", ""), typeof(EventArtScreen), now),
					(Show.CityEvent(city, "cityliberated", ""), typeof(EventArtScreen), 34),
					(Show.CaptureCity(city), typeof(EventArtScreen), now)
				})
				{
					Sim.ClearTasks();
					OriginalTunes.Stop();
					if (task is not Show) task.Run();
					IScreen shown = task is Show show ? show.Displayed : Common.TopScreen;
					if (task is Show) Common.AddScreen(shown);
					Assert.Equal((screen, tune), (shown.GetType(), OriginalTunes.Playing));
					Assert.NotNull(Heard);
					foreach (IScreen open in Common.Screens.ToArray()) Common.DestroyScreen(open);
				}
			}
			finally { foreach (string file in files) System.IO.File.Delete(file); }
		}

		// The next screen is added before the old one closes; its tune goes on.
		[OriginalFilesFact]
		public void AClosingScreenEndsOnlyItsOwnTune()
		{
			Sim.NewGame(width: 80, height: 50);
			IScreen title = new Credits(), story = new AurigaIntroScreen();
			Common.AddScreen(title);
			Common.AddScreen(story);
			Common.DestroyScreen(title);
			Assert.Equal(4, OriginalTunes.Playing);
			Common.DestroyScreen(story);
			Assert.Null(Heard);
		}

		// Attacker, defender, is the attacker ours, does the attacker win.
		[OriginalFilesTheory]
		[InlineData(UnitType.Cavalry, UnitType.Settlers, true, true, 38)]
		[InlineData(UnitType.Cavalry, UnitType.Settlers, false, true, 39)]
		[InlineData(UnitType.Armor, UnitType.Settlers, true, true, 40)]
		[InlineData(UnitType.Armor, UnitType.Settlers, false, true, 41)]
		[InlineData(UnitType.Bomber, UnitType.Settlers, true, true, 43)]
		[InlineData(UnitType.Militia, UnitType.Armor, true, false, 41)]
		[InlineData(UnitType.Militia, UnitType.Armor, false, false, 40)]
		public void ABattleSoundsWonOrLost(UnitType attacker, UnitType defender, bool weAttack, bool wins, int tune)
		{
			for (int tries = 0; tries < 12; tries++)
			{
				BaseUnit a = Fight(attacker, defender, weAttack, (short)(tries + 1));
				int heard = OriginalTunes.Playing;
				var loser = (IUnit)typeof(DestroyUnit).GetField("_unit", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(Common.TopScreen)!;
				if (loser != a != wins) continue;
				Assert.Equal(tune, heard);
				Common.DestroyScreen(Common.TopScreen);
				Assert.NotNull(Heard);   // rings on after the explosion
				return;
			}
			Assert.Fail("never that outcome");
		}

		// Up to the explosion, which is on top afterwards.
		private static BaseUnit Fight(UnitType attacker, UnitType defender, bool weAttack, short dice)
		{
			const int X = 40, Y = 25;
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			g.Animations = true;
			foreach (IUnit u in g.GetUnits()) g.DisbandUnit(u);
			for (int y = Y - 3; y <= Y + 3; y++)
			for (int x = X - 3; x <= X + 4; x++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			Player us = g.HumanPlayer, them = g.Players.First(p => p is not null && p != us && g.PlayerNumber(p) != 0);
			us.Explore(X, Y, range: 6);
			us.DeclareWar(them);
			Sim.ClearTasks();
			var map = new GamePlay();   // while it is our turn: it plays the others' turns first
			Common.AddScreen(map);
			map.Update(0);
			map.CenterOnPoint(X, Y);
			typeof(Game).GetField("_currentPlayer", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(g, g.PlayerNumber(weAttack ? us : them));
			var a = (BaseUnit)g.CreateUnit(attacker, X, Y, g.PlayerNumber(weAttack ? us : them))!;
			g.CreateUnit(defender, X + 1, Y, g.PlayerNumber(weAttack ? them : us));
			a.MovesLeft = a.Move;
			Sim.ClearTasks();
			OriginalTunes.Stop();
			Common.SetRandomSeed(dice);   // every new game has the same
			a.MoveTo(1, 0);
			for (int i = 0; i < 500 && Common.TopScreen is not DestroyUnit; i++) GameTask.Update();
			Assert.True(Common.TopScreen is DestroyUnit, "no explosion");
			return a;
		}
	}
}
