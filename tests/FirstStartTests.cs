// SPDX-License-Identifier: GPL-3.0-or-later
using System;
using System.IO;
using Xunit;
using CivOne.Original;

namespace CivOne.Tests
{
	// The game finds the player's files by itself, or asks once. Made-up files stand in for them.
	public class FirstStartTests : IDisposable
	{
		private readonly string _root = Path.Combine(Path.GetTempPath(), "civone-first-" + Guid.NewGuid().ToString("N"));

		public FirstStartTests()
		{
			Sim.EnsureRuntime();
			Directory.CreateDirectory(_root);
			Settings.Instance.OriginalFolder = "";
			Settings.Instance.OriginalAsked = false;
		}

		public void Dispose()
		{
			Settings.Instance.OriginalFolder = "";
			Directory.Delete(_root, true);
		}

		private string Game(params string[] at)
		{
			string folder = Path.Combine(_root, Path.Combine(at));
			Directory.CreateDirectory(folder);
			File.WriteAllText(Path.Combine(folder, OriginalArt.Units.ToLowerInvariant()), "x");
			File.WriteAllText(Path.Combine(folder, OriginalArt.Terrain), "x");
			return folder;
		}

		[Fact]
		public void TheFilesAreFoundInTheFolderAndBelowIt()
		{
			Assert.Null(OriginalArt.Locate(null));
			Assert.Null(OriginalArt.Locate(Path.Combine(_root, "nowhere")));
			Assert.Null(OriginalArt.Locate(_root));
			string game = Game("Games", "Civ", "CIV");
			Assert.Equal(game, OriginalArt.Locate(game));
			Assert.Equal(game, OriginalArt.Locate(_root));
			Assert.Null(OriginalArt.Locate(_root, 2));
		}

		[Fact]
		public void ACopyBesideTheProgramIsOfferedAtTheFirstStart()
		{
			string game = Game("Civ1");
			Assert.True(OriginalArt.MustAsk(_root));
			Assert.Equal(game, OriginalArt.Beside);
			Settings.Instance.OriginalFolder = game;   // either answer keeps the folder
			Assert.False(OriginalArt.MustAsk(_root));
		}

		[Fact]
		public void WithoutOneThePlayerIsAskedOnce()
		{
			Assert.True(OriginalArt.MustAsk(_root));
			Settings.Instance.OriginalAsked = true;   // "No"
			Assert.False(OriginalArt.MustAsk(_root));
			Game("Civ1");
			Assert.False(OriginalArt.MustAsk(_root));
			Assert.Equal("", Settings.Instance.OriginalFolder);   // the answer stands
		}

		[Fact]
		public void AMovedCopyIsFoundAgain()
		{
			Settings.Instance.OriginalFolder = Path.Combine(_root, "gone");
			string game = Game("Civ1");
			Assert.False(OriginalArt.MustAsk(_root));
			Assert.Equal(game, Settings.Instance.OriginalFolder);
		}
	}
}
