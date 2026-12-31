// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using CivOne.Enums;

namespace CivOne.Leaders
{
	// Leads the Russians in the graphics of 1991, which have his portrait and not Trotsky's.
	public class Stalin : BaseLeader
	{
		protected override Leader Leader => Leader.Stalin;

		public Stalin() : base("Stalin")
		{
			Aggression  = AggressionLevel.Aggressive;
			Militarism  = MilitarismLevel.Militaristic;
			Development = DevelopmentLevel.Normal;
		}
	}
}
