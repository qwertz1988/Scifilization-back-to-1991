// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The emissaries of 1991 and what the player may propose at the talks.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using CivOne.Advances;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Screens;
using CivOne.Screens.Dialogs;
using CivOne.Tasks;
using CivOne.Units;
using CivOne.UserInterface;
using Xunit;

namespace CivOne.Tests
{
	public class AudienceTests : IDisposable
	{
		private const BindingFlags Any = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

		private readonly Game _game;
		private readonly Player _me, _them, _third;
		private King _king = null!;

		public AudienceTests()
		{
			Sim.NewGame(width: 80, height: 50, competition: 5);
			_game = Game.Instance;
			_me = _game.HumanPlayer;
			Player[] others = _game.Players.Where(p => p is not null && p != _me && _game.PlayerNumber(p) != 0).ToArray();
			(_them, _third) = (others[0], others[1]);
			for (int x = 8; x < 60; x++)
			for (int y = 12; y < 30; y++) Map.Instance.ChangeTileType(x, y, Terrain.Grassland1);
			_game.AddCity(_me, 0, 12, 20);
			_game.AddCity(_them, 1, 30, 20);
			_game.AddCity(_third, 2, 50, 20);
			foreach (IUnit u in _game.GetUnits()) _game.DisbandUnit(u);
			Close();
		}

		public void Dispose() => Close();

		private static void Close()
		{
			Sim.ClearTasks();
			foreach (IScreen s in Common.Screens.ToArray()) Common.DestroyScreen(s);
		}

		private IUnit Unit(Player owner, UnitType type, int x, int y) => _game.CreateUnit(type, x, y, _game.PlayerNumber(owner))!;

		// Goodwill and a stronger army make them say yes: AIAccepts then rolls against 100 or more
		// for a request with a base chance of 70 and up; the rest is forced with the seed below.
		private void Friendly()
		{
			_them.SetAttitudeBonus(_me, 100);
			for (int i = 0; i < 4; i++) Unit(_me, UnitType.Legion, 12, 20);
			Unit(_them, UnitType.Militia, 30, 20);
		}

		private void Open(bool emissary = false)
		{
			Close();
			_king = new King(_them, aiInitiated: emissary);
			Common.AddScreen(_king);
			_king.Update(0);
		}

		private static Menu Menu => Common.Screens.OfType<Menu>().Last();
		private static string[] Choices => Common.Screens.OfType<Menu>().LastOrDefault()?.Items.Select(i => i.Text).ToArray() ?? Array.Empty<string>();
		private static void Pick(string start) => Menu.Items.First(i => i.Text.StartsWith(start)).Select();
		private string Speech => string.Join(" ", (string[])typeof(King).GetField("_speechLines", Any)!.GetValue(_king)!);

		// Asks until they agree: the answers are rolled.
		private void Until(Func<bool> done, params string[] path)
		{
			for (int i = 0; i < 200 && !done(); i++)
			{
				_me.SetRefused(_game.PlayerNumber(_them), 0);
				Open();
				foreach (string step in path)
				{
					if (!Choices.Any(c => c.StartsWith(step))) break;
					Pick(step);
				}
			}
			Assert.True(done(), $"never agreed: {string.Join(" / ", path)}, last words: {Speech}");
		}

		private static int Emissaries => Sim.PendingTaskTypes().Count(t => t.Contains("Show"));

		// ── the emissary ─────────────────────────────────────────────────────

		[Fact]
		public void UnitsSideBySideBringAnEmissaryAndThen16TurnsOfRest()
		{
			IUnit mine = Unit(_me, UnitType.Militia, 20, 20);
			Unit(_them, UnitType.Militia, 22, 20);
			Sim.ClearTasks();
			Emissary.UnitMoved(mine);
			Assert.Equal(0, Emissaries);

			mine.X = 21;
			Emissary.UnitMoved(mine);
			Emissary.UnitMoved(mine);
			Assert.Equal(1, Emissaries);

			for (int turn = 0; turn < Emissary.Pause; turn++)
			{
				Assert.False(Emissary.MayCome(_them));
				_me.NewTurn();
			}
			Assert.True(Emissary.MayCome(_them));
		}

