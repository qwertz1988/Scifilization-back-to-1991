// SPDX-License-Identifier: GPL-3.0-or-later

using System;

namespace CivOne.Original
{
	// As much of an 8086 as the sound drivers of 1991 need. They are programs, not data: the tunes
	// come out only by running them.
	internal sealed class Cpu8086
	{
		private const int AX = 0, CX = 1, DX = 2, BX = 3, SP = 4, BP = 5, SI = 6, DI = 7, ES = 0, CS = 1, SS = 2, DS = 3;
		private const ushort BackSegment = 0xF000, BackOffset = 0xFFF0;   // where a call returns to
		private const int Limit = 2000000;   // instructions a call may take

		internal readonly byte[] Memory = new byte[0x100000];
		private readonly ushort[] _r = new ushort[8], _s = new ushort[4];
		private bool _cf, _pf, _af, _zf, _sf, _of, _df, _if;
		private ushort _ip;
		private int _override = -1;

		internal Func<int, byte> In = _ => 0;
		internal Action<int, byte> Out = (_, _) => { };

		// Calls a far function with its arguments on the stack.
		internal ushort Call(ushort segment, ushort offset, params ushort[] arguments)
		{
			(_s[SS], _r[SP]) = (0x9000, 0xFFF0);
			_df = false;
			for (int i = arguments.Length - 1; i >= 0; i--) Push(arguments[i]);
			Push(BackSegment);
			Push(BackOffset);
			(_s[CS], _ip) = (segment, offset);
			for (int i = 0; i < Limit; i++)
			{
				if (_s[CS] == BackSegment && _ip == BackOffset) return _r[AX];
				Step();
			}
			throw new InvalidOperationException("the sound driver does not return");
		}

		private static int At(ushort segment, int offset) => ((segment << 4) + (offset & 0xFFFF)) & 0xFFFFF;
		private int Read(bool wide, int address) => wide ? Memory[address] | Memory[(address + 1) & 0xFFFFF] << 8 : Memory[address];
		private void Write(bool wide, int address, int value)
		{
			Memory[address] = (byte)value;
			if (wide) Memory[(address + 1) & 0xFFFFF] = (byte)(value >> 8);
		}
		private byte Fetch() => Memory[At(_s[CS], _ip++)];
		private ushort FetchWord() => (ushort)(Fetch() | Fetch() << 8);
		private int FetchValue(bool wide) => wide ? FetchWord() : Fetch();
		private int Reg(bool wide, int i) => wide ? _r[i] : i < 4 ? _r[i] & 0xFF : _r[i - 4] >> 8;
		private void SetReg(bool wide, int i, int value)
		{
			if (wide) _r[i] = (ushort)value;
			else if (i < 4) _r[i] = (ushort)((_r[i] & 0xFF00) | (value & 0xFF));
			else _r[i - 4] = (ushort)((_r[i - 4] & 0xFF) | (value & 0xFF) << 8);
		}
		private void Push(int value) { _r[SP] -= 2; Write(true, At(_s[SS], _r[SP]), value); }
		private ushort Pop() { int v = Read(true, At(_s[SS], _r[SP])); _r[SP] += 2; return (ushort)v; }
		private ushort Segment(int usual) => _s[_override >= 0 ? _override : usual];

		// The operand of a mod/rm byte: a register, or a place in memory.
		private int _reg, _rm, _address;
		private ushort _offset;
		private bool _inRegister;

