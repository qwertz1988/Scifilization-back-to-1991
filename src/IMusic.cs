// SPDX-License-Identifier: GPL-3.0-or-later

namespace CivOne
{
	// A tune that is made while it plays: 16-bit mono at Rate samples a second.
	public interface IMusic
	{
		int Rate { get; }

		// False when the tune is over; the buffer is filled with silence then.
		bool Fill(short[] buffer);
	}
}
