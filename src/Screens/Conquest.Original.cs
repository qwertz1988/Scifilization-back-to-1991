// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The hall of the defeated leaders. The small portraits' places are those of CivOneX's
// BaseLeader and Conquest (CC0, the CivOne contributors).

using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Leaders;
using CivOne.Original;

namespace CivOne.Screens
{
	internal partial class Conquest
	{
		private const int Places = 7;

		private OriginalStage? _stage;
		private OriginalPicture? _picture;

		private static OriginalPicture? Likeness(ILeader leader) =>
			OriginalPeople.Sheet(leader) ?? OriginalPeople.Painted(leader) ?? OriginalPeople.Framed((leader as BaseLeader)?.ArtPath, false);

		private static OriginalPicture? Small(ILeader leader) => OriginalPeople.Small(leader) ?? Likeness(leader)?.Shrink(27, 33);

		// The hall with the leaders so far, in colours that also suit the next one.
		private bool SetScene(int enemy)
		{
			OriginalPicture? hall = OriginalArt.Picture(OriginalFiles.Hall);
			if (!OriginalTheme.Active || hall is null) return false;
			int last = enemy < 0 ? _enemies.Length : enemy;
			int first = last == 0 ? 0 : (last - 1) / Places * Places;
			if (enemy >= 0 && enemy % Places == 0) first = enemy;
			OriginalPicture?[] before = _enemies.Skip(first).Take(last - first).Select(e => Small(e.Leader)).ToArray();
			_picture = Likeness(_enemies[enemy < 0 ? 0 : enemy].Leader);

			using Palette palette = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) palette.MergePalette(theme, 1, 17);
			OriginalPicture? next = enemy < 0 ? null : Small(_enemies[enemy].Leader);
			_stage = OriginalStage.Open(palette, true, before.Append(hall).Append(_picture).Concat(enemy < 0 ? Enumerable.Empty<OriginalPicture?>() : new[] { next }).ToArray());
			if (_stage is null) return false;

			_background = new Picture(_stage.Whole(hall), palette);
			for (int i = 0; i < before.Length; i++) Hang(before[i]!, i);
			Palette = palette;
			return true;
		}

		private void Hang(OriginalPicture small, int place)
		{
			using Bytemap portrait = _stage!.Cut(small, 0, 0, 27, 33, 0);
			_background.AddLayer(portrait, GetPoint(place % Places));
		}

		private Picture Face(FaceState face)
		{
			ILeader leader = _enemies[_enemy].Leader;
			if (_stage is null) return leader.GetPortrait(face);
			return new Picture(OriginalPeople.Sheet(leader) is null
				? _stage.Cut(_picture!, 0, 0, _picture!.Width, _picture.Height, 0)
				: OriginalPeople.Portrait(_stage, leader, face), Palette);
		}

		private void Line(string text, int y)
		{
			if (_stage is not null) OriginalText.Shadowed(this, 5, text, OX + 160, OY + y);
			else this.DrawText(text, 5, 20, OX + 159, OY + y + 1, TextAlign.Center).DrawText(text, 5, 23, OX + 159, OY + y, TextAlign.Center);
		}
	}
}