		private void ModRm()
		{
			byte b = Fetch();
			int mod = b >> 6;
			(_reg, _rm, _inRegister) = (b >> 3 & 7, b & 7, mod == 3);
			if (_inRegister) return;
			int segment = DS, at;
			switch (_rm)
			{
				case 0: at = _r[BX] + _r[SI]; break;
				case 1: at = _r[BX] + _r[DI]; break;
				case 2: at = _r[BP] + _r[SI]; segment = SS; break;
				case 3: at = _r[BP] + _r[DI]; segment = SS; break;
				case 4: at = _r[SI]; break;
				case 5: at = _r[DI]; break;
				case 6 when mod == 0: at = FetchWord(); break;
				case 6: at = _r[BP]; segment = SS; break;
				default: at = _r[BX]; break;
			}
			if (mod == 1) at += (sbyte)Fetch(); else if (mod == 2) at += FetchWord();
			_offset = (ushort)at;
			_address = At(Segment(segment), _offset);
		}
		private int Operand(bool wide) => _inRegister ? Reg(wide, _rm) : Read(wide, _address);
		private void SetOperand(bool wide, int value) { if (_inRegister) SetReg(wide, _rm, value); else Write(wide, _address, value); }

		private int Flags(bool wide, int value)
		{
			value &= wide ? 0xFFFF : 0xFF;
			(_zf, _sf) = (value == 0, (value & (wide ? 0x8000 : 0x80)) != 0);
			int p = value & 0xFF; p ^= p >> 4; p ^= p >> 2; p ^= p >> 1;
			_pf = (p & 1) == 0;
			return value;
		}
		private int Add(bool wide, int a, int b, int carry)
		{
			int r = a + b + carry, top = wide ? 0x8000 : 0x80;
			(_cf, _of, _af) = (r >= top * 2, ((a ^ r) & (b ^ r) & top) != 0, ((a ^ b ^ r) & 16) != 0);
			return Flags(wide, r);
		}
		private int Sub(bool wide, int a, int b, int borrow)
		{
			int r = a - b - borrow, top = wide ? 0x8000 : 0x80;
			(_cf, _of, _af) = (r < 0, ((a ^ b) & (a ^ r) & top) != 0, ((a ^ b ^ r) & 16) != 0);
			return Flags(wide, r);
		}
		private int Logic(bool wide, int r) { _cf = _of = _af = false; return Flags(wide, r); }

		private int Alu(int what, bool wide, int a, int b) => what switch
		{
			0 => Add(wide, a, b, 0),
			1 => Logic(wide, a | b),
			2 => Add(wide, a, b, _cf ? 1 : 0),
			3 => Sub(wide, a, b, _cf ? 1 : 0),
			4 => Logic(wide, a & b),
			6 => Logic(wide, a ^ b),
			_ => Sub(wide, a, b, 0),
		};

		private int Shift(int what, bool wide, int a, int count)
		{
			int bits = wide ? 16 : 8, top = 1 << (bits - 1), mask = top * 2 - 1;
			for (int i = 0; i < count; i++)
			{
				bool carry = _cf;
				int before = a;
				switch (what)
				{
					case 0: _cf = (a & top) != 0; a = a << 1 | (_cf ? 1 : 0); break;
					case 1: _cf = (a & 1) != 0; a = a >> 1 | (_cf ? top : 0); break;
					case 2: _cf = (a & top) != 0; a = a << 1 | (carry ? 1 : 0); break;
					case 3: _cf = (a & 1) != 0; a = a >> 1 | (carry ? top : 0); break;
					case 5: _cf = (a & 1) != 0; a >>= 1; break;
					case 7: _cf = (a & 1) != 0; a = a >> 1 | (a & top); break;
					default: _cf = (a & top) != 0; a <<= 1; break;
				}
				a &= mask;
				_of = ((a ^ before) & top) != 0;
			}
			if (count > 0 && what >= 4) Flags(wide, a);
			return a;
		}

		private bool Condition(int what)
		{
			bool r = (what >> 1) switch
			{
				0 => _of, 1 => _cf, 2 => _zf, 3 => _cf || _zf, 4 => _sf, 5 => _pf, 6 => _sf != _of, _ => _zf || _sf != _of,
			};
			return r != ((what & 1) != 0);
		}

