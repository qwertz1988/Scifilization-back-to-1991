// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Tiles;
using CivOne.Units;

namespace CivOne.Screens.Dialogs
{
	// The two sides of a battle with everything that counted, after the window of the same name
	// in Colonization, and the two numbers that were rolled. Any key or click closes it, and
	// the explosion follows.
	internal class CombatAnalysis : BaseDialog
	{
		private const int Column = 126, Margin = 6, Row = 10, IconRow = 18;
		private const int W = 2 * Column + 3 * Margin;

		private static bool IsTerrain(BattleReport r, string text) => text == r.Tile.Name;
		private static int RowHeight(BattleReport r, string text) => IsTerrain(r, text) ? IconRow : Row;
		private static int BonusHeight(BattleReport r) =>
			new[] { r.Attacker, r.Defender }.Max(s => s.Bonuses.Sum(b => RowHeight(r, b.Text)));

		private static int H(BattleReport r) => 26 + IconRow + 2 + BonusHeight(r) + 4 + Row + 6 + r.Rolls.Count * Row + 4 + Row * (r.Promoted ? 3 : 2) + 12;

		private static int Centre(int canvas, int size) => Math.Max(1, (canvas - size) / 2);

		public CombatAnalysis(BattleReport report)
			: base(Centre(RuntimeHandler.Runtime.CanvasWidth, W), Centre(RuntimeHandler.Runtime.CanvasHeight, H(report)), W, H(report))
		{
			const byte ink = CassetteTheme.WHITE, dim = CassetteTheme.INK_LOW, good = CassetteTheme.OK, bad = CassetteTheme.ALERT;
			int middle = W / 2;
			DialogBox.DrawText("COMBAT ANALYSIS", 0, ink, middle, 5, TextAlign.Center);

			int top = 26, bonusTop = top + IconRow + 2, sumTop = bonusTop + BonusHeight(report) + 4, rollTop = sumTop + Row + 6;
			void DrawSide(BattleReport.Side side, int x, string role, Func<(int Attack, int Defence), (int Own, int Other)> roll)
			{
				int right = x + Column;
				DialogBox.DrawText(role, 0, ink, x, 16);
				DialogBox.AddLayer(side.Picture, x, top);
				DialogBox.DrawText(side.Name, 0, ink, x + 20, top + 5);
				DialogBox.DrawText($"{side.Value}", 0, ink, right, top + 5, TextAlign.Right);

				int y = bonusTop;
				foreach ((string text, int percent) in side.Bonuses)
				{
					int high = RowHeight(report, text), offset = (high - Row) / 2 + 1;
					if (IsTerrain(report, text)) DialogBox.AddLayer(report.Tile.ToBitmap(TileSettings.Bare), x, y, dispose: true);
					DialogBox.DrawText(text, 0, ink, IsTerrain(report, text) ? x + 20 : x, y + offset);
					DialogBox.DrawText($"{(percent < 0 ? "" : "+")}{percent}%", 0, percent < 0 ? bad : percent > 0 ? good : dim, right, y + offset, TextAlign.Right);
					y += high;
				}

				DialogBox.FillRectangle(x, sumTop - 2, Column, 1, CassetteTheme.BORDER);
				DialogBox.DrawText("Strength (x8)", 0, ink, x, sumTop + 1);
				DialogBox.DrawText($"{side.Strength}", 0, ink, right, sumTop + 1, TextAlign.Right);

				y = rollTop;
				foreach ((int own, int other) in report.Rolls.Select(roll))
				{
					// A tie goes to the defender, except in the barbarians' second round.
					bool attacker = side == report.Attacker, second = y > rollTop;
					bool higher = own > other || (own == other && attacker == second);
					DialogBox.DrawText(report.Rolls.Count > 1 ? $"Rolled ({(second ? 2 : 1)})" : "Rolled", 0, ink, x, y);
					if (higher) DialogBox.DrawText("wins", 0, good, right - 28, y, TextAlign.Right);
					DialogBox.DrawText($"{own}", 0, higher ? good : bad, right, y, TextAlign.Right);
					y += Row;
				}
			}
			DrawSide(report.Attacker, Margin, "Attacker", r => (r.Attack, r.Defence));
			DrawSide(report.Defender, 2 * Margin + Column, "Defender", r => (r.Defence, r.Attack));

			int line = rollTop + report.Rolls.Count * Row + 4;
			DialogBox.FillRectangle(Margin, line - 3, W - 2 * Margin, 1, CassetteTheme.BORDER);
			double chance = report.AttackerChance * 100;
			string Percent(double p) => p > 0 && p < 1 ? "under 1%" : p < 100 && p > 99 ? "over 99%" : $"{Math.Round(p)}%";
			DialogBox.DrawText($"Chance before the battle: {Percent(chance)} to {Percent(100 - chance)}", 0, ink, middle, line, TextAlign.Center);
			line += Row;
			BattleReport.Side winner = report.AttackerWins ? report.Attacker : report.Defender;
			bool tie = report.Rolls.Last() is var last && last.Attack == last.Defence;
			DialogBox.DrawText(tie ? $"A tie. Winner: {winner.Name}" : $"Winner: {winner.Name}", 0, good, middle, line, TextAlign.Center);
			line += Row;
			if (report.Promoted) DialogBox.DrawText($"Now a veteran: {winner.Name}", 0, ink, middle, line, TextAlign.Center);
			DialogBox.DrawText("Press any key", 0, ink, middle, H(report) - 9, TextAlign.Center);
		}
	}
}
