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
			private bool _audioOpen;

			// Called on every update: keeps half a second of sound ahead of the speakers, so a
			// slow picture does not interrupt it.
			protected void PlayMusic(IMusic music)
			{
				if (music != _music)
				{
					if (_audioOpen) SDL_CloseAudio();
					_audioOpen = false;
					_music = music;
					if (music == null) return;

					var wanted = new SDL_AudioSpec { Frequency = music.Rate, Format = Signed16, Channels = 1, Samples = 2048 };
					_audioOpen = SDL_OpenAudio(ref wanted, IntPtr.Zero) == 0;
					if (_audioOpen) SDL_PauseAudio(0);
					else Log("No sound: the audio device does not open");
				}
				if (!_audioOpen) return;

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
