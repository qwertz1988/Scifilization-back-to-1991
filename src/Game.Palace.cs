// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System.Linq;
using CivOne.Buildings;
using CivOne.Screens;
using CivOne.Tasks;

namespace CivOne
{
	public partial class Game
	{
		internal PalaceData Palace = new PalaceData();

		// Once a turn, as in 1991: a player with a capital whose score has grown enough may add
		// to the palace. An autopilot would leave the screen standing there.
		private void OfferPalaceUpgrade()
		{
			if (!PalaceView.Available || Settings.Instance.Autopilot || HumanPlayer is not Player human) return;
			if (!human.Cities.Any(c => c.HasBuilding<Palace>())) return;
			if (Palace.Earn(human.Score, Difficulty)) GameTask.Enqueue(Show.Screen(new PalaceView(Palace, build: true)));
		}
	}
}
