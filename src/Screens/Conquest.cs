// CivOne
//
// To the extent possible under law, the person who associated CC0 with
// CivOne has waived all copyright and related or neighboring rights
// to CivOne.
//
// You should have received a copy of the CC0 legalcode along with this
// work. If not, see <http://creativecommons.org/publicdomain/zero/1.0/>.

using System.Drawing;
using System.Linq;
using CivOne.Civilizations;
using CivOne.Enums;
using CivOne.Events;
using CivOne.Graphics;
using CivOne.Leaders;

namespace CivOne.Screens
{
	[Expand]
	internal partial class Conquest : BaseScreen
	{
		private struct Enemy
		{
			public string DestroyYear;
			public ILeader Leader;
			public ICivilization Civilization;
		}

		private const int NOISE_COUNT = 64;
		private int _noiseCounter;
		private readonly byte[,] _noiseMap = null!;
		private readonly Enemy[] _enemies;

		private int _enemy = 0;
		private int _step = 0;

		private int _timer = 0;

		private Picture _background = null!, _overlay = null!;

		private string HumanName => Game.CurrentPlayer.LeaderName;

		private int OX => (Width - 320) / 2;
		private int OY => (Height - 200) / 2;

		private void SetPalette()
		{
			if (SetScene(_enemy)) return;
			Palette palette = _enemies[_enemy].Leader.GetPortrait().Palette;
			for (int i = 64; i < 144; i++)
			{
				Palette[i] = palette[i];
			}
		}

		private Point GetPoint(int number)
		{
			switch(number)
			{
				case 0: return new Point(8, 49);
				case 1: return new Point(284, 49);
				case 2: return new Point(54, 49);
				case 3: return new Point(238, 49);
				case 4: return new Point(100, 49);
				case 5: return new Point(192, 49);
				case 6: return new Point(146, 49);
			}
			return new Point(8, 49);
		}

		protected override bool HasUpdate(uint gameTick)
		{
			if (_enemy >= 0 && ++_timer > NOISE_COUNT)
			{
				_timer = 0;
				_step++;
				if (_step == 2)
				{
					_overlay = new Picture(_background);
					_overlay.AddLayer(Face(FaceState.Angry), 90, 0);
					_noiseCounter = NOISE_COUNT + 2;
					if (_stage is not null) Hang(Small(_enemies[_enemy].Leader)!, _enemy);
					else _background.AddLayer(_enemies[_enemy].Leader.PortraitSmall, GetPoint(_enemy));
				}
				if (_step == 3)
				{
					_step = 0;
					_enemy++;
					if (_enemy > _enemies.GetUpperBound(0))
					{
						_step = 4;
						_enemy = -1;
						_timer = 0;
						SetScene(-1);
						return true;
					}
					SetPalette();
				}
			}
			else if (++_timer > NOISE_COUNT && _step == 5)
			{
				Destroy();
				return true;
			}

			switch (_step)
			{
				case 0:
					this.AddLayer(_background, OX, OY)
						.AddLayer(Face(FaceState.Smiling), OX + 90, OY);
					break;
				case 1:
					this.AddLayer(_background, OX, OY)
						.AddLayer(Face(FaceState.Angry), OX + 90, OY);
					Line($"{_enemies[_enemy].DestroyYear}: {Human.Civilization.NamePlural} destroy", 151);
					Line($"{_enemies[_enemy].Civilization.Name} civilization!", 167);
					break;
				case 2:
					_overlay.ApplyNoise(_noiseMap, --_noiseCounter);
					if (_noiseCounter < -2) _timer = 90;
					this.AddLayer(_background, OX, OY)
						.AddLayer(_overlay, OX, OY);
					Line($"{_enemies[_enemy].DestroyYear}: {Human.Civilization.NamePlural} destroy", 151);
					Line($"{_enemies[_enemy].Civilization.Name} civilization!", 167);
					break;
				case 4:
					this.AddLayer(_background, OX, OY);
					Line("The entire world hails", 152);
					Line($"{HumanName} the CONQUEROR!", 167);
					break;
			}

			return true;
		}

		private void SkipStep()
		{
			if (_step < 1)
			{
				_timer = NOISE_COUNT;
				_step = 1;
			}
			if (_step == 4)
			{
				_timer = 0;
				_step = 5;
			}
		}

		public override bool KeyDown(KeyboardEventArgs args)
		{
			SkipStep();
			return true;
		}

		public override bool MouseDown(ScreenEventArgs args)
		{
			SkipStep();
			return true;
		}
		
		public Conquest()
		{
			Tune = Original.OriginalTunes.Long(Human);
			_background = new Picture(Free.Instance.Backdrop(320, 200), Common.GetPalette256);

			Palette = _background.Palette;
			
			this.AddLayer(_background, OX, OY);
			
			_noiseMap = new byte[320, 200];
			var rng = new Random();   // the screen's own dice; see ScreenDiceTests
			for (int x = 0; x < 320; x++)
			for (int y = 0; y < 200; y++)
			{
				_noiseMap[x, y] = (byte)rng.Next(1, NOISE_COUNT);
			}

			_enemies = Game.GetReplayData<ReplayData.CivilizationDestroyed>().Where(x => x.DestroyedById == Game.HumanPlayer.Civilization.Id).Select(x =>
				new Enemy
				{
					DestroyYear = Common.YearString((ushort)x.Turn),
					Leader = Common.Civilizations.First(c => c.Id == x.DestroyedId).Leader,
					Civilization = Common.Civilizations.First(c => c.Id == x.DestroyedId)
				}
			).ToArray();

			if (_enemies.Length == 0)
			{
				Destroy();
				return;
			}

			SetPalette();
		}
	}
}