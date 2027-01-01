// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Globalization;
using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Original;
using CivOne.Tiles;
using CivOne.Units;

namespace CivOne.Screens.Dialogs
{
	// The two sides of a battle with everything that counted, after the window of the same name
	// in Colonization, and the two numbers that were rolled. Any key or click closes it, and
	// the explosion follows.
	internal class CombatAnalysis : BaseDialog
	{
		private const int Column = 126, Margin = 8, Row = 10, IconRow = 18, GaugeW = 36;
		private const int W = 2 * Column + 3 * Margin + GaugeW;

		private static bool IsTerrain(BattleReport r, string text) => text == r.Tile.Name;
		private static int RowHeight(BattleReport r, string text) => IsTerrain(r, text) ? IconRow : Row;
		private static int BonusHeight(BattleReport r) =>
			new[] { r.Attacker, r.Defender }.Max(s => s.Bonuses.Sum(b => RowHeight(r, b.Text)));

		private static int H(BattleReport r) => 26 + IconRow + 2 + BonusHeight(r) + 4 + Row + 6 + r.Rolls.Count * Row + 4 + Row * (r.Promoted ? 3 : 2) + 12;

		// The rules count in eighths, so the values and their strengths are read on one scale.
		private static string Plain(int eighths) => (eighths / 8.0).ToString("0.0", CultureInfo.InvariantCulture);

		// A name leaves room for the number at the end of its column: "Helicopter", if the whole does not fit.
		internal static string Fit(string name)
		{
			int room = Column - 20 - 4 - Resources.GetTextSize(0, "99").Width;
			while (name.Contains(' ') && Resources.GetTextSize(0, name).Width > room) name = name.Substring(name.IndexOf(' ') + 1);
			return name;
		}

		private static int Centre(int canvas, int size) => Math.Max(1, (canvas - size) / 2);

		public CombatAnalysis(BattleReport report)
			: base(Centre(RuntimeHandler.Runtime.CanvasWidth, W), Centre(RuntimeHandler.Runtime.CanvasHeight, H(report)), W, H(report))
		{
			const byte ink = CassetteTheme.WHITE, dim = CassetteTheme.INK_LOW, good = CassetteTheme.OK, bad = CassetteTheme.ALERT;
			int middle = W / 2;
			byte white = OriginalTheme.Active ? OriginalPalette.Slot(15) : CassetteTheme.WHITE, frame = OriginalTheme.Active ? OriginalPalette.Slot(5) : CassetteTheme.INK_LOW;
			int most = Math.Max(1, Math.Max(report.Attacker.Strength, report.Defender.Strength));
			DialogBox.DrawText("COMBAT ANALYSIS", 0, ink, middle, 5, TextAlign.Center);

			int top = 26, bonusTop = top + IconRow + 2, sumTop = bonusTop + BonusHeight(report) + 4, rollTop = sumTop + Row + 6;
			void DrawSide(BattleReport.Side side, int x, string role, Func<(int Attack, int Defence), (int Own, int Other)> roll)
			{
				int right = x + Column;
				bool won = side == report.Attacker == report.AttackerWins;
				DialogBox.FillRectangle(x - 2, top - 1, Column + 4, IconRow, won ? good : bad);
				DialogBox.DrawText(role, 0, ink, x, 16);
				DialogBox.AddLayer(side.Picture, x, top);
				DialogBox.DrawText(Fit(side.Name), 0, white, x + 20, top + 5);
				DialogBox.DrawText($"{side.Value}", 0, white, right, top + 5, TextAlign.Right);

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
				DialogBox.DrawText("Strength", 0, ink, x, sumTop + 1);
				DialogBox.DrawText(Plain(side.Strength), 0, ink, right, sumTop + 1, TextAlign.Right);

				y = rollTop;
				foreach ((int own, int other) in report.Rolls.Select(roll))
				{
					// A tie goes to the defender, except in the barbarians' second round.
					bool attacker = side == report.Attacker, second = y > rollTop;
					bool higher = own > other || (own == other && attacker == second);
					DialogBox.DrawText(report.Rolls.Count > 1 ? $"Rolled ({(second ? 2 : 1)})" : "Rolled", 0, ink, x, y);
					if (higher) DialogBox.DrawText("wins", 0, good, right - 32, y, TextAlign.Right);
					DialogBox.DrawText(Plain(own), 0, higher ? good : bad, right, y, TextAlign.Right);
					// One column a side, or a narrow one for each of the two rolls, in the gap:
					// as high as the strength, filled up to the roll.
					int number = (y - rollTop) / Row, wide = 14 / report.Rolls.Count;
					int foot = rollTop + report.Rolls.Count * Row - 2, space = foot - 16;
					int cx = (attacker ? Margin + Column + 6 : 2 * Margin + Column + 14) + number * wide;
					int full = Math.Max(3, side.Strength * space / most), filled = Math.Min(full - 2, own * space / most);
					DialogBox.DrawRectangle(cx, foot - full, wide, full, frame);
					if (filled > 0) DialogBox.FillRectangle(cx + 1, foot - 1 - filled, wide - 2, filled, higher ? good : bad);
					y += Row;
				}
			}
			DrawSide(report.Attacker, Margin, "Attacker", r => (r.Attack, r.Defence));
			DrawSide(report.Defender, W - Margin - Column, "Defender", r => (r.Defence, r.Attack));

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
			if (report.AttackerEscapes) DialogBox.DrawText($"Not shot down: the {report.Attacker.Name} flies home", 0, ink, middle, line, TextAlign.Center);
			else if (report.Promoted) DialogBox.DrawText($"Now a veteran: {winner.Name}", 0, ink, middle, line, TextAlign.Center);
			DialogBox.DrawText("Press any key", 0, ink, middle, H(report) - 9, TextAlign.Center);
		}
	}
}
