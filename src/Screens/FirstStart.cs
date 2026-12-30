// SPDX-License-Identifier: GPL-3.0-or-later
#nullable enable
namespace CivOne.Screens
{
	// The question at the very first start: is there a copy of the 1991 game?
	[Break, Expand]
	internal class FirstStart : Setup
	{
		protected override void StartMenu() => AskForOriginal("Do you have Civilization of 1991?");
	}
}
