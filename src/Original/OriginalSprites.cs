// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The positions on the sheets are known from CivOne's MapTile and Unit sprites (CC0, Stefan
// Wouters and contributors), by way of the version Scifilization removed in fc169d7b.

using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;

using static CivOne.Enums.Direction;

namespace CivOne.Original
{
	// Cuts sprites from the original sheets. Null means there is none, and the caller draws
	// Scifilization's.
	internal static class OriginalSprites
	{
		private const byte SheetBackground = 3;   // behind the specials, huts, cities

		private static readonly Direction[] Cross = { North, East, South, West };
		private static readonly Direction[] Clockwise = { North, NorthEast, East, SouthEast, South, SouthWest, West, NorthWest };

		private static Bytemap? Cut(string sheet, int x, int y, int size = 16, byte transparent = 0) =>
			OriginalPalette.Active && OriginalArt.Picture(sheet) is OriginalPicture picture
				? Recolour(picture.Slice(x, y, size, size).ColourReplace(transparent, 0)) : null;

		private static Bytemap Recolour(Bytemap sprite)
		{
			for (int y = 0; y < sprite.Height; y++)
			for (int x = 0; x < sprite.Width; x++)
				sprite[x, y] = OriginalPalette.Slot(sprite[x, y]);
			return sprite;
		}

		private static Bytemap? Unit257(int x, int y, byte transparent = 0) => Cut(OriginalArt.Units, x, y, 16, transparent);

		public static bool HasTerrain => OriginalPalette.Active && OriginalArt.Picture(OriginalArt.Terrain) is not null;

		// The terrains of 1991: not the salt flats, nor the forested hills, which are put together.
		private static bool Known(Terrain type) => type >= Terrain.Desert && type <= Terrain.Grassland2;
		public static bool Draws(Terrain type) => HasTerrain && (Known(type) || type == Terrain.ForestedHills || type == Terrain.SaltFlat);

		public static Bytemap? LandBase() => HasTerrain ? Unit257(0, 64) : null;
		public static Bytemap? OceanBase() => Cut(OriginalArt.Terrain, 0, 160);
		// A glass pipe on grey footings, drawn for this fork: the tubes are Scifilization's.
		internal static Bytemap Tube(Direction directions)
		{
			var output = new Bytemap(16, 16);
			void Dot(int x, int y, byte colour) { if (x >= 0 && y >= 0 && x < 16 && y < 16) output[x, y] = OriginalPalette.Slot(colour); }

			// Shadow and rim first, then the glass, then its shine, so that the arms run into each other.
			for (int layer = 0; layer < 3; layer++)
			foreach ((Direction way, int dx, int dy) in new[] { (North, 0, -1), (South, 0, 1), (West, -1, 0), (East, 1, 0),
				(NorthEast, 1, -1), (NorthWest, -1, -1), (SouthEast, 1, 1), (SouthWest, -1, 1) })
			{
				if ((directions & way) == 0) continue;
				for (int i = 0; i <= 8; i++)
				{
					int x = (dx < 0 ? 7 : 8) + dx * i, y = (dy < 0 ? 7 : 8) + dy * i;
					bool footing = i == 5;
					if (dx == 0 || dy == 0)
					{
						void Across(int offset, byte colour) { if (dx == 0) Dot(7 + offset, y, colour); else Dot(x, 7 + offset, colour); }
						if (layer == 0) { Across(-1, 8); Across(2, 5); }
						if (layer == 1) { Across(0, footing ? (byte)7 : (byte)11); Across(1, footing ? (byte)8 : (byte)3); }
						if (layer == 2 && !footing) Across(0, i % 4 == 2 ? (byte)15 : (byte)11);
					}
					else
					{
						if (layer == 0) { Dot(x, y - 1, 8); Dot(x, y + 2, 5); }
						if (layer == 1) { Dot(x, y, footing ? (byte)7 : (byte)11); Dot(x, y + 1, footing ? (byte)8 : (byte)3); }
						if (layer == 2 && i % 4 == 2) Dot(x, y, 15);
					}
				}
			}

			// The station where the tubes meet.
			string[] station = { ".5555.", "57F778", "5FBB38", "57BB38", "573388", ".5885." };
			for (int y = 0; y < 6; y++)
			for (int x = 0; x < 6; x++)
				if (station[y][x] != '.') Dot(5 + x, 5 + y, System.Convert.ToByte(station[y][x].ToString(), 16));
			return output;
		}

