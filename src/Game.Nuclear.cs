// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Buildings;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Tasks;
using CivOne.Tiles;
using CivOne.Units;

namespace CivOne
{
	// The balance of terror (Choices.NuclearBalance; the user, Jan 2027). Everybody knows how many
	// missiles the others have, as from the inspectors of an atomic agency. Whoever uses the bomb
	// on people is answered with two missiles each by the victim and its allies, as far as they
	// reach; more than two on the same nation in one turn with all they have, up to one missile on
	// each city of the striker. The answer itself is not punished. So a nation with missiles, above all on
	// submarines, is left alone: see AI.Nuclear.
	public partial class Game
	{
		internal const int RevengeMissiles = 2, RevengeTurns = 10, MissileRange = 16;

		internal static bool NuclearBalance => !OriginalTree && Has(Choices.NuclearBalance);

		private const int Everything = 255;   // as a count: one at each city nobody has answered at yet

		// What a nation may still fire in answer, and until which turn.
		internal readonly Dictionary<(byte Avenger, byte Striker), (int Count, int Until)> RevengeOwed = new();

		// The strikers' cities an answer was fired at, and until which turn that counts.
		internal readonly Dictionary<(byte Striker, int X, int Y), int> Answered = new();

		private bool IsAnswered(byte striker, int x, int y) => Answered.TryGetValue((striker, x, y), out int until) && until >= _gameTurn;

		internal bool OwedEverything(Player avenger, Player striker) => Owed(avenger, striker) > 0 && RevengeOwed[(PlayerNumber(avenger), PlayerNumber(striker))].Count == Everything;

		// Whether an answer may still go to this city: one each, once everything is fired.
		internal bool MayAnswerAt(Player avenger, Player striker, int x, int y) => !OwedEverything(avenger, striker) || !IsAnswered(PlayerNumber(striker), x, y);

		internal static bool IsNation(Player? p) => IsPeople(p) && p!.Civilization is not (Barbarian or Olvir or Federation) && !p.IsDestroyed();

		internal IEnumerable<IUnit> Missiles(Player owner)
		{
			byte number = PlayerNumber(owner);
			return GetUnits().Where(u => u.Owner == number && u is Nuclear);
		}

		internal static bool AtSea(IUnit missile) => missile.Tile is ITile tile && tile.City is null && Submarine.Holds(missile);

		internal static bool Reaches(IUnit missile, Player target) => target.Cities.Any(c => Common.DistanceToTile(missile.X, missile.Y, c.X, c.Y) <= MissileRange);

		// What would still come back after a first strike by `striker`: half of the missiles in the
		// silos that reach it, and all of those on submarines, which nobody finds in time and which
		// can sail within reach.
		internal int SecondStrike(Player owner, Player striker)
		{
			IUnit[] all = Missiles(owner).ToArray();
			if (all.Length == 0) return 0;
			int atSea = all.Count(AtSea);
			return atSea + (all.Count(m => !AtSea(m) && Reaches(m, striker)) + 1) / 2;
		}

		// Who answers: the victim and its allies. An alliance with the striker ends with the strike.
		private Player[] Avengers(Player striker, Player? victim) => !IsNation(victim) || victim == striker ? Array.Empty<Player>() : Players
			.Where(p => p is not null && p != striker && IsNation(p)
				&& (p == victim || p.HasDefensePact(victim!))).ToArray();

		// How many missiles would answer a strike of one nation on another.
		internal int ExpectedRevenge(Player striker, Player victim) => Avengers(striker, victim)
			.Sum(p => Math.Min(RevengeMissiles, SecondStrike(p, striker)));

		internal int Owed(Player avenger, Player striker)
		{
			byte theirs = PlayerNumber(striker);
			if (!RevengeOwed.TryGetValue((PlayerNumber(avenger), theirs), out var owed) || owed.Until < _gameTurn) return 0;
			return owed.Count == Everything ? striker.Cities.Count(c => !IsAnswered(theirs, c.X, c.Y)) : owed.Count;
		}