		[Fact]
		public void TheirStepBringsThemToo()
		{
			Unit(_me, UnitType.Militia, 20, 20);
			IUnit theirs = Unit(_them, UnitType.Militia, 21, 21);
			Sim.ClearTasks();
			Emissary.UnitMoved(theirs);
			Assert.Equal(1, Emissaries);
		}

		[Fact]
		public void ARealStepOfAUnitCallsThem()
		{
			IUnit mine = Unit(_me, UnitType.Militia, 20, 20);
			Unit(_them, UnitType.Militia, 22, 20);
			Sim.ClearTasks();
			typeof(Game).GetField("_currentPlayer", Any)!.SetValue(_game, _game.PlayerNumber(_me));
			mine.MovesLeft = 1;
			Assert.True(mine.MoveTo(1, 0));
			for (int i = 0; i < 200 && !Common.HasScreenType<EmissaryDialog>(); i++) GameTask.Update();
			Assert.True(Common.HasScreenType<EmissaryDialog>());
		}

		[Fact]
		public void NobodyComesFromBarbariansOrUnderAutopilot()
		{
			IUnit mine = Unit(_me, UnitType.Militia, 20, 20);
			_game.CreateUnit(UnitType.Militia, 21, 20, 0);
			Sim.ClearTasks();
			Emissary.UnitMoved(mine);
			Assert.Equal(0, Emissaries);

			Unit(_them, UnitType.Militia, 19, 20);
			Settings.Instance.Autopilot = true;
			try { Emissary.UnitMoved(mine); }
			finally { Settings.Instance.Autopilot = false; }
			Assert.Equal(0, Emissaries);
		}

		[Theory]
		[InlineData("Yes", true)]
		[InlineData("No", false)]
		public void ThePlayerReceivesThemOrNot(string answer, bool meets)
		{
			Emissary.Send(_them);
			for (int i = 0; i < 20 && !Common.HasScreenType<EmissaryDialog>(); i++) GameTask.Update();
			IScreen ask = Common.Screens.OfType<EmissaryDialog>().Single();
			ask.Update(0);
			ask.KeyDown(new KeyboardEventArgs(Key.Escape));
			Assert.True(Common.HasScreenType<EmissaryDialog>());
			Pick(answer);
			for (int i = 0; i < 20; i++) GameTask.Update();
			Assert.False(Common.HasScreenType<EmissaryDialog>());
			Assert.Equal(meets, Common.HasScreenType<King>());
			Assert.False(_me.IsAtWar(_them));
		}

		// The longest name there is, beside the minister, in both sets of letters.
		[Fact]
		public void EveryTribeFitsInTheAnnouncement()
		{
			foreach (var civilization in Common.Civilizations)
			{
				Assert.True(46 + CivOne.Graphics.Resources.Instance.GetTextSize(0, $"{civilization.NamePlural} asks to speak").Width <= 202, civilization.NamePlural);
				Assert.True(8 + CivOne.Graphics.Resources.Instance.GetTextSize(0, $"Our treaty with the {civilization.NamePlural}").Width <= 198, civilization.NamePlural);
			}
		}

		[Fact]
		public void TheRestSurvivesASave()
		{
			_me.SetTalkPause(_them, 9);
			byte them = _game.PlayerNumber(_them);
			_me.SetRefused(them, 6);
			string path = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"audience_{Guid.NewGuid():N}.cos");
			try
			{
				_game.SaveCos(path);
				Sim.ResetState();
				Assert.True(Game.LoadCos(path));
				Assert.Equal(9, Game.Instance.HumanPlayer.TalkPauseEntries.Single(e => e.Key == them).Value);
				Assert.Equal(6, Game.Instance.HumanPlayer.RefusedTurns(Game.Instance.GetPlayer(them)));
			}
			finally { System.IO.File.Delete(path); }
		}

		// ── their talk ───────────────────────────────────────────────────────

		private void Grudge()   // whatever their character, they want war
		{
			_them.AddGrudge(_me, 50);
			Unit(_them, UnitType.Legion, 30, 20);
		}

