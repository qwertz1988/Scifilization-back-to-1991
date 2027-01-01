// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using CivOne.Screens;
using CivOne.Tasks;
using Xunit;

namespace CivOne.Tests
{
	public class StartupOrderTests
	{
		// The first start asks for the graphics. Chosen those of 1991, Scifilization's amber
		// picture must not follow: whether it comes is decided after the answer.
		[Fact]
		public void TheNextScreenIsChosenAfterTheAnswer()
		{
			Sim.EnsureRuntime();
			bool answered = false;
			IEnumerable<Type> Start()
			{
				yield return typeof(Credits);
				answered = true;
				yield return typeof(Splash);
			}
			Assert.NotNull(Show.Screens(Start()));
			Assert.False(answered, "the second screen was chosen before the first was shown");
		}

		[Fact]
		public void NoScreensNoTask()
		{
			Sim.EnsureRuntime();
			Assert.Null(Show.Screens(Array.Empty<Type>()));
		}
	}
}