		public static Bytemap? River(Direction directions) => HasTerrain ? Unit257(((int)directions & 15) * 16, 80) : null;

		// The four neighbours of the same terrain choose the picture.
		public static Bytemap? Land(Terrain type, Direction directions)
		{
			if (type == Terrain.ForestedHills) return ForestedHills(directions);
			if (type == Terrain.SaltFlat) return SaltFlat(directions);
			if (!Known(type)) return null;
			if (type == Terrain.Grassland2) type = Terrain.Grassland1;
			return Cut(OriginalArt.Terrain, ((int)directions & 15) * 16, (int)type * 16);
		}

		// The original desert, bleached, with the cracks of a dry lake.
		private static Bytemap? SaltFlat(Direction directions)
		{
			if (Land(Terrain.Desert, directions) is not Bytemap output) return null;
			for (int y = 0; y < 16; y++)
			for (int x = 0; x < 16; x++)
			{
				int sand = output[x, y] - OriginalPalette.First;
				if (sand <= 0) continue;
				bool crack = (x + (y / 5 % 2) * 4) % 8 == 2 + y % 5 / 3 || y % 5 == 4 && x % 8 != 5;
				output[x, y] = OriginalPalette.Slot((byte)(crack ? 21 : sand switch { 62 or 83 => 15, 84 => 17, 85 => 18, _ => 19 }));
			}
			return output;
		}

		// Three clumps cut from the forest: the whole forest would hide the hill.
		private static Bytemap? ForestedHills(Direction directions)
		{
			if (Land(Terrain.Hills, directions) is not Bytemap output || Land(Terrain.Forest, directions) is not Bytemap trees) return null;
			for (int y = 0; y < 16; y++)
			for (int x = 0; x < 16; x++)
				if (trees[x, y] != 0 && (Clump(x - 4, y - 3) || Clump(x - 11, y - 6) || Clump(x - 5, y - 12)))
					output[x, y] = trees[x, y];
			return output;
		}

		private static bool Clump(int x, int y) => x * x + y * y <= 9;

		// One ridge runs through bare and forested hills.
		public static bool SameRidge(Terrain a, Terrain b) => HasTerrain && IsHill(a) && IsHill(b);
		private static bool IsHill(Terrain type) => type == Terrain.Hills || type == Terrain.ForestedHills;

		public static Bytemap? Coast(Direction land, Direction rivers)
		{
			if (!HasTerrain) return null;
			Bytemap output = new Bytemap(16, 16);
			if (!CoastCorner(output, land))
			{
				CoastEdges(output, land);
				if (land.And(NorthWest) && land.Not(North | West)) Quarter(output, 32, 0, 0);
				if (land.And(NorthEast) && land.Not(North | East)) Quarter(output, 40, 8, 0);
				if (land.And(SouthWest) && land.Not(South | West)) Quarter(output, 32, 0, 8);
				if (land.And(SouthEast) && land.Not(South | East)) Quarter(output, 40, 8, 8);
			}
			for (int i = 0; i < Cross.Length; i++)
				if (rivers.And(Cross[i])) output.AddLayer(Cut(OriginalArt.Terrain, 128 + i * 16, 176)!);
			return output;
		}

		private static void Quarter(Bytemap output, int sheetX, int x, int y) =>
			output.AddLayer(Cut(OriginalArt.Terrain, sheetX, 176 + y, 8)!, x, y);

		private static bool CoastCorner(Bytemap output, Direction land)
		{
			int x =
				land.And(South | East) && land.Not(North | West | SouthWest | NorthEast) ? 224 :
				land.And(North | West) && land.Not(South | East | NorthEast | SouthWest) ? 240 :
				land.And(North | East) && land.Not(South | West | NorthWest | SouthEast) ? 256 :
				land.And(South | West) && land.Not(North | East | SouthEast | NorthWest) ? 272 : -1;
			if (x < 0 || Cut(OriginalArt.Coast, x, 100) is not Bytemap corner) return false;
			output.AddLayer(corner);
			return true;
		}