		[Fact]
		public void PaidTributeBuysATreaty()
		{
			Grudge();
			_me.Gold = 1000;
			int before = _them.Gold;
			Open(emissary: true);
			Pick("Pay");
			Assert.True(_me.Gold < 1000);
			Assert.Equal(1000 - _me.Gold, _them.Gold - before);
			Assert.Equal(Emissary.PauseAfterTreaty, _me.PeaceTreatyTurns(_them));
			Assert.Equal(Emissary.PauseAfterTreaty, _them.PeaceTreatyTurns(_me));
			_them.DeclareWar(_me);
			Assert.False(_them.IsAtWar(_me));
		}

		[Fact]
		public void RefusingWhoWantsWarBringsWar()
		{
			Grudge();
			_me.Gold = 1000;
			Open(emissary: true);
			Pick("Your threats");
			Assert.True(_them.IsAtWar(_me));
			Assert.Equal(1000, _me.Gold);
		}

		[Fact]
		public void TheWeakEndTheWarWithATreaty()
		{
			Friendly();
			_me.DeclareWar(_them);
			_them.Gold = 500;
			_me.Gold = 0;
			_them.SetAttitudeBonus(_me, 100);
			Open(emissary: true);
			if (Choices.Any(c => c.StartsWith("No, we have"))) Pick("No, we have");
			Pick("Sign");
			Assert.False(_me.IsAtWar(_them));
			Assert.True(_me.Gold > 0);
		}

		// ── what the player may propose ──────────────────────────────────────

		[Fact]
		public void EveryMenuFitsAndLeadsBack()
		{
			Open();
			foreach (string group in new[] { "Let us trade", "Accept our gift", "Of peace and war", "Hear our demands" })
			{
				Pick(group);
				Assert.InRange(Choices.Length, 4, 7);
				Pick("Something else");
			}
			Assert.Contains("Farewell", Choices);
		}

		[Fact]
		public void EmbassiesAreExchangedBothWays()
		{
			Friendly();
			Until(() => _me.HasEmbassy(_them) && _them.HasEmbassy(_me), "Let us trade", "Exchange embassies");
		}

		[Fact]
		public void AnAdvanceIsBoughtAndSoldForGold()
		{
			Friendly();
			IAdvance theirs = Common.Advances.First(a => !_me.HasAdvance(a));
			_them.AddAdvance(theirs, false);
			_me.Gold = 2000;
			_them.Gold = 0;
			Until(() => _them.Gold > 0, "Let us trade", "Buy an advance", theirs.Name);
			Assert.Equal(2000, _me.Gold + _them.Gold);

			IAdvance ours = Common.Advances.First(a => !_them.HasAdvance(a) && !_me.HasAdvance(a));
			_me.AddAdvance(ours, false);
			int mine = _me.Gold;
			Until(() => _them.HasAdvance(ours), "Let us trade", "Sell an advance", ours.Name);
			Assert.True(_me.Gold > mine);
			Assert.Equal(2000, _me.Gold + _them.Gold);
		}

		// They know everything, we nothing: the longest list there can be.
		[Fact]
		public void TheLongestListStaysOnTheScreen()
		{
			Friendly();
			foreach (IAdvance a in Common.Advances) _them.AddAdvance(a, false);
			_me.Gold = 9000;
			for (int i = 0; i < 200 && !Choices.Contains("Something else...") || Choices.Contains("Exchange embassies"); i++)
			{
				Open();
				Pick("Let us trade");
				Pick("Buy an advance");
			}
			Assert.True(Choices.Length > 5, string.Join(", ", Choices));
			_king.Update(0);
			int top = (int)typeof(King).GetProperty("BoxY", Any)!.GetValue(_king)!, height = (int)typeof(King).GetProperty("BoxHeight", Any)!.GetValue(_king)!;
			Assert.True(top >= 0 && top + height <= _king.Bitmap.Height, $"{top}+{height} of {_king.Bitmap.Height}, {Choices.Length} rows");
			Assert.True(Menu.Y >= top);
		}

		// The frame of 1991 is empty behind the box, a low box would let that show.
		[Fact]
		public void AShortAnswerStillFillsTheFrame()
		{
			_me.Gold = 60;
			_them.Gold = 0;
			Open();
			Pick("Accept our gift");
			Pick("Give gold");
			Assert.True(Choices.Length <= 2, string.Join(", ", Choices));
			Assert.True((int)typeof(King).GetProperty("BoxHeight", Any)!.GetValue(_king)! >= 60);
		}

