// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Tiles;

namespace CivOne.Units
{
	// What one battle was decided by, for the COMBAT ANALYSIS window. BaseUnit writes it down
	// while it works the battle out, so the window cannot differ from what was rolled.
	internal class BattleReport
	{
		internal class Side
		{
			internal readonly string Name;
			internal readonly int Value;       // attack or defence, as on the unit's page
			internal readonly Bytemap Picture; // taken now: the unit may be gone when it is shown
			internal readonly List<(string Text, int Percent)> Bonuses = new();
			internal int Strength;

			internal Side(IUnit unit, int value)
			{
				Name = (unit as ICivilopedia)?.Name ?? unit.Type.ToString();
				Value = value;
				Picture = unit.ToBitmap();
			}

			// The bonuses multiply, so each is measured against what was there before it.
			internal void Add(string text, int before, int after, bool always = false)
			{
				if (before == after && !always) return;
				Bonuses.Add((text, before == 0 ? 0 : (int)Math.Round(100.0 * (after - before) / before)));
			}
		}

		internal readonly Side Attacker, Defender;
		internal readonly ITile Tile;
		internal readonly List<(int Attack, int Defence)> Rolls = new();
		internal bool AttackerWins, AttackerEscapes, Promoted;

		internal BattleReport(IUnit attacker, IUnit defender)
		{
			Attacker = new Side(attacker, attacker.Attack);
			Defender = new Side(defender, defender.Defense);
			Tile = defender.Tile;
		}

		// Only for the player's own battles, and only when asked for.
		internal static BattleReport? For(IUnit attacker, IUnit defender)
		{
			if (!Settings.Instance.CombatAnalysis || Settings.Instance.Autopilot || Game.Instance?.HumanPlayer is not Player human) return null;
			return human == attacker.Owner || human == defender.Owner ? new BattleReport(attacker, defender) : null;
		}

		// The attacker needs the higher number; barbarians in a city need a second one, where a tie will do.
		internal static double Chance(int attack, int defence, bool twice)
		{
			double a = Math.Max(1, attack), d = Math.Max(1, defence), first = 0, second = 0;
			for (int i = 0; i < a; i++)
			{
				first += Math.Min(i, d);
				second += Math.Min(i + 1, d);
			}
			return first / (a * d) * (twice ? second / (a * d) : 1);
		}

		internal bool Twice;
		internal double AttackerChance => Chance(Attacker.Strength, Defender.Strength, Twice);
	}
}
