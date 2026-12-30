// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.IO;

namespace CivOne.Original
{
	// A tune of 1991, played by the game's own AdLib driver from the player's files.
	internal sealed class OriginalMusic : IMusic
	{
		private const int LoadSegment = 0x1000, Entries = 0x32;   // the driver's list of functions
		private const int Initialise = 0, PlayTune = 1, Worker = 3, FastWorker = 4;
		internal const int Ticks = 60;   // calls to the driver a second

		private readonly Cpu8086 _cpu = new Cpu8086();
		private readonly AdLib _card = new AdLib();
		private double _untilTick;
		private int _quiet;

		internal int Writes { get; private set; }
		internal double Seconds { get; private set; }

		public int Rate => AdLib.Rate;

		private ushort Call(int function, params ushort[] arguments) =>
			_cpu.Call(LoadSegment, BitConverter.ToUInt16(_cpu.Memory, LoadSegment * 16 + Entries + 2 * function), arguments);

		private OriginalMusic(byte[] driver, int tune)
		{
			int Word(int at) => BitConverter.ToUInt16(driver, at);
			int header = Word(8) * 16;
			Array.Copy(driver, header, _cpu.Memory, LoadSegment * 16, driver.Length - header);
			for (int i = 0; i < Word(6); i++)
			{
				int entry = Word(24) + 4 * i, at = (LoadSegment + Word(entry + 2)) * 16 + Word(entry);
				int value = BitConverter.ToUInt16(_cpu.Memory, at) + LoadSegment;
				(_cpu.Memory[at], _cpu.Memory[at + 1]) = ((byte)value, (byte)(value >> 8));
			}
			_cpu.In = port => port == 0x388 ? _card.Status : (byte)0;
			_cpu.Out = (port, value) => { if (port == 0x389) Writes++; _card.Port(port, value); };
			Call(Initialise, 0);
			Call(PlayTune, (ushort)tune, 3);
		}

		// The nations of 1991 in the order of their long tunes, from the fifth tune on.
		private static readonly string[] Nations =
			{ "American", "Aztec", "Egyptian", "Zulu", "French", "Roman", "Russian", "Greek", "English", "Babylonian", "Chinese", "Mongol", "Indian", "German" };
		private const int FirstLong = 5;

		// The nations that came later borrow one, always the same.
		internal static int LongTune(string nation)
		{
			int own = Array.IndexOf(Nations, nation == "Frank" ? "French" : nation);
			if (own < 0) { own = 0; foreach (char c in nation) own = (own * 31 + c) % Nations.Length; }
			return FirstLong + own;
		}

		internal static OriginalMusic? ForNation(string nation) => Open(LongTune(nation));

		// Null when the driver is missing or is not the one of 1991.
		internal static OriginalMusic? Open(int tune)
		{
			try
			{
				return OriginalArt.Bytes(OriginalFiles.AdLibDriver) is byte[] driver ? new OriginalMusic(driver, tune) : null;
			}
			catch (Exception ex) when (IsBroken(ex))
			{
				RuntimeHandler.Runtime?.Log($"The original music does not play: {ex.Message}");
				return null;
			}
		}

		private static bool IsBroken(Exception ex) => ex is IOException or NotSupportedException or InvalidOperationException or ArgumentException or ArithmeticException or IndexOutOfRangeException;

		public bool Fill(short[] buffer)
		{
			Array.Clear(buffer, 0, buffer.Length);
			if (_quiet > 2 * Rate) return false;
			try
			{
				for (int i = 0; i < buffer.Length; i++)
				{
					if (--_untilTick <= 0)
					{
						_untilTick += (double)Rate / Ticks;
						Call(Worker);
						Call(FastWorker);
					}
					buffer[i] = _card.Sample();
					_quiet = _card.Silent ? _quiet + 1 : 0;
				}
			}
			catch (Exception ex) when (IsBroken(ex)) { _quiet = int.MaxValue; return false; }
			Seconds += (double)buffer.Length / Rate;
			return true;
		}
	}
}