		[Fact]
		public void GoldBuysGoodwill()
		{
			_me.Gold = 120;
			_them.Gold = 0;
			Open();
			Pick("Accept our gift");
			Pick("Give gold");
			Assert.DoesNotContain(Choices, c => c.StartsWith("250"));
			Pick("100");
			Assert.Equal((20, 100), (_me.Gold, _them.Gold));
			Assert.Equal(20, _them.AttitudeToward(_me));
		}

		[Fact]
		public void PaidAlliesReallyGoToWar()
		{
			Friendly();
			_them.SetDefensePact(_me, 50);   // the friendly fight only for allies
			_me.DeclareWar(_third);
			_me.Gold = 5000;
			if (!_them.IsAtWar(_third)) Until(() => _them.IsAtWar(_third), "Of peace and war", "Join our war", $"The {_third.TribeNamePlural}", "Pay");
			Assert.True(_third.IsAtWar(_them));
			Assert.True(_me.Gold < 5000);
		}

		[Fact]
		public void TheyDoNotFightATreatyPartnerForGold()
		{
			Friendly();
			_me.DeclareWar(_third);
			_them.SetPeaceTreaty(_third, 50);
			_me.Gold = 5000;
			Open();
			foreach (string step in new[] { "Of peace and war", "Join our war", $"The {_third.TribeNamePlural}" }) Pick(step);
			Assert.False(_them.IsAtWar(_third));
			Assert.Equal(5000, _me.Gold);
			Assert.DoesNotContain(Choices, c => c.StartsWith("Pay"));
		}

		[Fact]
		public void TheyMakePeaceWithAThird()
		{
			Friendly();
			_them.DeclareWar(_third);
			Until(() => !_them.IsAtWar(_third), "Of peace and war", "Make peace", $"The {_third.TribeNamePlural}");
			Assert.True(_third.HasPeaceTreaty(_them));
		}

		[Fact]
		public void ATreatyHoldsForItsTurns()
		{
			Friendly();
			Until(() => _me.HasPeaceTreaty(_them), "Of peace and war", "Sign a peace treaty", "50 turns");
			Assert.Equal((50, 50), (_me.PeaceTreatyTurns(_them), _them.PeaceTreatyTurns(_me)));
		}

		[Fact]
		public void TheirSoldiersGoHome()
		{
			Friendly();
			IUnit soldier = Unit(_them, UnitType.Militia, 13, 21), far = Unit(_them, UnitType.Militia, 20, 20);
			Until(() => soldier.X == 30, "Hear our demands", "Withdraw your troops");
			Assert.Equal((30, 20), (soldier.X, soldier.Y));
			Assert.Equal((20, 20), (far.X, far.Y));
		}

		// ── cities, yearly tribute, embargo, threats ─────────────────────────

		// Three cities each, all in sight.
		private (City theirs, City ours) Cities()
		{
			Friendly();
			City[] c = { _game.AddCity(_them, 10, 34, 20)!, _game.AddCity(_them, 11, 34, 24)!, _game.AddCity(_me, 12, 26, 20)!, _game.AddCity(_me, 13, 26, 24)! };
			foreach (City city in c) city.Size = 2;
			foreach (Player p in new[] { _me, _them })
				foreach (City city in _game.GetCities().Where(x => x.Owner == _game.PlayerNumber(p) && x.X < 20 || x.X == 30)) if (!city.HasBuilding<CivOne.Buildings.Palace>()) city.AddBuilding(new CivOne.Buildings.Palace());
			foreach (Player p in new[] { _me, _them }) p.Explore(30, 22, range: 10);
			return (c[0], c[2]);
		}

		[Fact]
		public void ACityIsBoughtWithItsGarrison()
		{
			(City city, _) = Cities();
			IUnit guard = Unit(_them, UnitType.Militia, city.X, city.Y);
			_me.Gold = 5000;
			int theirs = _them.Gold;
			Until(() => city.Owner == _game.PlayerNumber(_me), "Let us trade", "Buy, sell or swap", "Buy one", city.Name);
			Assert.Equal(_game.PlayerNumber(_me), guard.Owner);
			Assert.Equal(5000 - _me.Gold, _them.Gold - theirs);
			Assert.True(_me.Gold < 5000);
		}