		private static void CoastEdges(Bytemap output, Direction land)
		{
			if (land.And(North))
			{
				Quarter(output, land.And(West) ? 80 : land.And(NorthWest) ? 96 : 64, 0, 0);
				Quarter(output, land.And(East) ? 88 : land.And(NorthEast) ? 56 : 24, 8, 0);
			}
			if (land.And(East))
			{
				Quarter(output, land.And(North) ? 88 : land.And(NorthEast) ? 104 : 72, 8, 0);
				Quarter(output, land.And(South) ? 88 : land.And(SouthEast) ? 56 : 24, 8, 8);
			}
			if (land.And(South))
			{
				Quarter(output, land.And(West) ? 80 : land.And(SouthWest) ? 48 : 16, 0, 8);
				Quarter(output, land.And(East) ? 88 : land.And(SouthEast) ? 104 : 72, 8, 8);
			}
			if (land.And(West))
			{
				Quarter(output, land.And(North) ? 80 : land.And(NorthWest) ? 48 : 16, 0, 0);
				Quarter(output, land.And(South) ? 80 : land.And(SouthWest) ? 96 : 64, 0, 8);
			}
		}

		// By what the special IS here, not by terrain: Scifilization put iron in the mountains,
		// where the 1991 sheet has gold, and gold in the rivers.
		public static Bytemap? Special(Terrain type)
		{
			switch (type)
			{
				case Terrain.Grassland1:
				case Terrain.Grassland2:
					return Cut(OriginalArt.Units, 152, 40, 8, SheetBackground) is Bytemap shield
						? new Bytemap(16, 16).AddLayer(shield, 4, 4) : null;
				case Terrain.Mountains: return NewArt.Map("Iron");
				case Terrain.River: return SpecialOf(Terrain.Mountains);   // gold
				case Terrain.Desert: return SpecialOf(Terrain.Swamp);      // oil
				case Terrain.ForestedHills: return SpecialOf(Terrain.Hills);   // coal
				default: return SpecialOf(type);
			}
		}

		public static Bytemap? Oasis() => SpecialOf(Terrain.Desert);

		private static Bytemap? SpecialOf(Terrain row) => Known(row) ? Unit257((int)row * 16, 112, SheetBackground) : null;

		public static Bytemap? Irrigation() => Unit257(64, 32);
		public static Bytemap? Mine() => Unit257(80, 32);
		public static Bytemap? Pollution() => Unit257(96, 32);
		public static Bytemap? Fortress() => Unit257(224, 112, SheetBackground);
		public static Bytemap? Hut() => Unit257(240, 112, SheetBackground);
		public static Bytemap? Fortify() => Unit257(208, 112, SheetBackground);

		public static Bytemap? Road(Direction directions) => Spokes(directions, 0, 48, 6);
		public static Bytemap? RailRoad(Direction directions) => Spokes(directions, 128, 96, 5);

		private static Bytemap? Spokes(Direction directions, int x, int y, byte dot)
		{
			if (!OriginalPalette.Active) return null;
			Bytemap output = new Bytemap(16, 16);
			if (directions == None) return output.FillRectangle(7, 7, 2, 2, OriginalPalette.Slot(dot));
			for (int i = 0; i < Clockwise.Length; i++)
				if (directions.And(Clockwise[i])) output.AddLayer(Unit257(x + i * 16, y)!);
			return output;
		}

		public static Bytemap? Fog(Direction directions)
		{
			if (!OriginalPalette.Active) return null;
			Bytemap output = new Bytemap(16, 16);
			for (int i = 0; i < Cross.Length; i++)
				if (directions.And(Cross[i])) output.AddLayer(Unit257(80 + i * 16, 128)!);
			return output;
		}

		public static Bytemap? Explosion(int frame) => Unit257(frame * 16, 96, 9);

