// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;
using System.Linq;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;
using CivOne.UserInterface;

using static CivOne.Enums.CursorType;

namespace CivOne.Screens
{
	[Break, Expand]
	internal class Setup : BaseScreen
	{
		private const int MenuFont = 6;
		
		private bool _update = true;
		
		protected override bool HasUpdate(uint gameTick)
		{
			if (!_update) return false;
			_update = false;
			
			if (!HasMenu)
			{
				StartMenu();
			}
			
			return false;
		}

		protected virtual void StartMenu() => MainMenu();

		// Asked once, at the first start without a copy of the 1991 game beside the program.
		protected void AskForGraphics()
		{
			if (OriginalArt.Beside is not string beside) { AskForOriginal("Do you have Civilization of 1991?"); return; }
			CreateMenu("Which graphics?",
				MenuItem.Create("Civilization of 1991").OnSelect((s, a) => { UseOriginal(beside); Destroy(); }),
				MenuItem.Create("Scifilization").OnSelect((s, a) =>
				{
					UseOriginal(beside);   // the folder is kept, for the switch in the options
					Settings.OriginalGraphics = false;
					Destroy();
				}));
		}

		protected void AskForShortcut() => CreateMenu("Put a shortcut on the desktop?",
			MenuItem.Create("Yes").OnSelect((s, a) =>
			{
				if (Runtime.CreateDesktopShortcut()) { Destroy(); return; }
				CloseMenus();
				ShortcutFailed(Destroy);
			}),
			MenuItem.Create("Not now").OnSelect(CloseScreen()),
			MenuItem.Create("No, do not ask again").OnSelect((s, a) =>
			{
				Settings.NoShortcut = true;
				Destroy();
			})
		);

		private void ShortcutFailed(Action next) => CreateMenu("The shortcut could not be made",
			MenuItem.Create("OK").OnSelect((s, a) => next()));

		private void MakeShortcut(object sender, MenuItemEventArgs<int> args)
		{
			bool made = Runtime.CreateDesktopShortcut();
			CloseMenus();
			if (made) SettingsMenu(4);   // the row has nothing left to do
			else ShortcutFailed(() => { CloseMenus(); SettingsMenu(3); });
		}

		private static string ShortcutStatus => RuntimeHandler.Runtime.DesktopShortcut switch
		{
			true => "yes",
			false => "create",
			null => "not possible here"
		};

		protected void AskForOriginal(string title) => CreateMenu(title,
			MenuItem.Create("Yes, choose its folder").OnSelect((s, a) =>
			{
				string path = Runtime.BrowseFolder("Folder with your original Civilization (1991) files");
				if (string.IsNullOrEmpty(path)) return;   // cancelled
				if (UseOriginal(path)) { Destroy(); return; }
				CloseMenus();
				AskForOriginal("No Civ 1 files there. Try again?");
			}),
			MenuItem.Create("No, use Scifilization's own look").OnSelect((s, a) =>
			{
				Settings.OriginalAsked = true;
				Destroy();
			})
		);

		private bool UseOriginal(string path)
		{
			if (OriginalArt.Locate(path) is not string folder) return false;
			Settings.OriginalFolder = folder;
			Settings.OriginalGraphics = true;
			SetColours();
			return true;
		}

		private void BrowseForPlugins(object sender, MenuItemEventArgs<int> args)
		{
			string path = Runtime.BrowseFolder("Location of CivOne plugin(s)");
			if (path is null)
			{
				// User pressed cancel
				return;
			}

			CloseMenus();
			MainMenu(2);
			FileSystem.CopyPlugins(path);
		}

