// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The start menu's Credits, and the Science Advisor who asks for the next research.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Screens;
using CivOne.Screens.Dialogs;
using Xunit;

namespace CivOne.Tests
{
	public class CreditsAndAdvisorTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic;

		public CreditsAndAdvisorTests() => Sim.NewGame(width: 40, height: 30, competition: 4);

		public void Dispose()
		{
			Settings.Instance.OriginalFolder = "";
			foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
		}

		private static void Fits()
		{
			int Width(string text) => Resources.Instance.GetTextSize(0, text).Width;
			foreach ((string project, string when, string[] people) in CreditsPage.History)
			{
				Assert.True(Width(project) + Width(when) < 300, project);
				foreach (string line in people) Assert.True(Width(line) <= 312, line);
			}
			Assert.InRange(20 + CreditsPage.History.Sum(h => 9 * (h.People.Length + 1) + 3), 100, 188);
			// Every advance has room in the advisor's window.
			foreach (IAdvance a in Common.Advances) Assert.True(Width(a.Name) <= 140, a.Name);
		}

		[Fact]
		public void EveryLineFits() => Fits();

		[OriginalFilesFact]
		public void EveryLineFitsInTheLettersOf1991()
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			Fits();
		}

		[Fact]
		public void TheStartMenuOpensTheCreditsAndThisForkIsLast()
		{
			var start = new Credits();
			Common.AddScreen(start);
			typeof(Credits).GetMethod("CreateMenu", Any)!.Invoke(start, null);
			Menu menu = Common.Screens.OfType<Menu>().Single();
			menu.Items.Single(i => i.Text == "Credits").Select();
			CreditsPage page = Assert.IsType<CreditsPage>(Common.TopScreen);
			Assert.Equal("qwertz1988", CreditsPage.History.Last().People.Single());
			page.KeyDown(new KeyboardEventArgs(Key.Enter));
			Assert.DoesNotContain(page, Common.Screens);
			Assert.Contains(menu, Common.Screens);
		}

		// The longest names there are, in the letters of 1991 as well.
		private static void DisorderFits()
		{
			DisorderNotifications.Clear();
			foreach (string name in Common.AllCityNames.OrderByDescending(n => Resources.Instance.GetTextSize(0, n).Width).Take(8)) DisorderNotifications.Add(name);
			var advisor = new AdvisorMessage(Advisor.Domestic, DisorderNotifications.Summary(), true);
			DisorderNotifications.Clear();
			Assert.Equal(5, advisor._message.Length);
			foreach (string line in advisor._message)
				Assert.True(38 + 46 + Resources.Instance.GetTextSize(0, line).Width <= 314, line);
		}

		[Fact]
		public void TheDisorderReportFitsBesideTheAdvisor() => DisorderFits();

		[OriginalFilesFact]
		public void TheDisorderReportFitsBesideThePortraitOf1991()
		{
			Settings.Instance.OriginalFolder = OriginalFilesFactAttribute.Folder;
			DisorderFits();
		}

		[Fact]
		public void DisorderIsReportedByTheDomesticAdvisor()
		{
			Sim.ClearTasks();
			DisorderNotifications.Add("York");
			Game.Instance.HumanPlayer.NewTurn();
			Assert.Contains("York", Sim.PendingMessageLines());
			for (int i = 0; i < 8 && !Common.HasScreenType<AdvisorMessage>(); i++) GameTask.Update();
			Assert.True(Common.HasScreenType<AdvisorMessage>());
			Assert.False(Common.HasScreenType<Newspaper>());
			Sim.ClearTasks();
		}

		[Fact]
		public void OnlyAChoiceClosesTheAdvisor()
		{
			Player human = Game.Instance.HumanPlayer;
			human.CurrentResearch = null;
			var ask = new ChooseTech();
			Common.AddScreen(ask);
			ask.Update(0);
			ask.KeyDown(new KeyboardEventArgs(Key.Escape));
			Assert.Contains(ask, Common.Screens);
			Menu<IAdvance> menu = Common.Screens.OfType<Menu<IAdvance>>().Single();
			menu.KeyDown(new KeyboardEventArgs(Key.Escape));
			menu.KeyDown(new KeyboardEventArgs(Key.Down));
			IAdvance second = menu.Items[1].Value;
			menu.KeyDown(new KeyboardEventArgs(Key.Enter));
			Assert.Equal(second.Id, human.CurrentResearch!.Id);
			Assert.DoesNotContain(ask, Common.Screens);
			Assert.DoesNotContain(menu, Common.Screens);
		}
	}
}
