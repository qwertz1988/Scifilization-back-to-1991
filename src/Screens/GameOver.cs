// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System.Linq;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.IO;
using CivOne.Original;

namespace CivOne.Screens
{
	[Expand]
	internal class GameOver : BaseScreen
	{
		private readonly Picture _background;
		private readonly string[] _textLines;
		private readonly bool _original;
		private int _currentLine = 0;
		private int _lineTick = 0;

		private int OX => (Width - 320) / 2;
		private int OY => (Height - 200) / 2;

		protected override bool HasUpdate(uint gameTick)
		{
			if (gameTick % 10 != 0) return false;
			_lineTick++;

			if (_lineTick % 6 != 0) return false;

			if (_textLines.Length <= _currentLine)
			{
				EndSequence.Run("Defeated", () => Runtime.Quit());
				Destroy();
				return true;
			}

			if (_original)
			{
				this.AddLayer(_background, OX, OY);
				OriginalText.Shadowed(this, 5, _textLines[_currentLine++], OX + 160, OY + 8);
				return true;
			}
			this.AddLayer(_background, OX, OY)
				.DrawText(_textLines[_currentLine], 5, 15, OX + 159, OY + 7, TextAlign.Center)
				.DrawText(_textLines[_currentLine], 5, 13, OX + 159, OY + 9, TextAlign.Center)
				.DrawText(_textLines[_currentLine], 5, 14, OX + 159, OY + 8, TextAlign.Center);

			_currentLine++;
			return true;
		}

		public GameOver()
		{
			Tune = OriginalTunes.Lament;
			// The ruins of 1991.
			OriginalPicture? ruins = OriginalArt.Picture(OriginalFiles.Ruins);
			using Palette palette = Common.DefaultPalette;
			OriginalStage? stage = OriginalStage.Open(palette, true, ruins);
			_original = stage is not null;
			_background = _original ? new Picture(stage!.Whole(ruins!), palette) : new Picture(Free.Instance.Backdrop(320, 200), Common.GetPalette256);
			Palette = _background.Palette;
			this.AddLayer(_background, OX, OY);

			// Load text and replace strings
			_textLines = TextFile.Instance.GetGameText("KING/ARCH");
			if (_original && OriginalArt.Lines(OriginalFiles.KingTexts) is string[] king)
				_textLines = king.SkipWhile(l => l != "*ARCH").Skip(1).TakeWhile(l => !l.StartsWith("*")).ToArray();
			for (int i = 0; i < _textLines.Length; i++)
				_textLines[i] = _textLines[i].Replace("$RPLC1", Human.LatestAdvance).Replace("$US", Human.LeaderName.ToUpper()).Replace("^", "");
		}
	}
}
