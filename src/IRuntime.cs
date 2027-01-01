// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne
{
	public interface IRuntime
	{
		event EventHandler Initialize, Draw;
		event UpdateEventHandler Update;
		event KeyboardEventHandler KeyboardUp, KeyboardDown;
		event ScreenEventHandler MouseUp, MouseDown, MouseMove, MouseWheel;
		Platform CurrentPlatform { get; }
		string StorageDirectory { get; }
		string GetSetting(string key);
		void SetSetting(string key, string value);
		RuntimeSettings Settings { get; }
		MouseCursor CurrentCursor { set; }
		Bytemap[] Layers { get; set; }
		Palette Palette { get; set; }
		IBitmap Cursor { set; }
		int CanvasWidth { get; }
		int CanvasHeight { get; }
		void Log(string text, params object[] parameters);
		string BrowseFolder(string caption = "");
		// Whether the desktop has a shortcut to the game; null where there can be none.
		bool? DesktopShortcut { get; }
		bool CreateDesktopShortcut();
		string WindowTitle { set; }
		// The tune to play; null stops it.
		IMusic? Music { set; }
		void Quit();
	}
}