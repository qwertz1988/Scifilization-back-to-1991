// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Runtime.InteropServices;

namespace CivOne
{
	internal static partial class SDL
	{
		internal abstract partial class Window
		{
			private const uint MusicDevice = 1;   // the one SDL_OpenAudio opens
			private const ushort Signed16 = 0x8010;   // AUDIO_S16LSB

			private IMusic _music;
			private bool _audioOpen, _audioFailed;

			protected void StopAudio()
			{
				if (_audioOpen) SDL_CloseAudio();
				(_audioOpen, _music) = (false, null);
			}

			// Called on every update: keeps half a second of sound ahead of the speakers, so a
			// slow picture does not interrupt it. The device stays open between tunes, since
			// opening it takes too long for a sound in the middle of a battle.
			protected void PlayMusic(IMusic music)
			{
				if (music != _music)
				{
					_music = music;
					if (_audioOpen) SDL_ClearQueuedAudio(MusicDevice);
				}
				if (_music == null || _audioFailed) return;
				if (!_audioOpen)
				{
					var wanted = new SDL_AudioSpec { Frequency = music.Rate, Format = Signed16, Channels = 1, Samples = 2048 };
					_audioOpen = SDL_OpenAudio(ref wanted, IntPtr.Zero) == 0;
					if (_audioOpen) SDL_PauseAudio(0);
					else
					{
						_audioFailed = true;
						Log("No sound: the audio device does not open");
						return;
					}
				}

				var part = new short[_music.Rate / 20];
				while (SDL_GetQueuedAudioSize(MusicDevice) < _music.Rate)   // bytes, two a sample
				{
					if (!_music.Fill(part)) return;
					GCHandle pin = GCHandle.Alloc(part, GCHandleType.Pinned);
					try { if (SDL_QueueAudio(MusicDevice, pin.AddrOfPinnedObject(), (uint)part.Length * 2) != 0) return; }
					finally { pin.Free(); }
				}
			}
		}
	}
}
