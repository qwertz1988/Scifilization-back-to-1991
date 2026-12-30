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

		// Room for the menu below the scene, or it lies over the scene's lower part.
		private bool Below => Height >= SceneHeight + 100;
		private int SceneX => (Width - SceneWidth) / 2;
		private int SceneY => Below ? 4 : 0;
		private int PanelWidth => Below ? Math.Min(Width - 16, 440) : SceneWidth;
		private int PanelX => (Width - PanelWidth) / 2;
		private int PanelY => Below ? SceneY + SceneHeight + 4 : SceneHeight - PanelHeight;
		private int WordsInPanel => Below ? 0 : _speechLines.Length;
		private int PanelHeight => 2 * Edge + 3 + (1 + WordsInPanel + _rows) * LineHeight;

		private int RowsBelow => (Below ? Height - PanelY - 4 : 160) / LineHeight - 3 - WordsInPanel;

		private void ShowMenu(Menu menu)
		{
			_rows = menu.Items.Count;
			if (_stage is not null)
			{
				menu.X = PanelX + Edge;
				menu.Y = PanelY + PanelHeight - Edge - _rows * LineHeight;
				menu.MenuWidth = PanelWidth - 2 * Edge;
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

			if (Below || _rows == 0)
			{
				int step = Math.Min(LineHeight + 1, 54 / Math.Max(1, _speechLines.Length));
				for (int i = 0; i < _speechLines.Length; i++) Words(_speechLines[i], SceneX + 38, SceneY + 141 + i * step, 246);
				if (_rows == 0) return true;
			}

			bool atWar = Human.IsAtWar(_enemy);
			this.FillRectangle(PanelX, PanelY, PanelWidth, PanelHeight, CassetteTheme.BG1);
			OriginalTheme.ToGreyPanel(Bitmap, PanelX, PanelY, PanelWidth, PanelHeight);
			this.DrawRectangle(PanelX, PanelY, PanelWidth, PanelHeight, OriginalPalette.Slot(5))
				.DrawRectangle3D(PanelX + 1, PanelY + 1, PanelWidth - 2, PanelHeight - 2, OriginalPalette.Slot(15), OriginalPalette.Slot(8));

			string mood = leader.Aggression == AggressionLevel.Aggressive ? "hostile" : leader.Aggression == AggressionLevel.Friendly ? "cordial" : "neutral";
			string state = atWar ? "At war" : Human.HasDefensePact(_enemy) ? "Allied" : "Peace";
			int y = PanelY + Edge + 1;
			Words($"{_enemy.LeaderName} of the {_enemy.TribeNamePlural}", PanelX + 8, y, PanelWidth / 2);
			this.DrawText($"{state}, {mood}. {_enemy.Government.Name}", FONT_ID, OriginalPalette.Slot((byte)(atWar ? 4 : 2)), PanelX + PanelWidth - 8, y, TextAlign.Right);
			for (int i = 0; i < WordsInPanel; i++) Words(_speechLines[i], PanelX + 8, y + (i + 1) * LineHeight, PanelWidth - 16);
			return true;
		}
	}
}
