// SPDX-License-Identifier: GPL-3.0-or-later
#nullable enable
namespace CivOne.Screens
{
	// The question at the very first start: which graphics? Afterwards the options have the switch.
	[Break, Expand]
	internal class FirstStart : Setup
	{
		protected override void StartMenu() => AskForGraphics();
	}

	// At a start without a shortcut to the game on the desktop.
	[Break, Expand]
	internal class ShortcutQuestion : Setup
	{
		protected override void StartMenu() => AskForShortcut();
	}
}