		private void CreateMenu(string title, int activeItem, MenuItemEventHandler<int>? always, params MenuItem<int>[] items) =>
			AddMenu(new Menu("Setup", Palette)
			{
				Title = title.ToUpper() + (title.EndsWith("?") ? "" : ":"),
				TitleColour = 15,
				ActiveColour = CassetteTheme.PHOS_FAINT,
				TextColour = CassetteTheme.INK_HIGH,
				DisabledColour = CassetteTheme.INK_LOW,
				FontId = MenuFont,
				IndentTitle = 2
			}
			.Items(items)
			.Always(always)
			.Center(this)
			.SetActiveItem(activeItem)
		);
		private void CreateMenu(string title, MenuItemEventHandler<int> always, params MenuItem<int>[] items) => CreateMenu(title, -1, always, items);
		private void CreateMenu(string title, int activeItem, params MenuItem<int>[] items) => CreateMenu(title, activeItem, null, items);
		private void CreateMenu(string title, params MenuItem<int>[] items) => CreateMenu(title, -1, null, items);
		
		private MenuItemEventHandler<int> GotoMenu(Action<int> action, int selectedItem = 0) => (s, a) =>
		{
			CloseMenus();
			action(selectedItem);
		};

		private MenuItemEventHandler<int> GotoMenu(Action action) => (s, a) =>
		{
			CloseMenus();
			action();
		};

		private MenuItemEventHandler<int> GotoScreen<T>(Action doneAction) where T : IScreen, new() => (s, a) =>
		{
			CloseMenus();
			T screen = new T();
			screen.Closed += (sender, args) => doneAction();
			Common.AddScreen(screen);
		};

		private MenuItemEventHandler<int> CloseScreen(Action? action = null) => (s, a) =>
		{
			Destroy();
			if (action is not null) action();
		};

		private void ChangeWindowTitle()
		{
			RuntimeHandler.Runtime.WindowTitle = Settings.WindowTitle;
			SettingsMenu(0);
		}
		
		private void MainMenu(int activeItem = 0) => CreateMenu("Scifilization Setup", activeItem,
			MenuItem.Create("Settings").OnSelect(GotoMenu(SettingsMenu)),
			MenuItem.Create("Patches").OnSelect(GotoMenu(PatchesMenu)),
			MenuItem.Create("Plugins").OnSelect(GotoMenu(PluginsMenu)),
			MenuItem.Create("Game Options").OnSelect(GotoMenu(GameOptionsMenu)),
			MenuItem.Create($"Original Civ 1 files: {OriginalStatus}").OnSelect(GotoMenu(OriginalMenu, OriginalArt.Files.Length)),
			MenuItem.Create("Launch Game").OnSelect(CloseScreen()),
			MenuItem.Create("Quit").OnSelect(CloseScreen(Runtime.Quit))
		);

		private void SettingsMenu(int activeItem = 0) => CreateMenu("Settings", activeItem,
			MenuItem.Create($"Window Title: {Settings.WindowTitle}").OnSelect(GotoScreen<WindowTitle>(ChangeWindowTitle)),
			MenuItem.Create($"Full Screen: {Settings.FullScreen.YesNo()}").OnSelect(GotoMenu(FullScreenMenu)),
			MenuItem.Create($"Window Scale: {Settings.Scale}x").OnSelect(GotoMenu(WindowScaleMenu)),
			MenuItem.Create($"Desktop shortcut: {ShortcutStatus}").SetEnabled(Runtime.DesktopShortcut == false).OnSelect(MakeShortcut),
			MenuItem.Create($"Back").OnSelect(GotoMenu(MainMenu, 0))
		);

		private static string OriginalStatus =>
			Settings.OriginalFolder.Length == 0 ? "not used"
			: !Settings.OriginalGraphics ? "switched off"
			: $"{OriginalArt.Files.Count(OriginalArt.Usable)} of {OriginalArt.Files.Length} found";

