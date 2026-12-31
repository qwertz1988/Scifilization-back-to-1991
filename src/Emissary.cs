// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Enums;
using CivOne.Civilizations;
using CivOne.Tasks;
using CivOne.Tiles;
using CivOne.Units;

namespace CivOne
{
	// The emissaries of 1991: when units of two civilizations stand side by side, the rival asks
	// for an audience. The player may refuse; either way the same rival waits 16 turns, or 32
	// after a treaty.
	internal static class Emissary
	{
		internal const int Pause = 16, PauseAfterTreaty = 32;

		// Whether this rival may ask the human for an audience now.
		internal static bool MayCome(Player them)
		{
			Player? human = Game.Instance.HumanPlayer;
			return !Settings.Instance.Autopilot && human is not null && them is not null && them != human
				&& Game.Instance.PlayerNumber(them) != 0 && !them.IsDestroyed() && !human.IsDestroyed()
				&& them.Civilization is not Olvir && !Game.IsOutsider(them)
				&& them.Government is not Governments.Anarchy
				&& !them.IsImplacableToward(human)
				&& !Game.Instance.IsNuclearPariah(them) && !Game.Instance.IsNuclearPariah(human)
				&& !human.HasTalkPause(them);
		}

		internal static void Send(Player them, List<AIDemand>? demands = null)
		{
			if (!MayCome(them)) return;
			Game.Instance.HumanPlayer.SetTalkPause(them, Pause);
			GameTask.Enqueue(Show.Emissary(them, demands));
		}

		// As in 1991 there is war until a treaty is signed. It begins when two peoples meet, not on
		// the first turn: before that it could change nothing but what the computer builds. The
		// player gets an emissary; the others settle it among themselves, and a warlike leader who
		// is clearly the stronger may prefer not to.
		internal static void FirstContact(Player a, Player b)
		{
			bool Ordinary(Player p) => p is not null && Civilizations.BaseCivilization.IsNation(p.Civilization.Id);
			if (a == b || !Ordinary(a) || !Ordinary(b) || a.HasMet(b)) return;
			byte first = Game.Instance.PlayerNumber(a), second = Game.Instance.PlayerNumber(b);
			a.SetMet(second);
			b.SetMet(first);
			if (a.IsAtWar(b) || a.HasPeaceTreaty(b) || b.HasPeaceTreaty(a) || a.HasDefensePact(b)) return;
			a.MeetAtWar(b);

			Player human = Game.Instance.HumanPlayer;
			if (!Settings.Instance.Autopilot && (a == human || b == human))
			{
				Send(a == human ? b : a);
				return;
			}
			int A = AI.Instance(a).MilitaryScore(a), B = AI.Instance(a).MilitaryScore(b);
			Player strong = A >= B ? a : b;
			if (strong.Civilization.Leader.Aggression == AggressionLevel.Aggressive
				&& Math.Max(A, B) * 2 > Math.Min(A, B) * 3 && Common.Random.Next(100) < 50) return;
			a.MakePeace(b);
			a.SetPeaceTreaty(b, Pause);
			b.SetPeaceTreaty(a, Pause);
		}

		// After every step of every unit.
		internal static void UnitMoved(IUnit unit)
		{
			if (!Game.Started) return;
			if (Game.Instance.WarUntilTreaty && unit.Owner != 0)
				foreach (byte other in unit.Tile.GetBorderTiles()
					.SelectMany(t => t.Units.Select(u => u.Owner).Concat(t.City is null ? new byte[0] : new[] { t.City.Owner })).Distinct().ToArray())
					FirstContact(Game.Instance.GetPlayer(unit.Owner), Game.Instance.GetPlayer(other));
			if (Settings.Instance.Autopilot) return;
			Player mover = Game.Instance.GetPlayer(unit.Owner), human = Game.Instance.HumanPlayer;
			if (mover is null || human is null || (mover != human && !MayCome(mover))) return;

			byte me = Game.Instance.PlayerNumber(human);
			foreach (ITile tile in unit.Tile.GetBorderTiles())
			{
				IUnit? other = tile.Units.FirstOrDefault(u => u.Owner != unit.Owner && (mover == human || u.Owner == me));
				if (other is null) continue;
				Send(mover == human ? Game.Instance.GetPlayer(other.Owner) : mover);
				if (mover != human) return;
			}
		}
	}
}
