// Original-graphics fork tests: the leaders, advisors and the other full-screen pictures of
// 1991. CIVONE_RENDER writes the pictures, see OriginalGraphicsTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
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
					("military", () => new MilitaryStatus()), ("science", () => new ScienceReport()), ("trade", () => new TradeReport()),
					("mood", () => new AttitudeSurvey()), ("cities", () => new CityStatus()), ("spies", () => new IntelligenceReport()),
				})
				{
					Common.AddScreen(open());
					Write($"report{width}_{name}");
					CloseAll();
				}
			}
		}
	}
}
