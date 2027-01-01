// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;
using Gov = CivOne.Governments;

namespace CivOne
{
	// What a computer player makes of the bomb while Game.NuclearBalance holds.
	internal partial class AI
	{
		private bool Balances => Game.NuclearBalance && Game.IsNation(Player);

		private IEnumerable<Player> Rivals => Game.Players.Where(p => p is not null && p != Player && Game.IsNation(p) && !Player.HasDefensePact(p));

		// ── arsenals ────────────────────────────────────────────────────────

		// A missile for every city of the enemies, or of the largest rival while there is peace,
		// as far as the own cities can keep them.
		internal int ArsenalWanted()
		{
			if (!Balances || !Player.ProductionAvailable(new Nuclear())) return 0;
			int atWar = Rivals.Where(Player.IsAtWar).Sum(p => p.Cities.Length);
			int largest = Rivals.Select(p => p.Cities.Length).DefaultIfEmpty(0).Max();
			return Math.Min(Math.Max(atWar, largest), Player.Cities.Length * 3 / 2);
		}

		// A missile takes shields to keep, and a city that riots, starves or stands empty has other worries.
		internal bool MissileWanted(City city)
		{
			if (!Balances || city.ShieldIncome < 6 || city.GrowthBlocked || city.FoodIncome < 0 || city.IsInDisorder) return false;
			if (city.Units.Count(u => u is Nuclear) > city.ShieldIncome / 6) return false;
			int building = OnOrder(p => p is Nuclear, except: city);
			return building < Math.Max(1, Player.Cities.Length / 3)
				&& Game.Missiles(Player).Count() + building < ArsenalWanted();
		}

		// Without the project nobody has missiles, so the best city starts it before anything that can wait.
		private bool ManhattanWanted(City city) =>
			Balances && city.ShieldIncome >= 10 && IsTopProductionCity(city) && !city.IsInDisorder
			&& !Game.WonderBuilt<ManhattanProject>() && Player.ProductionAvailable(new ManhattanProject())
			&& OnOrder(p => p is ManhattanProject, except: city) == 0;

		// The project, a boat with its yard, or a missile: what this city should build for the balance.
		private IProduction? DeterrentOrder(City city)
		{
			if (ManhattanWanted(city)) return new ManhattanProject();
			if (DeterrentBoatWanted(city))
			{
				if (city.AvailableProduction.Any(a => a is Submarine)) return new Submarine();
				if (city.AvailableProduction.Any(a => a is Shipyard) && !Player.Cities.Any(c => c.HasBuilding<Shipyard>())
					&& OnOrder(p => p is Shipyard, except: city) == 0) return new Shipyard();
			}
			return MissileWanted(city) ? new Nuclear() : null;
		}

		// The planner fills a queue and looks again when it is empty, dozens of turns later. This
		// goes next instead, once a turn.
		internal void ConsiderDeterrent()
		{
			if (!Balances) return;
			byte own = Game.PlayerNumber(Player);
			foreach (City city in Player.Cities.OrderByDescending(c => c.ShieldIncome))
			{
				if (city.ProductionQueue.Count == 0 || city.Tile?.Units.Any(u => u.Role == UnitRole.Defense) != true) continue;
				if (DeterrentOrder(city) is not IProduction order) continue;
				if (city.CurrentProduction.GetType() == order.GetType() || city.ProductionQueue.Any(p => p.GetType() == order.GetType())) continue;
				if (Game.GetUnits().Any(u => u.Owner != own && (u.Owner == 0 || Player.IsAtWar(Game.GetPlayer(u.Owner)))
					&& Common.DistanceToTile(u.X, u.Y, city.X, city.Y) <= 3)) continue;
				city.PrependProduction(order);
			}
		}

		// ── deterrence ──────────────────────────────────────────────────────

		// Whether the missiles of that nation and its allies keep this one from starting a war: as
		// many as a quarter of our cities, or half for a leader who shrinks from little.
		internal bool Deterred(Player enemy)
		{
			if (!Balances || !Game.IsNation(enemy)) return false;
			int back = Game.SecondStrike(enemy, Player)
				+ Game.Players.Where(p => p is not null && p != Player && p != enemy && Game.IsNation(p) && enemy.HasDefensePact(p)).Sum(p => Game.SecondStrike(p, Player));
			bool bold = Player.Government is Gov.Fascism || Leader.Aggression == AggressionLevel.Aggressive;
			return back * (bold ? 2 : 4) >= Math.Max(1, Player.Cities.Length);
		}

		// With half the cities it had in peace gone, a nation has nothing left to fear.
		private bool LastStand => _peacetimeCities >= 4 && Player.Cities.Length * 2 <= _peacetimeCities
			&& Game.Players.Any(p => p is not null && p != Player && !p.IsDestroyed() && Player.IsAtWar(p));

