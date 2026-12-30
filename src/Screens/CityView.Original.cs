// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The city on its hill, as in 1991. The pieces' places on the sheets, the houses for each age,
// and the walks of the crowds and the invaders are those of CivOneX's CityView (CC0, the CivOne
// contributors).

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Wonders;

namespace CivOne.Screens
{
	internal partial class CityView
	{
		private const int Unknown = -1;

		private OriginalStage? _stage;
		private OriginalPicture _homes = null!, _halls = null!, _marvels = null!, _hugeMarvels = null!;
		private OriginalPicture? _people;
		private Bytemap[] _walkers = null!;
		private int _step, _fades = -1;
		private int[] _phase = null!;
		private bool _leaving;

		private static OriginalPicture? Sheet(string name) => OriginalArt.Picture(name);

		// Whether the city can be shown as in 1991, and so replaces Scifilization's event art.
		internal static bool HasOriginal =>
			OriginalTheme.Active && new[] { OriginalFiles.Hill, OriginalFiles.Homes, OriginalFiles.Halls, OriginalFiles.ModernHalls, OriginalFiles.Marvels, OriginalFiles.HugeMarvels, OriginalFiles.People }.All(n => Sheet(n) is not null);

		// A celebration that may be dropped from a full queue. One with a caption of its own tells
		// of a city that changes hands, and that happens when the screen closes.
		internal bool IsCelebration => _weLovePresidentDay && !_ownCaption;
		private bool _ownCaption;

		private static string[] Lines(string text)
		{
			var lines = new List<string>();
			foreach (string word in text.Split(' '))
			{
				string longer = lines.Count == 0 ? word : $"{lines[lines.Count - 1]} {word}";
				if (lines.Count > 0 && OriginalText.Width(5, longer) <= 170) lines[lines.Count - 1] = longer;
				else lines.Add(word);
			}
			return lines.ToArray();
		}

		private bool OpenOriginal(string? walkers)
		{
			if (!HasOriginal) return false;
			_people = walkers is null ? Sheet(OriginalFiles.People) : Sheet(walkers);
			if (_people is null) return false;
			_homes = Sheet(OriginalFiles.Homes)!;
			_halls = Sheet(Game.GetPlayer(_city.Owner).HasAdvance<Invention>() ? OriginalFiles.ModernHalls : OriginalFiles.Halls)!;
			_marvels = Sheet(OriginalFiles.Marvels)!;
			_hugeMarvels = Sheet(OriginalFiles.HugeMarvels)!;
			OriginalPicture hill = Sheet(OriginalFiles.Hill)!;

			using Palette palette = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) palette.MergePalette(theme, 1, 17);
			_stage = OriginalStage.Open(palette, true, hill, _homes, _halls, _marvels, _hugeMarvels, _people)!;
			_background = new Picture(_stage.Whole(hill), palette);
			Palette = palette;
			return true;
		}

		// ── the city ──────────────────────────────────────────────────────────

		private void Put(OriginalPicture sheet, int left, int top, int width, int height, int x, int y, bool isNew = false)
		{
			using Bytemap piece = _stage!.Cut(sheet, left, top, width, height, 0);
			_background.AddLayer(piece, x, y);
			if (!isNew) _overlay.AddLayer(piece, x, y);
		}

		private static readonly Dictionary<Type, (CityViewMap Place, int X, int Y)> _hallPlaces = new()
		{
			[typeof(Barracks)] = (CityViewMap.Barracks, 1, 1), [typeof(Granary)] = (CityViewMap.Granary, 1, 51),
			[typeof(Temple)] = (CityViewMap.Temple, 1, 101), [typeof(MarketPlace)] = (CityViewMap.MarketPlace, 1, 151),
			[typeof(Library)] = (CityViewMap.Library, 51, 1), [typeof(Courthouse)] = (CityViewMap.Courthouse, 51, 51),
			[typeof(Bank)] = (CityViewMap.Bank, 101, 1), [typeof(Cathedral)] = (CityViewMap.Cathedral, 101, 51),
			[typeof(Buildings.University)] = (CityViewMap.University, 101, 101), [typeof(Colosseum)] = (CityViewMap.Colosseum, 151, 1),
			[typeof(Factory)] = (CityViewMap.Factory, 151, 51), [typeof(MfgPlant)] = (CityViewMap.MfgPlant, 151, 101),
			[typeof(RecyclingCenter)] = (CityViewMap.RecyclingCenter, 201, 1), [typeof(NuclearPlant)] = (CityViewMap.NuclearPlant, 201, 151),
		};

