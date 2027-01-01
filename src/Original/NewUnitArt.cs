// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// Our own drawings, in the style of 1991, for units the original game did not have.
// One letter is one pixel; tools/unit_art draws the same format for choosing.

using System.Collections.Generic;
using CivOne.Enums;
using CivOne.IO;

namespace CivOne.Original
{
	internal static class NewUnitArt
	{
		// Colour numbers of the original palette. 10 and 2 become the player's colours.
		private const string Letters = ".KWgdbsRrBncTYGeL1234567";   // digits: greys, light to dark
		private static readonly byte[] Inks = { 10, 5, 15, 7, 8, 6, 45, 4, 12, 1, 9, 11, 3, 14, 39, 38, 42, 17, 19, 21, 23, 25, 27, 29 };
		private const byte Light = 10, Dark = 2, White = 15;

		// Aircraft stand on a disc, as the original ones do; the others in a box that fits them.
		private static readonly HashSet<UnitType> OnDisc = new() { UnitType.Dirigible, UnitType.AttackHelicopter, UnitType.StealthBomber, UnitType.Fighter };

		private static readonly Dictionary<UnitType, string[]> Drawings = new()
		{
			[UnitType.Explorer] = new[]
			{
				"...........",
				"...WWW...K.",
				"..WWWWW..K.",
				".WWWWWWW.K.",
				"...sKs...K.",
				"...sss...K.",
				"..bbKbb.sK.",
				".bbbKbbbsK.",
				".b.bbbb..K.",
				".s.KKKK..K.",
				"...bb.bb.K.",
				"...KK.KK.K.",
				"bbKKKbKKKbb",
			},
			[UnitType.Longboat] = new[]
			{
				".............",
				"......K......",
				"..WRWRWRWRW..",
				"..WRWRWRWRW..",
				"..WRWRWRWRW..",
				"...WRWRWRW...",
				".s....K....s.",
				".bb...K...bb.",
				"..bYbRbYbRb..",
				"..bbbbbbbbb..",
				"TTBBBBBBBBBTT",
			},
			[UnitType.Dirigible] = new[]
			{
				".............",
				".............",
				".............",
				"...gggggg....",
				".gWWWWWWggR..",
				".WWWWWWWggRR.",
				".ggWWWWgggRR.",
				".dddggggddR..",
				"...dddddd....",
				"....K..K.....",
				"....bbbb.....",
				".............",
				".............",
			},
			[UnitType.HoverTank] = new[]
			{
				".............",
				"......K......",
				".....ddd.....",
				"....gdKdg....",
				"...ddddddd...",
				".ggggggggggg.",
				".dddKKKKKddd.",
				".KKK.....KKK.",
				".ncn.....ncn.",
				"..n.......n..",
				"bbbbbbbbbbbbb",
			},
			[UnitType.HengeGuardian] = new[]
			{
				"....ggggg....",
				"...gWgggdd...",
				"...gYggYgd...",
				"...ggggggd...",
				".ggggKKKggdd.",
				"gWggggggggddd",
				"ggg.ggggd.ddd",
				"ggd.gggdd.gdd",
				"gg..ggddd..gd",
				"gd..gg.dd..dd",
				"KK..gg.dd..KK",
				"...ggd.gdd...",
				"bbgggdbgdddbb",
			},
			[UnitType.Leviathan] = new[]
			{
				".GGG.........",
				"GGWGG........",
				"GGGGGG.......",
				"RRKGGG.......",
				"...GGG..GG...",
				"...GGG.GGGG..",
				"...GGGGGLLGG.",
				"...GGGGG..GGG",
				"...LGGG....GG",
				"cWWLGGcWWWcGG",
				"TBBBBBBBBBBTT",
			},
			[UnitType.CruiseMissile] = new[]
			{
				".............",
				"..3..........",
				"..23.........",
				"..2221111112.",
				"Yr5544444445.",
				"..56..665....",
				"..5..........",
				".............",
			},
			[UnitType.FusionInf] = new[]
			{
				".............",
				"....WgK......",
				"...WggdK.....",
				"...gKcnK...c.",
				"...ddKKKKKKKc",
				"..WgddgKKKd..",
				".WggdggdK....",
				".ggdKddKK....",
				".gdKWggK.....",
				"..KKggdWgK...",
				"..WggKKggdK..",
				".WgdK..KgdK..",
				"KKKKK..KKKKK.",
			},
			[UnitType.HydroEngineer] = new[]
			{
				".............",
				"......YYYYY..",
				".....YK...K..",
				"....YYK...K..",
				"...YY.K......",
				"..YY.WWW.....",
				"..KK.WBW.....",
				"bKKKKKKKKKKK.",
				".RRRRRRRRRRR.",
				"..KKKKKKKKK..",
				"TTBBBBBBBBBTT",
			},
			[UnitType.Gozira] = new[]
			{
				"....KKKK.....",
				"...KGGGGK.W..",
				"..KGYGGGGKW..",
				".KGGGGGGGGKW.",
				".KKKKRGGGGKW.",
				"..WRRRGGGGKWW",
				".KKKKGGGGGGKW",
				"...KLLGGGGGKW",
				"KKKKLLGGGGGGK",
				"KGGGLLGGGGGGK",
				"KKKLLLGGGGGGK",
				"cWcLLLGGGGGWc",
				"BBWWcBBWWWcBB",
			},
			[UnitType.Harvester] = new[]
			{
				".............",
				".....ggg.....",
				"....gWnng....",
				"....gnnng....",
				"..ddddddddd..",
				".dgYgYgYgYgd.",
				"..KKKKKKKKK..",
				"....K.n.K....",
				"......n......",
				".....nnn.....",
				".....ncn.....",
				"....nncnn....",
				"bbbTBBBBBTbbb",
			},
			[UnitType.ReaperDrone] = new[]
			{
				".............",
				"..........KK.",
				".........KdK.",
				"..KKKK..KdK..",
				".KggggKKddKKK",
				"KgWggggggggdY",
				"KcggggddddddK",
				".KKKKKKKKKKK.",
				"...KRK.K.....",
				"...KRK.......",
				".............",
			},
			[UnitType.Pikemen] = new[]
			{
				"...........WW",
				"..........WW.",
				"...gg....b...",
				"..gggg..b....",
				"..dsKd.b.....",
				"..sss.b......",
				"..RRRsb......",
				".RYYRb.......",
				".RYYsR.......",
				".RRbRR.......",
				"..brrrr......",
				".bKK.rKK.....",
				"bbbKKbKKKbbbb",
			},
			[UnitType.Dragoons] = new[]
			{
				"...KKK.......",
				"..KKKKK......",
				"...ssK.......",
				"..GGGsbKKKKKK",
				".GGGGG...dg..",
				"..GGG...dggg.",
				"..WWW.gdggKgg",
				".dgWWggggg..g",
				"dggWgggggg...",
				"d.gggggggg...",
				"d.g.g..g.g...",
				"..g.g..g..g..",
				"bKKbKKbKKbKKb",
			},
			[UnitType.MachineGunners] = new[]
			{
				".............",
				"..GGG........",
				".GGGGG.......",
				"..ssK........",
				"..sss.KKK....",
				".GGGsKKKKKKKK",
				"GGGGGGsKK....",
				"GGGGG.K.K....",
				"GGGGGK...K...",
				"bbbbbbbbbbbbb",
			},
			[UnitType.MobileSam] = new[]
			{
				"...........g.",
				"WWWWWWWWR.gW.",
				"gggggggg..gW.",
				"WWWWWWWWR.gW.",
				"gggggggg...g.",
				"..dd.dd....d.",
				"..GGGGGG...d.",
				".GGLGGGGGGGG.",
				"GGGGGGGGGGGGG",
				"KKKKKKKKKKKKK",
				"KdKdKdKdKdKdK",
				".KKKKKKKKKKK.",
				"bbbbbbbbbbbbb",
			},
			[UnitType.StealthBomber] = new[]
			{
				".............",
				"......T......",
				".....TKT.....",
				"....TKdKT....",
				"...TKdddKT...",
				"..TKdddddKT..",
				".TKddKdKddKT.",
				"TKdKdKdKdKdKT",
				"TKK.KdKdK.KKT",
				"TK...K.K...KT",
				".............",
				".............",
				".............",
			},
			[UnitType.Fighter] = new[]
			{
				"......K......",
				"......g......",
				".....dgd.....",
				".....gKg.....",
				".....gcg.....",
				"....dgWgd....",
				"...dgggggd...",
				"..dgggWgggd..",
				".dggdgggdggd.",
				".dgd.dgd.dgd.",
				".KK.KdWdK.KK.",
				"...dgdgdgd...",
				"...KK.R.KK...",
			},
			[UnitType.AttackHelicopter] = new[]
			{
				".............",
				".............",
				".KKKKKKKKKKK.",
				"......K......",
				".....GGG.....",
				"....GcWcG....",
				"....GcccG....",
				".dKKGGGGGKKd.",
				".Rd.GGGGG.dR.",
				"....dGGGd....",
				".....KKK.....",
				"....K...K....",
				".............",
			},
		};

