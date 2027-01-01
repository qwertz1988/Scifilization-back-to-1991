// SPDX-License-Identifier: GPL-3.0-or-later
//
// The game's shortcut on the Windows desktop. Stands alone: the tests compile this file too.

using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace CivOne
{
	internal static class DesktopShortcut
	{
		[ComImport]
		[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
		[Guid("000214F9-0000-0000-C000-000000000046")]
		private interface IShellLink
		{
			// pfd is a buffer the shell fills in; null when not wanted.
			void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszFile, int cchMaxPath, IntPtr pfd, int fFlags);
			void GetIDList(out IntPtr ppidl);
			void SetIDList(IntPtr pidl);
			void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszName, int cchMaxName);
			void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string pszName);
			void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszDir, int cchMaxPath);
			void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string pszDir);
			void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszArgs, int cchMaxPath);
			void SetArguments([MarshalAs(UnmanagedType.LPWStr)] string pszArgs);
			void GetHotkey(out short pwHotkey);
			void SetHotkey(short wHotkey);
			void GetShowCmd(out int piShowCmd);
			void SetShowCmd(int iShowCmd);
			void GetIconLocation([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder pszIconPath, int cchIconPath, out int piIcon);
			void SetIconLocation([MarshalAs(UnmanagedType.LPWStr)] string pszIconPath, int iIcon);
			void SetRelativePath([MarshalAs(UnmanagedType.LPWStr)] string pszPathRel, int dwReserved);
			void Resolve(IntPtr hwnd, int fFlags);
			void SetPath([MarshalAs(UnmanagedType.LPWStr)] string pszFile);
		}

		[ComImport]
		[Guid("00021401-0000-0000-C000-000000000046")]
		private class ShellLink
		{
		}

		private const string Name = "Scifilization - back to 1991";

		private static string Desktop => Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

		// Null where there can be none: not Windows, or the exe was opened inside its zip, which
		// Explorer unpacks to a temporary folder that is soon gone.
		internal static bool? Present
		{
			get
			{
				string exe = Environment.ProcessPath;
				if (!OperatingSystem.IsWindows() || exe is null || Desktop.Length == 0) return null;
				if (Same(Path.GetFileNameWithoutExtension(exe), "dotnet")) return null;
				if (Path.GetFullPath(exe).StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase)) return null;
				return LeadsToTheGame(exe, Desktop, Environment.GetFolderPath(Environment.SpecialFolder.CommonDesktopDirectory));
			}
		}

		internal static bool Create() => Present is not null && Create(Environment.ProcessPath, Desktop);

		// Whatever it is called: the player may have renamed it or made it by hand.
		internal static bool PointsTo(string exe, params string[] folders) =>
			folders.Where(Directory.Exists).SelectMany(Links).Any(link => Target(link) is string target && Same(target, Path.GetFullPath(exe)));

		// Any copy of the game will do, a player with two versions is not asked for each (the user,
		// Jan 2027). One that leads nowhere does not count.
		internal static bool LeadsToTheGame(string exe, params string[] folders) =>
			folders.Where(Directory.Exists).SelectMany(Links).Any(link => Target(link) is string target && Same(Path.GetFileName(target), Path.GetFileName(exe)) && File.Exists(target));

		internal static bool Create(string exe, string folder)
		{
			try
			{
				// One that leads nowhere is ours from a folder the game has left; another copy's stays.
				string file = Path.Combine(folder, $"{Name}.lnk");
				for (int i = 2; File.Exists(file) && File.Exists(Target(file)); i++) file = Path.Combine(folder, $"{Name} ({i}).lnk");

				var shortcut = (IShellLink)new ShellLink();
				shortcut.SetPath(exe);
				shortcut.SetDescription("Scifilization - back to 1991, a remake of Civilization");
				shortcut.SetWorkingDirectory(Path.GetDirectoryName(exe));
				shortcut.SetIconLocation(exe, 0);
				((IPersistFile)shortcut).Save(file, false);
				return File.Exists(file);
			}
			catch (Exception e) when (e is COMException or IOException or UnauthorizedAccessException)
			{
				return false;
			}
		}

		private static string[] Links(string folder)
		{
			try { return Directory.GetFiles(folder, "*.lnk"); }
			catch (Exception e) when (e is IOException or UnauthorizedAccessException) { return []; }
		}

		// Null if the file is no shortcut or cannot be read.
		internal static string Target(string link)
		{
			try
			{
				var shortcut = (IShellLink)new ShellLink();
				((IPersistFile)shortcut).Load(link, 0);
				var path = new StringBuilder(1024);
				shortcut.GetPath(path, path.Capacity, IntPtr.Zero, 0);
				return path.ToString();
			}
			catch (Exception e) when (e is COMException or IOException or UnauthorizedAccessException or ArgumentException)
			{
				return null;
			}
		}

		private static bool Same(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
	}
}
