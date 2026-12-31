// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

namespace CivOne.Concepts
{
	// The rules are Emissary.cs, Screens/King.cs and King.Audience.cs (the talks), Player.DeclareWar (pacts) and
	// Player.EstablishTribute.
	internal class Diplomacy : BaseConcept
	{
		private static readonly string[] _page1 =
		{
			"Peoples who meet are at WAR until",
			"they sign a TREATY. When their units",
			"stand side by side, an EMISSARY may",
			"ask to speak with you, again after",
			"16 turns, or 32 after a treaty.",
			"",
			"They may trade knowledge, or demand",
			"gold or an advance, and end with a",
			"treaty or with war. Some threats are",
			"empty, some are not.",
			"",
			"Talk through a DIPLOMAT, or with an",
			"EMBASSY by TALK in the Intelligence",
			"report (F3). If they turn you down,",
			"ask again 8 turns later.",
			"",
			"A treaty binds both. Attack, and you",
			"are asked first; they remember it.",
		};

		private static readonly string[] _page2 =
		{
			"TRADE: knowledge, maps, embassies;",
			"buy, sell or swap a CITY.",
			"GIFTS buy goodwill: 5 gold a turn.",
			"",
			"PEACE AND WAR: treaties of 20 to 100",
			"turns; a DEFENSE PACT; join our war;",
			"ally against the strongest; peace or",
			"no TRADE with another for 30 turns.",
			"",
			"DEMANDS: tribute, once or every turn;",
			"withdraw troops; give gold, a city or",
			"an advance, OR IT IS WAR. The weak",
			"may yield, and remember it.",
			"",
			"Leaders weigh their temper, your",
			"goodwill and both armies. TRIBUTE",
			"every turn keeps the peace as long",
			"as it is paid.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public Diplomacy()
		{
			Name = "Diplomacy";
		}
	}
}