		private static readonly Dictionary<Type, (CityViewMap Place, int X, int Y, int Width, int Height, int Rise)> _marvelPlaces = new()
		{
			[typeof(Lighthouse)] = (CityViewMap.Lighthouse, 229, 116, 40, 83, 52),
			[typeof(HangingGardens)] = (CityViewMap.HangingGardens, 159, 149, 69, 50, 19),
			[typeof(Oracle)] = (CityViewMap.AngkorWat, 164, 97, 64, 51, 20),
			[typeof(DarwinsVoyage)] = (CityViewMap.DarwinsVoyage, 40, 69, 62, 47, 16),
			[typeof(GreatLibrary)] = (CityViewMap.GreatLibrary, 61, 117, 41, 56, 25),
			[typeof(MagellansExpedition)] = (CityViewMap.MagellansExpedition, 268, 53, 51, 62, 31),
			[typeof(MichelangelosChapel)] = (CityViewMap.MichelangelosChapel, 9, 117, 51, 56, 25),
			[typeof(CopernicusObservatory)] = (CityViewMap.CopernicusObservatory, 126, 1, 57, 53, 22),
			[typeof(ShakespearesTheatre)] = (CityViewMap.ShakespearesTheatre, 276, 1, 43, 51, 20),
			[typeof(IsaacNewtonsCollege)] = (CityViewMap.IsaacNewtonsCollege, 103, 139, 55, 60, 29),
			[typeof(JSBachsCathedral)] = (CityViewMap.JSBachsCathedral, 184, 1, 41, 69, 38),
			[typeof(WomensSuffrage)] = (CityViewMap.WomensSuffrage, 253, 1, 22, 47, 16),
			[typeof(ManhattanProject)] = (CityViewMap.ManhattanProject, 226, 1, 26, 47, 16),
			[typeof(UnitedNations)] = (CityViewMap.UnitedNations, 103, 79, 60, 59, 28),
			[typeof(ApolloProgram)] = (CityViewMap.ApolloProgram, 270, 116, 49, 83, 52),
			[typeof(CureForCancer)] = (CityViewMap.CureForCancer, 240, 60, 27, 55, 24),
		};

		// The wonders that Scifilization's plan of the city has no place for.
		private static IEnumerable<Type> MoreWonders => HasOriginal
			? _marvelPlaces.Where(p => p.Value.Place >= CityViewMap.GreatLibrary && p.Value.Place != CityViewMap.Occupied).Select(p => p.Key)
			: Enumerable.Empty<Type>();

		private static CityViewMap MorePlace(Type type) =>
			_marvelPlaces.TryGetValue(type, out var at) ? at.Place : CityViewMap.Empty;

		private bool IsNew(Type type) => _production is not null && type.IsInstanceOfType(_production);

		// The house for the age: a column and one of two rows of the sheet.
		private (int Column, int Row) House(int age, int far, Random dice)
		{
			bool Near(int limit) => limit > 0 && dice.Next(limit) > far;
			int either = dice.Next(2);
			if (age >= 20) return _city.Size > 8 && Near((_city.Size - 7) * 2) ? (8 + either, dice.Next(2)) : (6 + either, 1);
			if (age >= 16) return Near(age - 16) ? (6 + either, 0) : (4 + either, 1);
			if (age >= 7) return Near(age - 7) ? (4 + either, 0) : (2 + either, 1);
			if (age >= 1) return Near(age) ? (2 + either, Near((age - 5) * 4) ? 1 : 0) : (_houseType, 1);
			return (_houseType, Near(-3 - age) ? 1 : 0);
		}

