// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The texts and pictures of the 1991 Civilopedia, for the articles it had. The places on the
// picture sheets are CivOne's (CC0, Stefan Wouters and contributors; terrain by way of
// ChrisWiGit's CivOneX).

using System.Collections.Generic;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Concepts;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Original
{
	internal static class OriginalPedia
	{
		private const string AdvanceTexts = "BLURB0.TXT", CityTexts = "BLURB1.TXT", UnitTexts = "BLURB2.TXT", ConceptTexts = "BLURB4.TXT";
		private const byte PageWhite = 253;

		public static bool Active => OriginalTheme.Active;

		// The article's story, as one paragraph. Null where the original had none. Its second
		// text, on the effect in the game, is left out: the rules here are not those of 1991.
		public static string? Story(ICivilopedia article)
		{
			string? file = article switch
			{
				IAdvance => AdvanceTexts,
				IBuilding or IWonder => CityTexts,
				IUnit => UnitTexts,
				IConcept => ConceptTexts,
				_ => null
			};
			if (file is null || OriginalArt.Texts(file) is not { } texts) return null;
			return texts.TryGetValue(article.Name.ToUpperInvariant(), out string? story) ? story : null;
		}

		// Colour numbers are the sheet's own; 0 is transparent.
		public sealed class Illustration
		{
			public Bytemap Pixels = null!;
			public Colour[] Colours = null!;
		}

		// The original's picture, or else our own.
		public static Illustration? Picture(ICivilopedia article) => Active ? Original(article) ?? NewArt.Picture(article.GetType().Name) : null;

		private static Illustration? Original(ICivilopedia article)
		{
			switch (article)
			{
				case BaseAdvance advance when Story(advance) is not null:
				{
					(byte page, byte column, byte row) = advance.PicturePlace;
					return Cut($"ICONPG{page}.PIC", 1 + 111 * column, 1 + 69 * row, column < 2 ? 110 : 96, row < 2 ? 68 : 60, PageWhite);
				}
				case IUnit unit when _units.TryGetValue(unit.Type, out var at):
					return Cut($"ICONPG{at.sheet}.PIC", 160 * at.column, 62 * at.row, 160, 60, PageWhite);
				case IBuilding building when _buildings.TryGetValue(building.GetType().Name, out var at):
				{
					Illustration? picture = Cut("CITYPIX2.PIC", 50 * at.column, 50 * at.row, 49, 49, 1);
					if (picture is null || !at.grass) return picture;
					Bytemap ground = Cut("CITYPIX2.PIC", 250, 0, 49, 49, 1)!.Pixels;
					picture.Pixels = ground.AddLayer(picture.Pixels);
					return picture;
				}
				case IWonder wonder when _wonders.TryGetValue(wonder.GetType().Name, out var at):
				{
					// The frame around each picture is not part of it.
					string sheet = at.second ? "WONDERS2.PIC" : "WONDERS.PIC";
					Illustration? picture = Cut(sheet, at.x, at.y, at.width, at.height, 0);
					picture?.Pixels.ColourReplace(at.second ? (byte)1 : (byte)2, 0);
					return picture;
				}
				case ITile tile when _terrains.TryGetValue(tile.Type, out var at):
					return Cut($"ICONPGT{at.sheet}.PIC", at.x, at.y, at.x > 200 ? 104 : 106, 86, PageWhite);
				default:
					return null;
			}
		}

		private static Illustration? Cut(string sheet, int x, int y, int width, int height, byte background) =>
			OriginalArt.Picture(sheet) is OriginalPicture picture
				? new Illustration { Pixels = picture.Slice(x, y, width, height).ColourReplace(background, 0), Colours = picture.Colours } : null;

		private static readonly Dictionary<UnitType, (char sheet, int column, int row)> _units = new()
		{
			[UnitType.Musketeers] = ('A', 0, 0), [UnitType.Battleship] = ('A', 1, 0), [UnitType.Ironclad] = ('A', 0, 1),
			[UnitType.Fighter] = ('A', 1, 1), [UnitType.Transport] = ('A', 0, 2), [UnitType.Bomber] = ('A', 1, 2),
			[UnitType.Artillery] = ('B', 0, 0), [UnitType.Frigate] = ('B', 1, 0), [UnitType.Trireme] = ('B', 0, 1),
			[UnitType.Sail] = ('B', 1, 1), [UnitType.SeaCaravan] = ('B', 1, 1), [UnitType.Catapult] = ('B', 0, 2), [UnitType.Cannon] = ('B', 1, 2),
			[UnitType.MechInf] = ('C', 0, 0), [UnitType.Diplomat] = ('C', 1, 0), [UnitType.Cruiser] = ('C', 0, 1),
			[UnitType.Cavalry] = ('C', 1, 1), [UnitType.Militia] = ('C', 0, 2), [UnitType.Submarine] = ('C', 1, 2),
			[UnitType.Nuclear] = ('D', 0, 0), [UnitType.Carrier] = ('D', 1, 0), [UnitType.Armor] = ('D', 0, 1),
			[UnitType.Settlers] = ('D', 1, 1), [UnitType.Chariot] = ('D', 0, 2), [UnitType.Riflemen] = ('D', 1, 2),
			[UnitType.Phalanx] = ('E', 0, 0), [UnitType.Legion] = ('E', 1, 0), [UnitType.Caravan] = ('E', 0, 1),
			[UnitType.Knights] = ('E', 1, 1),
		};

		// By name: Scifilization's own buildings borrow the numbers. "Grass" stands on a lawn.
		private static readonly Dictionary<string, (int column, int row, bool grass)> _buildings = new()
		{
			["Barracks"] = (0, 0, true), ["Library"] = (1, 0, true), ["Bank"] = (2, 0, true), ["Colosseum"] = (3, 0, false),
			["RecyclingCenter"] = (4, 0, true), ["Granary"] = (0, 1, true), ["Courthouse"] = (1, 1, true), ["Cathedral"] = (2, 1, true),
			["Factory"] = (3, 1, true), ["PowerPlant"] = (4, 1, false), ["Temple"] = (0, 2, true), ["CityWalls"] = (1, 2, false),
			["University"] = (2, 2, false), ["MfgPlant"] = (3, 2, true), ["HydroPlant"] = (4, 2, false), ["MarketPlace"] = (0, 3, true),
			["Aqueduct"] = (1, 3, false), ["MassTransit"] = (2, 3, false), ["SdiDefense"] = (3, 3, true), ["NuclearPlant"] = (4, 3, true),
		};

		// Of the Pyramids and the Great Wall the second sheet has only a corner.
		private static readonly Dictionary<string, (bool second, int x, int y, int width, int height)> _wonders = new()
		{
			["CopernicusObservatory"] = (false, 126, 1, 57, 53), ["JSBachsCathedral"] = (false, 184, 1, 41, 69),
			["ManhattanProject"] = (false, 226, 1, 26, 47), ["WomensSuffrage"] = (false, 253, 1, 22, 47),
			["ShakespearesTheatre"] = (false, 276, 1, 43, 51), ["DarwinsVoyage"] = (false, 40, 69, 62, 47),
			["UnitedNations"] = (false, 103, 79, 60, 59), ["GreatLibrary"] = (false, 164, 97, 64, 51),
			["CureForCancer"] = (false, 240, 60, 27, 55), ["MagellansExpedition"] = (false, 268, 53, 51, 62),
			["MichelangelosChapel"] = (false, 9, 117, 51, 56), ["IsaacNewtonsCollege"] = (false, 103, 139, 55, 60),
			["HangingGardens"] = (false, 159, 149, 69, 50), ["Lighthouse"] = (false, 229, 116, 40, 83),
			["ApolloProgram"] = (false, 270, 116, 49, 83), ["HooverDam"] = (true, 1, 14, 147, 20),
			["Colossus"] = (true, 88, 97, 124, 39),
		};

		private static readonly Dictionary<Terrain, (int sheet, int x, int y)> _terrains = new()
		{
			[Terrain.Tundra] = (1, 1, 1), [Terrain.Arctic] = (1, 108, 1), [Terrain.Swamp] = (1, 215, 1),
			[Terrain.Jungle] = (1, 1, 88), [Terrain.Ocean] = (1, 108, 88), [Terrain.River] = (1, 215, 88),
			[Terrain.Desert] = (2, 1, 1), [Terrain.Grassland1] = (2, 108, 1), [Terrain.Grassland2] = (2, 108, 1), [Terrain.Forest] = (2, 215, 1),
			[Terrain.Plains] = (2, 1, 88), [Terrain.Hills] = (2, 108, 88), [Terrain.Mountains] = (2, 215, 88),
		};
	}
}
