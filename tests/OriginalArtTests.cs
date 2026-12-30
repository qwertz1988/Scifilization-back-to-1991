// Original-graphics fork tests: the reader for the 1991 files (src/Original).
//
// The made-up files here are built by the tests. OriginalFilesFact tests read the
// player's own copy, from CIVONE_ORIGINAL or the folder "civilization original" beside the
// repo, and are skipped where there is none.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Tests
{
	public sealed class OriginalFilesFactAttribute : FactAttribute
	{
		public static string Folder =>
			Environment.GetEnvironmentVariable("CIVONE_ORIGINAL")
			?? Path.Combine(Path.GetDirectoryName(Sim.RepoRoot().TrimEnd('/', '\\'))!, "civilization original");

		public OriginalFilesFactAttribute()
		{
			if (!Directory.Exists(Folder)) Skip = "no copy of the 1991 game here";
		}
	}

	public sealed class OriginalFilesTheoryAttribute : TheoryAttribute
	{
		public OriginalFilesTheoryAttribute()
		{
			if (!Directory.Exists(OriginalFilesFactAttribute.Folder)) Skip = "no copy of the 1991 game here";
		}
	}

	public class OriginalArtTests
	{
		private static byte[] Chunk(string id, IEnumerable<byte> body)
		{
			byte[] b = body.ToArray();
			return id.Select(c => (byte)c).Concat(Word(b.Length)).Concat(b).ToArray();
		}

		private static byte[] Word(int n) => new[] { (byte)n, (byte)(n >> 8) };

		private static byte[] Palette() =>
			Chunk("M0", new byte[] { 0, 255 }.Concat(Enumerable.Range(0, 256).SelectMany(i => new[] { (byte)(i / 4), (byte)1, (byte)2 })));

		// Every byte but the marker stands for itself; runs are written by the caller.
		private static byte[] Image(int w, int h, byte[] rle) =>
			Chunk("X0", Word(w).Concat(Word(h)).Concat(new byte[] { 11 }).Concat(LZW.Encode(rle)));

		[Fact]
		public void APictureComesBackPixelForPixel()
		{
			// Random enough to fill the 2048-entry table several times over.
			var rng = new Random(1);
			byte[] pixels = Enumerable.Range(0, 200 * 100).Select(_ => (byte)rng.Next(0, 40)).ToArray();
			OriginalPicture p = OriginalPicture.Decode(Palette().Concat(Image(200, 100, pixels)).ToArray());

			Assert.NotNull(p);
			Assert.Equal((200, 100), (p.Width, p.Height));
			for (int i = 0; i < pixels.Length; i++) Assert.Equal(pixels[i], p[i % 200, i / 200]);
			Assert.Equal(new Colour(40, 4, 8), p.Colours[40]);
		}

		[Fact]
		public void RunsAndTheMarkerItselfAreUnpacked()
		{
			OriginalPicture p = OriginalPicture.Decode(Palette().Concat(Image(4, 2, new byte[] { 7, 0x90, 5, 0x90, 0, 3, 3 })).ToArray());
			Assert.Equal(new byte[] { 7, 7, 7, 7, 7, 0x90, 3, 3 }, Enumerable.Range(0, 8).Select(i => p[i % 4, i / 4]));
		}

		[Fact]
		public void ADamagedFileIsNotAPicture()
		{
			byte[] file = Palette().Concat(Image(20, 10, Enumerable.Repeat((byte)9, 200).ToArray())).ToArray();
			Assert.NotNull(OriginalPicture.Decode(file));
			for (int n = 0; n < file.Length; n++) Assert.Null(OriginalPicture.Decode(file.Take(n).ToArray()));

			var rng = new Random(2);
			for (int i = 0; i < 2000; i++)
			{
				byte[] bad = (byte[])file.Clone();
				for (int k = 0; k < 3; k++) bad[rng.Next(bad.Length)] = (byte)rng.Next(256);
				OriginalPicture.Decode(bad);   // must not throw
				OriginalFont.Decode(bad);
			}
		}

		[Fact]
		public void AFontLetterIsReadRowByRow()
		{
			// One face, letters A and B, 1 byte wide, 2 rows: widths, 8 header bytes, then the rows.
			byte[] file = { 1, 0, 14, 0, 3, 2, 65, 66, 1, 0, 1, 1, 1, 0, 0b10100000, 0b11000000, 0b01000000, 0b10000000 };
			OriginalFont f = Assert.Single(OriginalFont.Decode(file));
			Assert.Equal(2, f.FontHeight);
			Bytemap a = f.GetLetter('A', 5), b = f.GetLetter('B', 5);
			Assert.Equal(new byte[] { 5, 0, 5, 0, 5, 0 }, a.ToByteArray());
			Assert.Equal(new byte[] { 5, 5, 5, 0 }, b.ToByteArray());
			Assert.Null(OriginalFont.Decode(file.Take(file.Length - 1).ToArray()));
		}

		[Fact]
		public void WithoutAFolderNothingIsUsed()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = "";
			Assert.DoesNotContain(OriginalArt.Files, OriginalArt.Usable);
			Settings.Instance.OriginalFolder = Path.Combine(Path.GetTempPath(), "no such folder");
			Assert.DoesNotContain(OriginalArt.Files, OriginalArt.Usable);
			Settings.Instance.OriginalFolder = "";
		}

		[OriginalFilesFact]
		public void ThePlayersCopyIsReadInFull()
		{
			Sim.EnsureRuntime();
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			try
			{
				Assert.All(OriginalArt.Files, f => Assert.True(OriginalArt.Usable(f), f));
				foreach (string name in new[] { OriginalArt.Units, OriginalArt.Terrain, OriginalArt.Coast })
					Assert.Equal((320, 200), (OriginalArt.Picture(name).Width, OriginalArt.Picture(name).Height));
				Assert.Equal(9, OriginalArt.Fonts.Length);
			}
			finally { Settings.Instance.OriginalFolder = ""; }
		}
	}
}