		private int FlagWord
		{
			get => (_cf ? 1 : 0) | 2 | (_pf ? 4 : 0) | (_af ? 16 : 0) | (_zf ? 64 : 0) | (_sf ? 128 : 0) | (_if ? 512 : 0) | (_df ? 1024 : 0) | (_of ? 2048 : 0);
			set => (_cf, _pf, _af, _zf, _sf, _if, _df, _of) = ((value & 1) != 0, (value & 4) != 0, (value & 16) != 0, (value & 64) != 0, (value & 128) != 0, (value & 512) != 0, (value & 1024) != 0, (value & 2048) != 0);
		}

		private void Text(int op, bool wide)
		{
			int step = (wide ? 2 : 1) * (_df ? -1 : 1);
			int from = At(Segment(DS), _r[SI]), to = At(_s[ES], _r[DI]);
			switch (op & 0xFE)
			{
				case 0xA4: Write(wide, to, Read(wide, from)); _r[SI] += (ushort)step; _r[DI] += (ushort)step; break;
				case 0xA6: Sub(wide, Read(wide, from), Read(wide, to), 0); _r[SI] += (ushort)step; _r[DI] += (ushort)step; break;
				case 0xAA: Write(wide, to, _r[AX]); _r[DI] += (ushort)step; break;
				case 0xAC: SetReg(wide, AX, Read(wide, from)); _r[SI] += (ushort)step; break;
				default: Sub(wide, Reg(wide, AX), Read(wide, to), 0); _r[DI] += (ushort)step; break;
			}
		}

