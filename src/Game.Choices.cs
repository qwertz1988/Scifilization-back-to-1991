// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne
{
	public partial class Game
	{
		internal Choices Choices = Choices.Default;

		// Before the first game there is nothing to leave out.
		internal static bool Has(Choices choice) => ((Started ? Instance.Choices : Choices.Default) & choice) != 0;

		// A game of 1991 builds what 1991 had. The visitors' story brings its own buildings along, and
		// the visitors themselves, the Barbarians included, are not bound by the choice.
		internal static bool Allows(IProduction production, ICivilization? builder = null) =>
			!OriginalTree && !(Started && !Instance.Aliens && NeedsVisitors(production)) || OriginalTree && IsOf1991(production)
			|| builder is not null and not Civilizations.Barbarian && !BaseCivilization.IsNation(builder.Id)   // raiders hold cities, and lose them with what is on order
			|| Instance.Aliens && (production is Observatory or MissionControl or Starlab or IDomeComponent);

		// What only those who met the visitors can learn or build. A game without them leaves it out.
		private static bool NeedsVisitors(IProduction production) => production is IDomeComponent || production switch
		{
			IUnit unit => unit.RequiredTech,
			IBuilding building => building.RequiredTech,
			IWonder wonder => wonder.RequiredTech,
			_ => null
		} is BasePostContactAdvance;

		// Without the visitors the race to space is that of 1991: Apollo and the parts are enough, the
		// first ship to land wins, and it is lost when its capital falls. Their fuel is not needed.
		internal bool SpaceRaceOf1991 => !Aliens;
		internal bool ShipsHaveFuel(int player) => SpaceRaceOf1991 || Progress(player).HasExoticFuel;

		internal static bool IsOf1991(IProduction production) => production switch
		{
			IUnit unit => unit.Type <= UnitType.Caravan,
			IBuilding building => (Building)building.Id <= Building.SSModule,
			IWonder wonder => wonder is Pyramids or HangingGardens or Colossus or Lighthouse or GreatLibrary or Oracle or GreatWall
				or MagellansExpedition or MichelangelosChapel or CopernicusObservatory or ShakespearesTheatre or DarwinsVoyage
				or IsaacNewtonsCollege or JSBachsCathedral or HooverDam or WomensSuffrage or ManhattanProject or UnitedNations
				or ApolloProgram or CureForCancer or HumanGenomeProject,   // that was the SETI Program
			_ => true
		};

		// The fourteen of 1991 have the first numbers and those the fork brought back.
		internal static bool IsNationOf1991(ICivilization civ) => (Civilization)civ.Id is Civilization.Romans or Civilization.Babylonians
			or Civilization.Germans or Civilization.Egyptians or Civilization.Americans or Civilization.Greeks or Civilization.Indians
			or Civilization.Russians or Civilization.Zulus or Civilization.French or Civilization.Aztecs or Civilization.Chinese
			or Civilization.English or Civilization.Mongols;

		internal bool MayJoin(ICivilization civ) => BaseCivilization.IsNation(civ.Id) && ((Choices & Choices.AllNations) != 0 || IsNationOf1991(civ));
	}
}
