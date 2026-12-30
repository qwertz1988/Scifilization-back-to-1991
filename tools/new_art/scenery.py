"""Backgrounds shared by the unit portraits and the landscapes."""
from paint import *

def mist(p, x, y, w, h, c='ice', t0=1., t1=.45):
    """The pale patch of sky with a torn edge behind many originals."""
    for j in range(h):
        a = 3 + 2.5 * math.sin(j * .55) + 2 * math.sin(j * 1.3 + 1) + (4 if j < 2 or j > h - 3 else 0); b = 3 + 2.5 * math.sin(j * .6 + 2) + 2 * math.sin(j * 1.1) + (4 if j < 2 or j > h - 3 else 0)
        for i in range(int(a), int(w - b)): p.tone(x + i, y + j, t0 + (t1 - t0) * j / h + .06 * math.sin(i * .11 + j * .4), c)

def tree(p, x, y, r, trunk=8, c='green'):
    p.rect(x - 1, y - trunk, 3, trunk, 'brown', .6, .2); p.ball(x, y - trunk - r * .7, r, r, c, lo=.1); p.ball(x - r * .5, y - trunk - r * .2, r * .65, r * .6, c, lo=.15); p.ball(x + r * .6, y - trunk - r * .1, r * .6, r * .55, c, lo=.05)
