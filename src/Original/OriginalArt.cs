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
		private static readonly Dictionary<string, Dictionary<string, string>?> _texts = new();
		private static OriginalFont[]? _fonts;
		private static bool _fontsRead;

		public static OriginalPicture? Picture(string name)
		{
			if (!_pictures.TryGetValue(name, out OriginalPicture? picture))
				_pictures[name] = picture = Read(name, OriginalPicture.Decode);
			return picture;
		}

		public static string[]? Lines(string name) => Read(name, file =>
			new string(file.Select(b => (char)b).ToArray()).Split('\n').Select(l => l.Trim(' ', '\r', '\x1a')).Where(l => l.Length > 0).ToArray());

		// The articles of a text file by their headings, each as one paragraph.
		public static Dictionary<string, string>? Texts(string name)
		{
			if (!_texts.TryGetValue(name, out Dictionary<string, string>? texts))
				_texts[name] = texts = Read(name, DecodeTexts);
			return texts;
		}

		// A heading is a line that starts with a star; *END is the last. What comes before the
		// first is padding.
		internal static Dictionary<string, string>? DecodeTexts(byte[] file)
		{
			var texts = new Dictionary<string, string>();
			string? heading = null;
			var story = new List<string>();
			foreach (string raw in new string(file.Select(b => (char)b).ToArray()).Split('\n'))
			{
				string line = raw.Trim();
				if (!line.StartsWith("*"))
				{
					if (line.Length > 0) story.Add(line);
					continue;
				}
				if (heading is not null && !texts.ContainsKey(heading)) texts[heading] = string.Join(" ", story);
				story.Clear();
				heading = line.Substring(1).Trim();
				if (heading == "END") return texts;
			}
			return null;   // cut off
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

		// The folder that really holds the files: the given one, or one inside it. People choose the
		// folder above it, and archives add one of their own. Null: no copy of the game there.
		public static string? Locate(string? folder, int depth = 3)
		{
			var level = new List<string>();
			if (!string.IsNullOrEmpty(folder)) level.Add(folder!);
			for (int looked = 0; level.Count > 0 && depth >= 0; depth--)
			{
				var below = new List<string>();
				foreach (string at in level)
				{
					if (++looked > 2000) return null;   // somebody chose a whole drive
					try
					{
						var names = new HashSet<string>(Directory.GetFiles(at).Select(f => Path.GetFileName(f)), StringComparer.OrdinalIgnoreCase);
						if (names.Contains(Units) && names.Contains(Terrain)) return at;
						if (depth > 0) below.AddRange(Directory.GetDirectories(at));
					}
					catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { }
				}
				level = below;
			}
			return null;
		}

		// At the start: a copy of the game lying beside the program is used without a question.
		// True when there is none and the player was never asked.
		// A copy beside the program, which the first start offers.
		internal static string? Beside { get; private set; }

		public static bool MustAsk(string programFolder)
		{
			Settings settings = Settings.Instance;
			bool lost = settings.OriginalFolder.Length > 0 && !Directory.Exists(settings.OriginalFolder);
			if (settings.OriginalAsked && !lost) return false;
			string? found = Locate(programFolder, 2);
			if (lost && found is not null) settings.OriginalFolder = found;
			Beside = lost ? null : found;
			return !settings.OriginalAsked;
		}

		// The files the game can use, for the Setup menu.
		public static bool Usable(string name) => name == FontFile ? Fonts is not null : Picture(name) is not null;

		public static void Reload()
		{
			_pictures.Clear();
			_texts.Clear();
			_fonts = null;
			_fontsRead = false;
			CivOne.Graphics.Resources.Instance.ClearTextCache();
		}

		// The music and the sounds, which play with either graphics.
		public static byte[]? Bytes(string name) => Read(name, file => file, inEitherLook: true);

		private static T? Read<T>(string name, Func<byte[], T?> decode, bool inEitherLook = false) where T : class
		{
			string folder = Settings.Instance.OriginalFolder;
			if (folder.Length == 0 || !inEitherLook && !Settings.Instance.OriginalGraphics) return null;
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
