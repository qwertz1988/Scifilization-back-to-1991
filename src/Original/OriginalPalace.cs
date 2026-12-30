// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.
//
// The layout is CivOneX's (PalaceLayoutDelegate, by ChrisWi), rewritten for Scifilization's
// original-graphics fork.

using System.Collections.Generic;
using System.Linq;
using CivOne.Graphics;
using CivOne.IO;

namespace CivOne.Original
{
	// Where the pieces of the palace stand and what they look like. The original counts nine
	// places from 0; the seven sections are 1 to 7, 4 is the centre. The three in the middle
	// are there from the start (level 0), the others only once they are built (-1 before).
	internal sealed class OriginalPalace
	{
		private enum Piece { Centre, ShadedWall, Wall, LeftTower, RightTower }

		private const int Classical = 1, Islamic = 2;
		private const int Half = 24, Tower = 25, Section = 48, Top = 36, PieceHeight = 99;

		// How far down a piece starts, by level, style and piece.
		private static readonly int[,,] Drop =
		{
			{ { 1, 1, 1, 1, 1 }, { 0, 0, 0, 0, 0 }, { 0, 0, 0, 0, 0 } },
			{ { 1, 0, 0, 2, 2 }, { 1, 0, 0, 1, 1 }, { 1, 0, 0, 2, 2 } },
			{ { 1, 0, 0, 2, 2 }, { 1, 0, 0, 1, 1 }, { 1, 0, 0, 2, 2 } },
			{ { 1, 3, 3, 2, 2 }, { 1, 0, 0, 1, 1 }, { 1, 0, 0, 2, 2 } },
			{ { 1, 3, 3, 2, 2 }, { 1, 0, 0, 1, 1 }, { 1, 0, 0, 2, 2 } },
		};

		private readonly OriginalStage _stage;
		private readonly PalaceData _palace;

		private static OriginalPicture? Castle(int level) => OriginalArt.Picture($"CASTLE{level}.PIC");
		private static OriginalPicture? Ground(int level) => OriginalArt.Picture(level == 0 ? OriginalFiles.PalaceHill : $"CBACKS{level}.PIC");
		private static OriginalPicture? Trees(int garden, int level) => OriginalArt.Picture($"CBRUSH{level * 2 - (garden == 0 ? 2 : 1)}.PIC");

		private static OriginalPicture?[] All() => Enumerable.Range(0, 5).Select(Castle)
			.Concat(Enumerable.Range(0, 4).Select(Ground))
			.Concat(Enumerable.Range(1, 3).SelectMany(l => new[] { Trees(0, l), Trees(2, l) })).ToArray();

		internal static bool Available => OriginalTheme.Active && All().All(p => p is not null);

		internal const int TinyWidth = 63, TinyHeight = 15;

		// The palace above the population in the side bar; null until the first section stands.
		internal static Picture? Tiny(PalaceData palace)
		{
			if (!OriginalTheme.Active || OriginalArt.Picture(OriginalArt.Units) is not OriginalPicture sheet) return null;
			if (Enumerable.Range(0, PalaceData.Sections).All(i => palace.Level(i) == 0)) return null;
			var tiny = new Picture(TinyWidth, TinyHeight);
			for (int i = 1; i <= PalaceData.Sections; i++)
			{
				int level = LevelOf(palace, i);
				if (level <= 0) continue;
				int part = i == 4 ? 2 : i < 4 ? (LevelOf(palace, i - 1) == -1 ? 0 : 1) : LevelOf(palace, i + 1) == -1 ? 4 : 3;
				using Bytemap piece = sheet.Slice(160 + ((level - 1) * 5 + part) * 7, palace.Style(i - 1) * 16, 7, TinyHeight);
				for (int y = 0; y < TinyHeight; y++)
				for (int x = 0; x < 7; x++)
					if (piece[x, y] != 0) tiny.Bitmap[i * 7 + x, y] = OriginalPalette.Slot(piece[x, y]);
			}
			return tiny;
		}

		private OriginalPalace(OriginalStage stage, PalaceData palace)
		{
			_stage = stage;
			_palace = palace;
		}

		// Null when a picture is missing.
		internal static OriginalPalace? Open(Palette palette, PalaceData palace) =>
			OriginalStage.Open(palette, true, All()) is OriginalStage stage ? new OriginalPalace(stage, palace) : null;

		private int Level(int i) => LevelOf(_palace, i);

		private static int LevelOf(PalaceData palace, int i)
		{
			if (i < 1 || i > 7) return -1;
			int level = palace.Level(i - 1);
			return level == 0 && (i < 3 || i > 5) ? -1 : level;
		}
		private int Style(int i) => i < 1 || i > 7 ? 0 : _palace.Style(i - 1);
		private bool IsClassical(int i) => Style(i) == Classical;
		private bool LeftEnd(int i) => i < 4 && Level(i - 1) == -1;
		private bool RightEnd(int i) => i > 4 && Level(i + 1) == -1;

		private void Put(Picture target, int level, int style, Piece piece, int x, int y)
		{
			(int left, int top) = style == Classical ? (160, 1) : style == Islamic ? (0, 101) : (0, 1);
			(int px, int py, int width) = piece switch
			{
				Piece.Centre => (left, top, 52),
				Piece.ShadedWall => (left + 53, top, Half),
				Piece.Wall => (left + 78, top, Half),
				Piece.LeftTower when style == Classical => (160, 101, 35),
				Piece.RightTower when style == Classical => (196, 101, 35),
				Piece.LeftTower => (left + 103, top, 28),
				_ => (left + 132, top, 27)
			};
			using Bytemap cut = _stage.Cut(Castle(level)!, px, py, width, PieceHeight, 0);
			target.AddLayer(cut, x, y);
		}

