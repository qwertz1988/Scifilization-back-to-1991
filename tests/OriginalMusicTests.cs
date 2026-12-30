using System;
using System.IO;
using System.Linq;
using CivOne.Original;
using Xunit;

namespace CivOne.Tests
{
	public class OriginalMusicTests : IDisposable
	{
		public void Dispose() { Settings.Instance.OriginalFolder = ""; OriginalArt.Reload(); }

		public OriginalMusicTests()
		{
			Sim.EnsureRuntime();
			(Settings.Instance.OriginalFolder, Settings.Instance.OriginalGraphics) = (OriginalFilesFactAttribute.Folder, true);
			OriginalArt.Reload();
		}

		[Fact]
		public void ANationHasItsOwnTuneAndANewOneBorrows()
		{
			Assert.Equal((13, 5, 18, 9), (OriginalMusic.LongTune("English"), OriginalMusic.LongTune("American"), OriginalMusic.LongTune("German"), OriginalMusic.LongTune("Frank")));
			foreach (string nation in new[] { "Maori", "Khmer", "Federal", "Machine" }) Assert.InRange(OriginalMusic.LongTune(nation), 5, 18);
		}

		// Every nation's long tune sounds, and is not one flat noise.
		[OriginalFilesTheory]
		[InlineData(5)] [InlineData(6)] [InlineData(7)] [InlineData(8)] [InlineData(9)] [InlineData(10)] [InlineData(11)]
		[InlineData(12)] [InlineData(13)] [InlineData(14)] [InlineData(15)] [InlineData(16)] [InlineData(17)] [InlineData(18)]
		public void ANationsTunePlays(int tune)
		{
			OriginalMusic music = OriginalMusic.Open(tune)!;
			Assert.NotNull(music);
			var all = new short[music.Rate * 24];
			var part = new short[music.Rate / 10];
			int at = 0;
			while (at < all.Length && music.Fill(part)) { Array.Copy(part, 0, all, at, part.Length); at += part.Length; }
			int[] loud = Enumerable.Range(0, Math.Max(1, at / part.Length)).Select(i => all.Skip(i * part.Length).Take(part.Length).Max(v => Math.Abs((int)v))).ToArray();
			if (Environment.GetEnvironmentVariable("CIVONE_RENDER") is string folder && folder != "")
			{
				File.WriteAllText(Path.Combine(folder, $"tune{tune}.txt"), $"{tune}: {music.Seconds:0.0} s, {music.Writes} writes, loudest {loud.Max()}, quiet tenths {loud.Count(l => l < 200)} of {loud.Length}");
				using var w = new BinaryWriter(File.Create(Path.Combine(folder, $"tune{tune}.wav")));
				w.Write("RIFF".ToCharArray()); w.Write(36 + at * 2); w.Write("WAVEfmt ".ToCharArray()); w.Write(16);
				w.Write((short)1); w.Write((short)1); w.Write(music.Rate); w.Write(music.Rate * 2); w.Write((short)2); w.Write((short)16);
				w.Write("data".ToCharArray()); w.Write(at * 2);
				for (int i = 0; i < at; i++) w.Write(all[i]);
			}
			Assert.InRange(loud.Max(), 1000, 32766);
			Assert.True(at == all.Length, $"over after {music.Seconds} s");
			Assert.True(music.Writes > 200, $"{music.Writes} writes");
		}

		public static System.Collections.Generic.IEnumerable<object[]> TheOthers => new[] { 3, 4 }.Concat(Enumerable.Range(19, 26)).Select(t => new object[] { t });

		// The title, the short tunes and the sounds: each is heard, and the sounds come to an end.
		[OriginalFilesTheory]
		[MemberData(nameof(TheOthers))]
		public void EveryOtherTuneIsHeard(int tune)
		{
			OriginalMusic music = OriginalMusic.Open(tune)!;
			var part = new short[music.Rate / 10];
			int loud = 0;
			bool sounding = true;
			while (sounding && music.Seconds < (tune >= 38 ? 20 : 8)) if (sounding = music.Fill(part)) loud = Math.Max(loud, part.Max(v => Math.Abs((int)v)));
			Assert.InRange(loud, 500, 32766);
			if (tune >= 38) Assert.False(sounding, "never ends");
		}
	}
}
