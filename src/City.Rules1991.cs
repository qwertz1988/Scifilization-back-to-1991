// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// How a city worked in 1991. In force in a game with only the units, technologies, buildings
// and wonders of 1991 (Game.OriginalTree); any other game keeps Scifilization's rules.
// Rules and numbers as in OpenCiv1 (CityWorker, Actions), read there and written anew.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Governments;
using CivOne.Tasks;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;
using Communism = CivOne.Governments.Communism;
using Democracy = CivOne.Governments.Democracy;
using Monarchy = CivOne.Governments.Monarchy;
using UniversityBuilding = CivOne.Buildings.University;

namespace CivOne
{
	public partial class City
	{
		// On autopilot the player's cities get the computer's terms, as everywhere else.
		private bool RunByComputer => Player != Human || Settings.Instance.Autopilot;

		// What ten shields of cost and ten of food per citizen are for this city: the computer
		// players' advantage by level, 16 on the easiest and 8 on the hardest.
		private int CostFactor => Game.OriginalTree && RunByComputer ? 16 - 2 * Game.Difficulty : 10;

		// ── tiles ───────────────────────────────────────────────────────────────

		// `output` is what the land and its works give before railways and governments.
		private int Yield1991(ITile tile, int output, bool trade = false)
		{
			if (trade && output != 0 && HasWonder<Colossus>() && !Game.WonderObsolete<Colossus>()) output++;
			if (tile.RailRoad || tile.TransportTube) output += output / 2;
			if (output > 2 && !WasWeLoveKing && Player.AnarchyDespotism) output--;
			if (trade && output != 0) output += WasWeLoveKing ? (Player.AnarchyDespotism ? 0 : 1) : Player.Government.TradeBonus;
			return tile.Pollution ? (output + 1) / 2 : output;
		}

		private int Food1991(ITile tile) => Yield1991(tile, tile.Food + tile.Type switch
		{
			Terrain.Grassland1 or Terrain.Grassland2 or Terrain.River => tile.Irrigation ? 1 : 0,
			Terrain.Ocean or Terrain.Tundra or Terrain.Forest => tile.Special ? 1 : 0,
			_ => 0
		});

		private int Shields1991(ITile tile)
		{
			int output = tile.Shield + tile.Type switch
			{
				Terrain.Hills => tile.Mine ? 1 : 0,
				Terrain.Plains => tile.Special ? 1 : 0,
				_ => 0
			};
			return Yield1991(tile, tile.X == X && tile.Y == Y ? Math.Max(1, output) : output);
		}

		private int Trade1991(ITile tile)
		{
			int output = tile.Trade + (tile.Type == Terrain.Jungle && tile.Special ? 1 : 0);
			return Yield1991(tile, tile.X == X && tile.Y == Y ? Math.Max(1, output) : output, trade: true);
		}

		// Factory +50 %, Mfg. Plant +100 % in its place; power adds up to as much again as the
		// works, at most +50 %. All of the plain output.
		private int ShieldTotal1991
		{
			get
			{
				int works = HasBuilding<MfgPlant>() ? 4 : HasBuilding<Factory>() ? 2 : 0;
				int power = HasBuilding<PowerPlant>() || HasBuilding<HydroPlant>() || HasBuilding<NuclearPlant>() || HooverDamActive ? 2 : 0;
				return ShieldRaw + works * ShieldRaw / 4 + Math.Min(power, works) * ShieldRaw / 4;
			}
		}

		// ── trade ───────────────────────────────────────────────────────────────

		internal const int RoutesOf1991 = 3;

		private int Corruption1991(int trade)
		{
			IGovernment government = Player.Government;
			if (government is Democracy) return 0;
			int distance = government.FixedCorruptionDistance
				?? (HasBuilding<Palace>() ? 0 : Player.Cities.FirstOrDefault(c => c.HasBuilding<Palace>()) is City capital
					? Math.Min(32, Common.TradeDistance(X, Y, capital.X, capital.Y)) : 32);
			int lost = trade * distance * 3 / (10 * government.CorruptionMultiplier);
			return HasBuilding<Courthouse>() ? lost / 2 : lost;
		}

		// Only the city that sent the caravan keeps the route, and only its three best.
		private IEnumerable<City> Partners1991 => _tradeRoutes
			.Where(r => r.Initiated && r.Partner.Y != 255 && !SuspendedByWar(r.Partner))
			.Select(r => r.Partner)
			.OrderByDescending(p => p.BaseTrade * (p.Owner == Owner ? 1 : 2))
			.Take(RoutesOf1991);

		private int Route1991(City partner, int trade) => (partner.BaseTrade + trade + 4) / (partner.Owner == Owner ? 16 : 8);

		// Home trade and routes, before corruption takes its part of both.
		private int GrossTrade1991 => Partners1991.Aggregate(RawTrade, (trade, partner) => trade + Route1991(partner, trade));

		// ── science ─────────────────────────────────────────────────────────────

		private short Science1991()
		{
			if (Player.Government is Anarchy) return 0;
			int plain = TradeScience + _specialists.Count(c => c == Citizen.Scientist) * 2;
			int learning = plain / 2 + (Player.HasWonder<IsaacNewtonsCollege>() && !Game.WonderObsolete<IsaacNewtonsCollege>() ? plain / 3 : 0);
			int science = plain + (HasBuilding<Library>() ? learning : 0) + (HasBuilding<UniversityBuilding>() ? learning : 0);
			if (HasWonder<CopernicusObservatory>() && !Game.WonderObsolete<CopernicusObservatory>()) science *= 2;
			if (Player.HasWonder<HumanGenomeProject>()) science += science / 2;
			return (short)science;
		}