		private void OriginalMenu(int activeItem = 0) => CreateMenu("Original Civ 1 files", activeItem,
			OriginalArt.Files.Select(f => MenuItem.Create($"{f}: {(OriginalArt.Usable(f) ? "found" : "not found")}").Disable())
				.Concat(new[]
				{
					MenuItem.Create("Choose the Civ 1 folder").OnSelect(BrowseForOriginal),
					MenuItem.Create("Do not use original files").SetEnabled(Settings.OriginalFolder.Length > 0).OnSelect((s, a) =>
					{
						Settings.OriginalFolder = "";
						SetColours();
						GotoMenu(OriginalMenu, OriginalArt.Files.Length)(s, a);
					}),
					MenuItem.Create("Back").OnSelect(GotoMenu(MainMenu, 4))
				}).ToArray()
		);

		private void BrowseForOriginal(object sender, MenuItemEventArgs<int> args)
		{
			string path = Runtime.BrowseFolder("Folder with your original Civilization (1991) files");
			if (string.IsNullOrEmpty(path)) return;   // cancelled

			if (!UseOriginal(path)) Settings.OriginalFolder = path;   // the menu shows what is missing
			SetColours();
			CloseMenus();
			OriginalMenu(OriginalArt.Files.Length);
		}

		private void FullScreenMenu() => CreateMenu("Full Screen", GotoMenu(SettingsMenu, 1),
			MenuItem.Create($"{false.YesNo()} (default)").OnSelect((s, a) => Settings.FullScreen = false).SetActive(() => !Settings.FullScreen),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => Settings.FullScreen = true).SetActive(() => Settings.FullScreen),
			MenuItem.Create("Back")
		);

		private void WindowScaleMenu() => CreateMenu("Window Scale", GotoMenu(SettingsMenu, 2),
			MenuItem.Create("1x").OnSelect((s, a) => Settings.Scale = 1).SetActive(() => Settings.Scale == 1),
			MenuItem.Create("2x (default)").OnSelect((s, a) => Settings.Scale = 2).SetActive(() => Settings.Scale == 2),
			MenuItem.Create("3x").OnSelect((s, a) => Settings.Scale = 3).SetActive(() => Settings.Scale == 3),
			MenuItem.Create("4x").OnSelect((s, a) => Settings.Scale = 4).SetActive(() => Settings.Scale == 4),
			MenuItem.Create("Back")
		);


		private void PatchesMenu(int activeItem = 0) => CreateMenu("Patches", activeItem,
			MenuItem.Create($"Reveal world: {Settings.RevealWorld.YesNo()}").OnSelect(GotoMenu(RevealWorldMenu)),
			MenuItem.Create($"Side bar location: {(Settings.RightSideBar ? "right" : "left")}").OnSelect(GotoMenu(SideBarMenu)),
			MenuItem.Create($"Debug menu: {Settings.DebugMenu.YesNo()}").OnSelect(GotoMenu(DebugMenuMenu)),
			MenuItem.Create($"Cursor type: {Settings.CursorType.ToText()}").OnSelect(GotoMenu(CursorTypeMenu)),
			MenuItem.Create($"Enable Deity difficulty: {Settings.DeityEnabled.YesNo()}").OnSelect(GotoMenu(DeityEnabledMenu)),
			MenuItem.Create($"Enable (no keypad) arrow helper: {Settings.ArrowHelper.YesNo()}").OnSelect(GotoMenu(ArrowHelperMenu)),
			MenuItem.Create($"Custom map sizes (experimental): {Settings.CustomMapSize.YesNo()}").OnSelect(GotoMenu(CustomMapSizeMenu)),
			MenuItem.Create("Back").OnSelect(GotoMenu(MainMenu, 1))
		);

