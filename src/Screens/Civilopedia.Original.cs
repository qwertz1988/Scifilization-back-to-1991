// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
//
// The Civilopedia of 1991, with the player's own files: the white page with its frame, the
// picture, the headline and the original story. Then follow Scifilization's text on what the
// thing does and its figures, because the rules are Scifilization's.

using System;
using System.Collections.Generic;
using System.Linq;
using CivOne.Advances;
using CivOne.Buildings;
using CivOne.Concepts;
using CivOne.Enums;
using CivOne.Graphics;
using CivOne.Graphics.Sprites;
using CivOne.IO;
using CivOne.Original;
using CivOne.Tiles;
using CivOne.Units;
using CivOne.Wonders;

namespace CivOne.Screens
{
	internal partial class Civilopedia
	{
		private const int BookLine = 9, WidestColumn = 400, FrameSize = 8;
		private const byte Blue = 1, Green = 2, Black = 5, LightBlue = 9, Red = 12, Yellow = 14, White = 15;

		private static bool InOldBook => OriginalPedia.Active;
		private static byte Ink(byte colour) => OriginalPalette.Slot(colour);

		private int _bookPage;
		private List<List<Row>>? _bookPages;

		private int ColumnWidth => Math.Min(Width - 24, WidestColumn);
		private int ColumnLeft => (Width - ColumnWidth) / 2;

		// One line of the page. Target makes its first piece of text a link.
		private sealed class Row
		{
			public string Text = "", After = "";
			public byte Colour = Black;
			public int Indent, Height = BookLine;
			public ICivilopedia? Target;
			public Bytemap? Picture;   // in front of the text
		}

		private bool NextBookPage()
		{
			if (_singlePage is null || _bookPages is null || _bookPage + 1 >= _bookPages.Count) return false;
			_bookPage++;
			_update = true;
			return true;
		}

		private void DrawBook()
		{
			if (_singlePage is null)
			{
				DrawBookIndex();
				return;
			}
			OriginalPedia.Illustration? picture = OriginalPedia.Picture(_singlePage);
			int top = picture is not null ? Math.Max(76, 8 + picture.Pixels.Height) : _singlePage is IUnit ? 70 : 60;
			_bookPages ??= Paginate(top);

			this.Clear(Ink(White));
			DrawBookFrame();
			int titleLeft = ColumnLeft, picturesWidth = 0;
			if (picture is not null)
			{
				picturesWidth = picture.Pixels.Width;
				this.AddLayer(Merge(picture), titleLeft, 8);
			}
			else if (_singlePage is IUnit unit)
			{
				picturesWidth = 48;
				this.AddLayer(Triple(Graphics.Sprites.Unit.Base(unit.Type, Game.PlayerNumber(Human)).Bitmap), titleLeft + 8, 12);
			}
			int middle = titleLeft + picturesWidth + (ColumnWidth - picturesWidth) / 2;
			string title = _singlePage.Name.ToUpperInvariant();
			int room = ColumnWidth - picturesWidth - 4;
			int font = Resources.GetTextSize(5, title).Width <= room ? 5 : Resources.GetTextSize(0, title).Width <= room ? 0 : OriginalTheme.SmallFont;
			this.DrawText(title, font, Ink(Black), middle, 20, TextAlign.Center)
				.DrawText(GetCategory(), OriginalTheme.BookFont, Ink(7), middle, 38, TextAlign.Center);
			if (_discovered) this.DrawText($"({_how})", OriginalTheme.BookFont, Ink(7), middle, 50, TextAlign.Center);

			int y = top;
			foreach (Row row in _bookPages[_bookPage])
			{
				int x = ColumnLeft + row.Indent, textY = y + (row.Height - BookLine) / 2;
				if (row.Picture is not null) this.AddLayer(row.Picture, x - row.Picture.Width - 4, y + (row.Height - row.Picture.Height) / 2);
				this.DrawText(row.Text, OriginalTheme.BookFont, Ink(row.Colour), x, textY);
				int width = TextWidth(row.Text);
				if (row.After.Length > 0) this.DrawText(row.After, OriginalTheme.BookFont, Ink(Black), x + width, textY);
				if (row.Target is not null) _links.Add(new PageLink { X = x, Y = textY, W = width, Target = row.Target });
				y += row.Height;
			}
		}