		internal Picture Draw(Palette palette)
		{
			var picture = new Picture(_stage.Whole(Ground(0)!), palette);
			if (_palace.Garden(1) > 0)
			{
				using Bytemap ground = _stage.Whole(Ground(_palace.Garden(1))!);
				picture.AddLayer(ground, 0, 135);
			}
			Sections(picture);
			foreach (int garden in new[] { 0, 2 })
			{
				int level = _palace.Garden(garden);
				if (level == 0) continue;
				OriginalPicture trees = Trees(garden, level)!;
				using Bytemap cut = _stage.Cut(trees, 0, 0, trees.Width, trees.Height, 0);
				picture.AddLayer(cut, garden == 0 ? 0 : 184, level == 1 ? 105 : 94);
			}
			return picture;
		}

		private void Sections(Picture target)
		{
			int left = Enumerable.Range(1, 3).First(i => Level(i) != -1), right = Enumerable.Range(1, 7).Last(i => Level(i) != -1);

			// `at` is the level of the place the piece stands at: a tower behind its neighbour's wall
			// stands at the neighbour's.
			void Stand(int i, Piece piece, int x, int at, int y = Top) =>
				Put(target, Level(i), Style(i), piece, x, Drop[at, Style(i), (int)piece] + y + at);
			Piece WallOf(bool shaded) => shaded ? Piece.ShadedWall : Piece.Wall;

			int x = 16 - (Level(2) == -1 ? Half : 0) + (IsClassical(4) ? 1 : 0);
			for (int i = 1; i <= 7; i++)
			{
				int level = Level(i);
				if (level == -1) { x += Section; continue; }

				if (i == 4)
				{
					if (IsClassical(i)) x--;
					Stand(i, Piece.Centre, x - 2, level);
					x += Section - (IsClassical(i) ? 1 : 0);
				}
				else if (LeftEnd(i))
				{
					if (i == 3) Stand(i, WallOf(level > 0), x + Tower, level);
					// A classical one further out comes last, over its neighbour.
					if (!IsClassical(i) || i == 3) Stand(i, Piece.LeftTower, x, level);
					x += Tower + (i == 3 ? Half : 0);
				}
				else if (RightEnd(i))
				{
					if (i == 5)
					{
						Stand(i, Piece.ShadedWall, x, level);
						x += Half;
					}
					if (IsClassical(i) && Level(i - 1) > level) Stand(i, Piece.RightTower, x - 3, level, Top + Level(i - 1) - level + 1);
					else Stand(i, Piece.RightTower, x - (IsClassical(i) ? 3 : 2), level);
					x += Tower;
				}
				else
				{
					if (i == left + 1 && Style(i) == Style(left)) Stand(left, Piece.LeftTower, x + 7, level, Top - 2);
					if (i == right - 1 && Style(i) == Style(right)) Stand(right, Piece.RightTower, x + 7, level, Top - 2);
					Stand(i, WallOf(Level(i - 1) > level || i == 5 || Level(i - 2) == -1), x, level);
					Stand(i, Piece.Wall, x + Half, level);
					x += Section;
				}
			}
			if (left != 3 && IsClassical(left)) Stand(left, Piece.LeftTower, left * Section - 36, Level(left), Top + Level(left + 1) - Level(left));
		}

		// A section in one of the styles, as it would look one level higher.
		internal void Preview(Picture target, int section, int style, int x)
		{
			int i = section + 1, level = System.Math.Min(_palace.Level(section) + 1, PalaceData.TopLevel);
			void Show(Piece piece, int dx) => Put(target, level, style, piece, x + dx, Drop[level, style, (int)piece] + 1);

			if (i == 4) Show(Piece.Centre, 0);
			else if (LeftEnd(i))
			{
				if (i != 1) Show(Piece.ShadedWall, Tower);
				Show(Piece.LeftTower, 0);
			}
			else if (RightEnd(i))
			{
				if (i != 7) Show(Piece.Wall, 0);
				Show(Piece.RightTower, i != 7 ? Half : 0);
			}
			else
			{
				Show(Piece.Wall, 0);
				if (Level(i < 4 ? 1 : 7) != -1) Show(Piece.Wall, Half);
			}
		}

		internal bool CanBuild(int section)
		{
			int i = section + 1;
			return _palace.Level(section) < PalaceData.TopLevel && (Level(i) != -1 || Level(i - 1) > 0 || Level(i + 1) > 0);
		}

		// The section for a number from 1 to 7. One that has nothing to lean on yet stands for the
		// next one inwards, as in the original. Null when it is finished.
		internal int? Resolve(int number)
		{
			if (number < 1 || number > 7) return null;
			while (number != 4 && !CanBuild(number - 1) && Level(number) == -1) number += number < 4 ? 1 : -1;
			return CanBuild(number - 1) ? number - 1 : null;
		}

		internal IEnumerable<int> Buildable => Enumerable.Range(0, PalaceData.Sections).Where(CanBuild);
	}
}
