// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace CivOne.Original
{
	// The 1991 game's own files, read from the player's copy (Settings.OriginalFolder) and
	// never copied or shipped. Everything here is null when a file is missing or damaged, and
	// the caller then draws Scifilization's art.
	internal static class OriginalArt
	{
		internal const string Units = "SP257.PIC", Terrain = "TER257.PIC", Coast = "SP299.PIC", FontFile = "FONTS.CV";
		internal static readonly string[] Files = { Units, Terrain, Coast, FontFile };

		private static readonly Dictionary<string, OriginalPicture?> _pictures = new();
		private static OriginalFont[]? _fonts;
		private static bool _fontsRead;

		public static OriginalPicture? Picture(string name)
		{
			if (!_pictures.TryGetValue(name, out OriginalPicture? picture))
				_pictures[name] = picture = Read(name, OriginalPicture.Decode);
			return picture;
		}

		public static OriginalFont[]? Fonts
		{
			get
			{
				if (!_fontsRead) _fonts = Read(FontFile, OriginalFont.Decode);
				_fontsRead = true;
				return _fonts;
			}
		}

		// The files the game can use, for the Setup menu.
		public static bool Usable(string name) => name == FontFile ? Fonts is not null : Picture(name) is not null;

		public static void Reload()
		{
			_pictures.Clear();
			_fonts = null;
			_fontsRead = false;
			CivOne.Graphics.Resources.Instance.ClearTextCache();
		}

		private static T? Read<T>(string name, Func<byte[], T?> decode) where T : class
		{
			string folder = Settings.Instance.OriginalFolder;
			if (folder.Length == 0) return null;
			try
			{
				// Copies from a CD or an archive differ in case, which matters outside Windows.
				string? path = Directory.GetFiles(folder)
					.FirstOrDefault(f => Path.GetFileName(f).Equals(name, StringComparison.OrdinalIgnoreCase));
				T? content = path is null ? null : decode(File.ReadAllBytes(path));
				RuntimeHandler.Runtime.Log($"Original {name}: {(path is null ? "missing" : content is null ? "damaged" : "loaded")}");
				return content;
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
			{
				RuntimeHandler.Runtime.Log($"Original {name}: {e.GetType().Name}");
				return null;
			}
		}
	}
}