		// Musicians and tax collectors work in the market too.
		private short Market1991(int trade, Citizen specialist)
		{
			int output = trade + _specialists.Count(c => c == specialist) * 2;
			if (HasBuilding<MarketPlace>()) output += output / 2;
			if (HasBuilding<Bank>()) output += output / 2;
			return (short)output;
		}

		// ── upkeep ──────────────────────────────────────────────────────────────

		// Only the player paid, and nobody in anarchy. A Barracks costs more with the level and
		// with the weapons kept in it.
		private short Maintenance1991()
		{
			if (RunByComputer || Player.Government is Anarchy) return 0;
			int output = _buildings.Sum(b => b.Maintenance);
			if (HasBuilding<Barracks>())
				output += (Game.Difficulty >= 2 ? 1 : 0) + (Game.Difficulty >= 4 ? 1 : 0)
					+ (Player.HasAdvance<Gunpowder>() ? 1 : 0) + (Player.HasAdvance<Combustion>() ? 1 : 0);
			return (short)output;
		}

		// ── happiness ───────────────────────────────────────────────────────────

		private (int happy, int unhappy) Mood1991(int working)
		{
			if (Player.Civilization is Civilizations.Skynet or Civilizations.TheOthers or Civilizations.TheThing or Civilizations.Federation) return (0, 0);

			int unhappy = Size - 3;
			if (!RunByComputer)
			{
				int government = Player.Government switch { Monarchy => 2, Communism => 3, Republic => 4, Democracy => 5, _ => 1 };
				// So many cities make one more citizen unhappy, not in all of them at once.
				int step = (government / 2 + 2) * (7 - Game.Difficulty);
				unhappy = ((X * 7 + Y * 11) % step + Player.Cities.Length - step) / step + Size + Game.Difficulty - 6;
			}
			if (Game.HasResource(Player, StrategicResource.Salt)) unhappy--;
			int angry = Math.Max(0, unhappy - Size);   // unhappy twice over
			int happy = 0;

			void Settle()
			{
				while (unhappy < angry) { angry--; unhappy++; }
				happy = Math.Min(Size, Math.Max(0, happy));
				unhappy = Math.Min(Size, Math.Max(0, unhappy));
				while (happy + unhappy > Math.Max(0, working))
				{
					if (angry > 0) angry--; else happy = Math.Max(0, happy - 1);
					unhappy = Math.Max(0, unhappy - 1);
				}
			}

			Settle();
			happy = Luxuries / 2;
			Settle();

			if (HasBuilding<Colosseum>()) unhappy -= 3;
			if (HasBuilding<Cathedral>()) unhappy -= Player.HasWonder<MichelangelosChapel>() && !Game.WonderObsolete<MichelangelosChapel>() ? 6 : 4;
			if (HasBuilding<Temple>())
				unhappy -= (Player.HasAdvance<Mysticism>() ? 2 : 1) * (Player.HasWonder<Oracle>() && !Game.WonderObsolete<Oracle>() ? 2 : 1);
			Settle();

			if (Player.Government.MartialLaw) unhappy -= Math.Min(3, Tile.Units.Count(u => u.Attack > 0));
			else
			{
				int each = Math.Max(0, Player.Government.WarWeariness - (Player.HasWonder<WomensSuffrage>() ? 1 : 0));
				unhappy += each * Units.Count(u => u.Attack > 0 && (u.Class == UnitClass.Air || u.X != X || u.Y != Y));
			}
			Settle();

			if (Player.HasWonder<HangingGardens>() && !Game.WonderObsolete<HangingGardens>()) happy++;
			if (Player.HasWonder<CureForCancer>()) happy++;
			if (HasWonder<ShakespearesTheatre>() && !Game.WonderObsolete<ShakespearesTheatre>()) unhappy = 0;
			if (Map.ContentCities(Tile.ContinentId).Any(c => c.Size > 0 && c.Owner == Owner && c.HasWonder<JSBachsCathedral>())) unhappy -= 2;
			Settle();
			return (happy, unhappy);
		}

		// A city in the mood grows by one every turn under the elected governments, as long as
		// there is food for it.
		private void Celebrate1991(int happy, int unhappy, int foodIncome)
		{
			bool before = WasWeLoveKing;
			WasWeLoveKing = unhappy == 0 && Size > 2 && (Size + 1) / 2 <= happy && Player.Government is not Anarchy;
			// Told once, when it begins, as in the other games.
			WLTKNotifications.Remove(Name);
			if (WasWeLoveKing && !before)
			{
				if (Human == Owner && Game.Animations)
					GameTask.Enqueue(Show.CityEvent(this, "welovethekingday", $"We Love the King Day in {Name}!"));
				WLTKNotifications.Add(Name);
			}
			if (before && WasWeLoveKing && Player.Government is Republic or Democracy
			    && foodIncome > 0 && !GrowthBlocked) Size++;
		}

		// ── what is on offer ────────────────────────────────────────────────────

		private bool Offers1991(IBuilding building) => building switch
		{
			Courthouse => !HasBuilding<Palace>(),
			Factory => !HasBuilding<MfgPlant>(),
			Bank => HasBuilding<MarketPlace>(),
			UniversityBuilding => HasBuilding<Library>(),
			PowerPlant => HasBuilding<Factory>() && !Powered,
			HydroPlant => !Powered && CityTiles.Any(t => t.Type is Terrain.River or Terrain.Mountains),
			NuclearPlant => !Powered,
			_ => true
		};

		private bool Powered => HasBuilding<PowerPlant>() || HasBuilding<HydroPlant>() || HasBuilding<NuclearPlant>() || HooverDamActive;
	}
}
