// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The graphics can be switched in the options during a game. Every screen must then look as if
// the game had been in that look from the start.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CivOne;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;

namespace CivOne.Tests
{
	public class StyleSwitchTests : IDisposable
	{
		public StyleSwitchTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose()
		{
			foreach (IScreen screen in Common.Screens.ToArray()) Common.DestroyScreen(screen);
			OriginalInterfaceTests.Canvas(320, 200);
			Settings.Instance.OriginalGraphics = true;
			Settings.Instance.OriginalFolder = "";
		}

		private static byte[] Shot()
		{
			for (uint tick = 0; tick < 4; tick++)
				foreach (IScreen screen in Common.Screens.ToArray()) screen.Update(tick);
			using Palette palette = Common.TopScreen.Palette.Copy();
			var runtime = (TestRuntime)RuntimeHandler.Runtime;
			using var all = new Bytemap(runtime.CanvasWidth, runtime.CanvasHeight);
			foreach (IScreen screen in Common.Screens) all.AddLayer(screen.Bitmap, 0, 0);
			return all.ToByteArray().SelectMany(i => new[] { palette[i].R, palette[i].G, palette[i].B }).ToArray();
		}

		private static Dictionary<string, byte[]> Everything(GamePlay map, City city)
		{
			var shots = new Dictionary<string, byte[]>();
			map.CenterOnPoint(30, 18);
			shots["map"] = Shot();
			foreach (char menu in "GOAWC")
			{
				map.KeyDown(new KeyboardEventArgs(menu, KeyModifier.Alt));
				shots["menu_" + menu] = Shot();
				map.KeyDown(new KeyboardEventArgs(Key.Escape));
			}
			var open = OriginalInterfaceTests.Dialogs();
			open["city"] = () => new CityManager(city);
			open["production"] = () => new CityChooseProduction(city);
			foreach (ICivilopedia page in Reflect.GetCivilopediaAll().Where((_, i) => i % 12 == 0))   // all 270 take minutes
			 open["pedia_" + page.GetType().Name] = () => new Civilopedia(page);
			foreach (var (name, screen) in open)
			{
				Common.AddScreen(screen());
				shots[name] = Shot();
				while (Common.Screens.Length > 1) Common.DestroyScreen(Common.Screens.Last());
			}
			return shots;
		}

		private static byte[] Switch()
		{
			var options = new GameOptions();
			Common.AddScreen(options);
			options.Update(0);
			options.KeyDown(new KeyboardEventArgs(Key.Enter, KeyModifier.None));
			byte[] shot = Shot();
			options.KeyDown(new KeyboardEventArgs(Key.Escape, KeyModifier.None));
			Common.DestroyScreen(options);
			return shot;
		}

		// As if the program had just been started in the present look: nothing drawn before is kept.
		private static void ForgetEverythingDrawn()
		{
			foreach (Type type in typeof(Game).Assembly.GetTypes().Where(t => !t.ContainsGenericParameters))
			foreach (FieldInfo field in type.GetFields(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
			{
				if (!typeof(ISprite).IsAssignableFrom(field.FieldType) && !field.FieldType.Name.StartsWith("ISpriteCollection")) continue;
				(field.GetValue(null) as ICached)?.Clear();
			}
		}

		[OriginalFilesTheory]
		[InlineData(true, 576, 360)]
		[InlineData(false, 576, 360)]
		[InlineData(true, 320, 200)]
		[InlineData(false, 320, 200)]
		public void EveryScreenLooksAsIfTheGameHadStartedThatWay(bool startsWith1991, int width, int height)
		{
			Settings.Instance.OriginalGraphics = startsWith1991;
			OriginalInterfaceTests.Canvas(width, height);
			City city = OriginalInterfaceTests.ACity();
			var map = new GamePlay();
			Common.AddScreen(map);
			var before = Everything(map, city);

			byte[] optionsAfter = Switch();
			Assert.Equal(!startsWith1991, OriginalTheme.Active);
			var switched = Everything(map, city);

			ForgetEverythingDrawn();
			Common.DestroyScreen(map);
			Common.AddScreen(map = new GamePlay());
			var fresh = Everything(map, city);
			Assert.Equal(fresh.Count, switched.Count);
			fresh["options at once"] = fresh["options"];
			switched["options at once"] = optionsAfter;

			// The water moves, which changes a few dozen pixels between two pictures.
			string[] wrong = fresh.Keys.Select(name => (name, differ: Differ(fresh[name], switched[name])))
				.Where(s => s.differ > 100).Select(s => $"{s.name}: {s.differ}").ToArray();
			Assert.True(wrong.Length == 0, string.Join(", ", wrong));
			Assert.True(Differ(before["map"], switched["map"]) > 10000, "the look did not change");
		}

		private static int Differ(byte[] a, byte[] b)
		{
			int differ = 0;
			for (int i = 0; i < a.Length; i += 3) if (a[i] != b[i] || a[i + 1] != b[i + 1] || a[i + 2] != b[i + 2]) differ++;
			return differ;
		}
	}
}