		private void Step()
		{
			_override = -1;
			int repeat = 0;
			byte op;
			while (true)
			{
				op = Fetch();
				if (op is 0x26 or 0x2E or 0x36 or 0x3E) _override = op >> 3 & 3;
				else if (op is 0xF2 or 0xF3) repeat = op;
				else break;
			}
			bool wide = (op & 1) != 0;
			int a, b;

			if (op < 0x40 && (op & 7) < 6)
			{
				int what = op >> 3;
				if ((op & 4) != 0)
				{
					a = Alu(what, wide, Reg(wide, AX), FetchValue(wide));
					if (what != 7) SetReg(wide, AX, a);
					return;
				}
				ModRm();
				bool toRegister = (op & 2) != 0;
				(a, b) = toRegister ? (Reg(wide, _reg), Operand(wide)) : (Operand(wide), Reg(wide, _reg));
				a = Alu(what, wide, a, b);
				if (what == 7) return;
				if (toRegister) SetReg(wide, _reg, a); else SetOperand(wide, a);
				return;
			}
			if (op >= 0x70 && op < 0x80) { a = (sbyte)Fetch(); if (Condition(op & 15)) _ip += (ushort)a; return; }
			switch (op & 0xF8)
			{
				case 0x40: case 0x48:
					bool carry = _cf;
					_r[op & 7] = (ushort)(op < 0x48 ? Add(true, _r[op & 7], 1, 0) : Sub(true, _r[op & 7], 1, 0));
					_cf = carry;
					return;
				case 0x50: Push(_r[op & 7]); return;
				case 0x58: _r[op & 7] = Pop(); return;
				case 0x90: (_r[AX], _r[op & 7]) = (_r[op & 7], _r[AX]); return;
				case 0xB0: SetReg(false, op & 7, Fetch()); return;
				case 0xB8: _r[op & 7] = FetchWord(); return;
			}
			switch (op)
			{
				case 0x06: case 0x0E: case 0x16: case 0x1E: Push(_s[op >> 3]); break;
				case 0x07: case 0x17: case 0x1F: _s[op >> 3] = Pop(); break;
				case 0x80: case 0x81: case 0x82: case 0x83:
					ModRm();
					a = Operand(wide);
					b = op == 0x81 ? FetchWord() : op == 0x83 ? (ushort)(sbyte)Fetch() : Fetch();
					a = Alu(_reg, wide, a, b);
					if (_reg != 7) SetOperand(wide, a);
					break;
				case 0x84: case 0x85: ModRm(); Logic(wide, Operand(wide) & Reg(wide, _reg)); break;
				case 0x86: case 0x87: ModRm(); a = Operand(wide); SetOperand(wide, Reg(wide, _reg)); SetReg(wide, _reg, a); break;
				case 0x88: case 0x89: ModRm(); SetOperand(wide, Reg(wide, _reg)); break;
				case 0x8A: case 0x8B: ModRm(); SetReg(wide, _reg, Operand(wide)); break;
				case 0x8C: ModRm(); SetOperand(true, _s[_reg & 3]); break;
				case 0x8D: ModRm(); _r[_reg] = _offset; break;
				case 0x8E: ModRm(); _s[_reg & 3] = (ushort)Operand(true); break;
				case 0x8F: ModRm(); SetOperand(true, Pop()); break;
				case 0x98: _r[AX] = (ushort)(sbyte)_r[AX]; break;
				case 0x99: _r[DX] = (ushort)((_r[AX] & 0x8000) != 0 ? 0xFFFF : 0); break;
				case 0x9A: a = FetchWord(); b = FetchWord(); Push(_s[CS]); Push(_ip); (_ip, _s[CS]) = ((ushort)a, (ushort)b); break;
				case 0x9C: Push(FlagWord); break;
				case 0x9D: FlagWord = Pop(); break;
				case 0x9E: a = _r[AX] >> 8; FlagWord = (FlagWord & 0xFF00) | a; break;
				case 0x9F: SetReg(false, 4, FlagWord); break;
				case 0xA0: case 0xA1: SetReg(wide, AX, Read(wide, At(Segment(DS), FetchWord()))); break;
				case 0xA2: case 0xA3: Write(wide, At(Segment(DS), FetchWord()), _r[AX]); break;
				case 0xA8: case 0xA9: Logic(wide, Reg(wide, AX) & FetchValue(wide)); break;
				case 0xA4: case 0xA5: case 0xA6: case 0xA7: case 0xAA: case 0xAB: case 0xAC: case 0xAD: case 0xAE: case 0xAF:
					if (repeat == 0) { Text(op, wide); break; }
					while (_r[CX] != 0)
					{
						_r[CX]--;
						Text(op, wide);
						if ((op & 0xF6) == 0xA6 && _zf != (repeat == 0xF3)) break;
					}
					break;
				case 0xC2: a = FetchWord(); _ip = Pop(); _r[SP] += (ushort)a; break;
				case 0xC3: _ip = Pop(); break;
				case 0xC4: case 0xC5: ModRm(); _r[_reg] = (ushort)Read(true, _address); _s[op == 0xC4 ? ES : DS] = (ushort)Read(true, _address + 2); break;
				case 0xC6: case 0xC7: ModRm(); SetOperand(wide, FetchValue(wide)); break;
				case 0xCA: a = FetchWord(); _ip = Pop(); _s[CS] = Pop(); _r[SP] += (ushort)a; break;
				case 0xCB: _ip = Pop(); _s[CS] = Pop(); break;
				case 0xCD: Interrupt(Fetch()); break;
				case 0xCF: _ip = Pop(); _s[CS] = Pop(); FlagWord = Pop(); break;
				case 0xD0: case 0xD1: case 0xD2: case 0xD3:
					ModRm();
					SetOperand(wide, Shift(_reg, wide, Operand(wide), op < 0xD2 ? 1 : _r[CX] & 0xFF));
					break;
				case 0xD7: SetReg(false, AX, Memory[At(Segment(DS), _r[BX] + (_r[AX] & 0xFF))]); break;
				case 0xE0: a = (sbyte)Fetch(); if (--_r[CX] != 0 && !_zf) _ip += (ushort)a; break;
				case 0xE1: a = (sbyte)Fetch(); if (--_r[CX] != 0 && _zf) _ip += (ushort)a; break;
				case 0xE2: a = (sbyte)Fetch(); if (--_r[CX] != 0) _ip += (ushort)a; break;
				case 0xE3: a = (sbyte)Fetch(); if (_r[CX] == 0) _ip += (ushort)a; break;
				case 0xE4: case 0xE5: Input(wide, Fetch()); break;
				case 0xE6: case 0xE7: Output(wide, Fetch()); break;
				case 0xEC: case 0xED: Input(wide, _r[DX]); break;
				case 0xEE: case 0xEF: Output(wide, _r[DX]); break;
				case 0xE8: a = FetchWord(); Push(_ip); _ip += (ushort)a; break;
				case 0xE9: a = FetchWord(); _ip += (ushort)a; break;
				case 0xEA: a = FetchWord(); b = FetchWord(); (_ip, _s[CS]) = ((ushort)a, (ushort)b); break;
				case 0xEB: a = (sbyte)Fetch(); _ip += (ushort)a; break;
				case 0xF5: _cf = !_cf; break;
				case 0xF6: case 0xF7: Group3(wide); break;
				case 0xF8: _cf = false; break;
				case 0xF9: _cf = true; break;
				case 0xFA: _if = false; break;
				case 0xFB: _if = true; break;
				case 0xFC: _df = false; break;
				case 0xFD: _df = true; break;
				case 0xFE: case 0xFF: Group5(wide); break;
				default: throw new NotSupportedException($"instruction {op:X2} in a sound driver");
			}
		}

