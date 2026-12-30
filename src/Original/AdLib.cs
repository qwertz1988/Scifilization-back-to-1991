// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace CivOne.Original
{
	// The sound chip of an AdLib card (Yamaha YM3812): nine voices of two sine waves each, one of
	// which bends the other. Written after the chip's manual, for music and not for measurements.
	internal sealed class AdLib
	{
		private enum Phase { Off, Attack, Decay, Sustain, Release }

		private sealed class Operator
		{
			internal int Multiple, TotalLevel, KeyScale, Attack, Decay, SustainLevel, Release, Wave;
			internal bool Tremolo, Vibrato, Holds, RateScale;
			internal Phase Phase;
			internal double Level = Silence, Angle, Last, Before;   // Level in dB below full
		}

		private sealed class Voice
		{
			internal int Number, Block, Feedback;
			internal bool On, Adds;
			internal readonly Operator First = new Operator(), Second = new Operator();
			internal int Key => Block << 1 | Number >> 9;
		}

		internal const int Rate = 44100;
		private const double Silence = 96;

		private static readonly double[] Multiples = { .5, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 10, 12, 12, 15, 15 };
		private static readonly int[] ScaleLevels = { 0, 32, 40, 45, 48, 51, 53, 55, 56, 58, 59, 60, 61, 62, 63, 64 };

		private readonly Voice[] _voices = new Voice[9];
		private readonly System.Random _noise = new System.Random(1991);
		private int _register, _drums;
		private bool _waves, _timer;
		private double _time;

		internal AdLib() { for (int i = 0; i < 9; i++) _voices[i] = new Voice(); }

		// A driver looks for the card by starting its timer and waiting for the alarm.
		internal byte Status => (byte)(_timer ? 0xC0 : 0);

		internal void Port(int port, byte value)
		{
			if (port == 0x388) _register = value;
			else if (port == 0x389) Write(_register, value);
		}

		private Operator? OperatorAt(int offset)
		{
			int group = offset >> 3, place = offset & 7;
			if (group > 2 || place > 5) return null;
			Voice v = _voices[group * 3 + place % 3];
			return place < 3 ? v.First : v.Second;
		}

		private void Write(int register, int value)
		{
			switch (register)
			{
				case 0x01: _waves = (value & 0x20) != 0; return;
				case 0x04: _timer = (value & 0x80) == 0 && (value & 3) != 0; return;
				case 0xBD: Drums(value); return;
			}
			int low = register & 15;
			switch (register & 0xF0)
			{
				case 0xA0 when low < 9: _voices[low].Number = (_voices[low].Number & 0x300) | value; return;
				case 0xB0 when low < 9:
					Voice v = _voices[low];
					(v.Number, v.Block) = ((v.Number & 0xFF) | (value & 3) << 8, value >> 2 & 7);
					bool on = (value & 0x20) != 0;
					if (on != v.On) { Key(v.First, on); Key(v.Second, on); }
					v.On = on;
					return;
				case 0xC0 when low < 9: (_voices[low].Feedback, _voices[low].Adds) = (value >> 1 & 7, (value & 1) != 0); return;
			}
			if (OperatorAt(register & 31) is not Operator o) return;
			switch (register & 0xE0)
			{
				case 0x20: (o.Tremolo, o.Vibrato, o.Holds, o.RateScale, o.Multiple) = ((value & 0x80) != 0, (value & 0x40) != 0, (value & 0x20) != 0, (value & 0x10) != 0, value & 15); break;
				case 0x40: (o.KeyScale, o.TotalLevel) = (value >> 6, value & 63); break;
				case 0x60: (o.Attack, o.Decay) = (value >> 4, value & 15); break;
				case 0x80: (o.SustainLevel, o.Release) = (value >> 4, value & 15); break;
				case 0xE0: o.Wave = value & 3; break;
			}
		}

		private static void Key(Operator o, bool on)
		{
			if (on) (o.Phase, o.Angle) = (Phase.Attack, 0);
			else if (o.Phase != Phase.Off) o.Phase = Phase.Release;
		}

		// With the drums on, the last three voices are five instruments.
		private void Drums(int value)
		{
			int before = (_drums & 0x20) != 0 ? _drums & 31 : 0, now = (value & 0x20) != 0 ? value & 31 : 0;
			void Strike(int bit, Operator o) { if (((before ^ now) & bit) != 0) Key(o, (now & bit) != 0); }
			Strike(16, _voices[6].First); Strike(16, _voices[6].Second);
			Strike(8, _voices[7].Second); Strike(4, _voices[8].First); Strike(2, _voices[8].Second); Strike(1, _voices[7].First);
			_drums = value;
		}

		private static void Envelope(Operator o, Voice v)
		{
			// The time for the whole range halves with every four steps.
			double PerSample(int rate, double slowest)
			{
				if (rate == 0) return 0;
				int r = Math.Min(63, rate * 4 + (o.RateScale ? v.Key : v.Key >> 2));
				return (1 + (r & 3) / 4.0) * Math.Pow(2, (r >> 2) - 1) / (slowest * Rate);
			}
			switch (o.Phase)
			{
				case Phase.Attack:
					o.Level -= (o.Level + .2) * Math.Min(1, 6.2 * PerSample(o.Attack, 2.826));
					if (o.Attack == 15 || o.Level <= 0) (o.Level, o.Phase) = (0, Phase.Decay);
					break;
				case Phase.Decay:
					double sustain = o.SustainLevel == 15 ? 93 : o.SustainLevel * 3;
					o.Level += Silence * PerSample(o.Decay, 39.28);
					if (o.Level >= sustain) (o.Level, o.Phase) = (Math.Max(o.Level, sustain), Phase.Sustain);
					break;
				case Phase.Sustain when !o.Holds:
				case Phase.Release:
					o.Level += Silence * PerSample(o.Release, 39.28);
					break;
			}
			if (o.Level >= Silence) { o.Level = Silence; if (o.Phase != Phase.Attack) o.Phase = Phase.Off; }
		}

		private double Play(Operator o, Voice v, double bend, bool noise = false)
		{
			Envelope(o, v);
			double hertz = v.Number * Math.Pow(2, v.Block - 20) * 49716 * Multiples[o.Multiple];
			if (o.Vibrato) hertz *= 1 + Math.Sin(_time * 2 * Math.PI * 6.1) * ((_drums & 0x40) != 0 ? .0081 : .004);
			o.Angle += hertz / Rate;
			o.Angle -= Math.Floor(o.Angle);
			if (o.Phase == Phase.Off) return 0;

			double down = o.Level + o.TotalLevel * .75;
			if (o.Tremolo) down += (.5 + .5 * Math.Sin(_time * 2 * Math.PI * 3.7)) * ((_drums & 0x80) != 0 ? 4.8 : 1);
			if (o.KeyScale > 0)
			{
				int scale = Math.Max(0, ScaleLevels[v.Number >> 6] * 4 - (8 - v.Block) * 32);
				down += (o.KeyScale == 3 ? scale : o.KeyScale == 1 ? scale / 2.0 : scale / 4.0) * .1875;
			}
			double at = o.Angle + bend, wave;
			at -= Math.Floor(at);
			if (noise) wave = _noise.NextDouble() * 2 - 1;
			else
			{
				wave = Math.Sin(at * 2 * Math.PI);
				if (_waves && o.Wave == 1) wave = Math.Max(0, wave);
				else if (_waves && o.Wave == 2) wave = Math.Abs(wave);
				else if (_waves && o.Wave == 3) wave = at % .5 < .25 ? Math.Abs(wave) : 0;
			}
			return wave * Math.Pow(10, -down / 20);
		}

		internal bool Silent
		{
			get
			{
				foreach (Voice v in _voices) if (v.First.Phase != Phase.Off && v.Adds || v.Second.Phase != Phase.Off) return false;
				return true;
			}
		}

		internal short Sample()
		{
			_time += 1.0 / Rate;
			double sum = 0;
			bool drums = (_drums & 0x20) != 0;
			for (int i = 0; i < 9; i++)
			{
				Voice v = _voices[i];
				if (drums && i > 6)
				{
					sum += 2 * (Play(v.First, v, 0, i == 7) + Play(v.Second, v, 0, true));
					continue;
				}
				if (v.First.Phase == Phase.Off && v.Second.Phase == Phase.Off) continue;
				double back = v.Feedback == 0 ? 0 : (v.First.Last + v.First.Before) * Math.Pow(2, v.Feedback - 7);
				double first = Play(v.First, v, back);
				(v.First.Before, v.First.Last) = (v.First.Last, first);
				double second = Play(v.Second, v, v.Adds ? 0 : first * 4);
				sum += (drums && i == 6 ? 2 : 1) * (v.Adds ? first + second : second);
			}
			return (short)Math.Max(-32767, Math.Min(32767, sum * 5000));
		}
	}
}