		private static int TextWidth(string text) => text.Length == 0 ? 0 : Resources.GetTextSize(OriginalTheme.BookFont, text).Width;

		// How many names the index shows at once.
		private int IndexStep
		{
			get
			{
				if (!InOldBook) return 78;
				GetListLayout(out int perColumn, out int columns, out _);
				return perColumn * columns;
			}
		}

		private void DrawBookIndex()
		{
			this.Clear(Ink(Yellow))
				.FillRectangle(Width / 2 - 100, 2, 200, 11, Ink(White))
				.FillRectangle(2, 28, Width - 4, Height - 30, Ink(White))
				.DrawText("ENCYCLOPEDIA of CIVILIZATION", 0, Ink(Black), Width / 2 + 1, 5, TextAlign.Center)
				.DrawText("ENCYCLOPEDIA of CIVILIZATION", 0, Ink(Green), Width / 2, 4, TextAlign.Center);
			if (_pages.Length > IndexStep) this.DrawText("MORE", 0, Ink(Red), OX + 8, 18, TextAlign.Left);
			this.DrawText("EXIT", 0, Ink(Red), OX + 286, 18, TextAlign.Left);

			GetListLayout(out int perColumn, out int columns, out int columnWidth);
			for (int i = _startIndex; i < Math.Min(_pages.Length, _startIndex + perColumn * columns); i++)
			{
				int x = LIST_PAD + (i - _startIndex) / perColumn * columnWidth, y = LIST_Y + (i - _startIndex) % perColumn * LIST_LINE;
				string name = _pages[i].Name;
				while (name.Length > 1 && Resources.GetTextSize(0, name).Width > columnWidth - 4) name = name.TrimEnd('.').Remove(name.TrimEnd('.').Length - 1) + ".";
				this.DrawText(name, 0, Ink(Black), x, y);
				_links.Add(new PageLink { X = x, Y = y, W = columnWidth, Target = _pages[i] });
			}
		}

		// ─── what stands on the pages ────────────────────────────────────────────

		private List<List<Row>> Paginate(int top)
		{
			int room = Height - FrameSize - 1 - top;
			var story = new List<Row>();
			// "Civilopedia Text" off leaves the story out.
			if (Game.CivilopediaText && OriginalPedia.Story(_singlePage) is string text)
				story.AddRange(Wrap(text, Blue));
			List<Row> facts = Facts();

			var pages = new List<List<Row>>();
			if (story.Count > 0 && facts.Count > 0 && story.Concat(facts).Sum(r => r.Height) + BookLine <= room)
			{
				story.Add(new Row());
				pages.Add(story.Concat(facts).ToList());
				return pages;
			}
			foreach (List<Row> part in new[] { story, facts })
			{
				int left = 0;
				foreach (Row row in part)
				{
					if (row.Height > left) { pages.Add(new List<Row>()); left = room; }
					if (pages[pages.Count - 1].Count == 0 && row.Text.Length == 0) continue;   // no gap at the top
					pages[pages.Count - 1].Add(row);
					left -= row.Height;
				}
			}
			if (pages.Count == 0) pages.Add(new List<Row>());
			return pages;
		}

