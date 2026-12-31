// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using CivOne.IO;

namespace CivOne.Graphics.Sprites
{
	public static class Pattern
	{
		private static Free Free => Free.Instance;

		private static Bytemap PatternPanelGrey() =>
			Original.OriginalTheme.Active ? Original.OriginalSprites.GreyPanel(32, 16) : Free.PanelGrey;

		private static Bytemap PatternPanelBlue() =>
			Original.OriginalTheme.Active ? Original.OriginalSprites.BluePanel(32, 16) : Free.PanelBlue;

		public static readonly ISprite PanelGrey = new CachedSprite(PatternPanelGrey);
		public static readonly ISprite PanelBlue = new CachedSprite(PatternPanelBlue);

		public static void ClearCaches()
		{
			foreach (ISprite pattern in new[] { PanelGrey, PanelBlue }) (pattern as ICached)?.Clear();
		}
	}
}