		private void DrawOriginalCity()
		{
			CityViewMap[,] map = GetCityMap;
			Random dice = Common.RandomFromName(_city.Name);
			Player owner = Game.GetPlayer(_city.Owner);
			bool Has<T>() => _city.Wonders.Any(w => w is T) || _city.Buildings.Any(b => b is T);

			if (Has<Pyramids>()) Put(_hugeMarvels, 131, 54, 188, 29, 133, 0, IsNew(typeof(Pyramids)));
			if (Has<Colossus>()) Put(_hugeMarvels, 88, 97, 124, 39, 170, 0, IsNew(typeof(Colossus)));
			if (Has<HooverDam>()) Put(_hugeMarvels, 1, 14, 147, 20, 0, 8, IsNew(typeof(HooverDam)));
			if (Has<GreatWall>()) Put(_hugeMarvels, 1, 38, 66, 81, 0, 0, IsNew(typeof(GreatWall)));
			if (Has<Aqueduct>()) Put(_halls, 51, 151, 49, 49, 0, 72, IsNew(typeof(Aqueduct)));

			int age = (int)Math.Floor((owner.Advances.Count() - 9) / 2.0);
			bool cars = owner.HasAdvance<Automobile>();
			var halls = _hallPlaces.ToDictionary(p => p.Value.Place, p => p.Key);
			var marvels = _marvelPlaces.ToDictionary(p => p.Value.Place, p => p.Key);

			// From the back to the front, row by row, so that nothing covers what stands before it.
			for (int yy = 10; yy >= 0; yy--)
			for (int xx = 0; xx < 18; xx++)
			{
				int x = 16 * xx + 8 * yy, y = 106 - 8 * yy;
				CityViewMap place = map[xx, yy];
				if (place == CityViewMap.House)
				{
					(int column, int row) = House(age, Math.Max(Math.Abs(9 - xx), yy), dice);
					Put(_homes, 1 + 32 * column, 1 + 32 * row, 31, 31, x, y);
				}
				else if (place == CityViewMap.Tree) Put(_homes, 0, 65, 24, 8, x - 5, y + 24);
				else if (place == CityViewMap.Road)
				{
					bool Road(int rx, int ry) => rx >= 0 && rx < 18 && ry >= 0 && ry < 11 && map[rx, ry] == CityViewMap.Road;
					Direction road = 0;
					if (Road(xx, yy + 1)) road |= Direction.North;
					if (Road(xx + 1, yy)) road |= Direction.East;
					if (Road(xx, yy - 1)) road |= Direction.South;
					if (Road(xx - 1, yy)) road |= Direction.West;
					if (road != 0) Put(_homes, (int)road % 8 * 24, 65 + (int)road / 8 * 8 + (cars ? 16 : 0), 24, 8, x - 5, y + 24);
				}
				else if (halls.TryGetValue(place, out Type hall))
					Put(_halls, _hallPlaces[hall].X, _hallPlaces[hall].Y, 49, 49, x, y - 18, IsNew(hall));
				else if (marvels.TryGetValue(place, out Type marvel))
				{
					var at = _marvelPlaces[marvel];
					Put(_marvels, at.X, at.Y, at.Width, at.Height, x, y - at.Rise, IsNew(marvel));
				}
			}

			if (!Has<CityWalls>()) return;
			bool newWalls = IsNew(typeof(CityWalls));
			for (int x = 0; x < 142; x += 43) Put(_halls, 251, 101, 43, 49, x, 108, newWalls);
			for (int x = 191; x < 320; x += 43) Put(_halls, 251, 101, 43, 49, x, 108, newWalls);
			Put(_halls, 51, 101, 49, 49, 142, 108, newWalls);
		}

		private void DrawPeople()
		{
			bool modern = Human.HasAdvance<Industrialization>();
			int i = 0, left = 24, group = Unknown;
			foreach (Citizen citizen in _city.Citizens)
			{
				int before = group;
				group = Common.CitizenGroup(citizen);
				if (before >= 0 && group != before) left += group == 2 ? 8 : group == 3 ? 12 : 0;
				int figure = Math.Min((int)citizen, (int)Citizen.Entertainer);
				int room = Math.Min(11, 262 / Math.Max(1, _city.Citizens.Count()));   // big cities close up
				Put(_people!, figure * 35 + 1, modern ? 1 : 52, 34, modern ? 50 : 52, left + room * i++, 140);
			}
		}

		// ── the constructor's part ────────────────────────────────────────────

