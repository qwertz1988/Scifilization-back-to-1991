// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;
using System.IO;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.Original;

namespace CivOne
{
	public class Settings
	{
		private static IRuntime Runtime => RuntimeHandler.Runtime;
		private static void Log(string text, params object[] parameters) => RuntimeHandler.Runtime.Log(text, parameters);

		// Maximum canvas size used when ExpandWidth/ExpandHeight are explicitly set.
		public const int MaxExpandWidth  = 7680;
		public const int MaxExpandHeight = 4320;

		// Conservative canvas cap for auto-expand (when no explicit size is configured).
		public const int AutoExpandMaxWidth  = 1280;
		public const int AutoExpandMaxHeight =  720;

		// Set default settings
		private string _windowTitle = "Scifilization";
		private bool _fullScreen = false;
		private bool _rightSideBar = false;
		private int _scale = 2;
		private AspectRatio _aspectRatio = AspectRatio.Expand;
		private int _expandWidth, _expandHeight;
		private bool _revealWorld = false;
		private bool _riverFastMovement = false;
		private bool _debugMenu = false;
		private bool _cursorCoords = false;
		private bool _quietBuilds = false;
		private bool _combatAnalysis = true;
		private bool _music = true;
		private bool _originalGraphics = true, _aliens = true, _newAdvances = true;
		private Victories _victories = Victories.All;
		private Choices _choices = Choices.Default;
		private int _competition = 7, _difficulty = -1;
		private string _world = "";
		private string _originalFolder = "";
		private bool _originalAsked, _noShortcut;
		private bool _powerSaving = false;
		private bool _autopilot = false;
		private bool _watchMode = false;
		private bool _deityEnabled = false;
		private bool _arrowHelper = false;
		private bool _customMapSize = false;
		private CursorType _cursorType = CursorType.Default;
		private GameOption _instantAdvice, _endOfTurn, _animations, _enemyMoves, _civilopediaText;
		
		internal string StorageDirectory => Runtime.StorageDirectory;
		internal string CaptureDirectory => Path.Combine(StorageDirectory, "capture");
		internal string DataDirectory => Path.Combine(StorageDirectory, "data");
		internal string PluginsDirectory => Path.Combine(StorageDirectory, "plugins");
		internal string SavesDirectory => Path.Combine(StorageDirectory, "saves");
		internal string AutoSavePath => Path.Combine(SavesDirectory, "autosave.cos");

		// Settings

		// The player's own copy of the 1991 game, whose art is used where there is some. Empty: not used.
		internal string OriginalFolder
		{
			get => _originalFolder;
			set
			{
				_originalFolder = value ?? "";
				SetSetting("OriginalFolder", _originalFolder);
				OriginalAsked = true;
				ReloadArt();
			}
		}

		// Whether the player has been asked for that folder, or has answered in Setup.
		internal bool OriginalAsked
		{
			get => _originalFolder.Length > 0 || _originalAsked;
			set => SetSetting("OriginalAsked", (_originalAsked = value) ? "1" : "0");
		}

		// The player does not want to be asked for a desktop shortcut again.
		internal bool NoShortcut
		{
			get => _noShortcut;
			set => SetSetting("NoShortcut", (_noShortcut = value) ? "1" : "0");
		}

		// Off: Scifilization's own look, although the folder above is known.
		internal bool OriginalGraphics
		{
			get => _originalGraphics;
			set
			{
				_originalGraphics = value;
				SetSetting("OriginalGraphics", _originalGraphics ? "1" : "0");
				ReloadArt();
			}
		}

		private static void ReloadArt()
		{
			OriginalArt.Reload();
			Common.ReloadPalette256();
			MapTile.ReloadTileCaches();
			Unit.ClearCaches();
			Pattern.ClearCaches();
		}

		internal string WindowTitle
		{
			get => _windowTitle;
			set
			{
				_windowTitle = value;
				SetSetting("WindowTitle", _windowTitle);
				Common.ReloadSettings = true;
			}
		}
		
