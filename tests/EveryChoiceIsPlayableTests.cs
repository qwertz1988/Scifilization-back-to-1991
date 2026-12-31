// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Whatever is chosen for a new game, it can be played: nothing on offer needs something that
// was left out, and no unit goes out of date before there is a better one.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Tests
{
	public class EveryChoiceIsPlayableTests : IDisposable
	{
		public EveryChoiceIsPlayableTests() => Sim.EnsureRuntime();

		public void Dispose()
		{
			Settings s = Settings.Instance;
			(s.Aliens, s.NewAdvances, s.Victories, s.Choices, s.Autopilot) = (true, true, Victories.All, Choices.Default, false);
		}

		private static Game AGame(bool aliens, bool everything, Choices choices, Victories ways = Victories.All)
		{
			Settings s = Settings.Instance;
			(s.Aliens, s.NewAdvances, s.Victories, s.Choices) = (aliens, everything, ways, choices);
			Sim.NewGame(width: 80, height: 50);
			return Game.Instance;
		}

		private static string Name(object of) => of.GetType().Name;

		// Comes with the visitors or a power of the story, or asks for a rival overseas or five
		// libraries, or is retired (Player.WonderAvailable).
		private static bool Story(IProduction x) => x is Gozira or Leviathan or HengeGuardian or Harvester or IOlvirBuilding
			or IDomeComponent or TheReprocessor or TheVessel or InterstellarProbe or ZhengHeVoyage
			|| !Game.OriginalTree && x is GreatLibrary
			|| (x as IUnit)?.RequiredTech is BasePostContactAdvance || (x as IBuilding)?.RequiredTech is BasePostContactAdvance
			|| (x as IWonder)?.RequiredTech is BasePostContactAdvance;

		// All that has to be known before it: the simplest first, as a player would learn them.
		private static HashSet<byte> Before(IAdvance advance) => advance.RequiredTechs.SelectMany(a => Before(a).Append(a.Id)).ToHashSet();

		[Theory]
		[InlineData(true, true)]
		[InlineData(true, false)]
		[InlineData(false, true)]
		[InlineData(false, false)]
		public void NothingOnOfferIsOutOfReach(bool aliens, bool everything)
		{
			foreach (Choices choices in new[] { Choices.All, Choices.None })
			{
				Game g = AGame(aliens, everything, choices);
				Player p = g.HumanPlayer;
				for (int y = 22; y <= 28; y++)
				for (int x = 37; x <= 43; x++) Map.Instance.ChangeTileType(x, y, x > 40 ? Terrain.Ocean : x == 39 ? Terrain.River : Terrain.Grassland1);
				Map.Instance.RecalculateContinentsIfDirty();
				// Not the capital: that has a Palace and wants no Courthouse.
				g.AddCity(p, 1, 38, 45);
				City city = g.AddCity(p, 0, 40, 25)!;
				city.Size = 10;

				var offered = new HashSet<string>();
				void Look()
				{
					for (int more = -1; more != offered.Count;)
					{
						more = offered.Count;
						foreach (IProduction x in city.AvailableProduction.ToArray())
						{
							offered.Add(Name(x));
							if (x is IBuilding b && x is not (Buildings.ISpaceShip or Palace or PowerPlant or HydroPlant or NuclearPlant) && !city.HasBuilding(b.GetType())) city.AddBuilding(b);
							if (x is ManhattanProject or ApolloProgram or FusionCore) city.AddWonder((IWonder)x);
						}
					}
				}

				// Every advance, in an order in which a player could learn them, and what can be
				// built on the way. Each building stands as soon as it can.
				var stale = new List<string>();
				Look();
				for (int i = 0; i < 300; i++)
				{
					IAdvance? next = p.AvailableResearch.Where(a => a is not FutureTech).OrderBy(a => Before(a).Count).ThenBy(a => a.Id).FirstOrDefault();
					if (next is null) break;
					IUnit[] before = Reflect.GetUnits().Where(p.ProductionAvailable).ToArray();
					p.AddAdvance(next, false);
					Look();
					foreach (IUnit old in before.Where(u => !p.ProductionAvailable(u)))
						if (!city.AvailableProduction.OfType<IUnit>().Any(u => u.Class == old.Class && (u.Attack >= old.Attack || u.Role == old.Role) && (u.Defense >= old.Defense || old.Attack > old.Defense))) stale.Add($"{Name(old)} by {Name(next)}");
				}
				string[] unknown = Common.Advances.Where(a => a is not (FutureTech or BasePostContactAdvance) && Game.Allows(a) && !p.HasAdvance(a)).Select(Name).ToArray();
				string[] never = Reflect.GetProduction().Where(x => Game.Allows(x, p.Civilization) && !offered.Contains(Name(x)) && !Story(x) && !(aliens && x is Buildings.ISpaceShip)).Select(Name).OrderBy(n => n).ToArray();
				string found = $"{(unknown.Length > 0 ? "unknown: " + string.Join(",", unknown) : "")}{(stale.Count > 0 ? " stale: " + string.Join(",", stale) : "")} never: {string.Join(",", never)}";
				Assert.True(found == " never: ", $"{choices}: {found}");
			}
		}
	}
}
