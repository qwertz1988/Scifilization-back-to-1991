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
	// Leads the Chinese in the graphics of 1991, which have his portrait and not Deng's.
	public class Mao : BaseLeader
	{
		protected override Leader Leader => Leader.Mao;

		public Mao() : base("Mao Tse Tung")
		{
			Aggression  = AggressionLevel.Normal;
			Militarism  = MilitarismLevel.Civilized;
			Development = DevelopmentLevel.Normal;
		}
	}
}
