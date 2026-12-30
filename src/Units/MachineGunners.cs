// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using CivOne.Advances;
using CivOne.Enums;

namespace CivOne.Units
{
	internal class MachineGunners : BaseUnitLand
	{
		public override UnitType? UpgradesTo => UnitType.MechInf;

		private static readonly string[] _page1 =
		{
			"MACHINE GUNNERS dig in and wait.",
			"",
			"Infantry and horsemen who cross",
			"open ground in front of them do",
			"not reach the other side.",
		};

		private static readonly string[] _page2 =
		{
			"Requires STEEL.",
			"",
			"Stronger in defence than RIFLEMEN,",
			"but slow and poor in attack. ARMOR",
			"and ARTILLERY break the deadlock.",
			"",
			"MECH. INF. defend as well, and",
			"move three times as fast.",
		};

		public override string[] GetPageText(byte pageNumber) => pageNumber == 1 ? _page1 : _page2;

		public MachineGunners() : base(4, 2, 6, 1)
		{
			Type = UnitType.MachineGunners;
			Name = "Machine Gunners";
			RequiredTech = new Steel();
			ObsoleteTech = null;
			SetIcon('D', 1, 2);
		}
	}
}
