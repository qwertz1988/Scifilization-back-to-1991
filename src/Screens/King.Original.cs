// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The audience of 1991: the leader in the throne room of their government, and their words on
// the panel below. The layout follows CivOneX's King (CC0, the CivOne contributors).

using System;
using System.Linq;
using CivOne.Advances;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Leaders;
using CivOne.Original;

namespace CivOne.Screens
{
	internal partial class King
	{
		private const int SceneWidth = 320, SceneHeight = 200;
		private const int Edge = 4;

		private OriginalStage? _stage;
		private OriginalPicture? _room, _picture;
		private int _rows;   // of the open menu

		private void OpenStage()
		{
			ILeader leader = _enemy.Civilization.Leader;
			_room = OriginalPeople.ThroneRoom(_enemy.Government, _enemy.HasAdvance<Invention>());
			_picture = OriginalPeople.Sheet(leader) ?? NewArt.Person(BaseLeader.ArtName(leader.Name))
				?? OriginalPeople.Framed((leader as BaseLeader)?.ArtPath, _enemy.Civilization is Olvir or Federation or Skynet or TheOthers or TheThing);
			using Palette palette = Common.DefaultPalette;
			using (Palette theme = CassetteTheme.CreatePalette()) palette.MergePalette(theme, 1, 17);
			_stage = OriginalStage.Open(palette, true, _room, _picture);
			if (_stage is not null) Palette = palette;
		}

		private int LineHeight => Resources.GetFontHeight(FONT_ID);

		// The words and the answers stand in one box over the carpet, as in 1991; long lists grow
		// upwards. Without answers the words stand on the carpet itself.
		private int _boxWidth = 250;
		private int SceneX => (Width - SceneWidth) / 2;
		private int SceneY => Math.Max(0, (Height - SceneHeight) / 2);
		private int BoxX => (Width - _boxWidth) / 2;
		private int BoxHeight => Math.Max(LeastBox, 2 * Edge + 3 + (_speechLines.Length + _rows) * LineHeight);
		private const int LeastBox = 60; // a lower box leaves the frame's empty inside showing above it
		private int BoxY => SceneY + SceneHeight - 2 - BoxHeight;
		private int RowsBelow => (SceneHeight - 16) / LineHeight - _speechLines.Length;

		private void ShowMenu(Menu menu)
		{
			_rows = menu.Items.Count;
			if (_stage is not null)
			{
				_boxWidth = Math.Min(SceneWidth - 4, Math.Max(250, menu.Items.Select(i => i.Text).Concat(_speechLines)
					.Max(t => Resources.GetTextSize(FONT_ID, t ?? "").Width) + 24));
				menu.X = BoxX + Edge;
				menu.Y = BoxY + BoxHeight - Edge - _rows * LineHeight;
				menu.MenuWidth = _boxWidth - 2 * Edge;
				menu.OnGreyPanel = true;
				DrawScene();
			}
			AddMenu(menu);
		}

		private void Words(string line, int x, int y, int width)
		{
			int font = Resources.GetTextSize(FONT_ID, line).Width > width ? OriginalTheme.SmallFont : FONT_ID;
			this.DrawText(line, font, OriginalPalette.Slot(5), x, y);
		}

		private bool DrawOriginalScene()
		{
			if (_stage is null) return false;
			if (!HasMenu && !_menuAdded) _rows = 0;

			this.FillRectangle(0, 0, Width, Height, OriginalPalette.Slot(5));
			using (Bytemap room = _stage.Whole(_room!)) this.AddLayer(room, SceneX, SceneY);
			ILeader leader = _enemy.Civilization.Leader;
			using (Bytemap portrait = OriginalPeople.Sheet(leader) is null
				? OriginalPeople.Painted(leader, _portraitState) is OriginalPicture painted ? _stage.Cut(painted, 0, 0, painted.Width, painted.Height, 0)
				: _stage.Cut(_picture!, 0, 0, _picture!.Width, _picture.Height, 0)
				: OriginalPeople.Portrait(_stage, leader, _portraitState))
				this.AddLayer(portrait, SceneX + 90, SceneY + OriginalPeople.PortraitHeight - portrait.Height);

			// Whom we are speaking to, where the window has room outside the scene.
			if (SceneY >= LineHeight + 4)
			{
				bool atWar = Human.IsAtWar(_enemy);
				string state = atWar ? "at war" : Human.HasDefensePact(_enemy) ? "allied"
					: Human.HasPeaceTreaty(_enemy) ? $"treaty for {Human.PeaceTreatyTurns(_enemy)} turns" : "peace";
				this.DrawText($"{_enemy.LeaderName} of the {_enemy.TribeNamePlural}: {state}", FONT_ID,
					OriginalPalette.Slot((byte)(atWar ? 12 : 15)), Width / 2, SceneY - LineHeight - 3, TextAlign.Center);
			}

			if (_rows == 0)
			{
				int step = Math.Min(LineHeight + 1, 54 / Math.Max(1, _speechLines.Length));
				for (int i = 0; i < _speechLines.Length; i++) Words(_speechLines[i], SceneX + 38, SceneY + 141 + i * step, 246);
				return true;
			}

			this.FillRectangle(BoxX, BoxY, _boxWidth, BoxHeight, CassetteTheme.BG1);
			OriginalTheme.ToGreyPanel(Bitmap, BoxX, BoxY, _boxWidth, BoxHeight);
			this.DrawRectangle(BoxX, BoxY, _boxWidth, BoxHeight, OriginalPalette.Slot(5))
				.DrawRectangle3D(BoxX + 1, BoxY + 1, _boxWidth - 2, BoxHeight - 2, OriginalPalette.Slot(15), OriginalPalette.Slot(8));
			for (int i = 0; i < _speechLines.Length; i++) Words(_speechLines[i], BoxX + 8, BoxY + Edge + 1 + i * LineHeight, _boxWidth - 16);
			return true;
		}
	}
}
