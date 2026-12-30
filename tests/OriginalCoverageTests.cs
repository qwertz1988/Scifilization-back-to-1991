// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens;
using CivOne.Screens.Reports;
using Xunit;

namespace CivOne.Tests
{
	// With the 1991 graphics on, nothing Scifilization drew may show through.
	public class OriginalCoverageTests : IDisposable
	{
		public OriginalCoverageTests()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
		}

		public void Dispose()
		{
			foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
			Settings.Instance.OriginalFolder = "";
		}

		private static bool FromTheOriginalPalette(Bytemap map) => map.ToByteArray().All(p => p == 0 || p >= 112 && p <= 224);

		private static BaseScreen Show(BaseScreen screen)
		{
			Common.AddScreen(screen);
			screen.Update(0);
			return screen;
		}

		[OriginalFilesFact]
		public void EveryUnitInventionAndLandscapeHasAPicture()
		{
			var missing = Reflect.GetUnits().Cast<ICivilopedia>().Concat(Reflect.GetAdvances())
				.Concat(Reflect.GetBuildings()).Concat(Reflect.GetWonders()).Concat(Reflect.GetCivilopediaTerrainTypes())
				.Where(a => OriginalPedia.Picture(a) is null).Select(a => a.GetType().Name).ToArray();
			Assert.True(missing.Length == 0, string.Join(", ", missing));
		}

		// These seven are shown with the pictures of 1991 themselves.
		private static readonly string[] _shownOtherwise =
			{ "citycaptured", "cityconquered", "cityfounded", "cityliberated", "civilunrest0", "spaceshiparrived", "welovethekingday" };

		[OriginalFilesFact]
		public void EveryEventHasAPicture()
		{
			string folder = Path.Combine(Sim.RepoRoot(), "runtime/sdl/Resources/defaults/data/event_art");
			string[] names = Directory.GetFiles(folder, "*.png").Select(f => Path.GetFileNameWithoutExtension(f)!).ToArray();
			Assert.NotEmpty(names);
			var missing = names.Except(_shownOtherwise).Where(n => NewArt.Scene(n) is null).ToArray();
			Assert.True(missing.Length == 0, string.Join(", ", missing));
		}

		[OriginalFilesFact]
		public void EveryLeaderHasAPortrait()
		{
			var missing = Reflect.GetCivilizations().Where(c => c is not Barbarian).Select(c => c.Leader)
				.Where(l => OriginalPeople.Sheet(l) is null && OriginalPeople.Painted(l) is null).Select(l => l.Name).Distinct().ToArray();
			Assert.True(missing.Length == 0, string.Join(", ", missing));
		}

		[OriginalFilesFact]
		public void TheTubesAreDrawnInTheOriginalColours()
		{
			for (int way = 1; way < 256; way++)
			{
				Bytemap tube = MapTile.TransportTube[(Direction)way].Bitmap;
				Assert.True(FromTheOriginalPalette(tube) && tube.ToByteArray().Distinct().Count() > 5, $"{(Direction)way}");
			}
			// An arm reaches its edge, where the neighbour's arm goes on at the same height.
			Bytemap across = MapTile.TransportTube[Direction.East | Direction.West].Bitmap;
			for (int y = 0; y < 16; y++) Assert.Equal(across[0, y] == 0, across[15, y] == 0);
		}

		[OriginalFilesFact]
		public void TheSpaceshipGrowsPartByPart()
		{
			Sim.NewGame(width: 80, height: 50);
			Game g = Game.Instance;
			var progress = g.Progress(g.PlayerNumber(g.HumanPlayer));
			int Drawn()
			{
				BaseScreen screen = Show(new SpaceShips());
				// The sky's dots are few and the same each time; everything else here is ship.
				int pixels = 0;
				for (int y = 8; y < screen.Bitmap.Height; y++)
				for (int x = 1; x < screen.Bitmap.Width - 80; x++) if (screen.Bitmap[x, y] != 0) pixels++;
				Common.DestroyScreen(screen);
				return pixels;
			}
			int last = Drawn();
			for (int part = 0; part < 16; part++)
			{
				progress.SpaceshipStructural = Math.Min(OriginalSpaceship.StructurePlaces, (part + 1) * 2);
				progress.SpaceshipComponent = Math.Min(Game.MAX_SS_COMPONENT, part + 1);
				progress.SpaceshipModule = Math.Min(Game.MAX_SS_MODULE, part + 1);
				int now = Drawn();
				Assert.True(now > last, $"step {part}: {last} -> {now}");
				last = now;
			}
		}

		[OriginalFilesFact]
		public void ReportsHaveTheirColourAndMessagesTheStars()
		{
			Sim.NewGame(width: 80, height: 50);
			Palette trade = Show(new TradeReport()).Palette, losses = Show(new MilitaryLosses()).Palette;
			Colour green = trade[CassetteTheme.BG0], red = losses[CassetteTheme.BG0];
			Assert.True(green.G > green.R && green.G > green.B, "trade");
			Assert.True(red.R > red.G && red.R > red.B, "losses");

			BaseScreen message = Show(new OlvirArrivalTransmission("1996 CE", VisitorArchetype.Refugees, true, "2026 CE"));
			// Below the first words there is sky and no frame.
			var sky = new HashSet<byte>();
			for (int y = message.Bitmap.Height / 2; y < message.Bitmap.Height - 12; y++)
			for (int x = 0; x < message.Bitmap.Width; x++) sky.Add(message.Bitmap[x, y]);
			foreach (byte star in new byte[] { 7, 8, 9, 15 }) Assert.Contains(OriginalPalette.Slot(star), sky);
			Assert.DoesNotContain(CassetteTheme.BORDER, sky);
		}
	}
}