		// Whether fear of the answer keeps the missiles in their silos.
		internal bool Restrained(Player target) =>
			Balances && Game.IsNation(target) && !LastStand && Game.ExpectedRevenge(Player, target) > 0;

		// ── revenge ─────────────────────────────────────────────────────────

		// Two missiles at whoever used the bomb on people, or one at each city after a salvo; and in a last stand all there is, at the
		// enemies among the nations. The human is hit for a strike of its own, or after an
		// ultimatum (ConsiderUltimatum), and never out of the blue.
		internal void ConsiderRevenge()
		{
			if (!Balances) return;
			foreach (Player striker in Game.Players.Where(p => p is not null && p != Player && Game.IsNation(p)))
			{
				int owed = Game.Owed(Player, striker);
				if (owed > 0) Strike(striker, owed);
				else if (LastStand && striker != HumanOpponent && Player.IsAtWar(striker)) Strike(striker, LastStandMissiles);
			}
		}

		private const int LastStandMissiles = 3;   // a turn

		private void Strike(Player enemy, int missiles)
		{
			byte own = Game.PlayerNumber(Player), theirs = Game.PlayerNumber(enemy);
			if (enemy.HasWonder<FusionCore>()) return;   // nothing gets through
			var struck = new List<City>();
			for (; missiles > 0; missiles--)
			{
				IUnit[] ready = Game.Missiles(Player).Where(m => Game.Reaches(m, enemy)).ToArray();
				if (ready.Length == 0) return;
				// Silos first, then the largest cities; never where others would burn as well.
				City? target = enemy.Cities.Where(c => c.Tile is not null && c.Size > 0
						&& SdiDefense.Over(c.X, c.Y, own) is null && Game.MayAnswerAt(Player, enemy, c.X, c.Y)
						&& struck.All(s => Common.DistanceToTile(s.X, s.Y, c.X, c.Y) > 1)
						&& ready.Any(m => Common.DistanceToTile(m.X, m.Y, c.X, c.Y) <= Game.MissileRange)
						&& Map.QueryMapPart(c.X - 1, c.Y - 1, 3, 3).All(t => t is null
							|| (t.City is null || t.City.Owner == theirs) && t.Units.All(u => u.Owner == theirs || u.Owner == 0)))
					.OrderByDescending(c => c.Tile.Units.Count(u => u is Nuclear)).ThenByDescending(c => c.Size).FirstOrDefault();
				if (target is null) return;
				IUnit missile = ready.Where(m => Common.DistanceToTile(m.X, m.Y, target.X, target.Y) <= Game.MissileRange)
					.OrderBy(m => Game.AtSea(m) ? 1 : 0).First();
				struck.Add(target);
				Log($"{Player.TribeName}: missile at {target.Name} ({enemy.TribeName})");
				Game.Launch(missile, target.X, target.Y);
			}
		}

		// ── submarines ──────────────────────────────────────────────────────

		private const int MissilesPerBoat = 8;

		// In peace the boats lie off the rival with the most missiles, or the most cities.
		private City? DeterrenceTarget(int x, int y)
		{
			if (!Balances) return null;
			Player? rival = Rivals.Where(p => p.Cities.Any(c => c.Tile is not null && Player.Visible(c.X, c.Y)))
				.OrderByDescending(p => Game.Missiles(p).Count()).ThenByDescending(p => p.Cities.Length).FirstOrDefault();
			return rival?.Cities.Where(c => c.Tile is not null && c.Size > 0 && Player.Visible(c.X, c.Y))
				.OrderBy(c => Common.DistanceToTile(x, y, c.X, c.Y)).FirstOrDefault();
		}

		// Ports with missiles that no boat has taken aboard.
		private IEnumerable<City> PortSilos()
		{
			if (!Balances) return Enumerable.Empty<City>();
			byte own = Game.PlayerNumber(Player);
			return Game.Missiles(Player)
				.Where(u => u.Tile?.City is City c && c.Owner == own && u.Tile.GetBorderTiles().Any(t => t is not null && t.IsOcean))
				.Select(u => u.Tile.City!).Distinct();
		}

		private bool DeterrentBoatWanted(City city)
		{
			if (!Balances) return false;
			byte own = Game.PlayerNumber(Player);
			int missiles = Game.Missiles(Player).Count();
			return missiles >= 2 && PortSilos().Any()
				&& Game.GetUnits().Count(u => u.Owner == own && u is Submarine) + OnOrder(p => p is Submarine, except: city)
					< (missiles + MissilesPerBoat - 1) / MissilesPerBoat;
		}
	}
}
