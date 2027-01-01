// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	// The page: a scene for the marked answer on the left, the answers on the right, and the
	// help below. The scenes are laid out from the map's own pictures, so they follow the graphics.
	internal partial class GameChoices
	{
		private const int Cell = 32, Side = 3, SceneSize = Cell * Side;

		private void Panel(int x, int y, int width, int height)
		{
			this.FillRectangle(x, y, width, height, CassetteTheme.BG1);
			if (OriginalTheme.Active)
			{
				OriginalTheme.ToGreyPanel(Bitmap, x, y, width, height);
				this.DrawRectangle(x, y, width, height, OriginalPalette.Slot(5))
					.DrawRectangle3D(x + 1, y + 1, width - 2, height - 2, OriginalPalette.Slot(15), OriginalPalette.Slot(8));
			}
			else this.DrawRectangle(x, y, width, height, CassetteTheme.BORDER);
		}

		protected override bool HasUpdate(uint gameTick)
		{
			if (!_update) return false;
			_update = false;

			bool old = OriginalTheme.Active;
			byte ink = old ? OriginalPalette.Slot(5) : CassetteTheme.INK_HIGH, pale = old ? OriginalPalette.Slot(8) : CassetteTheme.INK_LOW;
			byte head = old ? OriginalPalette.Slot(15) : CassetteTheme.PHOS;
			int left = (Width - 320) / 2, top = (Height - 200) / 2, line = Resources.GetFontHeight(0) + 1;
			this.FillRectangle(0, 0, Width, Height, old ? OriginalPalette.Slot(3) : CassetteTheme.BG0);

			Page page = _pages[_page];
			_rows = page.Rows();
			if (old) OriginalText.Shadowed(this, 5, page.Title, left + 160, top + 2);
			else this.DrawText(page.Title, 0, CassetteTheme.PHOS_GLOW, left + 160, top + 6, TextAlign.Center);

			Row marked = _rows[_cursor];
			Panel(left + 6, top + 20, SceneSize + 8, SceneSize + 8);
			Bytemap[] scene = marked.Picture?.Invoke() ?? Array.Empty<Bytemap>();
			for (int i = 0; i < scene.Length && i < Side * Side; i++)
			{
				using Bytemap big = Double(scene[i]);
				this.AddLayer(big, left + 10 + i % Side * Cell, top + 24 + i / Side * Cell);
			}

			int x = left + 116, y = top + 20, width = 198;
			int columns = _rows.Length > 10 ? 2 : 1, deep = (_rows.Length + columns - 1) / columns;
			int height = page.HelpLines > 4 ? 104 : 122;
			int rowHeight = Math.Min(line + 3, (height - 4 - line - 8) / deep), rowWidth = (width - 8) / columns;
			Panel(x, y, width, height);
			this.DrawText(page.Question, 0, head, x + 7, y + 5);
			_rowRects = new Rectangle[_rows.Length];
			for (int i = 0; i < _rows.Length; i++)
			{
				Row row = _rows[i];
				var r = _rowRects[i] = new Rectangle(x + 4 + i / deep * rowWidth, y + line + 8 + i % deep * rowHeight, rowWidth, rowHeight);
				if (i == _cursor) this.FillRectangle(r.X, r.Y, r.Width, r.Height, old ? OriginalPalette.Slot(11) : CassetteTheme.PHOS_FAINT);
				byte colour = !row.Enabled ? pale : i == _cursor && !old ? CassetteTheme.PHOS_GLOW : ink;
				int textY = r.Y + (rowHeight - line + 1) / 2;
				if (row.State is not null)
				{
					this.DrawRectangle(r.X + 4, textY, 7, 7, colour);
					if (row.State()) this.FillRectangle(r.X + 6, textY + 2, 3, 3, colour);
				}
				this.DrawText(row.Text, 0, colour, r.X + (row.State is null ? 4 : 15), textY);
			}

			int helpTop = top + 145 - (page.HelpLines - 4) * line;
			Panel(left + 6, helpTop, 308, page.HelpLines * line + 7);
			int helpY = helpTop + 4;
			foreach (string text in NewGame.WrapToWidth(marked.Help, 296))
			{
				this.DrawText(text, 0, ink, left + 12, helpY);
				helpY += line;
			}
			string place = IsSummary ? "" : $"{_page + 1} of {_pages.Length - 1}   ";
			this.DrawText($"{place}Enter: {(marked.State is null ? "choose" : "switch")}   Esc: back", 0, old ? OriginalPalette.Slot(15) : CassetteTheme.INK_MID, left + 160, top + 199 - line, TextAlign.Center);
			return true;
		}

		private static Bytemap Double(Bytemap small)
		{
			var big = new Bytemap(Cell, Cell);
			for (int y = 0; y < Cell; y++)
			for (int x = 0; x < Cell; x++)
				big[x, y] = small[x / 2, y / 2];
			return big;
		}

		// ── the scenes ───────────────────────────────────────────────────────────

		private static Bytemap Tile(ISprite ground, params ISprite?[] layers)
		{
			var tile = new Bytemap(16, 16);
			tile.AddLayer(ground.Bitmap);
			foreach (ISprite? layer in layers)
				if (layer?.Bitmap is Bytemap picture) tile.AddLayer(picture);
			return tile;
		}

		private static Bytemap Grass(params ISprite?[] on) => Tile(MapTile.LandBase, on);
		private static Bytemap Sea(params ISprite?[] on) => Tile(MapTile.OceanBase, on);
		private static Bytemap Stands(UnitType type, int player) => Grass(Graphics.Sprites.Unit.Base(type, (byte)player));

		private static readonly UnitType[] Mix =
		{
			UnitType.Settlers, UnitType.Phalanx, UnitType.Legion, UnitType.Knights, UnitType.Chariot, UnitType.Catapult, UnitType.Musketeers, UnitType.Cavalry, UnitType.Cannon
		};

		// One of a different colour for each civilization.
		private static Bytemap[] Units(int first, int count) => Enumerable.Range(0, Math.Min(count, Side * Side)).Select(i => Stands(Mix[(first + i) % Mix.Length], i + 1)).ToArray();
		private static Bytemap[] Peoples() => Units(3, 9);

		private static Bytemap[] Sights() => new[]
		{
			Stands(UnitType.Settlers, 1), Grass(MapTile.Hills[Direction.None]), Stands(UnitType.Militia, 2),
			Grass(MapTile.Forest[Direction.None]), Stands(UnitType.Legion, 3), Grass(MapTile.Mountains[Direction.None], MapTile.RiverGold),
			Grass(MapTile.Desert[Direction.None], MapTile.Oasis), Sea(Graphics.Sprites.Unit.Base(UnitType.Trireme, 4)), Stands(UnitType.Knights, 5)
		};
		private static Bytemap[] Army(params UnitType[] types) => types.Select((t, i) => Stands(t, i / Side + 1)).ToArray();
		private static Bytemap[] Army1991() => Army(UnitType.Phalanx, UnitType.Legion, UnitType.Knights, UnitType.Musketeers, UnitType.Cannon, UnitType.Riflemen, UnitType.Armor, UnitType.Artillery, UnitType.Fighter);
		private static Bytemap[] ArmyNew() => Army(UnitType.Pikemen, UnitType.Explorer, UnitType.Dragoons, UnitType.MachineGunners, UnitType.Dirigible, UnitType.MobileSam, UnitType.AttackHelicopter, UnitType.StealthBomber, UnitType.HoverTank);

		private static Bytemap[] Land() => new[]
		{
			Grass(MapTile.Hills[Direction.None]), Grass(MapTile.Mountains[Direction.None]), Grass(MapTile.Forest[Direction.None]),
			Grass(MapTile.Plains[Direction.None], MapTile.Horses), Grass(), Grass(MapTile.Desert[Direction.None], MapTile.Oasis),
			Grass(MapTile.Mountains[Direction.None], MapTile.RiverGold), Grass(MapTile.Swamp[Direction.None]), Sea(MapTile.Fish)
		};
		private static Bytemap[] Resources5() => new[]
		{
			Grass(MapTile.Mountains[Direction.None], MapTile.Iron), Grass(), Grass(MapTile.Hills[Direction.None], MapTile.Coal),
			Grass(), Grass(MapTile.Hills[Direction.None], MapTile.Copper), Grass(),
			Grass(MapTile.Desert[Direction.None], MapTile.DesertOil), Grass(), Grass(MapTile.Desert[Direction.None], MapTile.Salt)
		};
		private static Bytemap[] WoodedHills() => Enumerable.Range(0, 9).Select(i => i % 2 == 0 ? Grass(MapTile.ForestedHills[Direction.None]) : Grass()).ToArray();
		private static Bytemap Laid(Bytemap ground, Bytemap on)
		{
			using (on) ground.AddLayer(on);
			return ground;
		}
		private static Bytemap[] Works()
		{
			ISprite tube = MapTile.TransportTube[Direction.East | Direction.West];
			Bytemap Terrace() => Laid(Grass(MapTile.Hills[Direction.None]), MapTile.Terrace);
			Bytemap Farm() => Laid(Grass(MapTile.Desert[Direction.None]), MapTile.MoistureFarm);
			return new[] { Terrace(), Stands(UnitType.Settlers, 1), Farm(), Terrace(), Grass(), Farm(), Sea(tube), Sea(tube), Sea(tube) };
		}
		private static Bytemap[] Visitors() => new[]
		{
			Stands(UnitType.Harvester, 0), Grass(), Stands(UnitType.Harvester, 0),
			Grass(), Stands(UnitType.FusionInf, 0), Grass(),
			Stands(UnitType.Riflemen, 1), Stands(UnitType.Armor, 1), Stands(UnitType.Artillery, 1)
		};
		private static Bytemap[] Curse() => new[]
		{
			Grass(MapTile.Swamp[Direction.None]), Grass(MapTile.Forest[Direction.None]), Grass(MapTile.Swamp[Direction.None]),
			Grass(MapTile.Forest[Direction.None]), Stands(UnitType.HengeGuardian, 0), Grass(MapTile.Forest[Direction.None]),
			Grass(MapTile.Swamp[Direction.None]), Stands(UnitType.Militia, 1), Grass(MapTile.Swamp[Direction.None])
		};
		private static Bytemap[] War() => new[]
		{
			Stands(UnitType.Legion, 1), Grass(), Stands(UnitType.Knights, 2),
			Stands(UnitType.Catapult, 1), Grass(), Stands(UnitType.Phalanx, 2),
			Stands(UnitType.Legion, 1), Grass(), Stands(UnitType.Knights, 2)
		};
		private static Bytemap[] Arsenal() => new[]
		{
			Stands(UnitType.Nuclear, 1), Grass(), Stands(UnitType.Nuclear, 5),
			Stands(UnitType.Nuclear, 1), Grass(MapTile.Pollution), Stands(UnitType.Nuclear, 5),
			Sea(Graphics.Sprites.Unit.Base(UnitType.Submarine, 1)), Sea(MapTile.Fish), Sea(Graphics.Sprites.Unit.Base(UnitType.Submarine, 5))
		};
		private static Bytemap[] CivilWar() => new[]
		{
			Stands(UnitType.Musketeers, 1), Grass(MapTile.Road[Direction.East | Direction.West]), Stands(UnitType.Musketeers, 5),
			Stands(UnitType.Musketeers, 1), Grass(MapTile.Pollution), Stands(UnitType.Musketeers, 5),
			Stands(UnitType.Cannon, 1), Grass(MapTile.Road[Direction.East | Direction.West]), Stands(UnitType.Cannon, 5)
		};
		private static Bytemap[] Workshop() => Enumerable.Range(0, 9).Select(i => i == 4 ? Grass(MapTile.Hills[Direction.None], MapTile.Mine) : Grass(MapTile.Shield)).ToArray();
		private static Bytemap[] Conquest() => Enumerable.Range(0, 9).Select(i => i == 4 ? Stands(UnitType.Knights, 1) : Grass(MapTile.Fortress)).ToArray();
		private static Bytemap[] Residence() => Enumerable.Range(0, 9).Select(i => i == 4 ? Grass(MapTile.Fortress) : Grass(i % 2 == 0 ? MapTile.Forest[Direction.None] : null)).ToArray();

		private static Bytemap[] Victory(Victories way) => way switch
		{
			Victories.Economy => new[]
			{
				Stands(UnitType.Caravan, 1), Grass(MapTile.Road[Direction.East | Direction.West]), Stands(UnitType.Caravan, 2),
				Grass(MapTile.Mountains[Direction.None], MapTile.RiverGold), Grass(), Grass(MapTile.Jungle[Direction.None], MapTile.Gems),
				Sea(Graphics.Sprites.Unit.Base(UnitType.Transport, 1)), Sea(MapTile.Fish), Sea(Graphics.Sprites.Unit.Base(UnitType.Sail, 3))
			},
			Victories.Culture => Enumerable.Range(0, 9).Select(i => i == 4 ? Stands(UnitType.Diplomat, 1) : Grass(MapTile.Irrigation)).ToArray(),
			Victories.Diaspora => Enumerable.Range(0, 9).Select(i => i == 4 ? Stands(UnitType.Settlers, 1) : Grass(MapTile.Desert[Direction.None])).ToArray(),
			Victories.Dome => Visitors(),
			_ => Units(0, 9)
		};
	}
}