		// The first 28 units are the original ones, in the original order. Some of the others
		// have a drawing of our own in the same style.
		public static bool HasUnit(UnitType type) => OriginalPalette.Active && ((int)Art(type) < 28 || NewUnitArt.Has(type));
		private static UnitType Art(UnitType type) => type == UnitType.SeaCaravan ? UnitType.Sail : type;

		public static Bytemap? Unit(UnitType type, int player)
		{
			if (!HasUnit(type)) return null;
			int id = (int)Art(type);
			byte light = OriginalPalette.Light(player), dark = OriginalPalette.Dark(player);
			Bytemap unit = NewUnitArt.Has(type) ? NewUnitArt.Draw(type)
				: OriginalArt.Picture(OriginalArt.Units)!.Slice(id % 20 * 16, id < 20 ? 160 : 176, 16, 16)
					.FillRectangle(0, 0, 16, 1, 0)
					.FillRectangle(0, 1, 1, 15, 0);
			// Details that would vanish on a white or grey unit get another colour.
			if (light == 15) unit.ColourReplace(15, 11);
			else if (dark == 8) unit.ColourReplace(7, 3);
			for (int y = 0; y < 16; y++)
			for (int x = 0; x < 16; x++)
				unit[x, y] = unit[x, y] == 10 ? light : unit[x, y] == 2 ? dark : unit[x, y];
			return Recolour(unit);
		}

		public static TextSettings UnitLetter(int player)
		{
			TextSettings text = TextSettings.UnitText();
			text.Colour = OriginalPalette.Slot((byte)(OriginalPalette.Light(player) == 15 ? 9 : 15));
			return text.WithShadow(OriginalPalette.Slot(5));
		}

		// A city's size as the original wrote it on the square.
		public static Bytemap? CitySize(int size) => Text($"{size}", 0, 5);
		public static Bytemap? CityName(string name) => Text(name, 0, 11, 5);
		public static Bytemap? SmallText(string text, byte colour) => Text(text, 1, colour);

		// The unhappy citizen that stands in for the size while a city riots.
		public static Bytemap? Rioter() => OriginalPalette.Active
			? Recolour(OriginalArt.Picture(OriginalArt.Units)!.Slice(32, 128, 8, 12)) : null;

		private static readonly string[] _percent = { "1 1", "  1", " 1 ", "1  ", "1 1" };

		// The small original font has no percent sign.
		private static Bytemap Letter(OriginalFont font, char c, byte colour)
		{
			if (c != '%' || font.FontHeight > 6) return font.GetLetter(c, colour);
			Bytemap output = new Bytemap(3, 5);
			for (int y = 0; y < 5; y++)
			for (int x = 0; x < 3; x++)
				if (_percent[y][x] == '1') output[x, y] = colour;
			return output;
		}

		// Null when a letter is not in the original font.
		private static Bytemap? Text(string text, int face, byte colour, byte shadow = 0)
		{
			if (!OriginalPalette.Active || OriginalArt.Fonts is not OriginalFont[] fonts || face >= fonts.Length) return null;
			OriginalFont font = fonts[face];
			int width = 1;
			foreach (char c in text)
			{
				if (c < font.FirstChar || c > font.LastChar) return null;
				width += Letter(font, c, 1).Width + 1;
			}
			Bytemap output = new Bytemap(width, font.FontHeight + 1);
			for (int pass = shadow == 0 ? 1 : 0, x = 0; pass < 2; pass++, x = 0)
			foreach (char c in text)
			{
				Bytemap letter = Letter(font, c, OriginalPalette.Slot(pass == 0 ? shadow : colour));
				output.AddLayer(letter, x, 1 - pass);
				x += letter.Width + 1;
			}
			return output;
		}

		// The city square without its number.
		// Glass over the city: K outline, c light, T shaded, W shine, g base; '.' is the owner's colour.
		private static readonly string[] _dome =
		{
			"....KKKK....",
			"..KKccccKK..",
			".KcWccccccK.",
			".KWccccccTK.",
			"KcWcccccccTK",
			"KcccccccccTK",
			"KcccccccccTK",
			"KcccccccccTK",
			"KccccccccTTK",
			"KTccccccTTTK",
			"KggggggggggK",
			".KKKKKKKKKK.",
		};