		private bool BuildOriginal(string? caption)
		{
			_ownCaption = caption is not null;
			Player mover = Game.CurrentPlayer;
			string? walkers =
				_captured ? mover.HasAdvance<Conscription>() ? OriginalFiles.Invaders : mover.HasAdvance<Gunpowder>() ? OriginalFiles.Musketeers : OriginalFiles.Legions :
				_disorder ? mover.HasAdvance<Advances.University>() ? OriginalFiles.Riot : OriginalFiles.AncientRiot :
				_weLovePresidentDay ? mover.HasAdvance<Industrialization>() ? OriginalFiles.Parade : OriginalFiles.AncientParade :
				_founded ? OriginalFiles.Wagons : null;
			if (!OpenOriginal(walkers)) return false;
			_overlay = new Picture(_background);

			if (_founded)
			{
				_walkers = Enumerable.Range(0, 4).Select(f => _stage!.Cut(_people!, 1, 1 + 16 * f, 48, 15, 0)).ToArray();
				_background.AddLayer(new Picture(320, 1), 0, 0);
				OriginalText.Shadowed(_background, 5, $"{_city.Name} founded: {Game.GameYear}.", 160, 2);
				return true;
			}

			DrawOriginalCity();

			if (walkers is not null)
			{
				(int left, int top, int width, int height) = walkers switch
				{
					OriginalFiles.Invaders or OriginalFiles.Musketeers => (0, 2, 78, 60),
					OriginalFiles.Riot => (1, 1, 78, 63),
					OriginalFiles.AncientRiot => (1, 1, 74, 65),
					_ => (1, 1, 78, 65)
				};
				_walkers = Enumerable.Range(0, 10)
					.Select(f => _stage!.Cut(_people!, left + f % 4 * (width + 1), top + f / 4 * (height + 1), width, height, 0)).ToArray();
				_phase = Enumerable.Range(0, 4).Select(_ => _rng.Next(10)).ToArray();
				string text = caption ??
					(_captured ? $"{mover.TribeNamePlural} capture {_city.Name}." :
					 _disorder ? $"Civil disorder in {_city.Name}! Mayor flees in panic." :
					 $"'We Love the President' day celebrated in {_city.Name}!");
				using Picture panel = OriginalText.Panel(Lines(text));
				_background.AddLayer(panel, 80, 8);
				return true;
			}

			if (_production is not null)
			{
				_noiseMap = new byte[320, 200];
				for (int x = 0; x < 320; x++)
				for (int y = 0; y < 200; y++) _noiseMap[x, y] = (byte)_rng.Next(1, NOISE_COUNT);
				using (Picture panel = OriginalText.Panel($"{_city.Name} builds", $"{((ICivilopedia)_production).Name}."))
				{
					_background.AddLayer(panel, 80, 10);
					_overlay.AddLayer(panel, 80, 10);
				}
				ShowNewcomer();
				return true;
			}

			OriginalText.Shadowed(_background, 5, _city.Name, 160, 2);
			OriginalText.Shadowed(_background, 5, Game.GameYear, 160, 15);
			if (_firstView) _fades = 0;
			else DrawPeople();
			return true;
		}

		// What the 1991 city has no place for is shown as its picture from the Civilopedia.
		private void ShowNewcomer()
		{
			Type type = _production!.GetType();
			if (_hallPlaces.ContainsKey(type) || _marvelPlaces.ContainsKey(type) ||
			    _production is Pyramids or Colossus or HooverDam or GreatWall or Aqueduct or CityWalls) return;
			if (OriginalPedia.Picture((ICivilopedia)_production) is not OriginalPedia.Illustration picture) return;

			int width = picture.Pixels.Width, height = picture.Pixels.Height;
			var pixels = new byte[(width + 6) * (height + 6)];
			var colours = new Colour[256];
			for (int i = 0; i < Math.Min(picture.Colours.Length, 253); i++) colours[i] = picture.Colours[i];
			colours[0] = colours[254] = new Colour(252, 252, 252);
			colours[253] = new Colour(0, 0, 0);
			for (int y = 0; y < height + 6; y++)
			for (int x = 0; x < width + 6; x++)
			{
				int px = x - 3, py = y - 3;
				bool inside = px >= 0 && py >= 0 && px < width && py < height;
				pixels[y * (width + 6) + x] = inside ? picture.Pixels[px, py]
					: x == 0 || y == 0 || x == width + 5 || y == height + 5 ? (byte)253 : (byte)254;
			}
			var card = new OriginalPicture(width + 6, height + 6, pixels, colours);

			// The city fades to the colours that are left: the card gets its own first.
			using Palette palette = _background.Palette.Copy();
			OriginalPicture sceneNow = Snapshot(_background, palette);
			OriginalPicture sceneBefore = Snapshot(_overlay, palette);
			OriginalStage stage = OriginalStage.Open(palette, true, card, sceneNow, sceneBefore)!;
			_background = new Picture(stage.Whole(sceneNow), palette);
			_overlay = new Picture(stage.Whole(sceneBefore), palette);
			using Bytemap drawn = stage.Whole(card);
			_background.AddLayer(drawn, (320 - card.Width) / 2, 58);
			Palette = palette;
		}