		private void OweRevenge(Player striker, Player? victim)
		{
			if (!NuclearBalance || !IsNation(striker) || !IsNation(victim) || victim == striker) return;
			byte theirs = PlayerNumber(striker), struck = PlayerNumber(victim!);
			int salvo = NuclearStrikes.Count(s => s.Length > 2 && s[0] == _gameTurn && s[1] == theirs && s[2] == struck);
			// A new salvo opens every city again, those of an earlier exchange included.
			if (salvo == 3) foreach (var city in Answered.Keys.Where(k => k.Striker == theirs).ToArray()) Answered.Remove(city);
			foreach (Player p in Avengers(striker, victim))
				RevengeOwed[(PlayerNumber(p), theirs)] = (salvo > 2 || OwedEverything(p, striker) ? Everything : Owed(p, striker) + RevengeMissiles, _gameTurn + RevengeTurns);
			int ours = HumanPlayer is null || HumanPlayer == striker || Settings.Instance.Autopilot || !Missiles(HumanPlayer).Any() ? 0 : Owed(HumanPlayer, striker);
			if (ours > 0)
				GameTask.Enqueue(Message.Newspaper(null!, "The strike demands an answer.", $"We may fire {ours} missile{(ours == 1 ? "" : "s")} at", $"the {striker.TribeNamePlural} without blame{(OwedEverything(HumanPlayer!, striker) ? "," : ".")}",
					OwedEverything(HumanPlayer!, striker) ? "one at each city." : ""));
		}

		private bool SpendRevenge(Player avenger, Player? striker, int x, int y)
		{
			if (striker is null || Owed(avenger, striker) is not (> 0 and int owed) || !MayAnswerAt(avenger, striker, x, y)) return false;
			var key = (PlayerNumber(avenger), PlayerNumber(striker));
			if (OwedEverything(avenger, striker))
			{
				if (Map[x, y]?.City is not null) Answered[(key.Item2, x, y)] = _gameTurn + RevengeTurns;
				return true;
			}
			if (owed == 1) RevengeOwed.Remove(key);
			else RevengeOwed[key] = (owed - 1, RevengeOwed[key].Until);
			return true;
		}

		// Until which turn a full retaliation is old news.
		internal int NuclearWarUntil { get; private set; } = -1;

		private bool NuclearWarBegins()
		{
			bool begins = _gameTurn > NuclearWarUntil;
			NuclearWarUntil = _gameTurn + RevengeTurns;
			return begins;
		}

		// A Fusion Core stops what is aimed anywhere at its nation, an SDI Defense what is aimed at
		// or beside one city. Named, both ways: the side being shot at most needs to know who fired.
		internal bool ShotDown(Player firedBy, int x, int y)
		{
			ITile aim = Map[x, y];
			byte own = PlayerNumber(firedBy);
			Player? target = aim.City is not null
				? GetPlayer(aim.City.Owner)
				: (aim.Units.FirstOrDefault(u => u.Owner != own) is IUnit du ? GetPlayer(du.Owner) : null);
			City? shield = SdiDefense.Over(x, y, own);
			bool core = target is not null && target.HasWonder<Wonders.FusionCore>();
			if (shield is not null && !core) target = GetPlayer(shield.Owner);
			if (target is null || (!core && shield is null)) return false;

			DecisionLogger.LogNuclearStrike(firedBy, target, aim.City, "intercepted");
			if (HumanPlayer == firedBy || HumanPlayer == target)
				GameTask.Enqueue(Message.Newspaper(null!,
					$"The {firedBy.TribeNamePlural} fired a nuclear",
					aim.City is not null ? $"weapon at {aim.City.Name}." : "weapon at our forces.",
					core ? $"The {target.TribeName} Fusion Core shot it down." : $"The SDI Defense of {shield!.Name} shot it down."));
			if (NuclearBalance) SpendRevenge(firedBy, target, x, y);
			return true;
		}

		// A computer player's strategic launch, from the silo or the tube it is in. The picture is
		// shown when the human is hit, and otherwise once a turn: a full exchange has dozens.
		private int _blastShown = -1;

		internal void Launch(IUnit missile, int x, int y)
		{
			Player by = GetPlayer(missile.Owner);
			DisbandUnit(missile);
			if (ShotDown(by, x, y)) return;
			bool show = !Settings.Instance.Autopilot && (Map[x, y].City is City c && c.Player == HumanPlayer || _blastShown != _gameTurn);
			_blastShown = _gameTurn;
			if (!show) { ApplyNuclearStrike(x, y, by); return; }
			Show blast = Show.EventArt("nuclearbombdetonation", "Nuclear bomb detonated!");
			blast.Done += (s, a) => ApplyNuclearStrike(x, y, by);
			GameTask.Enqueue(blast);
		}
	}
}