		// 1991 had no aliens: its city square, with a dome in place of the streets.
		public static Bytemap? DomeCity(int player, bool garrison)
		{
			if (!OriginalPalette.Active) return null;
			Bytemap output = new Bytemap(16, 16);
			if (garrison) output.FillRectangle(0, 0, 16, 16, 5);
			output.FillRectangle(1, 1, 14, 14, 15)
				.FillRectangle(2, 1, 13, 13, OriginalPalette.Dark(player))
				.FillRectangle(2, 2, 12, 12, OriginalPalette.Light(player));
			for (int y = 0; y < 12; y++)
			for (int x = 0; x < 12; x++)
				if (_dome[y][x] != '.')
					output[x + 2, y + 2] = _dome[y][x] switch { 'K' => 5, 'c' => 11, 'T' => 3, 'W' => 15, _ => 7 };
			return Recolour(output);
		}

		public static Bytemap? City(int player, bool garrison)
		{
			if (!OriginalPalette.Active) return null;
			byte light = OriginalPalette.Light(player), dark = OriginalPalette.Dark(player);
			Bytemap output = new Bytemap(16, 16);
			if (garrison) output.FillRectangle(0, 0, 16, 16, 5);
			output.FillRectangle(1, 1, 14, 14, 15)
				.FillRectangle(2, 1, 13, 13, dark)
				.FillRectangle(2, 2, 12, 12, light)
				.AddLayer(OriginalArt.Picture(OriginalArt.Units)!.Slice(192, 112, 16, 16)
					.ColourReplace(SheetBackground, 0).ColourReplace(5, dark));
			return Recolour(output);
		}

		// ─── the city screen ─────────────────────────────────────────────────────

		public enum Icon { Food, Shield, Trade, Tax, Science, Unhappy, Luxury, FoodLoss, ShieldLoss, TradeLoss }

		private static readonly (int x, int y)[] _iconPlaces =
			{ (128, 32), (136, 32), (144, 32), (152, 32), (128, 40), (136, 40), (144, 40), (128, 32), (136, 32), (144, 32) };

		// SP299 also has the panel pattern and the small building pictures.
		public static bool HasCityScreen => OriginalPalette.Active && OriginalArt.Picture(OriginalArt.Coast) is not null && OriginalArt.Fonts is not null;

		public static Bytemap? CityIcon(Icon icon)
		{
			if (!OriginalPalette.Active) return null;
			Bytemap sprite = OriginalArt.Picture(OriginalArt.Units)!.Slice(_iconPlaces[(int)icon].x, _iconPlaces[(int)icon].y, 8, 8)
				.ColourReplace(SheetBackground, 0);
			// What is lost is black.
			if (icon >= Icon.FoodLoss)
				for (int y = 0; y < 8; y++)
				for (int x = 0; x < 8; x++)
					if (sprite[x, y] is not 0 and not 5) sprite[x, y] = icon == Icon.FoodLoss || sprite[x, y] == 15 ? (byte)5 : sprite[x, y];
			return Recolour(sprite);
		}

		public static Bytemap? SmokeStack() => OriginalPalette.Active
			? Recolour(OriginalArt.Picture(OriginalArt.Units)!.Slice(50, 32, 12, 14).ColourReplace(SheetBackground, 0)) : null;

		public static Bytemap? Citizen(Citizen citizen)
		{
			if (!OriginalPalette.Active) return null;
			// Scifilization's artist is new: an entertainer in other clothes.
			bool artist = citizen == Enums.Citizen.Artist;
			Bytemap sprite = OriginalArt.Picture(OriginalArt.Units)!.Slice((artist ? (int)Enums.Citizen.Entertainer : (int)citizen) * 8, 128, 8, 16);
			if (artist) sprite.ColourReplace(15, 13);
			return Recolour(sprite);
		}

		public static Bytemap? Lamp(int stage) =>
			OriginalArt.Picture(OriginalArt.Units) is OriginalPicture sheet && stage is >= 0 and <= 3
				? Recolour(sheet.Slice(128 + 8 * stage, 48, 8, 8)) : null;

		public static Bytemap BluePanel(int width, int height) =>
			Panel(width, height, OriginalArt.Picture(OriginalArt.Coast)!.Slice(288, 120, 32, 16).ColourReplace(7, 57).ColourReplace(22, 9));