		[Fact]
		public void WithoutTheGoldTheCityStays()
		{
			(City city, _) = Cities();
			_me.Gold = 5;
			for (int i = 0; i < 20; i++)
			{
				_me.SetRefused(_game.PlayerNumber(_them), 0);
				Open();
				foreach (string step in new[] { "Let us trade", "Buy, sell or swap", "Buy one", city.Name })
					if (Choices.Any(c => c.StartsWith(step))) Pick(step);
			}
			Assert.Equal((_game.PlayerNumber(_them), 5), (city.Owner, _me.Gold));
		}

		[Fact]
		public void ACityIsSoldAndAnotherSwapped()
		{
			(City theirs, City ours) = Cities();
			_them.Gold = 3000;
			int mine = _me.Gold;
			Until(() => ours.Owner == _game.PlayerNumber(_them), "Let us trade", "Buy, sell or swap", "Sell you", ours.Name);
			Assert.True(_me.Gold > mine);
			Assert.Equal(3000 - _them.Gold, _me.Gold - mine);

			City other = _me.Cities.First(c => !c.HasBuilding<CivOne.Buildings.Palace>());
			Until(() => theirs.Owner == _game.PlayerNumber(_me), "Let us trade", "Buy, sell or swap", "Swap one", theirs.Name, other.Name);
			Assert.Equal(_game.PlayerNumber(_them), other.Owner);
		}

		[Fact]
		public void TheWeakPayEveryTurn()
		{
			Friendly();
			_them.Gold = 400;
			Until(() => _them.PaysTributeTo(_me), "Hear our demands", "Pay us tribute every turn");
			Assert.Equal(25, _them.TributeAmountTo(_me));
			int gold = _them.Gold;
			_them.NewTurn();
			Assert.True(_them.Gold <= gold - 25 + 20, $"{gold} to {_them.Gold}");
		}

		[Fact]
		public void WeMayPayThemEveryTurnAndStop()
		{
			_me.Gold = 300;
			Until(() => _me.PaysTributeTo(_them), "Accept our gift", "Pay you tribute", "Pay ");
			Open();
			Pick("Accept our gift");
			Pick("End our yearly tribute");
			Assert.False(_me.PaysTributeTo(_them));
		}

		[Fact]
		public void TogetherAgainstTheStrongest()
		{
			Friendly();
			_third.SetCulture(1000000);
			for (int i = 0; i < 12; i++) _third.AddAdvance(Common.Advances.First(a => !_third.HasAdvance(a)), false);
			for (int i = 0; i < 5; i++) _game.AddCity(_third, 20 + i, 44 + 3 * i, 26)!.Size = 6;
			Assert.Equal(_third, _game.Players.Where(p => p is not null && _game.PlayerNumber(p) != 0).OrderByDescending(p => p.Score).First());
			Until(() => _them.IsAtWar(_third), "Of peace and war", "Ally against", "Yes");
			Assert.True(_me.IsAtWar(_third) && _me.HasDefensePact(_them) && _them.HasDefensePact(_me));
		}

		[Fact]
		public void TheyStopTradingWithAnother()
		{
			Friendly();
			Until(() => _them.TradeSuspended(_third), "Of peace and war", "Stop trading", $"The {_third.TribeNamePlural}");
			Assert.False(_them.IsAtWar(_third));
			Assert.True(_third.HasGrudge(_me));
		}

		[Fact]
		public void AThreatIsPaidOrAnswered()
		{
			Friendly();
			_them.Gold = 300;
			_me.Gold = 0;
			Until(() => _me.Gold > 0, "Hear our demands", "Gold, or it is war");
			Assert.Equal(300, _me.Gold + _them.Gold);
			Assert.False(_me.IsAtWar(_them));
			Assert.True(_them.AttitudeToward(_me) < 100, "they forgot it");
		}

		[Fact]
		public void TheStrongDoNotGiveIn()
		{
			Unit(_me, UnitType.Militia, 12, 20);
			for (int i = 0; i < 6; i++) Unit(_them, UnitType.Legion, 30, 20);
			_them.Gold = 300;
			Open();
			Pick("Hear our demands");
			Pick("Gold, or it is war");
			Assert.Equal(new[] { "It is war", "We spoke in haste" }, Choices);
			Pick("It is war");
			Assert.True(_me.IsAtWar(_them));
			Assert.Equal(300, _them.Gold);
		}

