// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;

namespace CivOne.Enums
{
	// What a new game contains, besides Game.Aliens, Game.NewAdvances and the ways to win.
	// Chosen on the screens of a new game and saved with it, so the values are never renumbered.
	[Flags]
	internal enum Choices
	{
		None = 0,
		CursedWonders = 1,
		Palace = 2,
		ProductionPenalty = 4,
		WarUntilTreaty = 8,
		CivilWar = 16,
		Resources = 32,         // iron, coal, oil, copper and salt that production needs; without them the bonuses of 1991
		NewTerrains = 64,       // wooded hills
		NewImprovements = 128,  // terraces, moisture farms, sea tubes, terraforming
		AllNations = 256,       // without it the fourteen of 1991
		NuclearBalance = 512,   // arsenals, deterrence and revenge (Game.Nuclear)
		All = 1023,
		Default = All & ~ProductionPenalty
	}
}