		private List<Row> Facts()
		{
			var rows = new List<Row>();
			for (byte page = 1; page <= 2; page++)
			{
				string[] text = GetBlurb(page);
				if (text.Length == 0 || page == 2 && text.SequenceEqual(GetBlurb(1))) continue;   // his inventions say it twice
				if (rows.Count > 0) rows.Add(new Row());
				foreach (string paragraph in Join(text)) rows.AddRange(paragraph.Length == 0 ? new[] { new Row() } : Wrap(paragraph, Black));
			}
			if (rows.Count > 0 && _singlePage is not IConcept) rows.Add(new Row());

			void Line(string text) => rows.Add(new Row { Text = text, Colour = LightBlue });
			void Tech(string label, IAdvance? tech)
			{
				if (tech is null) Line($"{label} nothing");
				else { Line(label); Link(tech, 16); }
			}
			void Link(object target, int indent, string after = "", Bytemap? picture = null, byte colour = Blue) => rows.Add(new Row
			{
				Text = ((ICivilopedia)target).Name, After = after, Target = (ICivilopedia)target, Indent = indent, Colour = colour,
				Picture = picture, Height = picture is null ? BookLine : Math.Max(BookLine, picture.Height + 1)
			});

			switch (_singlePage)
			{
				case ITile tile:
					List<string[]> blocks = TerrainTable(tile, out int move, out int defense);
					foreach (string[] block in blocks)
					{
						rows.Add(new Row { Text = block[0], Colour = Blue });
						foreach (string line in block.Skip(1)) rows.Add(new Row { Text = line, Colour = LightBlue, Indent = 4 });
						rows.Add(new Row { Height = 4 });
					}
					rows.Add(new Row { Text = TerrainNoteDespotism });
					rows.Add(new Row { Text = TerrainNoteRepublic });
					rows.Add(new Row { Height = 4 });
					rows.Add(new Row { Text = $"Movement cost: {move} MP", Colour = Blue });
					rows.Add(new Row { Text = $"Defense bonus: +{defense}%", Colour = Blue });
					break;
				case IBuilding building:
					Tech("Requires", building.RequiredTech);
					Line($"Cost: {building.Price * 10} shields.");
					rows.Add(new Row { Text = $"Maintenance: {building.Maintenance}{IconGlyphs.Gold} a turn.", Colour = Red });
					break;
				case IWonder wonder:
					Tech("Requires", wonder.RequiredTech);
					Line($"Cost: {wonder.Price * 10} shields.");
					if (wonder.ObsoleteTech is not null) Tech("Obsolete with", wonder.ObsoleteTech);
					break;
				case IUnit unit:
					Tech("Requires", unit.RequiredTech);
					Line($"Cost: {unit.Price * 10} resources.");
					Line($"Attack: {unit.Attack}   Defense: {unit.Defense}   Movement: {unit.Move}");
					if (unit.ObsoleteTech is not null) Tech("Obsolete with", unit.ObsoleteTech);
					break;
				case IAdvance advance:
					if (advance.RequiredTechs.Length > 0) Line("Requires");
					foreach (IAdvance needed in advance.RequiredTechs) Link(needed, 16);
					IAdvance[] next = Common.Advances.Where(a => a.Requires(advance.Id)).ToArray();
					bool Needs(IAdvance? tech) => tech is not null && tech.Id == advance.Id;
					IUnit[] units = Reflect.GetUnits().Where(u => Needs(u.RequiredTech)).ToArray();
					IBuilding[] buildings = Reflect.GetBuildings().Where(b => Needs(b.RequiredTech)).ToArray();
					IWonder[] wonders = Reflect.GetWonders().Where(w => Listed(w) && Needs(w.RequiredTech)).ToArray();
					if (next.Length + units.Length + buildings.Length + wonders.Length > 0) Line("Allows");
					foreach (IAdvance tech in next)
					{
						string with = string.Join(" and ", tech.RequiredTechs.Where(a => a.Id != advance.Id).Select(a => a.Name));
						Link(tech, 16, with.Length > 0 ? $" (with {with})" : "");
					}
					foreach (IUnit u in units) Link(u, 36, " unit", Graphics.Sprites.Unit.Base(u.Type, Game.PlayerNumber(Human)).Bitmap, Red);
					foreach (IBuilding b in buildings) Link(b, 36, " improvement", OriginalSprites.BuildingIcon(b), Green);
					foreach (IWonder w in wonders) Link(w, 36, " Wonder", OriginalSprites.BuildingIcon(w), Green);
					break;
			}
			return rows;
		}

		// Scifilization's lines are cut for its narrow page. They are joined again, but lists stay.
		private static IEnumerable<string> Join(string[] lines)
		{
			string text = "";
			string last = "";
			foreach (string line in lines)
			{
				bool goesOn = last.Length >= 20 && line.Length > 0 && char.IsLetterOrDigit(line[0]) && !last.EndsWith(":") && !last.StartsWith(" ");
				if (goesOn) text += " " + line.Trim();
				else
				{
					if (text.Length > 0) yield return text;
					if (line.Length == 0) yield return "";
					text = line;
				}
				last = line;
			}
			if (text.Length > 0) yield return text;
		}

