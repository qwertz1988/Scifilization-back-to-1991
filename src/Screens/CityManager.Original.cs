// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The city screen of 1991. The panels and their places follow CivOneX's CityManagerPanels
// (CC0, Stefan Wouters, Christian Wimmer and contributors) and what OpenCiv1 shows of the
// original. On a canvas larger than 320x200 the panels grow. Scifilization's own figures and its governor
// have a Data panel, and its queue stands under the shields.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using CivOne.Buildings;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;
using CivOne.Screens.Dialogs;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Screens
{
	internal partial class CityManager
	{
		private enum Tab { Info, Happy, Map, Data }

		// Colours of the original palette.
		private const byte Black = 5, Blue = 1, LightBlue = 9, White = 15, Yellow = 14, Red = 12, Green = 10, Grey = 7;

		private const int TextRow = 7;
		private Tab _tab = Tab.Info;
		private bool _blinkOn;

		private bool Original => OriginalSprites.HasCityScreen;
		private bool Own => !_viewCity && _city.Player == Game.HumanPlayer;

		// ─── layout: 320x200 gives the original's coordinates ─────────────────────

		private int MapScale => Math.Max(1, Math.Min(Width / 240, Height / 150));
		private int MapSide => 80 * MapScale + 2;
		private int LeftW => (Width - 7 - MapSide) * 123 / 231;
		private int BottomY => 24 + MapSide;
		private int BottomH => Height - BottomY - 2;
		private bool DataPanelFits => MapSide > 140;   // else it is a tab

		private Rectangle HeaderBox => new Rectangle(2, 1, LeftW + 2 + MapSide, 21);
		private Rectangle ResourceBox => new Rectangle(2, 23, LeftW, 43);
		private Rectangle DataBox => new Rectangle(2, 67, LeftW, 7 * TextRow + 5);
		private Rectangle HomeUnitsBox
		{
			get
			{
				int top = DataPanelFits ? DataBox.Bottom + 1 : 67;
				return new Rectangle(2, top, LeftW, 23 + MapSide - top);
			}
		}
		private Rectangle MapBox => new Rectangle(4 + LeftW, 23, MapSide, MapSide);
		private Rectangle BuildingBox => new Rectangle(MapBox.Right + 2, 1, Width - MapBox.Right - 4, BottomY - 9);
		private Rectangle FoodBox => new Rectangle(2, BottomY, (Width - 6) * 91 / 314, BottomH);
		private Rectangle ProductionBox
		{
			get
			{
				int w = (Width - 6) * 90 / 314;
				return new Rectangle(Width - w, BottomY - 7, w, BottomH + 7);
			}
		}
		private Rectangle InfoBox => new Rectangle(FoodBox.Right + 2, BottomY, ProductionBox.X - FoodBox.Right - 4, BottomH);
		private Rectangle InfoPage => new Rectangle(InfoBox.X + 3, InfoBox.Y + 11, InfoBox.Width - 6, InfoBox.Height - 13);

		private Rectangle ChangeButton => new Rectangle(ProductionBox.X + 1, ProductionBox.Y + 8, 33, 9);
		private Rectangle BuyButton => new Rectangle(ProductionBox.Right - 20, ProductionBox.Y + 8, 18, 9);
		private Rectangle RenameButton => new Rectangle(ProductionBox.X + 1, ProductionBox.Bottom - 10, 34, 9);
		private Rectangle ExitButton => new Rectangle(ProductionBox.Right - 24, ProductionBox.Bottom - 10, 22, 9);

		private const int BuildingRow = 6;
		private int BuildingRows => Math.Max(1, (BuildingBox.Height - 13) / BuildingRow);
		private Rectangle MoreButton => new Rectangle(BuildingBox.Right - 26, BuildingBox.Bottom - 10, 25, 9);

		private (string label, Tab? tab, Rectangle area)[] Tabs()
		{
			var names = new List<(string, Tab?)> { ("Info", Tab.Info), ("Happy", Tab.Happy), ("Map", Tab.Map) };
			if (!DataPanelFits) names.Add(("Data", Tab.Data));
			names.Add(("View", null));   // leads to the picture of the city
			int w = InfoBox.Width / names.Count;
			return names.Select((n, i) => (n.Item1, n.Item2, new Rectangle(InfoBox.X + i * w, InfoBox.Y,
				i == names.Count - 1 ? InfoBox.Width - i * w : w, 9))).ToArray();
		}

		private Rectangle GovernorLine
		{
			get
			{
				Rectangle page = DataPanelFits ? DataBox : InfoPage;
				return new Rectangle(page.X, page.Y + 3 + (DataPanelFits ? 6 : 10) * TextRow, page.Width, TextRow);
			}
		}

		// ─── drawing helpers ─────────────────────────────────────────────────────

		private void Fill(int x, int y, int w, int h, byte colour)
		{
			if (w > 0 && h > 0) this.FillRectangle(x, y, w, h, OriginalPalette.Slot(colour));
		}

		private void Frame(Rectangle r, byte colour)
		{
			Fill(r.X, r.Y, r.Width, 1, colour);
			Fill(r.X, r.Bottom - 1, r.Width, 1, colour);
			Fill(r.X, r.Y, 1, r.Height, colour);
			Fill(r.Right - 1, r.Y, 1, r.Height, colour);
		}

		private void Box(Rectangle r, string? title = null)
		{
			Pattern(r);
			Frame(r, Blue);
			if (title is null) return;
			Fill(r.X, r.Y, r.Width, 9, Blue);
			Say(title, r.X + 6, r.Y + 2);
		}

		private void Pattern(Rectangle r)
		{
			if (r.Width > 0 && r.Height > 0) this.AddLayer(OriginalSprites.BluePanel(r.Width, r.Height), r.X, r.Y, dispose: true);
		}

		private static int WidthOf(string text) =>
			OriginalSprites.SmallText(text, White) is Bytemap map ? map.Width : Resources.GetTextSize(1, text).Width;

		private void Say(string text, int x, int y, byte colour = White, TextAlign align = TextAlign.Left)
		{
			if (text.Length == 0) return;
			int w = WidthOf(text);
			x -= align == TextAlign.Center ? w / 2 : align == TextAlign.Right ? w : 0;
			if (OriginalSprites.SmallText(text, colour) is Bytemap map) this.AddLayer(map, x, y, dispose: true);
			else this.DrawText(text, 1, OriginalPalette.Slot(colour), x, y - 1);   // letters the original font lacks
		}

		private static string Fit(string text, int width)
		{
			if (WidthOf(text) <= width) return text;
			while (text.Length > 1 && WidthOf(text + ".") > width) text = text.Substring(0, text.Length - 1);
			return text + ".";
		}

		private void Button(Rectangle r, string text, byte colour = LightBlue)
		{
			Fill(r.X, r.Y, r.Width, r.Height, colour);
			Fill(r.X, r.Y, r.Width, 1, Grey);
			Fill(r.X, r.Y, 1, r.Height, Grey);
			Fill(r.X + 1, r.Bottom - 1, r.Width - 1, 1, Blue);
			Fill(r.Right - 1, r.Y, 1, r.Height - 1, Blue);
			Say(text, r.X + r.Width / 2 + 1, r.Y + 2, Blue, TextAlign.Center);
		}

		private void Put(Bytemap? sprite, int x, int y, int scale = 1)
		{
			if (sprite is null) return;
			if (scale == 1) this.AddLayer(sprite, x, y, dispose: true);
			else
			{
				using (sprite)
				using (Bytemap large = sprite.Scale(scale)) this.AddLayer(large, x, y);
			}
		}

		// Groups of icons in one line, moved together until they fit.
		private void IconLine(int x, int y, int width, params (OriginalSprites.Icon icon, int count)[] groups)
		{
			int total = groups.Sum(g => Math.Max(0, g.count));
			int gaps = 4 * Math.Max(0, groups.Count(g => g.count > 0) - 1);
			double step = total < 2 ? 8 : Math.Min(8, (width - gaps - 8) / (double)(total - 1));
			double at = x;
			if (step < 2.5)   // only outlines would be left
			{
				foreach (var (icon, count) in groups.Where(g => g.count > 0))
				{
					Put(OriginalSprites.CityIcon(icon), (int)at, y);
					Say($"{count}", (int)at + 10, y + 2);
					at += 14 + WidthOf($"{count}");
				}
				return;
			}
			foreach (var (icon, count) in groups)
			{
				for (int i = 0; i < count; i++, at += step) Put(OriginalSprites.CityIcon(icon), (int)at, y);
				if (count > 0) at += 4;
			}
		}

		// ─── panels ──────────────────────────────────────────────────────────────

		private bool DrawOriginal(uint gameTick)
		{
			bool blink = ProductionInvalid && gameTick % 4 > 1;
			if (!_update && blink == _blinkOn) return false;
			_blinkOn = blink;
			_update = false;

			Fill(0, 0, Width, Height, Black);
			DrawOriginalHeader();
			DrawOriginalResources();
			if (DataPanelFits) { Box(DataBox); DrawOriginalData(DataBox, false); }
			DrawHomeUnits();
			DrawOriginalMap();
			DrawOriginalBuildings();
			DrawFoodStorage();
			DrawOriginalInfo();
			DrawOriginalProduction(blink);
			return true;
		}

		private int[] CitizenPlaces()
		{
			Citizen[] citizens = _city.Citizens.ToArray();
			int[] places = new int[citizens.Length];
			double step = citizens.Length < 2 ? 8 : Math.Min(8, (HeaderBox.Width - 16 - 8 - 12) / (double)(citizens.Length - 1));
			double x = HeaderBox.X + 6;
			for (int i = 0; i < citizens.Length; i++, x += step)
			{
				if (i > 0 && Common.CitizenGroup(citizens[i]) is int group && group != Common.CitizenGroup(citizens[i - 1]))
					x += group == 3 ? 6 : 2;
				places[i] = (int)x;
			}
			return places;
		}

		private void DrawOriginalHeader()
		{
			Box(HeaderBox);
			Say($"{_city.Name} (Pop:{Common.NumberSeperator(_city.Population)})", HeaderBox.X + HeaderBox.Width / 2, HeaderBox.Y + 1, White, TextAlign.Center);
			Citizen[] citizens = _city.Citizens.ToArray();
			int[] places = CitizenPlaces();
			for (int i = 0; i < places.Length; i++) Put(OriginalSprites.Citizen(citizens[i]), places[i], HeaderBox.Y + 7);
		}

		private void DrawOriginalResources()
		{
			Rectangle r = ResourceBox;
			Box(r, "City Resources");
			int x = r.X + 2, w = r.Width - 4;
			int food = _city.FoodIncome, shields = _city.ShieldIncome;
			// What the city uses, then what is left over or missing.
			IconLine(x, r.Y + 9, w, (OriginalSprites.Icon.Food, _city.FoodCosts + Math.Min(0, food)),
				(food < 0 ? OriginalSprites.Icon.FoodLoss : OriginalSprites.Icon.Food, Math.Abs(food)));
			IconLine(x, r.Y + 17, w, (OriginalSprites.Icon.Shield, _city.ShieldCosts + Math.Min(0, shields)),
				(shields < 0 ? OriginalSprites.Icon.ShieldLoss : OriginalSprites.Icon.Shield, Math.Abs(shields)));
			IconLine(x, r.Y + 25, w, (OriginalSprites.Icon.Trade, _city.TradeTotal), (OriginalSprites.Icon.TradeLoss, _city.Corruption));
			IconLine(x, r.Y + 33, w, (OriginalSprites.Icon.Luxury, _city.Luxuries), (OriginalSprites.Icon.Tax, _city.Taxes),
				(OriginalSprites.Icon.Science, _city.Science));
		}

		private void DrawHomeUnits()
		{
			Rectangle r = HomeUnitsBox;
			Box(r);
			IUnit[] units = _city.Units;
			int scale = MapScale, columns, room;
			while (true)
			{
				columns = Math.Max(1, (r.Width - 6) / UnitSize(scale));
				room = columns * Math.Max(1, (r.Height - 4) / UnitSize(scale));
				if (units.Length <= room || scale == 1) break;
				scale--;
			}
			for (int i = 0; i < units.Length && i < room; i++)
			{
				if (i == room - 1 && units.Length > room) { Say($"+{units.Length - i}", r.Right - 3, r.Bottom - 8, White, TextAlign.Right); break; }
				DrawUnit(units[i].ToBitmap(false), r.X + 4 + i % columns * UnitSize(scale), r.Y + 2 + i / columns * UnitSize(scale), scale);
			}
		}

		// Three quarters of the map beside them, which at its full size made them too big (the user,
		// Jan 2027). The small canvas of 1991 keeps the sprite as it is.
		private static int UnitSize(int scale) => scale == 1 ? 16 : 12 * scale;

		// The sprite is shared with the map: it must not be disposed here.
		private void DrawUnit(Bytemap sprite, int x, int y, int scale)
		{
			if (scale == 1) this.AddLayer(sprite, x, y);
			else using (Bytemap large = Sized(sprite, UnitSize(scale))) this.AddLayer(large, x, y);
		}

		private void DrawOriginalMap()
		{
			Rectangle r = MapBox;
			Fill(r.X, r.Y, r.Width, r.Height, Black);
			ITile[,] tiles = _city.CityRadius;
			using (IBitmap map = tiles.ToBitmap(TileSettings.CityManager, Settings.RevealWorld ? null : Game.GetPlayer(_city.Owner)))
			using (Bytemap large = map.Bitmap.Scale(MapScale))
				this.AddLayer(large, r.X + 1, r.Y + 1);
			Frame(r, Blue);

			int size = 16 * MapScale;
			var worked = new HashSet<ITile>(_city.ResourceTiles);
			Player owner = Game.GetPlayer(_city.Owner);
			for (int tx = 0; tx < 5; tx++)
			for (int ty = 0; ty < 5; ty++)
			{
				ITile tile = tiles[tx, ty];
				var square = new Rectangle(r.X + 1 + tx * size, r.Y + 1 + ty * size, size, size);
				if (tile is null || !Settings.RevealWorld && !owner.Visible(tile))
				{
					// The transparent corners would show the map screen behind this one.
					Fill(square.X, square.Y, size, size, Black);
					continue;
				}
				if (_city.OccupiedTile(tile)) Frame(square, Red);
				if (worked.Contains(tile)) DrawYield(tile, square.X, square.Y);
			}
		}

		private void DrawYield(ITile tile, int x, int y)
		{
			int food = _city.FoodValue(tile), shield = _city.ShieldValue(tile), trade = _city.TradeValue(tile);
			int count = food + shield + trade, s = MapScale;
			if (count == 0)
			{
				Put(OriginalSprites.CityIcon(OriginalSprites.Icon.Unhappy), x + 4 * s, y + 4 * s, s);
				return;
			}
			int perLine = Math.Max(2, (count + 1) / 2);
			int step = perLine == 2 ? 8 * s : 8 * s / (perLine - 1);
			for (int i = 0; i < count; i++)
				Put(OriginalSprites.CityIcon(i >= food + shield ? OriginalSprites.Icon.Trade : i >= food ? OriginalSprites.Icon.Shield : OriginalSprites.Icon.Food),
					x + i % perLine * step, y + i / perLine * 8 * s, s);
		}

		private void DrawOriginalBuildings()
		{
			Rectangle r = BuildingBox;
			Box(r);
			IProduction[] items = Improvements;
			int start = _buildingsPage * BuildingRows;
			for (int i = start; i < items.Length && i < start + BuildingRows; i++)
			{
				int row = i - start, y = r.Y + 2 + row * BuildingRow;
				Put(OriginalSprites.BuildingIcon(items[i]), r.X + (row % 2 == 0 ? 21 : 1), y);
				bool sale = Own && !_city.BuildingSold && items[i] is IBuilding;
				Say(Fit((items[i] as ICivilopedia)?.Name ?? "", r.Width - 44 - (sale ? 10 : 0)), r.X + 42, y + 2, items[i] is IWonder ? Yellow : White);
				if (sale) Put(OriginalSprites.SellMark(), r.Right - 10, y + 1);
			}
			if (items.Length > BuildingRows) Button(MoreButton, "More");
		}

		private void DrawFoodStorage()
		{
			Rectangle r = FoodBox;
			Fill(r.X, r.Y, r.Width, r.Height, Blue);
			Say("Food Storage", r.X + 6, r.Y + 2);

			// Ten rows, one place more in each than the city has citizens.
			int needed = Math.Max(1, _city.FoodRequired), perLine = Math.Max(1, (needed + 9) / 10);
			double step = Math.Min(8, (r.Width - 13) / (double)Math.Max(1, perLine - 1));
			int rowH = Math.Max(1, Math.Min(8, (r.Height - 11) / 10));
			var store = new Rectangle(r.X + 1, r.Y + 9, Math.Min(r.Width - 2, (int)((perLine - 1) * step) + 10), rowH * 10 + 1);
			Pattern(store);
			if (_city.HasBuilding<Granary>()) Fill(store.X + 2, store.Y + rowH * 5, store.Width - 4, 1, Blue);
			for (int i = 0; i < _city.Food && i < perLine * 10; i++)
				Put(OriginalSprites.CityIcon(OriginalSprites.Icon.Food), store.X + 1 + (int)(i % perLine * step), store.Y + 1 + i / perLine * rowH);
		}

		private void DrawOriginalInfo()
		{
			Box(InfoBox);
			foreach (var (label, tab, area) in Tabs()) Button(area, label, tab == _tab ? White : LightBlue);
			Rectangle page = InfoPage;
			switch (_tab)
			{
				case Tab.Happy: DrawHappyPage(page); break;
				case Tab.Map: DrawUnitMapPage(page); break;
				case Tab.Data when !DataPanelFits: DrawOriginalData(page, true); break;
				default: DrawInfoPage(page); break;
			}
		}

		private IUnit[] PresentUnits => Game.GetUnits().Where(u => u.X == _city.X && u.Y == _city.Y).ToArray();

		private int RouteLines => Math.Min(_city.TradeRouteCount, InfoPage.Height > 100 ? 8 : 3);
		private int UnitsEnd => InfoPage.Bottom - RouteLines * TextRow - (_city.SmokeStacks > 0 ? 15 : 0);

		// Where each unit in the city stands on the Info page, and is clicked. Those without room
		// are left out.
		private (Rectangle[] places, int scale) PresentUnitPlaces(int count)
		{
			Rectangle page = InfoPage;
			for (int scale = MapScale; ; scale--)
			{
				int size = UnitSize(scale), across = scale == 1 ? (page.Width > 200 ? 22 : 18) : size + 4;
				int down = page.Height > 100 ? size + 8 : 16, columns = Math.Max(1, (page.Width + across - size) / across);
				var places = Enumerable.Range(0, count)
					.Select(i => new Rectangle(page.X + i % columns * across, page.Y + i / columns * down, size, size))
					.Where(r => r.Bottom <= UnitsEnd).ToArray();
				if (places.Length == count || scale == 1) return (places, scale);
			}
		}

		private void DrawInfoPage(Rectangle page)
		{
			var paid = _city.PaidTradeRoutes;
			var routes = _city.TradeRoutes.OrderByDescending(r => paid.Contains(r)).ThenByDescending(r => r.Value).ToArray();
			int lines = RouteLines, y = page.Bottom - lines * TextRow, unitsEnd = UnitsEnd;

			IUnit[] units = PresentUnits;
			var (places, scale) = PresentUnitPlaces(units.Length);
			for (int i = 0; i < places.Length; i++)
			{
				DrawUnit(units[i].ToBitmap(), places[i].X, places[i].Y, scale);
				string home = units[i].Home?.Name ?? "NON";
				if (i == places.Length - 1 && units.Length > places.Length) home = $"+{units.Length - places.Length}";
				else home = (home.Length > 3 ? home.Substring(0, 3) : home) + ".";
				Say(home, places[i].X, places[i].Bottom, Black);
			}

			for (int i = 0; i < lines; i++, y += TextRow)
			{
				bool more = i == lines - 1 && routes.Length > lines;
				Say(more ? $"+{routes.Length - i} more routes" : $"{routes[i].Partner.Name}:+{routes[i].Value}",
					page.X, y, !more && paid.Contains(routes[i]) ? Green : White);
			}
			double step = Math.Min(13, (page.Width - 12) / (double)Math.Max(1, _city.SmokeStacks));
			for (int i = 0; i < _city.SmokeStacks; i++) Put(OriginalSprites.SmokeStack(), page.X + (int)(i * step), unitsEnd);
		}

		// The original showed row by row what calmed the citizens. Scifilization works that out
		// in one go, so this names the helpers without a share for each.
		private void DrawHappyPage(Rectangle page)
		{
			Citizen[] citizens = _city.Citizens.ToArray();
			double step = Math.Min(8, (page.Width - 8) / (double)Math.Max(1, citizens.Length - 1));
			for (int i = 0; i < citizens.Length; i++) Put(OriginalSprites.Citizen(citizens[i]), page.X + (int)(i * step), page.Y);
			int y = page.Y + 16;
			Fill(page.X, y, page.Width, 1, Blue);
			y += 3;
			Say($"{_city.HappyCitizens} happy {_city.ContentCitizens} content {_city.UnhappyCitizens} angry", page.X, y);
			y += TextRow + 1;
			(string text, byte colour) state = _city.IsInDisorder ? ("Civil disorder", Red)
				: _city.WasWeLoveKing ? ("We love the King day", Yellow) : ("The city is calm", Green);
			Say(state.text, page.X, y, state.colour);
			y += TextRow + 2;
			if (_city.Luxuries > 0)
			{
				IconLine(page.X, y, page.Width, (OriginalSprites.Icon.Luxury, _city.Luxuries));
				y += 9;
			}
			foreach (IBuilding building in _city.Buildings.Where(b => b is Temple or Colosseum or Cathedral or Hospital
				or NeuralLab or CivicMonument or BreedingShrine or CascadeCathedral))
			{
				if (y + 8 > page.Bottom) break;
				Put(OriginalSprites.BuildingIcon(building), page.X, y - 1);
				Say(building.Name, page.X + 22, y + 1);
				y += 10;
			}
		}

		private void DrawUnitMapPage(Rectangle page)
		{
			// Whole pixels per square would leave most of the page empty, so squares differ by one.
			double scale = Math.Min((page.Width - 2) / (double)Map.WIDTH, (page.Height - 2) / (double)Map.HEIGHT);
			int w = (int)(Map.WIDTH * scale), h = (int)(Map.HEIGHT * scale);
			int x0 = page.X + (page.Width - w) / 2, y0 = page.Y + (page.Height - h) / 2;
			Fill(x0, y0, w, h, Black);
			Frame(new Rectangle(x0 - 1, y0 - 1, w + 2, h + 2), LightBlue);
			byte sea = OriginalPalette.Slot(1), land = OriginalPalette.Slot(2);
			for (int x = 0; x < w; x++)
			for (int y = 0; y < h; y++)
			{
				int mx = (int)(x / scale), my = (int)(y / scale);
				if (Settings.RevealWorld || Human.Visible(mx, my)) Bitmap[x0 + x, y0 + y] = Map[mx, my]!.IsOcean ? sea : land;
			}
			void Dot(int mx, int my, byte colour) =>
				Fill(x0 + Math.Min(w - 2, (int)(mx * scale)), y0 + Math.Min(h - 2, (int)(my * scale)), 2, 2, colour);
			foreach (IUnit unit in _city.Units) Dot(unit.X, unit.Y, OriginalPalette.Light(_city.Owner) == White ? Yellow : OriginalPalette.Light(_city.Owner));
			Dot(_city.X, _city.Y, White);
		}

		// Scifilization's figures that the original screen has no place for.
		private void DrawOriginalData(Rectangle page, bool oneColumn)
		{
			int food = _city.FoodIncome;
			bool greys = Game.Instance.GreyCities.Contains((_city.X, _city.Y));
			int tax = _city.Player.TaxesRate, luxury = _city.Player.LuxuriesRate;
			(string label, string value, byte colour)[] rows =
			{
				("Growth", food > 0 ? $"{(_city.FoodRequired - _city.Food + food - 1) / food} turns" : food < 0 ? "famine" : "none", food < 0 ? Red : White),
				("Treasury", $"{_city.NetGold:+0;-0;0}", _city.NetGold < 0 ? Red : White),
				("Corruption", greys ? $"{_city.Corruption} Greys" : $"{_city.Corruption}", greys ? Red : White),
				("Pollution", $"{_city.SmokeStacks}", _city.SmokeStacks > 0 ? Red : White),
				("Upkeep", $"{_city.ShieldCosts} shields", White),
				("Tax", $"{tax * 10}% {_city.Taxes}", White),
				("Science", $"{(10 - tax - luxury) * 10}% {_city.Science}", White),
				("Luxury", $"{luxury * 10}% {_city.Luxuries}", White),
				("Output", $"{_city.EconomicOutput}", White),
				("Culture", $"{_city.CultureRate}", White),
			};
			int perColumn = oneColumn ? rows.Length : 5, columns = (rows.Length + perColumn - 1) / perColumn;
			int w = (page.Width - 6) / columns;
			for (int i = 0; i < rows.Length; i++)
			{
				int x = page.X + 3 + i / perColumn * w, y = page.Y + 3 + i % perColumn * TextRow;
				Say(rows[i].label, x, y);
				Say(rows[i].value, x + w - 6, y, rows[i].colour, TextAlign.Right);
			}
			if (!Own) return;
			Rectangle line = GovernorLine;
			string mode = GovernorLabel(_city);
			Say("Governor (G)", line.X + 3, line.Y, Yellow);
			Say(mode.Substring(0, 1) + mode.Substring(1).ToLower(), line.Right - 9, line.Y, mode == "OFF" ? White : Green, TextAlign.Right);
		}

		private void DrawOriginalProduction(bool blink)
		{
			Rectangle r = ProductionBox;
			Fill(r.X, r.Y, r.Width, r.Height, Blue);
			IProduction item = _city.CurrentProduction;
			// A unit's picture leaves room for its name only on a larger canvas; 1991 had none.
			if (item is not IUnit) Say(Fit((item as ICivilopedia)?.Name ?? "", r.Width - 4), r.X + r.Width / 2, r.Y + 1, White, TextAlign.Center);
			else if (r.Width > 120) Say(Fit((item as ICivilopedia)?.Name ?? "", r.Width / 2 - 12), r.X + 3, r.Y + 1);
			if (Own)
			{
				Button(ChangeButton, "Change", blink ? Yellow : LightBlue);
				Button(BuyButton, "Buy", _city.BuyPrice > 0 ? LightBlue : Grey);
			}
			if (item is IUnit unit)
			{
				// Between the two buttons, as in 1991.
				Bytemap picture = unit.ToBitmap(_city.Owner);
				this.AddLayer(picture, (ChangeButton.Right + BuyButton.X) / 2 - 8, r.Y + 1);
			}

			var notes = new List<(string text, byte colour)>();
			StrategicResource missing = _city.MissingResource(item);
			if (missing != StrategicResource.None) notes.Add(($"No {missing}: +50%", Yellow));
			IProduction[] queue = _city.ProductionQueue.ToArray();
			int most = r.Height > 140 ? 6 : 2;
			for (int i = 0; i < queue.Length && i < most; i++)
				notes.Add(i == most - 1 && queue.Length > most ? ($"+{queue.Length - i} more", White)
					: ($"{i + 1}. {(queue[i] as ICivilopedia)?.Name}", White));

			int bottom = RenameButton.Y - 2, notesTop = bottom - notes.Count * TextRow;
			int cost = Math.Max(1, Math.Max(_city.ProductionCost(item), _city.Shields));
			int perLine = Math.Max(10, (cost + 9) / 10), rows = (cost + perLine - 1) / perLine;
			double step = Math.Min(8, (r.Width - 13) / (double)Math.Max(1, perLine - 1));
			int rowH = Math.Max(1, Math.Min(8, (notesTop - r.Y - 21) / rows));
			var box = new Rectangle(r.X + 1, r.Y + 18, Math.Min(r.Width - 2, (int)((perLine - 1) * step) + 10), rows * rowH + 1 + (rowH < 8 ? 8 - rowH : 0));
			Pattern(box);
			for (int i = 0; i < _city.Shields; i++)
				Put(OriginalSprites.CityIcon(OriginalSprites.Icon.Shield), box.X + 1 + (int)(i % perLine * step), box.Y + 1 + i / perLine * rowH);

			for (int i = 0; i < notes.Count; i++) Say(Fit(notes[i].text, r.Width - 6), r.X + 3, notesTop + i * TextRow, notes[i].colour);
			if (Own) Button(RenameButton, "Rename");
			Button(ExitButton, "Exit", Red);
		}

		// ─── input ───────────────────────────────────────────────────────────────

		private bool OriginalKey(KeyboardEventArgs args)
		{
			Tab? tab = args.KeyChar switch { 'I' => Tab.Info, 'H' => Tab.Happy, 'M' => Tab.Map, 'D' => DataPanelFits ? null : Tab.Data, _ => null };
			if (tab is not null) return Show(tab.Value);
			if (args.KeyChar == 'V') return ShowView();
			return false;
		}

		private bool Show(Tab tab)
		{
			_tab = tab;
			_update = true;
			return true;
		}

		private bool ShowView()
		{
			Common.AddScreen(new CityView(_city, viewOnly: true));
			return true;
		}

		private bool OriginalClick(ScreenEventArgs args)
		{
			Point at = args.Location;
			if (ExitButton.Contains(at)) { CloseScreen(); return true; }
			foreach (var (_, tab, area) in Tabs())
				if (area.Contains(at)) return tab is null ? ShowView() : Show(tab.Value);
			if (InfoBox.Contains(at) && _tab == Tab.Info) return WakeUnit(at);

			// Paging changes nothing in the city, so it also works in a city only looked at.
			if (Improvements.Length > BuildingRows && MoreButton.Contains(at))
			{
				_buildingsPage = (_buildingsPage + 1) * BuildingRows >= Improvements.Length ? 0 : _buildingsPage + 1;
				_update = true;
				return true;
			}
			if (!Own) return true;

			// These two open when the button is let go, or the menu would get the release.
			if (ChangeButton.Contains(at) || BuyButton.Contains(at)) return true;
			if (RenameButton.Contains(at)) return OpenRename();
			if ((DataPanelFits || _tab == Tab.Data) && GovernorLine.Contains(at)) return CycleGovernor();
			if (MapBox.Contains(at)) return WorkTile(at);
			if (HeaderBox.Contains(at)) return ClickCitizen(at);
			if (BuildingBox.Contains(at) && !_city.BuildingSold && at.X >= BuildingBox.Right - 12)
			{
				int row = (at.Y - BuildingBox.Y - 2) / BuildingRow;
				if (at.Y < BuildingBox.Y + 2 || row >= BuildingRows) return true;
				if (Improvements.ElementAtOrDefault(_buildingsPage * BuildingRows + row) is IBuilding building)
				{
					var confirm = new ConfirmSell(building);
					confirm.Sell += SellBuilding;
					Common.AddScreen(confirm);
				}
			}
			return true;
		}

		private bool OriginalRelease(Point at)
		{
			_mouseDown = false;
			if (Own && ChangeButton.Contains(at)) return OpenChange();
			if (Own && BuyButton.Contains(at)) return OpenBuy();
			return false;
		}

		private bool WorkTile(Point at)
		{
			int size = 16 * MapScale, x = (at.X - MapBox.X - 1) / size, y = (at.Y - MapBox.Y - 1) / size;
			if (at.X <= MapBox.X || at.Y <= MapBox.Y || x > 4 || y > 4) return true;
			if (_city.CityRadius[x, y] is ITile tile) _city.SetResourceTile(tile);
			_update = true;
			return true;
		}

		private bool ClickCitizen(Point at)
		{
			if (at.Y < HeaderBox.Y + 7) return true;
			Citizen[] citizens = _city.Citizens.ToArray();
			int[] places = CitizenPlaces();
			// The last one drawn lies on top.
			int hit = Array.FindLastIndex(places, x => at.X >= x && at.X < x + 8);
			if (hit < 0) return true;
			if ((int)citizens[hit] >= (int)Citizen.Taxman)
				_city.ChangeSpecialist(citizens.Take(hit).Count(c => (int)c >= (int)Citizen.Taxman));
			else if (_city.ResourceTiles.LastOrDefault(t => t.X != _city.X || t.Y != _city.Y) is ITile tile)
				_city.SetResourceTile(tile);   // takes a worker off the land
			_update = true;
			return true;
		}

		private bool WakeUnit(Point at)
		{
			if (!Own) return true;
			IUnit[] units = PresentUnits;
			int hit = Array.FindIndex(PresentUnitPlaces(units.Length).places, r => r.Contains(at));
			if (hit >= 0) Wake(units[hit]);
			return true;
		}
	}
}
