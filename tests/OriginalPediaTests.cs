// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The Civilopedia with the player's own files: every article of 1991 has its story, and the
// pages hold everything. CIVONE_RENDER writes pictures, see OriginalGraphicsTests.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Concepts;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;
using Xunit;

namespace CivOne.Tests
{
	public class OriginalPediaTests : IDisposable
	{
		public OriginalPediaTests()
		{
			Sim.NewGame(width: 80, height: 50);
			Game.Instance.CivilopediaText = true;
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose()
		{
			Settings.Instance.OriginalFolder = "";
			((TestRuntime)RuntimeHandler.Runtime).CanvasWidth = 320;
			((TestRuntime)RuntimeHandler.Runtime).CanvasHeight = 200;
		}

		private static void Canvas(int width, int height)
		{
			((TestRuntime)RuntimeHandler.Runtime).CanvasWidth = width;
			((TestRuntime)RuntimeHandler.Runtime).CanvasHeight = height;
		}

		[Fact]
		public void TheTextFileIsReadByItsHeadings()
		{
			byte[] file = Encoding.ASCII.GetBytes("junk\r\n\r\n*ONE\r\nfirst\r\nsecond\r\n\r\n*ONE2\r\neffect\r\n*END\r\nrest");
			Dictionary<string, string> texts = OriginalArt.DecodeTexts(file);
			Assert.Equal(new[] { "ONE", "ONE2" }, texts.Keys);
			Assert.Equal("first second", texts["ONE"]);
			Assert.Null(OriginalArt.DecodeTexts(file.Take(30).ToArray()));   // cut off
		}

		[OriginalFilesFact]
		public void EveryArticleOf1991HasItsStoryAndPicture()
		{
			ICivilopedia[] all = Reflect.GetCivilopediaAdvances().Concat(Reflect.GetCivilopediaCityImprovements())
				.Concat(Reflect.GetCivilopediaWonders()).Concat(Reflect.GetCivilopediaUnits()).Concat(Reflect.GetConcepts()).ToArray();
			// The other way round: no original text is left over but these. Scifilization has no SDI
			// Defense and no SETI Program, and turned the Oracle into Angkor Wat.
			string[] gone = { "SDI DEFENSE", "SETI PROGRAM", "ORACLE" };
			foreach (string file in new[] { "BLURB0.TXT", "BLURB1.TXT", "BLURB2.TXT" })
			{
				HashSet<string> used = all.Select(OriginalPedia.Story).ToHashSet();
				Dictionary<string, string> texts = OriginalArt.Texts(file)!;
				string[] unused = texts.Where(t => !used.Contains(t.Value) && !texts.ContainsKey(t.Key.TrimEnd('2') + "2" == t.Key ? t.Key.TrimEnd('2') : "")).Select(t => t.Key).ToArray();
				Assert.Empty(unused.Except(gone));
			}
			// Every advance and unit with a story also has its picture; so do the buildings but these.
			string[] plain = { "Palace", "SS Structural", "SS Component", "SS Module" };
			foreach (ICivilopedia article in all.Where(a => a is IAdvance or IBuilding or IUnit && OriginalPedia.Story(a) is not null))
			{
				bool drawn = OriginalPedia.Picture(article) is { } p && p.Pixels.ToByteArray().Distinct().Count() > 3;
				Assert.True(drawn == (OriginalPedia.Story(article) is not null && !plain.Contains(article.Name)), article.Name);
			}
			Assert.Equal(67, all.Count(a => a is IAdvance && OriginalPedia.Picture(a) is not null));
			Assert.Null(OriginalPedia.Story(new HoverTank()));
			Assert.NotNull(OriginalSprites.BuildingIcon(new MarketPlace()));
		}

		[OriginalFilesFact]
		public void EveryPageOfTheBookFitsAndCloses()
		{
			Canvas(320, 200);
			foreach (ICivilopedia article in Civilopedia.Complete)
			{
				Civilopedia page = Open(article);
				int turns = 0;
				for (; Common.Screens.Contains(page) && turns < 12; turns++)
				{
					page.Update(0);
					// Nothing runs into the frame, whose inner edge stays white.
					for (int y = 9; y < 191; y++) Assert.True(page.Bitmap[310, y] == OriginalPalette.Slot(15), $"{article.Name} page {turns + 1}, row {y}");
					page.KeyDown(new KeyboardEventArgs(Key.Enter));
				}
				Assert.True(turns < 12, article.Name);
			}
		}

		[OriginalFilesFact]
		public void TheIndexTurnsToEveryNameAndOpensIt()
		{
			Canvas(320, 200);
			var index = new Civilopedia(Civilopedia.Advances);
			Common.AddScreen(index);
			var seen = new HashSet<string>();
			for (int turn = 0; turn < 2; turn++)
			{
				index.Update(0);
				for (int x = 20; x < 320; x += 100)
				for (int y = 35; y < 190; y += 9)
				{
					index.MouseDown(new ScreenEventArgs(x, y, MouseButton.Left));
					if (Common.TopScreen == index) continue;
					seen.Add(((ICivilopedia)typeof(Civilopedia).GetField("_singlePage", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.GetValue(Common.TopScreen)!).Name);
					Common.DestroyScreen(Common.TopScreen);
				}
				index.MouseDown(new ScreenEventArgs(12, 20, MouseButton.Left));   // MORE
			}
			Common.DestroyScreen(index);
			Assert.Equal(Civilopedia.Advances.Select(a => a.Name).OrderBy(n => n), seen.OrderBy(n => n));
		}

		private static Civilopedia Open(ICivilopedia article, bool discovered = false)
		{
			var page = new Civilopedia(article, discovered);
			Common.AddScreen(page);
			page.Update(0);
			return page;
		}

		private static void Write(IScreen screen, string name)
		{
			string folder = Environment.GetEnvironmentVariable("CIVONE_RENDER");
			if (string.IsNullOrEmpty(folder)) return;
			Bytemap all = screen.Bitmap;
			using FileStream f = File.Create(Path.Combine(folder, $"pedia{all.Width}_{name}.ppm"));
			f.Write(Encoding.ASCII.GetBytes($"P6 {all.Width} {all.Height} 255\n"));
			f.Write(all.ToByteArray().SelectMany(i => new[] { screen.Palette[i].R, screen.Palette[i].G, screen.Palette[i].B }).ToArray());
		}

		[OriginalFilesFact]
		public void PagesAreDrawnAtBothSizes()
		{
			foreach (var (width, height) in new[] { (320, 200), (576, 360) })
			{
				Canvas(width, height);
				var articles = new ICivilopedia[] { new Alphabet(), new SpaceFlight(), new Temple(), new Pyramids(), new Battleship(), new HoverTank(), new Hills() };
				foreach (ICivilopedia article in articles)
				{
					Civilopedia page = Open(article, article is Alphabet);
					for (int n = 1; Common.Screens.Contains(page) && n < 9; n++)
					{
						page.Update(0);
						Write(page, $"{article.GetType().Name}{n}");
						page.KeyDown(new KeyboardEventArgs(Key.Enter));
					}
					Assert.DoesNotContain(page, Common.Screens);   // the last page closes the book
				}
				var index = new Civilopedia(Civilopedia.Advances);
				Common.AddScreen(index);
				index.Update(0);
				Write(index, "index");
				Common.DestroyScreen(index);
			}
		}
	}
}