		public static Bytemap GreyPanel(int width, int height) =>
			Panel(width, height, OriginalArt.Picture(OriginalArt.Coast)!.Slice(288, 120, 32, 16));

		private static Bytemap Panel(int width, int height, Bytemap tile)
		{
			Recolour(tile);
			Bytemap output = new Bytemap(width, height);
			for (int y = 0; y < height; y++)
			for (int x = 0; x < width; x++)
				output[x, y] = tile[x % 32, y % 16];
			return output;
		}

		private static readonly byte[,] _sellMark =
		{
			{ 0, 0, 5, 5, 5, 0, 0 },
			{ 0, 5, 15, 15, 15, 5, 0 },
			{ 5, 15, 12, 12, 12, 15, 5 },
			{ 5, 15, 12, 12, 12, 15, 5 },
			{ 0, 5, 15, 15, 15, 5, 0 },
			{ 0, 0, 5, 5, 5, 0, 0 },
		};

		public static Bytemap SellMark()
		{
			Bytemap output = new Bytemap(7, 6);
			for (int y = 0; y < 6; y++)
			for (int x = 0; x < 7; x++) output[x, y] = _sellMark[y, x];
			return Recolour(output);
		}

		// Column and row on SP299. By name: Scifilization's own buildings borrow these numbers.
		private static readonly System.Collections.Generic.Dictionary<string, (int column, int row)> _buildingPlaces = new()
		{
			["Palace"] = (0, 0), ["Barracks"] = (0, 1), ["Granary"] = (0, 2), ["Temple"] = (0, 3), ["MarketPlace"] = (0, 4),
			["Library"] = (1, 0), ["Courthouse"] = (1, 1), ["CityWalls"] = (1, 2), ["Aqueduct"] = (1, 3), ["Bank"] = (1, 4),
			["Cathedral"] = (2, 0), ["University"] = (2, 1), ["MassTransit"] = (2, 2), ["Colosseum"] = (2, 3), ["Factory"] = (2, 4),
			["MfgPlant"] = (3, 0), ["SdiDefense"] = (3, 1), ["RecyclingCenter"] = (3, 2), ["PowerPlant"] = (3, 3), ["HydroPlant"] = (3, 4),
			["NuclearPlant"] = (4, 0), ["Pyramids"] = (4, 1), ["HangingGardens"] = (4, 2), ["Colossus"] = (4, 3), ["Lighthouse"] = (4, 4),
			["GreatLibrary"] = (5, 0), ["Oracle"] = (5, 1), ["GreatWall"] = (5, 2), ["MagellansExpedition"] = (5, 3), ["MichelangelosChapel"] = (5, 4),
			["CopernicusObservatory"] = (6, 0), ["ShakespearesTheatre"] = (6, 1), ["IsaacNewtonsCollege"] = (6, 2), ["JSBachsCathedral"] = (6, 3),
			["DarwinsVoyage"] = (6, 4), ["HooverDam"] = (7, 0), ["WomensSuffrage"] = (7, 1), ["ManhattanProject"] = (7, 2),
			["UnitedNations"] = (7, 3), ["ApolloProgram"] = (7, 4), ["SETIProgram"] = (0, 5), ["CureForCancer"] = (1, 5),
		};

		// Null for the buildings and wonders that neither the original nor we have drawn.
		public static Bytemap? BuildingIcon(IProduction building)
		{
			if (!HasCityScreen) return null;
			string name = building is Wonders.HumanGenomeProject && Game.OriginalTree ? "SETIProgram" : building.GetType().Name;
			if (NewArt.Icon(name) is Bytemap own) return own;
			if (!_buildingPlaces.TryGetValue(name, out var at)) return null;
			Bytemap icon = OriginalArt.Picture(OriginalArt.Coast)!.Slice(160 + 19 * at.column, 50 + 10 * at.row, 20, 10).ColourReplace(0, 5);
			return Recolour(icon.FillRectangle(0, 0, 1, 10, 0).FillRectangle(19, 0, 1, 10, 0));
		}
	}
}