		private static OriginalPicture Snapshot(Picture picture, Palette palette)
		{
			var pixels = new byte[picture.Width * picture.Height];
			for (int y = 0; y < picture.Height; y++)
			for (int x = 0; x < picture.Width; x++) pixels[y * picture.Width + x] = picture.Bitmap[x, y];
			var colours = new Colour[256];
			for (int i = 0; i < 256; i++) colours[i] = palette[i];
			return new OriginalPicture(picture.Width, picture.Height, pixels, colours);
		}

		// ── movement ──────────────────────────────────────────────────────────

		private void PutWalker(Bytemap figure, int x, int y)
		{
			for (int yy = 0; yy < figure.Height; yy++)
			for (int xx = 0; xx < figure.Width; xx++)
				if (figure[xx, yy] is byte pixel and > 0 && x + xx >= 0 && x + xx < 320 && y + yy >= 0 && y + yy < 200)
					Bitmap[OX + x + xx, OY + y + yy] = pixel;
		}

		private void LeaveOriginal()
		{
			if (_leaving) return;
			_leaving = true;
			Destroy();
			Skipped?.Invoke(this, null);
		}

		private bool UpdateOriginal(uint gameTick)
		{
			if (_leaving) return false;
			if (_walkers is null && _noiseCounter <= 0) return Still();
			if (_walkers is null && _noiseMap is null) return Still();

			if (_noiseMap is not null)
			{
				_overlay.ApplyNoise(_noiseMap, _noiseCounter--);
				Background();
				if (_noiseCounter > 0) this.AddLayer(_overlay, OX, OY);
				return true;
			}

			bool drawn = _step > 0;
			if (drawn && !_update && gameTick % (_captured ? 1u : _founded ? 3u : 4u) != 0) return false;
			_update = false;
			Background();
			if (_founded)
			{
				int[] turn = { 0, 2, 3, 1 }, right = { 0, 27, 14, 40 }, down = { 120, 125, 131, 135 };
				for (int i = 0; i < 4; i++) PutWalker(_walkers![(_step + turn[i]) % 4], 80 + _step + right[i], down[i]);
				if (++_step > 60) LeaveOriginal();
				return true;
			}
			if (_captured)
			{
				for (int i = 7; i >= 0; i--) PutWalker(_walkers![_step % 30 / 3], _step - 65 - 48 * i, 195 - _walkers![0].Height);
				if (++_step > 320 + 65 + 48 * 7) LeaveOriginal();
				return true;
			}
			const int Steps = 156;
			int[] group = { -96, -36, 0, -56 }, height = { 126, 128, 130, 132 };
			int walk = -48 + 3 * (_weLovePresidentDay ? Steps - 1 - _step : _step);
			for (int i = 0; i < 4; i++)
				PutWalker(_walkers![(_step + _phase[i]) % 10], walk + (_weLovePresidentDay ? group[i] * 3 / 2 : group[i]), height[i]);
			if (++_step >= Steps) LeaveOriginal();
			return true;
		}

		private void Background()
		{
			this.Clear();
			this.AddLayer(_background, OX, OY);
		}

		// A view that stands still; the first one fades in.
		private bool Still()
		{
			if (_fades is >= 0 and < 10)
			{
				_fadeStep = ++_fades / 10f;
				FadeColours();
				_update = true;
			}
			if (!_update) return false;
			_update = false;
			Background();
			return true;
		}
	}
}