		private void RevealWorldMenu() => CreateMenu("Reveal world", GotoMenu(PatchesMenu, 0),
			MenuItem.Create($"{false.YesNo()} (default)").OnSelect((s, a) => Settings.RevealWorld = false).SetActive(() => !Settings.RevealWorld),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => Settings.RevealWorld = true).SetActive(() => Settings.RevealWorld),
			MenuItem.Create("Back")
		);

		private void SideBarMenu() => CreateMenu("Side bar location", GotoMenu(PatchesMenu, 1),
			MenuItem.Create("Left (default)").OnSelect((s, a) => Settings.RightSideBar = false).SetActive(() => !Settings.RightSideBar),
			MenuItem.Create("Right").OnSelect((s, a) => Settings.RightSideBar = true).SetActive(() => Settings.RightSideBar),
			MenuItem.Create("Back")
		);

		private void DebugMenuMenu() => CreateMenu("Show debug menu", GotoMenu(PatchesMenu, 2),
			MenuItem.Create($"{false.YesNo()} (default)").OnSelect((s, a) => Settings.DebugMenu = false).SetActive(() => !Settings.DebugMenu),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => Settings.DebugMenu = true).SetActive(() => Settings.DebugMenu),
			MenuItem.Create("Back")
		);

		private void CursorTypeMenu() => CreateMenu("Mouse cursor type", GotoMenu(PatchesMenu, 3),
			MenuItem.Create($"{Builtin.ToText()} (default)").OnSelect((s, a) => Settings.CursorType = Builtin).SetActive(() => Settings.CursorType == Builtin),
			MenuItem.Create(Native.ToText()).OnSelect((s, a) => Settings.CursorType = Native).SetActive(() => Settings.CursorType == Native),
			MenuItem.Create("Back")
		);

		private void DeityEnabledMenu() => CreateMenu("Enable Deity difficulty", GotoMenu(PatchesMenu, 4),
			MenuItem.Create($"{false.YesNo()} (default)").OnSelect((s, a) => Settings.DeityEnabled = false).SetActive(() => !Settings.DeityEnabled),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => Settings.DeityEnabled = true).SetActive(() => Settings.DeityEnabled),
			MenuItem.Create("Back")
		);

		private void ArrowHelperMenu() => CreateMenu("Enable (no keypad) arrow helper", GotoMenu(PatchesMenu, 5),
			MenuItem.Create($"{false.YesNo()} (default)").OnSelect((s, a) => Settings.ArrowHelper = false).SetActive(() => !Settings.ArrowHelper),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => Settings.ArrowHelper = true).SetActive(() => Settings.ArrowHelper),
			MenuItem.Create("Back")
		);

		private void CustomMapSizeMenu() => CreateMenu("Custom map sizes (experimental)", GotoMenu(PatchesMenu, 6),
			MenuItem.Create($"{false.YesNo()} (default)").OnSelect((s, a) => Settings.CustomMapSize = false).SetActive(() => !Settings.CustomMapSize),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => Settings.CustomMapSize = true).SetActive(() => Settings.CustomMapSize),
			MenuItem.Create("Back")
		);

		private void PluginsMenu(int activeItem = 0) => CreateMenu("Plugins", activeItem,
			new MenuItem<int>[0]
				.Concat(
					Reflect.Plugins().Any() ?
						Reflect.Plugins().Select(x => MenuItem.Create(x.ToString()).SetEnabled(!x.Deleted).OnSelect(GotoMenu(PluginMenu(x.Id, x)))) :
						new[] { MenuItem.Create("No plugins installed").Disable() }
				)
				.Concat(new []
				{
					MenuItem.Create(null).Disable(),
					MenuItem.Create("Add plugins").OnSelect(BrowseForPlugins),
					MenuItem.Create("Back").OnSelect(GotoMenu(MainMenu, 2))
				}).ToArray()
		);

		private Action PluginMenu(int item, Plugin plugin) => () => CreateMenu(plugin.Name, 0,
			MenuItem.Create($"Version: {plugin.Version}").Disable(),
			MenuItem.Create($"Author: {plugin.Author}").Disable(),
			MenuItem.Create($"Status: {plugin.Enabled.EnabledDisabled()}").OnSelect(GotoMenu(PluginStatusMenu(item, plugin))),
			MenuItem.Create($"Delete plugin").OnSelect(GotoMenu(PluginDeleteMenu(item, plugin))),
			MenuItem.Create("Back").OnSelect(GotoMenu(PluginsMenu, item))
		);

		private Action PluginStatusMenu(int item, Plugin plugin) => () => CreateMenu($"{plugin.Name} Status", (plugin.Enabled ? 1 : 0), GotoMenu(PluginMenu(item, plugin)),
			MenuItem.Create(false.EnabledDisabled()).OnSelect((s, a) => plugin.Enabled = false),
			MenuItem.Create(true.EnabledDisabled()).OnSelect((s, a) => plugin.Enabled = true),
			MenuItem.Create("Back")
		);

		private Action PluginDeleteMenu(int item, Plugin plugin) => () => CreateMenu($"Delete {plugin.Name} from disk?", 0,
			MenuItem.Create(false.YesNo()).OnSelect(GotoMenu(PluginsMenu, item)),
			MenuItem.Create(true.YesNo()).OnSelect((s, a) => plugin.Delete()).OnSelect(GotoMenu(PluginsMenu, item))
		);
		
		private void GameOptionsMenu(int activeItem = 0) => CreateMenu("Game Options", activeItem,
			MenuItem.Create($"Instant Advice: {Settings.InstantAdvice.ToText()}").OnSelect(GotoMenu(GameOptionMenu(0, "Instant Advice", () => Settings.InstantAdvice, (GameOption option) => Settings.InstantAdvice = option))),
			MenuItem.Create($"End of Turn: {Settings.EndOfTurn.ToText()}").OnSelect(GotoMenu(GameOptionMenu(1, "End of Turn", () => Settings.EndOfTurn, (GameOption option) => Settings.EndOfTurn = option))),
			MenuItem.Create($"Animations: {Settings.Animations.ToText()}").OnSelect(GotoMenu(GameOptionMenu(2, "Animations", () => Settings.Animations, (GameOption option) => Settings.Animations = option))),
			MenuItem.Create($"Enemy Moves: {Settings.EnemyMoves.ToText()}").OnSelect(GotoMenu(GameOptionMenu(3, "Enemy Moves", () => Settings.EnemyMoves, (GameOption option) => Settings.EnemyMoves = option))),
			MenuItem.Create($"Civipedia Text: {Settings.CivilopediaText.ToText()}").OnSelect(GotoMenu(GameOptionMenu(4, "Civipedia Text", () => Settings.CivilopediaText, (GameOption option) => Settings.CivilopediaText = option))),
			 MenuItem.Create("Back").OnSelect(GotoMenu(MainMenu, 3))
		);

		private Action GameOptionMenu(int item, string title, Func<GameOption> getOption, Action<GameOption> setOption) => () => CreateMenu(title, GotoMenu(GameOptionsMenu, item),
			MenuItem.Create(GameOption.Default.ToText()).OnSelect((s, a) => setOption(GameOption.Default)).SetActive(() => getOption() == GameOption.Default),
			MenuItem.Create(GameOption.On.ToText()).OnSelect((s, a) => setOption(GameOption.On)).SetActive(() => getOption() == GameOption.On),
			MenuItem.Create(GameOption.Off.ToText()).OnSelect((s, a) => setOption(GameOption.Off)).SetActive(() => getOption() == GameOption.Off),
			MenuItem.Create("Back")
		);

		private void Resize(object sender, ResizeEventArgs args)
		{
			this.Clear(3);

			foreach (Menu menu in Menus["Setup"])
			{
				menu.Center(this).ForceUpdate();
			}

			_update = true;
		}
		
		public Setup() : base(MouseCursor.Pointer)
		{
			OnResize += Resize;
			
			SetColours();
			this.Clear(3);
		}

		private void SetColours()
		{
			using Palette p = Common.GetPalette256.Copy();
			OriginalTheme.AddTo(p);
			Palette = p;
		}
	}
}
