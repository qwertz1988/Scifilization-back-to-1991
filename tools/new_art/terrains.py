"""Landscapes for the Civilopedia, 106x84 like the originals'."""
from paint import *
from inventions import tree
def new():
    p = Paint(106, 84); p.rect(0, 0, 106, 40, 'ice', .35, 1.05, 'y'); return p
def hill(p, cx, top, half, c, lo, hi, base=84):
    for x in range(int(cx - half), int(cx + half)):
        y0 = top + (base - top) * (1 - math.cos((x - cx) / half * math.pi)) / 2 + 1.2 * math.sin(x * .8)
        for y in range(int(y0), base): p.tone(x, y, hi - (hi - lo) * ((x - cx + half) / (2 * half)) - .2 * (y - y0) / 40 + .12 * math.sin(x * 1.7 + y * .9), c)
def SaltFlat():
    p = new(); p.poly([(0, 38), (14, 28), (28, 35), (46, 25), (62, 36), (80, 29), (106, 38), (106, 42), (0, 42)], 'purple', .75, .45)
    p.rect(0, 40, 106, 44, 'white', .55, 1.1, 'y')
    rows = [40, 43, 47, 53, 61, 71, 84]
    for r, (y0, y1) in enumerate(zip(rows, rows[1:])):
        step = 7 + r * 5; pts = [(x + (step // 2 if r % 2 else 0), y0 + (1 + r // 2) * ((x // step) % 2)) for x in range(-step, 106 + 2 * step, step)]
        p.path(pts, R['stone'][3] if r > 1 else R['white'][1])
        for x, y in pts[::1]: p.line(x, y, x + (step // 4 if (x // step) % 2 else -step // 4), y1 + (1 + r // 2) // 2, R['stone'][3] if r > 1 else R['white'][1])
    p.ball(79, 57, 13, 3, 'blue', lo=.75, hi=1.1)
    for x, y, s in ((22, 63, 11), (36, 60, 7), (12, 76, 8)): p.cone(x, y - s, y, s, 'white', .1, 1.05); p.ball(x + 1, y, s, 1.5, 'white', lo=.0, hi=.3)
    return p
def ForestedHills():
    p = new(); p.ball(26, 12, 13, 4, 'white', lo=.7); p.ball(38, 14, 11, 3, 'white', lo=.7); p.ball(82, 8, 12, 3, 'white', lo=.7)
    hill(p, 78, 22, 60, 'green', .3, .95); hill(p, 24, 30, 56, 'green', .25, .9); hill(p, 66, 50, 62, 'lawn', .2, 1.1)
    for i, (x, y, r) in enumerate(((60, 38, 4), (68, 32, 4), (78, 30, 4), (88, 33, 4), (97, 39, 4), (72, 41, 5), (85, 43, 5), (8, 44, 5), (18, 39, 5), (29, 40, 5), (39, 46, 5), (14, 55, 6), (28, 56, 6), (6, 70, 7), (22, 72, 7), (96, 56, 6), (50, 63, 6), (66, 60, 6), (82, 64, 7), (40, 78, 7), (98, 78, 8), (60, 80, 7))):
        if i % 3 == 1: p.rect(x, y - 2, 2, 4, 'brown', .4); p.cone(x + 1, y - 3 * r, y - 1, r, 'green', 0, .75)
        else: tree(p, x, y, r, 4)
    return p
ALL = {n: f for n, f in list(globals().items()) if callable(f) and n[0].isupper() and getattr(f, '__module__', '') == __name__ and n != 'ALL' and n != 'Paint'}