		private void Input(bool wide, int port)
		{
			SetReg(false, AX, In(port));
			if (wide) SetReg(false, 4, In(port + 1));
		}
		private void Output(bool wide, int port)
		{
			Out(port, (byte)_r[AX]);
			if (wide) Out(port + 1, (byte)(_r[AX] >> 8));
		}

		// Nothing of DOS is there. The time of day is all a driver asks for.
		private void Interrupt(int number)
		{
			if (number is not (0x1A or 0x21)) throw new NotSupportedException($"interrupt {number:X2} in a sound driver");
			_cf = false;
			if (number == 0x1A) _r[CX] = _r[DX] = 0;
		}

		private void Group3(bool wide)
		{
			ModRm();
			int a = Operand(wide), bits = wide ? 16 : 8;
			switch (_reg)
			{
				case 0: case 1: Logic(wide, a & FetchValue(wide)); break;
				case 2: SetOperand(wide, ~a); break;
				case 3: SetOperand(wide, Sub(wide, 0, a, 0)); break;
				case 4: case 5:
					long product = _reg == 4 ? (long)Reg(wide, AX) * a : wide ? (long)(short)_r[AX] * (short)a : (sbyte)_r[AX] * (sbyte)a;
					_r[AX] = (ushort)product;
					if (wide) _r[DX] = (ushort)(product >> 16);
					long low = _reg == 4 ? product & ((1L << bits) - 1) : wide ? (short)product : (sbyte)product;
					_cf = _of = low != product;
					break;
				default:
					if (a == 0) throw new DivideByZeroException("in a sound driver");
					long n = wide ? (uint)(_r[DX] << 16 | _r[AX]) : _r[AX], d = a;
					if (_reg == 7) (n, d) = wide ? ((int)n, (short)a) : ((short)n, (sbyte)a);
					if (wide) (_r[AX], _r[DX]) = ((ushort)(n / d), (ushort)(n % d));
					else _r[AX] = (ushort)((n / d & 0xFF) | (n % d & 0xFF) << 8);
					break;
			}
		}

		private void Group5(bool wide)
		{
			ModRm();
			int a = Operand(wide);
			bool carry = _cf;
			switch (_reg)
			{
				case 0: SetOperand(wide, Add(wide, a, 1, 0)); _cf = carry; break;
				case 1: SetOperand(wide, Sub(wide, a, 1, 0)); _cf = carry; break;
				case 2: Push(_ip); _ip = (ushort)a; break;
				case 3: Push(_s[CS]); Push(_ip); (_ip, _s[CS]) = ((ushort)a, (ushort)Read(true, _address + 2)); break;
				case 4: _ip = (ushort)a; break;
				case 5: (_ip, _s[CS]) = ((ushort)a, (ushort)Read(true, _address + 2)); break;
				default: Push(a); break;
			}
		}
	}
}
