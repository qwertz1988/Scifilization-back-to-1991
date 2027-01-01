// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;

namespace CivOne.Enums
{
	// The ways to win that a new game may leave out. Conquest is always one, and the endings
	// of the aliens' story come with the aliens.
	[Flags]
	internal enum Victories
	{
		None = 0,
		Dome = 1,
		Economy = 2,
		Culture = 4,
		Diaspora = 8,
		// 16 was the highest score in 2100, until Jan 2027: no game ends at a date of its own.
		All = Dome | Economy | Culture | Diaspora
	}
}
