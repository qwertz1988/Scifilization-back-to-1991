// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System.Collections.Generic;
using System.Linq;
using CivOne.Advances;
using CivOne.Enums;
using CivOne.Tiles;

namespace CivOne.Units
{
	internal class Submarine : BaseUnitSea
	{
		// Launch tubes: Nuclear units rest aboard at the end of a turn, as aircraft do on a
		// Carrier, and sail along. Nothing else does.
		internal const int Tubes = 16;

		private static IEnumerable<IUnit> Missiles(ITile tile, byte owner) => tile.Units
			.Where(u => u.Owner == owner && u is Nuclear);

		// Is there a tube for this unit where it stands?
		internal static bool Holds(IUnit unit) => Missiles(unit.Tile, unit.Owner)
			.Take(Tubes * unit.Tile.Units.Count(u => u.Owner == unit.Owner && u is Submarine)).Contains(unit);

		internal static bool Carries(IUnit unit) => unit is Submarine && unit.Tile is ITile tile && tile.City is null && Missiles(tile, unit.Owner).Any();

		// A computer player's orders for this boat: it leaves port with the warheads there
		// (AI.MissileRun). Not saved: after a load in port the next order sets it again.
		internal bool OnMissileRun { get; set; }

		protected override void MovementDone(ITile previousTile)
		{
			IEnumerable<IUnit> aboard = Missiles(previousTile, Owner);
			// Out of a port sail only the ones put to sleep, as with troops; a computer player's,
			// which never wake again, when the boat is on a missile run.
			if (previousTile.City is not null)
				aboard = aboard.Where(u => Human == Owner && !Settings.Instance.Autopilot ? u.Sentry : OnMissileRun);
			foreach (IUnit missile in aboard.Take(Tubes).ToArray())
			{
				missile.X = X;
				missile.Y = Y;
			}

			base.MovementDone(previousTile);
		}

		private static readonly string[] _page1 =
		{
			"The SUBMARINE attacks from beneath",
			"the surface, with the heaviest",
			"torpedoes at sea.",
			"",
			"It carries up to 16 NUCLEAR",
			"missiles, and nothing else.",
			"In port, set them to SENTRY to",
			"take them aboard.",
		};

		private static readonly string[] _page2 =
		{
			"Requires MASS PRODUCTION.",
			"Needs OIL: +50% shields without.",
			"",
			"Deadly to transports and merchant",
			"shipping, and dangerous even to",
			"capital ships.",
			"",
			"Fragile once found. Keep it away",
			"from CRUISERS and from coasts",
			"where aircraft patrol.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public Submarine() : base(5, 8, 2, 3, 2)
		{
			Type = UnitType.Submarine;
			Name = "Submarine";
			RequiredTech = new MassProduction();
			ObsoleteTech = null;
			SetIcon('C', 1, 2);
		}
	}
}