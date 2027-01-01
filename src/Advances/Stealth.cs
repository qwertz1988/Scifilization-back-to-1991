// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using CivOne.Enums;

namespace CivOne.Advances
{
	internal class Stealth : BaseAdvance
	{
		private static readonly string[] _page1 =
		{
			"STEALTH is the art of building an",
			"aircraft that radar does not see.",
			"",
			"Flat, slanted faces throw the",
			"radar beam aside, and a dark skin",
			"swallows what is left of it.",
			"",
			"Allows the STEALTH BOMBER.",
		};

		private static readonly string[] _page2 =
		{
			"An aircraft of this shape does not",
			"want to fly. Only computers that",
			"correct it many times a second",
			"keep it in the air.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		// The picture's place is Superconductor's; the sheets of 1991 have none for it.
		public Stealth() : base(5, 2, 2, Advance.SuperConductor, Advance.Robotics)
		{
			Name = "Stealth";
			Type = Advance.Stealth;
		}
	}
}
