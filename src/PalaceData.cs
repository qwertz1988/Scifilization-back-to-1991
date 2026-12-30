// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.
//
// Taken from CivOneX by ChrisWi and shortened for Scifilization's original-graphics fork.

using System;
using System.Linq;

namespace CivOne
{
	// The human player's palace of the 1991 game: seven sections side by side and three gardens.
	internal class PalaceData
	{
		internal const int Sections = 7, Gardens = 3, Styles = 3, TopLevel = 4, TopGarden = 3;

		// The original asks at most this often. There are 28 + 9 = 37 steps.
		internal const int MaxUpgrades = 37;

		private readonly int[] _levels = new int[Sections], _styles = new int[Sections], _gardens = new int[Gardens];

		// How often an upgrade was earned; it sets the score for the next one.
		internal int Earned { get; private set; }

		internal int Level(int section) => _levels[section];
		internal int Style(int section) => _styles[section];   // 0 medieval, 1 classical, 2 islamic
		internal int Garden(int garden) => _gardens[garden];

		internal bool HasSection => _levels.Any(l => l > 0);
		internal bool Complete => _levels.All(l => l == TopLevel) && _gardens.All(g => g == TopGarden);

		// One more section or garden for each step, and each step dearer than the one before.
		internal static int ScoreFor(int upgrade, int difficulty) => upgrade * (upgrade + 1) / 2 * (7 - difficulty) / 2 + 1;

		// True when the player may build now.
		internal bool Earn(int score, int difficulty)
		{
			if (Earned >= MaxUpgrades || Complete || score < ScoreFor(Earned + 1, difficulty)) return false;
			Earned++;
			return true;
		}

		internal void Build(int section, int style)
		{
			_levels[section] = Math.Min(_levels[section] + 1, TopLevel);
			_styles[section] = style;
		}

		internal void Plant(int garden) => _gardens[garden] = Math.Min(_gardens[garden] + 1, TopGarden);

		internal int[] Save() => new[] { Earned }.Concat(_levels).Concat(_styles).Concat(_gardens).ToArray();

		// A save without a palace, or with a damaged one, starts a new one.
		internal static PalaceData Load(int[]? saved)
		{
			var palace = new PalaceData();
			if (saved is null || saved.Length != 1 + 2 * Sections + Gardens) return palace;
			int Within(int value, int top) => Math.Max(0, Math.Min(top, value));
			palace.Earned = Within(saved[0], MaxUpgrades);
			for (int i = 0; i < Sections; i++)
			{
				palace._levels[i] = Within(saved[1 + i], TopLevel);
				palace._styles[i] = Within(saved[1 + Sections + i], Styles - 1);
			}
			for (int i = 0; i < Gardens; i++) palace._gardens[i] = Within(saved[1 + 2 * Sections + i], TopGarden);
			return palace;
		}
	}
}
