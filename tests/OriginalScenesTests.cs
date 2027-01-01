// Original-graphics fork tests: the leaders, advisors and the other full-screen pictures of
// 1991. CIVONE_RENDER writes the pictures, see OriginalGraphicsTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Governments;
using CivOne.Graphics;
using CivOne.Leaders;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Screens.Dialogs;
using CivOne.Screens.Reports;
using CivOne.Wonders;

namespace CivOne.Tests
{
	public class OriginalScenesTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		public OriginalScenesTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			typeof(Game).GetField("_currentPlayer", Any)!.SetValue(g, g.PlayerNumber(g.HumanPlayer));
		}

		public void Dispose()
		{
			CloseAll();
			Canvas(320, 200);
			Settings.Instance.OriginalFolder = "";
		}

		private static void CloseAll()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
		}

		private static void Canvas(int width, int height)
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			runtime.CanvasWidth = width;
			runtime.CanvasHeight = height;
		}

		// The screens over each other, in the colours of the first.
		private static void Write(string name)
		{
			// Twice: a screen opens its menu when it is drawn.
			for (int i = 0; i < 2; i++)
				foreach (IScreen screen in Common.Screens.ToArray()) screen.Update(0);
			IScreen[] screens = Common.Screens.ToArray();
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is not string folder) return;
			int width = screens[0].Bitmap.Width, height = screens[0].Bitmap.Height;
			using var file = File.Create(Path.Combine(folder, name + ".ppm"));
			file.Write(System.Text.Encoding.ASCII.GetBytes($"P6\n{width} {height}\n255\n"));
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++)
			{
				Colour c = Colour.Black;
				foreach (IScreen screen in screens)
					if (x < screen.Bitmap.Width && y < screen.Bitmap.Height && screen.Bitmap[x, y] is byte i and > 0) c = screen.Palette[i];
				file.WriteByte(c.R); file.WriteByte(c.G); file.WriteByte(c.B);
			}
		}

		private static Player Enemy(ICivilization civilization, IGovernment government)
		{
			// The pictures of the installed game.
			string art = Path.Combine(Settings.Instance.DataDirectory, "leader_art");
			if (!Directory.Exists(art))
			{
				string root = AppContext.BaseDirectory;
				while (!File.Exists(Path.Combine(root, "CivOne.csproj"))) root = Path.GetDirectoryName(root)!;
				Directory.CreateDirectory(art);
				foreach (string file in Directory.GetFiles(Path.Combine(root, "runtime", "sdl", "Resources", "defaults", "data", "leader_art")))
					File.Copy(file, Path.Combine(art, Path.GetFileName(file)), true);
			}
			Player enemy = Game.Instance.Players.First(p => p != Game.Instance.HumanPlayer && !(p.Civilization is Barbarian));
			typeof(Player).GetField("_civilization", Any)!.SetValue(enemy, civilization);
			enemy.Government = government;
			return enemy;
		}

		[OriginalFilesFact]
		public void TheLeadersReceiveInTheirThroneRooms()
		{
			var scenes = new (string, Func<ICivilization>, IGovernment, FaceState)[]
			{
				("english", () => new English(), new Governments.Monarchy(), FaceState.Neutral),
				("mongol", () => new Mongol(), new Governments.Despotism(), FaceState.Angry),
				("indian", () => new Indian(), new Governments.Democracy(), FaceState.Smiling),
				("japanese", () => new Japanese(), new Governments.Monarchy(), FaceState.Neutral),
				("lakota", () => new Lakota(), new Governments.Republic(), FaceState.Neutral),
				("chinese", () => new Chinese(), new Governments.Communism(), FaceState.Neutral),
				("mali", () => new Malian(), new Governments.Monarchy(), FaceState.Smiling),
				("russian", () => new Russian(), new Governments.Monarchy(), FaceState.Angry),
				("olvir", () => new Olvir(), new Governments.Despotism(), FaceState.Neutral),
			};
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				foreach (var (name, civilization, government, face) in scenes)
				{
					var king = new King(Enemy(civilization(), government));
					Common.AddScreen(king);
					if (face != FaceState.Neutral)
						typeof(King).GetMethod("SetResponse", Any)!.Invoke(king, new object[] { face, new[] { "Your generosity saves our people.", "We will not forget this." } });
					Write($"king{width}_{name}");
					Menu menu = Common.Screens.OfType<Menu>().Last();
					Assert.True(menu.X >= 0 && menu.X + menu.MenuWidth <= width, name);
					Assert.True(menu.Y > 0 && menu.Y + menu.Items.Count * Resources.Instance.GetFontHeight(0) <= king.Bitmap.Height, name);
					if (name == "mongol")
					{
						typeof(King).GetMethod("CloseMenus", Any)!.Invoke(king, new object?[] { null });
						typeof(King).GetMethod("SetResponse", Any)!.Invoke(king, new object[] { face, new[] { "Then Rome has 5 turns.", "Evacuate it, if you love it." } });
						Write($"king{width}_answer");
					}
					CloseAll();
				}
			}
		}

		[OriginalFilesFact]
		public void TheAdvisorsShowTheirFaces()
		{
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				foreach (Advisor advisor in Enum.GetValues(typeof(Advisor)))
				{
					Common.AddScreen(new AdvisorMessage(advisor, new[] { "Our cities need more temples,", "or the people will riot." }, false));
					Write($"advisor{width}_{advisor}");
					CloseAll();
				}
				foreach (var (name, open) in new (string, Func<IScreen>)[]
				{
					("military", () => new MilitaryStatus()), ("agency", () => new AtomicAgency()), ("science", () => new ScienceReport()), ("trade", () => new TradeReport()),
					("mood", () => new AttitudeSurvey()), ("cities", () => new CityStatus()), ("spies", () => new IntelligenceReport()),
				})
				{
					Common.AddScreen(open());
					Write($"report{width}_{name}");
					CloseAll();
				}
			}
		}

		private static City ACity(string name, byte size, bool modern, params IProduction[] built)
		{
			Game g = Game.Instance;
			Player me = g.HumanPlayer;
			if (modern)
				foreach (IAdvance advance in Common.Advances.Where(a => a.Id < 60)) me.AddAdvance(advance, false);
			City? city = g.GetCities().FirstOrDefault();
			if (city is null)
			{
				Map.Instance.ChangeTileType(30, 20, Terrain.Grassland1);
				city = g.AddCity(me, 1, 30, 20);
			}
			city!.Size = size;
			foreach (IProduction one in built)
				if (one is IBuilding building) city.AddBuilding(building); else if (one is IWonder wonder) city.AddWonder(wonder);
			return city;
		}

		private static void Run(CityView view, int ticks)
		{
			for (uint i = 0; i < ticks && Common.Screens.Contains(view); i++) view.Update(i);
		}

		[OriginalFilesFact]
		public void TheCityStandsOnItsHill()
		{
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				void Show(string name, CityView view, int ticks)
				{
					Common.AddScreen(view);
					Run(view, ticks);
					Assert.Contains(view, Common.Screens);
					Write($"view{width}_{name}");
					CloseAll();
				}
				bool first = width == 320;
				if (first)
				{
					Show("founded", new CityView(ACity("Rome", 1, false), founded: true), 60);
					Show("village", new CityView(ACity("Rome", 3, false, new Barracks(), new Granary()), viewOnly: true), 3);
					Show("temple", new CityView(ACity("Rome", 6, false, new Temple(), new Library(), new CityWalls(), new Pyramids(), new GreatWall()), production: new Temple()), 20);
					Show("riot", CityView.Disorder(ACity("Rome", 6, false)), 300);
					Show("invaders", CityView.Capture(ACity("Rome", 6, false), "Rome conquered!"), 250);
				}
				City big = ACity("Rome", 14, true, new MarketPlace(), new Courthouse(), new Bank(), new Cathedral(), new Buildings.University(), new Colosseum(),
					new Factory(), new Aqueduct(), new NuclearPlant(), new Lighthouse(), new HangingGardens(), new GreatLibrary(), new Colossus(), new UnitedNations(),
					new ShakespearesTheatre(), new Harbour());
				Show("city", new CityView(big, viewOnly: true), 3);
				Show("harbour", new CityView(big, production: new Harbour()), 80);
				Show("love", CityView.WeLovePresidentDay(big), 300);
				Show("modernriot", CityView.Disorder(big), 300);
			}
		}

		[OriginalFilesFact]
		public void TheCrowdsLeaveByThemselvesAndTheGoldStays()
		{
			City city = ACity("Rome", 6, false);
			Game.Instance.HumanPlayer.Gold = 500;
			foreach (Func<CityView> open in new Func<CityView>[]
			{
				() => new CityView(city, founded: true), () => CityView.Disorder(city), () => CityView.WeLovePresidentDay(city), () => CityView.Capture(city),
			})
			{
				CityView view = open();
				int closed = 0;
				view.Closed += (s, a) => closed++;
				Common.AddScreen(view);
				Run(view, 3000);
				Assert.Equal(1, closed);
				Assert.DoesNotContain(view, Common.Screens);
			}
			Assert.Equal(500, Game.Instance.HumanPlayer.Gold);
		}

		[OriginalFilesFact]
		public void ACelebrationMayBeDroppedButNotADefection()
		{
			City city = ACity("Rome", 6, false);
			Assert.True(CityView.WeLovePresidentDay(city).IsCelebration);
			Assert.False(CityView.Celebrate(city, "Rome DEFECTS").IsCelebration);
			Assert.IsType<CityView>(Tasks.Show.CityEvent(city, "civilunrest0", "Civil disorder in Rome!").Displayed);
		}

		private static T Until<T>(T screen, int ticks) where T : IScreen
		{
			Common.AddScreen(screen);
			for (uint i = 0; i < ticks && Common.Screens.Contains(screen); i++) screen.Update(i);
			return screen;
		}

		private static void Set(object target, string field, object value) => target.GetType().GetField(field, Any)!.SetValue(target, value);

		[OriginalFilesFact]
		public void TheOtherScreensAreThoseOf1991()
		{
			string root = AppContext.BaseDirectory;
			while (!File.Exists(Path.Combine(root, "CivOne.csproj"))) root = Path.GetDirectoryName(root)!;
			string events = Path.Combine(root, "runtime", "sdl", "Resources", "defaults", "data", "event_art");
			Player me = Game.Instance.HumanPlayer;
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				void Shot(string name, Action open)
				{
					open();
					Write($"scene{width}_{name}");
					CloseAll();
				}
				Shot("intro", () => Until(new Credits(), 700));
				Shot("credits", () => Until(new Credits(), 150));
				Shot("credits2", () => Until(new Credits(), 420));
				Shot("title", () => { var c = new Credits(); Common.AddScreen(c); c.SkipIntro(); for (uint i = 0; i < 90; i++) c.Update(i); });
				Shot("menu_as_last", () => { (Settings.Instance.World, Settings.Instance.Difficulty) = ("2,1,1,1,1", 1); Until(Credits.AtMenu(), 6); (Settings.Instance.World, Settings.Instance.Difficulty) = ("", -1); });
				Shot("newgame", () => Until(new NewGame(), 3));
				Shot("newgame_tribe", () => { var n = new NewGame(); Set(n, "_difficulty", 1); Set(n, "_competition", 7); Common.AddScreen(n);
					typeof(NewGame).GetMethod("SetCompetition", Any)!.Invoke(n, new object[] { 7 }); });
				Shot("newgame_choices", () => Until(new GameChoices(15, _ => { }, () => { }), 2));
				Shot("newgame_name", () => { var n = new NewGame(); Common.AddScreen(n); Set(n, "_difficulty", 2);
					typeof(NewGame).GetMethod("SetCompetition", Any)!.Invoke(n, new object[] { 7 });
					typeof(NewGame).GetMethod("SetTribe", Any)!.Invoke(n, new object?[] { null, new MenuItemEventArgs<int>(3) }); });
				Shot("custom", () => { var c = new CustomizeWorld(); foreach (int answer in new[] { 2, 0, 2 }) typeof(CustomizeWorld).GetMethod("Confirm", Any)!.Invoke(c, new object[] { answer }); Until(c, 2); });
				Shot("news", () => Until(new Newspaper(null, new[] { "Romans complete the", "Hanging Gardens." }), 2));
				foreach (string war in new[] { "NuclearStrike", "NuclearWar" }) Assert.Equal((320, 200), (NewArt.Scene(war)!.Width, NewArt.Scene(war)!.Height));
				Shot("strike", () => Until(new Newspaper(null, new[] { "FIRST NUCLEAR STRIKE!", "The Babylonians bomb", "Constantinople." }, picture: "NuclearStrike"), 2));
				Shot("war", () => Until(new Newspaper(null, new[] { "NUCLEAR WAR!", "The Babylonians strike back at", "the Babylonians with all they have." }, picture: "NuclearWar"), 2));
				Shot("longnews", () => Until(new Newspaper(null, new[] { "The Zulus fired a nuclear", "weapon at Constantinople, but the engineers", "of the Fusion Core shot it down.", "Nobody was hurt." }), 2));
				Shot("cabinet", () => Until(new Newspaper(null, new[] { "Roman government", "changed to Monarchy!" }, showGovernment: true), 2));
				Shot("discovery", () => Until(Whole(new Discovery(new Pottery())), 2));
				Shot("photo", () => Until(new EventArtScreen(Path.Combine(events, "pollution.png"), "Pollution in Rome!", "pollution"), 2));
				Shot("arrived", () => Until(new EventArtScreen(Path.Combine(events, "spaceshiparrived.png"), "The Romans reach Alpha Centauri!", "spaceshiparrived"), 2));
				Shot("defeat", () => Until(new GameOver(), 61));
			}
			foreach (IAdvance advance in Common.Advances.Where(a => a.Id < 60)) me.AddAdvance(advance, false);
			Canvas(320, 200);
			Until(Whole(new Discovery(new SpaceFlight())), 2);
			Write("scene320_modern");
			CloseAll();
			Until(Whole(new Discovery(Common.Advances.First(a => a is CivOne.Advances.BasePostContactAdvance))), 2);
			Write("scene320_his");
		}

		// The first key shows the whole drawing at once.
		private static Discovery Whole(Discovery screen)
		{
			screen.KeyDown(new CivOne.Events.KeyboardEventArgs(Key.Enter));
			return screen;
		}

		// As in 1991: the drawing is the white of the board at first and comes out of it, while the
		// room stays as it is. A key brings it whole, and only the next one closes.
		[OriginalFilesTheory]
		[InlineData(false)]
		[InlineData(true)]
		public void ADiscoveryAppearsOnTheBoard(bool modern)
		{
			var clock = Discovery.Clock;
			string folder = Settings.Instance.OriginalFolder;
			long now = 5000;
			try
			{
				Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder!;
				Discovery.Clock = () => now;
				Sim.NewGame();
				if (modern) foreach (IAdvance advance in Common.Advances.Where(a => a.Id < 60)) Game.Instance.HumanPlayer.AddAdvance(advance, false);
				OriginalInterfaceTests.Canvas(320, 200);
				var screen = new Discovery(modern ? new SpaceFlight() : new Pottery());
				Common.AddScreen(screen);
				(int R, int G, int B)[] Look()
				{
					screen.Update(1);
					if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is string render)
					{
						using var f = new BinaryWriter(File.Create(Path.Combine(render, $"appear_{modern}_{now}.ppm")));
						f.Write(System.Text.Encoding.ASCII.GetBytes("P6 320 200 255\n"));
						f.Write(screen.Bitmap.ToByteArray().SelectMany(i => new[] { screen.Palette[i].R, screen.Palette[i].G, screen.Palette[i].B }).ToArray());
					}
					return screen.Bitmap.ToByteArray().Select(i => ((int)screen.Palette[i].R, (int)screen.Palette[i].G, (int)screen.Palette[i].B)).ToArray();
				}
				int Colours((int, int, int)[] look) => Enumerable.Range(75, 30).SelectMany(y => Enumerable.Range(150, 50).Select(x => look[y * 320 + x])).Distinct().Count();
				var blank = Look();
				now += Discovery.AppearMilliseconds / 3; var faint = Look();
				now += Discovery.AppearMilliseconds; var whole = Look();
				Assert.Equal(1, Colours(blank));
				Assert.True(Colours(whole) > 10, $"{Colours(whole)}");
				Assert.NotEqual(faint, whole);
				// Nothing outside the board moves.
				(int left, int top, int width, int height) = modern ? (80, 53, 182, 66) : (119, 61, 125, 68);
				for (int y = 0; y < 200; y++) for (int x = 0; x < 320; x++)
					if (x < left || y < top || x >= left + width || y >= top + height) Assert.Equal(whole[y * 320 + x], blank[y * 320 + x]);
				screen.KeyDown(new CivOne.Events.KeyboardEventArgs(Key.Enter));
				Assert.DoesNotContain(Common.Screens, s => s == screen);

				var skipped = new Discovery(modern ? new SpaceFlight() : new Pottery());
				Common.AddScreen(skipped);
				skipped.Update(1);
				skipped.KeyDown(new CivOne.Events.KeyboardEventArgs(Key.Enter));
				Assert.Contains(Common.Screens, s => s == skipped);
				screen = skipped;
				Assert.Equal(whole, Look());
				skipped.KeyDown(new CivOne.Events.KeyboardEventArgs(Key.Enter));
				Assert.DoesNotContain(Common.Screens, s => s == skipped);
			}
			finally { (Discovery.Clock, Settings.Instance.OriginalFolder) = (clock, folder); }
		}

		[OriginalFilesFact]
		public void TheDefeatedLeadersHangInTheHall()
		{
			Game g = Game.Instance;
			var log = (System.Collections.IList)typeof(Game).GetFields(Any).First(f => typeof(System.Collections.IList).IsAssignableFrom(f.FieldType) && f.FieldType.IsGenericType
				&& f.FieldType.GetGenericArguments()[0] == typeof(ReplayData)).GetValue(g)!;
			ICivilization[] beaten = { new English(), new Japanese(), new Mongol() };
			foreach (ICivilization civ in beaten) log.Add(new ReplayData.CivilizationDestroyed(100, Common.Civilizations.First(c => c.GetType() == civ.GetType()).Id, g.HumanPlayer.Civilization.Id));
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				foreach (int ticks in new[] { 30, 100, 240, 300, 640 })
				{
					Conquest hall = Until(new Conquest(), ticks);
					Assert.Contains(hall, Common.Screens);
					Write($"hall{width}_{ticks}");
					CloseAll();
				}
			}
		}

		[OriginalFilesFact]
		public void TheBombBurstsOverTheMap()
		{
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				Common.AddScreen(new GamePlay());
				Common.GamePlay.CenterOnPoint(30, 20);
				Common.GamePlay.Update(0);
				var blast = new Nuke(30, 20);
				Common.AddScreen(blast);
				for (uint i = 0; i < 14; i++) blast.Update(i);
				Assert.Contains(blast, Common.Screens);
				Write($"scene{width}_nuke");
				for (uint i = 14; i < 60 && Common.Screens.Contains(blast); i++) blast.Update(i);
				Assert.DoesNotContain(blast, Common.Screens);
				CloseAll();
			}
		}

		[OriginalFilesFact]
		public void EveryEventHasAPictureInTheStyleOf1991()
		{
			string root = Sim.RepoRoot();
			string folder = Path.Combine(root, "runtime", "sdl", "Resources", "defaults", "data", "event_art");
			string[] ours = Directory.GetFiles(folder, "*.png").Select(f => Path.GetFileNameWithoutExtension(f)!).ToArray();
			Assert.NotEmpty(ours);
			// The city view and the arrival show these with the original's own pictures.
			string[] original = { "cityfounded", "citycaptured", "cityconquered", "cityliberated", "civilunrest0", "welovethekingday", "spaceshiparrived" };
			Assert.Empty(ours.Except(original).Where(n => NewArt.Scene(n) is null));
			foreach (int width in new[] { 320, 576 })
			{
				Canvas(width, width == 320 ? 200 : 360);
				foreach (string name in ours)
				{
					if (NewArt.Scene(name) is not OriginalPicture scene) continue;
					Assert.Equal((320, 200), (scene.Width, scene.Height));
					var screen = new EventArtScreen(Path.Combine(folder, name + ".png"), "The long night is over, and the whole city has gathered to hear what the old voice will say.");
					Common.AddScreen(screen);
					if (width == 576 || name is "Koan1" or "TheDoor" or "GreyGoo") Write($"event{width}_{name}");
					Assert.True(screen.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None)));
					CloseAll();
				}
			}
		}

		[OriginalFilesFact]
		public void EveryLeaderHasAPortraitWithThreeFaces()
		{
			Canvas(320, 200);
			var leaders = typeof(BaseLeader).Assembly.GetTypes().Where(t => !t.IsAbstract && typeof(BaseLeader).IsAssignableFrom(t))
				.Select(t => (ILeader)Activator.CreateInstance(t, true)!).ToArray();
			Assert.True(leaders.Length >= 35);
			var missing = leaders.Where(l => OriginalPeople.Sheet(l) is null && OriginalPeople.Painted(l) is null).Select(l => $"{l.GetType().Name}: {l.Name}").ToArray();
			Assert.True(missing.Length == 0, string.Join(", ", missing));
			foreach (ILeader leader in leaders.Where(l => OriginalPeople.Sheet(l) is null && NewArt.Person(BaseLeader.ArtName(l.Name))!.Width > 139))
			{
				OriginalPicture calm = OriginalPeople.Painted(leader)!, smile = OriginalPeople.Painted(leader, FaceState.Smiling)!, angry = OriginalPeople.Painted(leader, FaceState.Angry)!;
				int Changed(OriginalPicture a, OriginalPicture b) => Enumerable.Range(0, 139 * 133).Count(i => a[i % 139, i / 139] != b[i % 139, i / 139]);
				Assert.True(Changed(calm, smile) > 60 && Changed(calm, angry) > 60 && Changed(smile, angry) > 60, leader.Name);
			}
		}

		[OriginalFilesFact]
		public void TheTitleHasTheNewNameAndItsAuthor()
		{
			OriginalPicture logo = OriginalArt.Picture("LOGO.PIC")!, title = OriginalTitle.Scifilization(logo)!;
			bool Ink(int x, int y) => title[x, y] != 0;
			int[] rows = Enumerable.Range(0, title.Height).Where(y => Enumerable.Range(0, 320).Any(x => Ink(x, y))).ToArray();
			Assert.InRange(rows.First(), 62, 68);    // "Sid Meier's" began at 64
			// The name stands in the middle, in a gap of the rule.
			int[] name = Enumerable.Range(0, 320).Where(x => Ink(x, 70) || Ink(x, 72)).ToArray();
			Assert.InRange(name.First() + name.Last(), 312, 328);
			Assert.False(Ink(name.First() - 3, 76) || Ink(name.Last() + 3, 76));
			Assert.True(Ink(20, 76) && Ink(300, 76));
			Assert.Equal(74, Enumerable.Range(0, 82).First(y => Ink(20, y)));
			// Without a name, only the rule.
			OriginalPicture plain = OriginalTitle.Scifilization(logo, "")!;
			Assert.False(Enumerable.Range(0, 320 * 74).Any(i => plain[i % 320, i / 320] != 0));
			Assert.True(rows.Last() <= 137);
			Assert.False(Ink(0, 100) || Ink(319, 100));
			Assert.Equal(logo.Colours, title.Colours);
			Assert.False(Enumerable.Range(0, 320).Any(x => Ink(x, 81) || Ink(x, 137)));
			// Thirteen letters, each from the first row to the last.
			int letters = 0;
			for (int x = 1, start = -1; x < 320; x++)
			{
				bool column = Enumerable.Range(82, 55).Any(y => Ink(x, y));
				if (column && start < 0) start = x;
				if (column || start < 0) continue;
				Assert.Contains(Enumerable.Range(start, x - start), c => Ink(c, 82));
				Assert.Contains(Enumerable.Range(start, x - start), c => Ink(c, 136));
				(start, letters) = (-1, letters + 1);
			}
			Assert.Equal(13, letters);
		}
	}
}