		public static bool Has(UnitType type) => Drawings.ContainsKey(type);

		// 16x16 with its frame, in the colour numbers of the original sheet; 0 is transparent.
		public static Bytemap Draw(UnitType type)
		{
			string[] rows = Drawings[type];
			Bytemap tile = new Bytemap(16, 16);
			if (OnDisc.Contains(type)) DrawDisc(tile, rows);
			else DrawBox(tile, rows);
			return tile;
		}

		private static void DrawBox(Bytemap tile, string[] rows)
		{
			int width = rows[0].Length, height = rows.Length;
			int left = 1 + (13 - width) / 2, top = 1 + (13 - height) / 2;
			for (int y = 0; y < height + 2; y++)
			for (int x = 0; x < width + 2; x++)
				tile[left + x, top + y] = x == 0 || y == height + 1 ? White
					: y == 0 || x == width + 1 ? Dark : Ink(rows[y - 1][x - 1]);
		}

		private static void DrawDisc(Bytemap tile, string[] rows)
		{
			for (int y = 1; y < 16; y++)
			for (int x = 1; x < 16; x++)
			{
				if (!InDisc(x, y)) continue;
				byte ink = x >= 2 && x <= 14 && y >= 2 && y <= 14 ? Ink(rows[y - 2][x - 2]) : Light;
				bool edge = !InDisc(x + 1, y) || !InDisc(x - 1, y) || !InDisc(x, y + 1) || !InDisc(x, y - 1);
				tile[x, y] = edge && ink == Light ? x > y ? Dark : White : ink;
			}
		}

		private static bool InDisc(int x, int y) => (x - 8) * (x - 8) + (y - 8) * (y - 8) <= 50;
		private static byte Ink(char letter) => Inks[Letters.IndexOf(letter)];
	}
}