		private IEnumerable<Row> Wrap(string text, byte colour)
		{
			text = text.Replace('\u2014', '-').Replace('\u2013', '-');   // the original letters have no dashes
			int indent = text.Length - text.TrimStart().Length;
			string line = "";
			foreach (string word in text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string longer = line.Length == 0 ? word : line + " " + word;
				if (line.Length > 0 && TextWidth(longer) > ColumnWidth - 4 * indent)
				{
					yield return new Row { Text = line, Colour = colour, Indent = 4 * indent };
					longer = word;
				}
				line = longer;
			}
			yield return new Row { Text = line, Colour = colour, Indent = 4 * indent };
		}

		// ─── pictures ────────────────────────────────────────────────────────────

		private void DrawBookFrame()
		{
			if (OriginalArt.Picture(OriginalArt.Coast) is not OriginalPicture sheet) return;
			int style = _singlePage.Name.Length % 2 * 32;   // the original drew lots
			Bytemap Piece(int i)
			{
				Bytemap piece = sheet.Slice(192 + style + 8 * (i % 4), 120 + 8 * (i / 4), FrameSize, FrameSize);
				for (int y = 0; y < FrameSize; y++)
				for (int x = 0; x < FrameSize; x++) piece[x, y] = Ink(piece[x, y]);
				return piece;
			}
			int right = Width - FrameSize, bottom = Height - FrameSize;
			for (int x = FrameSize; x < right; x += FrameSize) this.AddLayer(Piece(4), x, 0).AddLayer(Piece(6), x, bottom);
			for (int y = FrameSize; y < bottom; y += FrameSize) this.AddLayer(Piece(7), 0, y).AddLayer(Piece(5), right, y);
			this.AddLayer(Piece(0), 0, 0).AddLayer(Piece(1), right, 0).AddLayer(Piece(2), 0, bottom).AddLayer(Piece(3), right, bottom);
		}

		// Gives the picture's colours the palette slots that nothing on this page uses: neither
		// Scifilization's tokens nor the original colours of the letters and small pictures.
		private Bytemap Merge(OriginalPedia.Illustration picture)
		{
			var free = new Queue<int>(Enumerable.Range(19, OriginalPalette.Slot(1) - 19)
				.Concat(Enumerable.Range(OriginalPalette.SlotOf255 + 1, 255 - OriginalPalette.SlotOf255)));
			var slots = new Dictionary<byte, byte> { [0] = 0 };
			using Palette palette = Palette.Copy();
			Bytemap output = new Bytemap(picture.Pixels.Width, picture.Pixels.Height);
			for (int y = 0; y < output.Height; y++)
			for (int x = 0; x < output.Width; x++)
			{
				byte colour = picture.Pixels[x, y];
				if (!slots.TryGetValue(colour, out byte slot))
				{
					if (free.Count == 0) slot = Nearest(palette, picture.Colours[colour], slots.Values);
					else palette[slot = (byte)free.Dequeue()] = picture.Colours[colour];
					slots[colour] = slot;
				}
				output[x, y] = slot;
			}
			Palette = palette;
			return output;
		}

		private static byte Nearest(Palette palette, Colour colour, IEnumerable<byte> slots)
		{
			int Distance(Colour c) => Math.Abs(c.R - colour.R) + Math.Abs(c.G - colour.G) + Math.Abs(c.B - colour.B);
			return slots.Where(s => s != 0).OrderBy(s => Distance(palette[s])).First();
		}

		private static Bytemap Triple(Bytemap sprite)
		{
			Bytemap output = new Bytemap(sprite.Width * 3, sprite.Height * 3);
			for (int y = 0; y < output.Height; y++)
			for (int x = 0; x < output.Width; x++) output[x, y] = sprite[x / 3, y / 3];
			return output;
		}
	}
}