		// Refused once, they hear nothing more for eight turns; the others still do.
		[Fact]
		public void AfterARefusalTheyDoNotListenForEightTurns()
		{
			Unit(_me, UnitType.Militia, 12, 20);
			for (int i = 0; i < 6; i++) Unit(_them, UnitType.Legion, 30, 20);
			_them.Gold = 300;
			Open();
			Assert.Contains(Choices, c => c.StartsWith("Let us trade"));
			Pick("Hear our demands");
			Pick("Gold, or it is war");
			Pick("We spoke in haste");
			for (int turn = 0; turn < King.RefusalPause; turn++)
			{
				Open();
				Assert.Equal(new[] { "This means WAR!", "Farewell" }, Choices);
				Assert.Contains(turn == 7 ? "next turn" : $"in {8 - turn} turns", Speech);
				_me.NewTurn();
			}
			Open();
			Assert.Contains(Choices, c => c.StartsWith("Let us trade"));
			Assert.Equal(0, _me.RefusedTurns(_third));
		}

		// Every request is rolled in the same place: a plain no counts too, a yes does not.
		[Fact]
		public void OnlyARefusalMakesThemWait()
		{
			bool no = false, yes = false;
			for (int i = 0; i < 200 && !(no && yes); i++)
			{
				_me.SetRefused(_game.PlayerNumber(_them), 0);
				Open();
				bool agreed = (bool)typeof(King).GetMethod("AIAccepts", Any)!.Invoke(_king, new object[] { 50 })!;
				Assert.Equal(agreed ? 0 : King.RefusalPause, _me.RefusedTurns(_them));
				if (agreed) yes = true; else no = true;
			}
			Assert.True(no && yes);
		}

		[Fact]
		public void TheirOwnEmissaryIsHeardDuringThePause()
		{
			_me.SetRefused(_game.PlayerNumber(_them), 5);
			Open(emissary: true);
			Assert.DoesNotContain("You have had our answer", Speech);
		}

		// The Senate signs any peace: under Democracy always, and since Dec 2026 in a Republic.
		[Theory]
		[InlineData("Republic", true)]
		[InlineData("Democracy", true)]
		[InlineData("Monarchy", false)]
		public void TheSenateSignsPeace(string government, bool forced)
		{
			_me.Government = Reflect.GetGovernments().First(g => g.GetType().Name == government);
			_me.MeetAtWar(_them);
			Open();
			typeof(King).GetMethod("OfferPeace", Any)!.Invoke(_king, new object[] { false });
			Assert.Contains(Choices, c => c.StartsWith("Sign"));
			Assert.Equal(forced, !Choices.Any(c => c.StartsWith("Reject")));
		}

		// ── treaties bind the player ─────────────────────────────────────────

		[Fact]
		public void AnAttackOnATreatyPartnerAsksFirst()
		{
			IUnit mine = Unit(_me, UnitType.Legion, 20, 20), theirs = Unit(_them, UnitType.Militia, 21, 20);
			typeof(Game).GetField("_currentPlayer", Any)!.SetValue(_game, _game.PlayerNumber(_me));
			_me.SetPeaceTreaty(_them, 32);
			_them.SetPeaceTreaty(_me, 32);
			Sim.ClearTasks();
			mine.MovesLeft = 1;
			mine.MoveTo(1, 0);
			for (int i = 0; i < 50 && !Common.HasScreenType<BreakTreaty>(); i++) GameTask.Update();
			Assert.False(_me.IsAtWar(_them));
			Common.Screens.OfType<BreakTreaty>().Single().Update(0);
			Pick("Break the treaty");
			Assert.True(_me.IsAtWar(_them));
			Assert.False(_them.HasPeaceTreaty(_me));
			Assert.True(_them.HasGrudge(_me));
			Assert.True(_game.GetUnits().Any(u => ReferenceEquals(u, theirs)));
		}

		[Fact]
		public void DeclaringWarAtTheTableEndsTheTreaty()
		{
			_me.SetPeaceTreaty(_them, 32);
			_them.SetPeaceTreaty(_me, 32);
			Open();
			Pick("This means WAR");
			Assert.True(_me.IsAtWar(_them));
			Assert.False(_me.HasPeaceTreaty(_them));
		}
	}
}