		public bool FullScreen
		{
			get => _fullScreen;
			set
			{
				_fullScreen = value;
				SetSetting("FullScreen", _fullScreen ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}
		
		public int Scale
		{
			get => _scale;
			set
			{
				if (value < 1 || value > 4) return;
				_scale = value;
				SetSetting("Scale", _scale.ToString());
				Common.ReloadSettings = true;
			}
		}

		public AspectRatio AspectRatio
		{
			get => _aspectRatio;
			set
			{
				_aspectRatio = value;
				string saveValue = ((int)_aspectRatio).ToString();
				SetSetting("AspectRatio", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public int ExpandWidth
		{
			get => _expandWidth;
			set
			{
				_expandWidth = value;
				string saveValue = ((int)_expandWidth).ToString();
				SetSetting("ExpandWidth", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public int ExpandHeight
		{
			get => _expandHeight;
			set
			{
				_expandHeight = value;
				string saveValue = ((int)_expandHeight).ToString();
				SetSetting("ExpandHeight", saveValue);
				Common.ReloadSettings = true;
			}
		}

		// Patches
		
		internal bool RevealWorld
		{
			get => _revealWorld;
			set
			{
				_revealWorld = value;
				SetSetting("RevealWorld", _revealWorld ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		internal bool RiverFastMovement
		{
			get => _riverFastMovement;
			set
			{
				_riverFastMovement = value;
				SetSetting("RiverFastMovement", _riverFastMovement ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}
		
		internal bool RightSideBar
		{
			get => _rightSideBar;
			set
			{
				_rightSideBar = value;
				SetSetting("SideBar", _rightSideBar ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}
		
		internal bool DebugMenu
		{
			get => _debugMenu;
			set
			{
				_debugMenu = value;
				SetSetting("DebugMenu", _debugMenu ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		internal bool CursorCoords
		{
			get => _cursorCoords;
			set
			{
				_cursorCoords = value;
				SetSetting("CursorCoords", _cursorCoords ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		// When a completed building's city still has items in its production queue,
		// skip the City Manager popup — the queue already answers "what next?".
		internal bool QuietBuilds
		{
			get => _quietBuilds;
			set
			{
				_quietBuilds = value;
				SetSetting("QuietBuilds", _quietBuilds ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		// When off, wonders never roll their cursed outcome (Gozira, Skynet, the
		// Portal's Greys, Grey Goo, the Internet split, the Thing, …) — a fully
		// vanilla-wonder game. Default on; turn off for clean balance autoplay or a
		// gentler game.
		internal bool CursedWonders
		{
			get => (Choices & Choices.CursedWonders) != 0;
			set => Choices = value ? Choices | Choices.CursedWonders : Choices & ~Choices.CursedWonders;
		}

		// What the next new game starts with (Game.Aliens, Game.NewAdvances keep it for that game).
		internal bool Aliens
		{
			get => _aliens;
			set
			{
				_aliens = value;
				SetSetting("Aliens", _aliens ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		// See Aliens.
		internal bool NewAdvances
		{
			get => _newAdvances;
			set
			{
				_newAdvances = value;
				SetSetting("NewAdvances", _newAdvances ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		// How many civilizations the last new game had.
		internal int Competition
		{
			get => _competition;
			set => SetSetting("Competition", (_competition = value).ToString());
		}

		// -1 before the first game.
		internal int Difficulty
		{
			get => _difficulty;
			set => SetSetting("Difficulty", (_difficulty = value).ToString());
		}

		// The map of the last new game: "earth", "epic", or the answers of Customize World. Empty before the first.
		internal string World
		{
			get => _world;
			set => SetSetting("World", _world = value);
		}

		// The rest of what the next new game starts with (Game.Choices).
		internal Choices Choices
		{
			get => _choices;
			set
			{
				_choices = value & Choices.All;
				SetSetting("Choices", ((int)_choices).ToString());
				SetSetting("ChoicesKnown", ((int)Choices.All).ToString());
				Common.ReloadSettings = true;
			}
		}

		// See Aliens. Game.Victories keeps it for that game.
		internal Victories Victories
		{
			get => _victories;
			set
			{
				_victories = value & Victories.All;
				SetSetting("Victories", ((int)_victories).ToString());
				Common.ReloadSettings = true;
			}
		}

		// When on, the tunes and battle sounds of 1991 play, from the player's own sound driver.
		internal bool Music
		{
			get => _music;
			set
			{
				_music = value;
				SetSetting("Music", _music ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		// When on, the player adds to a palace as the score grows. It needs the 1991 pictures.
		internal bool Palace
		{
			get => (Choices & Choices.Palace) != 0;
			set => Choices = value ? Choices | Choices.Palace : Choices & ~Choices.Palace;
		}

		// When on, a window after each of the player's battles shows what decided it.
		internal bool CombatAnalysis
		{
			get => _combatAnalysis;
			set
			{
				_combatAnalysis = value;
				SetSetting("CombatAnalysis", _combatAnalysis ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		// When on, choosing a different item by hand empties the city's shield box (the rule this
		// project added in April 2026). Off by default, as in Civ 1: the shields stay in the box.
		internal bool ProductionChangePenalty
		{
			get => (Choices & Choices.ProductionPenalty) != 0;
			set => Choices = value ? Choices | Choices.ProductionPenalty : Choices & ~Choices.ProductionPenalty;
		}

		// When true the entire game runs hands-off: the human player's units route through
		// the AI, modal dialogs auto-dismiss after a beat, the End-of-Turn confirmation is
		// bypassed, and the game self-progresses to victory or defeat. Used for unattended
		// playtests / regression runs.
		//
		// Session-only: never persisted to the profile. Every launch starts with Autopilot
		// off. A forgotten in-game toggle can no longer trap the next session into hands-off
		// play — restart the game and you're back in normal interactive mode.
		public bool Autopilot
		{
			get => _autopilot;
			set
			{
				_autopilot = value;
				Common.ReloadSettings = true;
			}
		}

		// Watch mode: run an autopilot game at a pace a person can follow.
		//
		// The perf work made a 750-turn game take ~26 minutes, which is faster than anyone can
		// read. This turns off the two things that buy that speed — the fast-forward that skips
		// frame pacing entirely for AI turns, and the 0.1s dwell on auto-dismissed screens —
		// without touching either default. Nothing else changes: the same turns run, they are
		// merely drawn and held long enough to see.
		//
		// Session-only, like Autopilot: a forgotten toggle must not make the next run crawl.
		public bool WatchMode
		{
			get => _watchMode;
			set
			{
				_watchMode = value;
				Common.ReloadSettings = true;
			}
		}

		// When true the SDL main loop sleeps to cap both idle polling and active rendering at
		// ~60 Hz, cutting CPU/battery on machines that would otherwise run the loop flat-out.
		// Turn-based gameplay doesn't lose anything from the cap; animations stay smooth.
		// Public because the SDL runtime assembly reads it from its main loop.
		public bool PowerSaving
		{
			get => _powerSaving;
			set
			{
				_powerSaving = value;
				SetSetting("PowerSaving", _powerSaving ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}
		
		internal bool DeityEnabled
		{
			get => _deityEnabled;
			set
			{
				_deityEnabled = value;
				SetSetting("DeityEnabled", _deityEnabled ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		internal bool ArrowHelper
		{
			get => _arrowHelper;
			set
			{
				_arrowHelper = value;
				SetSetting("ArrowHelper", _arrowHelper ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}

		internal bool CustomMapSize
		{
			get => _customMapSize;
			set
			{
				_customMapSize = value;
				SetSetting("CustomMapSize", _customMapSize ? "1" : "0");
				Common.ReloadSettings = true;
			}
		}
		
		public CursorType CursorType
		{
			get
			{
				// Default was the DOS sprite cursor; a profile that saved it gets the built-in one.
				return _cursorType == CursorType.Default ? CursorType.Builtin : _cursorType;
			}
			internal set
			{
				_cursorType = value;
				string saveValue = ((int)_cursorType).ToString();
				SetSetting("CursorType", saveValue);
				Cursor.ClearCache();
				Common.ReloadSettings = true;
			}
		}

		// Game options
		public GameOption InstantAdvice
		{
			get => _instantAdvice;
			set
			{
				_instantAdvice = value;
				string saveValue = ((int)_instantAdvice).ToString();
				SetSetting("GameInstantAdvice", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public GameOption EndOfTurn
		{
			get => _endOfTurn;
			set
			{
				_endOfTurn = value;
				string saveValue = ((int)_endOfTurn).ToString();
				SetSetting("GameEndOfTurn", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public GameOption Animations
		{
			get => _animations;
			set
			{
				_animations = value;
				string saveValue = ((int)_animations).ToString();
				SetSetting("GameAnimations", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public GameOption EnemyMoves
		{
			get => _enemyMoves;
			set
			{
				_enemyMoves = value;
				string saveValue = ((int)_enemyMoves).ToString();
				SetSetting("GameEnemyMoves", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public GameOption CivilopediaText
		{
			get => _civilopediaText;
			set
			{
				_civilopediaText = value;
				string saveValue = ((int)_civilopediaText).ToString();
				SetSetting("GameCivilopediaText", saveValue);
				Common.ReloadSettings = true;
			}
		}

		public string[] DisabledPlugins
		{
			get => GetSetting("DisabledPlugins")?.Split(';') ?? new string[0];
			set => SetSetting("DisabledPlugins", string.Join(";", value));
		}

		internal void RevealWorldCheat() => _revealWorld = !_revealWorld;
		
		internal int ScaleX => _scale;
		internal int ScaleY => _scale;
		
		private string GetSetting(string settingName) => Runtime.GetSetting(settingName);

		private bool GetSetting<T>(string settingName, ref T output) where T: struct, IConvertible
		{
			if (!Int32.TryParse(GetSetting(settingName), out int value)) return false;
			if (!Enum.IsDefined(typeof(T), value)) return false;
			output = (T)Enum.Parse(typeof(T), value.ToString());
			return true;
		}

		private void GetSetting(string settingName, ref string output) => output = GetSetting(settingName) ?? output;

		private void GetSetting(string settingName, ref bool output) => output = (GetSetting(settingName) == "1");
		
		private bool GetSetting(string settingName, ref int output, int minValue = int.MinValue, int maxValue = int.MaxValue)
		{
			if (!Int32.TryParse(GetSetting(settingName), out int value)) return false;
			if (value < minValue || value > maxValue) return false;
			output = value;
			return true;
		}
		
		private void SetSetting(string settingName, string value) => Runtime.SetSetting(settingName, value);
		
		private void CreateDirectories()
		{
			foreach (string dir in (string[])[StorageDirectory, CaptureDirectory, DataDirectory, PluginsDirectory, SavesDirectory])
			if (!Directory.Exists(dir))
			{
				Directory.CreateDirectory(dir);
			}
			
			// Save and Load use saves/c, the DOS game's drive C:. The other 25 drive letters
			// were made at every start and never used.
			Directory.CreateDirectory(Path.Combine(SavesDirectory, "c"));
		}
		
		private static Settings _instance = null!;
		public static Settings Instance
		{
			get
			{
				if (_instance is null)
					_instance = new Settings();
				return _instance;
			}
		}
		
		private Settings()
		{
			CreateDirectories();
			
			// Read settings
			GetSetting("WindowTitle", ref _windowTitle);
			GetSetting("FullScreen", ref _fullScreen);
			GetSetting("SideBar", ref _rightSideBar);
			GetSetting("Scale", ref _scale, 1, 8);
			// AspectRatio is always Expand; ignore any stored value.
			if (!GetSetting("ExpandWidth", ref _expandWidth, 320, MaxExpandWidth) || !GetSetting("ExpandHeight", ref _expandHeight, 200, MaxExpandHeight))
			{
				_expandWidth = -1;
				_expandHeight = -1;
			}
			GetSetting("RevealWorld", ref _revealWorld);
			GetSetting("RiverFastMovement", ref _riverFastMovement);
			GetSetting("DebugMenu", ref _debugMenu);
			GetSetting("CursorCoords", ref _cursorCoords);
			GetSetting("QuietBuilds", ref _quietBuilds);
			_combatAnalysis = GetSetting("CombatAnalysis") != "0";
			_music = GetSetting("Music") != "0";
			GetSetting("OriginalFolder", ref _originalFolder);
			GetSetting("OriginalAsked", ref _originalAsked);
			GetSetting("NoShortcut", ref _noShortcut);
			// On until switched off: the bool overload of GetSetting reads "never set" as off.
			_originalGraphics = GetSetting("OriginalGraphics") != "0";
			_aliens = GetSetting("Aliens") != "0";
			_newAdvances = GetSetting("NewAdvances") != "0";
			_victories = int.TryParse(GetSetting("Victories"), out int victories) ? (Victories)victories & Victories.All : Victories.All;
			// A choice that came after the settings were written has its default, not "no".
			if (int.TryParse(GetSetting("Choices"), out int choices))
				_choices = (Choices)choices & Choices.All
					| Choices.Default & ~(Choices)(int.TryParse(GetSetting("ChoicesKnown"), out int known) ? known : 511);
			else
			{
				// Settings of their own before Dec 2026.
				bool penalty = false;
				GetSetting("ProductionChangePenalty", ref penalty);
				if (penalty) _choices |= Choices.ProductionPenalty;
				if (GetSetting("CursedWonders") != "1") _choices &= ~Choices.CursedWonders;
				if (GetSetting("Palace") == "0") _choices &= ~Choices.Palace;
			}
			GetSetting("Competition", ref _competition, 3, 15);
			GetSetting("Difficulty", ref _difficulty, 0, 5);
			GetSetting("World", ref _world);
			GetSetting("PowerSaving", ref _powerSaving);
			// Autopilot intentionally NOT loaded from the profile — always starts off.
			GetSetting("DeityEnabled", ref _deityEnabled);
			GetSetting("ArrowHelper", ref _arrowHelper);
			GetSetting("CustomMapSize", ref _customMapSize);
			GetSetting<CursorType>("CursorType", ref _cursorType);
			GetSetting<GameOption>("GameInstantAdvice", ref _instantAdvice);
			GetSetting<GameOption>("GameEndOfTurn", ref _endOfTurn);
			GetSetting<GameOption>("GameAnimations", ref _animations);
			GetSetting<GameOption>("GameEnemyMoves", ref _enemyMoves);
			GetSetting<GameOption>("GameCivilopediaText", ref _civilopediaText);
		}
	}
}