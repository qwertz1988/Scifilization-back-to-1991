// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Our own pictures for what the 1991 game did not have (tools/new_art).

using System;
using System.IO;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;
using Xunit;

namespace CivOne.Tests
{
	public class NewArtTests : IDisposable
	{
		public NewArtTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose() => Settings.Instance.OriginalFolder = "";

		private static void Write(string name, int width, (byte R, byte G, byte B)[] pixels)
		{
			string folder = Environment.GetEnvironmentVariable("CIVONE_RENDER");
			if (string.IsNullOrEmpty(folder)) return;
			using FileStream f = File.Create(Path.Combine(folder, name + ".ppm"));
			f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {width} {pixels.Length / width} 255\n"));
			f.Write(pixels.SelectMany(p => new[] { p.R, p.G, p.B }).ToArray());
		}

		[Fact]
		public void TheSheetIsThereWithoutTheOriginalFiles()
		{
			Settings.Instance.OriginalFolder = "";
			Assert.True(NewArt.Has("book", "Harbour") && NewArt.Has("icon", "Stonehenge") && NewArt.Has("map", "Iron"));
			Assert.NotNull(NewArt.Picture("Harbour"));
			Assert.Null(NewArt.Map("Iron"));                                  // his picture then
			Assert.Null(OriginalPedia.Picture(new Harbour()));
		}

		[OriginalFilesFact]
		public void EveryBuildingAndWonderHasAnIconAndAPicture()
		{
			var all = Reflect.GetBuildings().Cast<object>().Concat(Reflect.GetWonders()).ToArray();
			const int across = 10, w = 152, h = 104;
			var pixels = Enumerable.Repeat(((byte)236, (byte)236, (byte)236), across * w * h * ((all.Length + across - 1) / across)).ToArray();
			using Palette palette = Common.GetPalette256.Copy();
			CassetteTheme.ApplyTo(palette);
			void Put(int slot, int dx, int dy, Bytemap map, Func<byte, Colour> colour)
			{
				for (int y = 0; y < map.Height; y++)
				for (int x = 0; x < map.Width; x++)
					if (map[x, y] != 0) { Colour c = colour(map[x, y]); pixels[(slot / across * h + dy + y) * across * w + slot % across * w + dx + x] = (c.R, c.G, c.B); }
			}
			for (int i = 0; i < all.Length; i++)
			{
				string name = all[i].GetType().Name;
				Bytemap icon = OriginalSprites.BuildingIcon((IProduction)all[i]);
				Assert.True(icon is { Width: 20, Height: 10 }, name);
				Assert.True(icon.ToByteArray().All(p => p == 0 || p >= 112 && p <= 224) && icon[0, 5] == 0 && icon[19, 5] == 0, name);
				OriginalPedia.Illustration picture = OriginalPedia.Picture((ICivilopedia)all[i]);
				Assert.True(picture is not null, name);
				Put(i, 2, 2, picture.Pixels, c => picture.Colours[c]);
				Put(i, 2, 90, icon, c => palette[c]);
			}
			Write("newart", across * w, pixels);
		}

		// The pages as the game shows them, one of each kind.
		[OriginalFilesFact]
		public void ThePagesShowThePictures()
		{
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			(int w, int h) = (runtime.CanvasWidth, runtime.CanvasHeight);
			Sim.NewGame(width: 80, height: 50);
			(runtime.CanvasWidth, runtime.CanvasHeight) = (320, 200);
			var pixels = new (byte, byte, byte)[960 * 600];
			var articles = new ICivilopedia[] { new Harbour(), new TajMahal(), new Colossus(), new Xenobiology(), new HoverTank(), new Lighthouse(), new HooverDam(), new Gozira(), Civilopedia.Complete.First(a => a.Name.StartsWith("Salt")) };
			for (int i = 0; i < articles.Length; i++)
			{
				var page = new Civilopedia(articles[i]);
				page.Update(0);
				Assert.True(page.Bitmap.Width == 320 && page.Bitmap.ToByteArray().Distinct().Count() > 8, articles[i].Name);
				for (int y = 0; y < 200; y++)
				for (int x = 0; x < 320; x++) { Colour c = page.Palette[page.Bitmap[x, y]]; pixels[(i / 3 * 200 + y) * 960 + i % 3 * 320 + x] = (c.R, c.G, c.B); }
			}
			(runtime.CanvasWidth, runtime.CanvasHeight) = (w, h);
			Write("newpages", 960, pixels);
		}

		[OriginalFilesFact]
		public void TheMapNoLongerShowsHisArt()
		{
			Bytemap[] sprites = Enum.GetValues(typeof(OlvirImprovementType)).Cast<OlvirImprovementType>().Select(t => OlvirSprites.Get(t).Bitmap)
				.Concat(new[] { MapTile.Iron.Bitmap, MapTile.Copper.Bitmap, MapTile.Salt.Bitmap, MapTile.Terrace, MapTile.MoistureFarm, MapTile.TransportTube[Direction.North].Bitmap })
				.Concat(Enumerable.Range(0, 16).Select(d => OriginalSprites.Land(Terrain.SaltFlat, (Direction)d))).ToArray();
			foreach (Bytemap sprite in sprites)
			{
				Assert.Contains(sprite.ToByteArray(), p => p != 0);
				Assert.All(sprite.ToByteArray(), p => Assert.True(p == 0 || p >= 112 && p <= 224));
			}
			using Palette palette = Common.GetPalette256.Copy();
			CassetteTheme.ApplyTo(palette);
			int width = sprites.Length * 16;
			var pixels = new (byte, byte, byte)[width * 16];
			for (int i = 0; i < sprites.Length; i++)
			for (int y = 0; y < 16; y++)
			for (int x = 0; x < 16; x++)
			{
				byte p = sprites[i][x, y];
				Colour c = palette[p == 0 ? MapTile.LandBase.Bitmap[x, y] : p];
				pixels[y * width + i * 16 + x] = (c.R, c.G, c.B);
			}
			Write("newmap", width, pixels);

			Settings.Instance.OriginalFolder = "";                            // and back
			Assert.All(OlvirSprites.Get(OlvirImprovementType.Aquafarm).Bitmap.ToByteArray(), p => Assert.True(p < 112));
		}
	}
}
