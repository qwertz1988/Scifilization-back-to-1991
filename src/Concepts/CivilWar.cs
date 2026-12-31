// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

namespace CivOne.Concepts
{
	// The rule is Game.CivilWar, called when a city changes hands in BaseUnit.
	internal class CivilWar : BaseConcept
	{
		private static readonly string[] _page1 =
		{
			"When an enemy takes the CAPITAL of a",
			"large empire, the empire breaks in",
			"two.",
			"",
			"The half of its cities farthest from",
			"the capital becomes a new nation,",
			"with its own leader and colour. It",
			"takes the garrisons, half the gold",
			"and everything the empire knew, and",
			"is at war with it.",
			"",
			"This can happen to you as well as to",
			"your rivals.",
		};

		private static readonly string[] _page2 =
		{
			$"The empire must hold {Game.CivilWarCities} cities or",
			"more besides the lost capital.",
			"There are never more than 15 nations",
			"at once.",
			"",
			"Guard your capital, or strike at",
			"theirs. Half an empire is easier to",
			"fight, and the new nation may be",
			"glad of a treaty.",
			"",
			"A nation that is destroyed is gone",
			"for good. Nobody takes its place.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public CivilWar()
		{
			Name = "Civil War";
		}
	}
}
