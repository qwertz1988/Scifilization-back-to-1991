// SPDX-License-Identifier: GPL-3.0-or-later

using CivOne.Screens;

namespace CivOne.Original
{
	// Which tune of 1991 goes with which moment, and what is playing now.
	internal static class OriginalTunes
	{
		internal const int Title = 3, Evolution = 4, Threat = 33, Triumph = 34, Lament = 35, Alarm = 36, Blocked = 37,
			Won = 38, Lost = 39, WonModern = 40, LostModern = 41, NuclearBlast = 42, AirRaid = 43, NewBuilding = 44;
		private const int ShortAfterLong = 14;

		// The screen that ends the present tune when it closes, if any.
		private static BaseScreen? _owner;

		internal static int Playing { get; private set; }

		internal static int Long(Player player) => OriginalMusic.LongTune(player.Civilization.Name);
		internal static int Short(Player player) => Long(player) + ShortAfterLong;

		internal static void Play(int tune, BaseScreen? owner = null)
		{
			if (tune <= 0 || !Settings.Instance.Music || RuntimeHandler.Runtime is not IRuntime runtime) return;
			if (OriginalMusic.Open(tune) is not OriginalMusic music) return;
			runtime.Music = music;
			(_owner, Playing) = (owner, tune);
		}

		internal static void Stop()
		{
			(_owner, Playing) = (null, 0);
			if (RuntimeHandler.Runtime is IRuntime runtime) runtime.Music = null;
		}

		// A screen's tune starts when it is shown, not when it is made: it may wait in the queue.
		internal static void Opened(IScreen screen)
		{
			if (screen is BaseScreen { Tune: > 0 } shown) Play(shown.Tune, shown.TuneRunsOut ? null : shown);
		}

		internal static void Closed(IScreen screen)
		{
			if (_owner is not null && ReferenceEquals(_owner, screen)) Stop();
		}

		// The player's win or loss, with the noise of old or of modern weapons.
		internal static int Battle(Units.IUnit attacker, Units.IUnit defender, bool attackerWins, bool humanWins)
		{
			if (attackerWins && attacker is Units.Bomber) return AirRaid;
			bool modern = Modern(attacker) || (!attackerWins && Modern(defender));
			return humanWins ? (modern ? WonModern : Won) : modern ? LostModern : Lost;
		}

		private static bool Modern(Units.IUnit unit) => unit.Attack > 4 || unit.Defense > 2;

		internal static int Event(string? key) => key switch
		{
			"famine" or "nuclearmeltdown" or "civilunrest0" or "civilunrest1" or "civilunrest2" or "governmentcollapses" => Alarm,
			"welovethekingday" or "cityliberated" => Triumph,
			"nuclearbombdetonation" => NuclearBlast,
			"spaceshiparrived" => Title,
			_ => 0
		};
	}
}
