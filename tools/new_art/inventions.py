"""Scifilization's own inventions, for the Civilopedia page; at most 110x68 like the originals."""
from paint import *
from wonders import globe

def new(): return Paint(96, 64)

def mist(p, x, y, w, h, c='ice', t0=1., t1=.45):
    """The pale patch of sky with a torn edge behind many originals."""
    for j in range(h):
        a = 3 + 2.5 * math.sin(j * .55) + 2 * math.sin(j * 1.3 + 1) + (4 if j < 2 or j > h - 3 else 0); b = 3 + 2.5 * math.sin(j * .6 + 2) + 2 * math.sin(j * 1.1) + (4 if j < 2 or j > h - 3 else 0)
        for i in range(int(a), int(w - b)): p.tone(x + i, y + j, t0 + (t1 - t0) * j / h + .06 * math.sin(i * .11 + j * .4), c)

def tree(p, x, y, r, trunk=8, c='green'):
    p.rect(x - 1, y - trunk, 3, trunk, 'brown', .6, .2); p.ball(x, y - trunk - r * .7, r, r, c, lo=.1); p.ball(x - r * .5, y - trunk - r * .2, r * .65, r * .6, c, lo=.15); p.ball(x + r * .6, y - trunk - r * .1, r * .6, r * .55, c, lo=.05)

def person(p, x, y, c, skin='skin', s=1.):
    p.ball(x, y - 15 * s, 3 * s, 3.5 * s, skin, lo=.3); p.poly([(x - 4 * s, y - 11 * s), (x + 4 * s, y - 11 * s), (x + 5 * s, y), (x - 5 * s, y)], c, .8, .3)

def AquaticColonization():
    p = new(); mist(p, 0, 0, 96, 64, 'blue', .85, .05); p.poly([(4, 63), (12, 54), (50, 51), (90, 56), (90, 63)], 'sand', .7, .3)
    for x, y, r in ((30, 54, 19), (62, 55, 14)): p.ball(x, y, r, r, 'teal', True, .25, 1.1); p.ring(x, y, r, r, 'white', 1, 180, 360, .8); p.rect(x - r, y - 1, 2 * r, 4, 'grey', .8, .3)
    for x, y, h in ((22, 53, 9), (29, 53, 14), (36, 53, 10), (57, 54, 8), (64, 54, 11)): p.box(x - 2, y, 5, h, 2, 'white'); p.windows(x - 1, y - h + 2, 2, h // 3, 2, 3, 1, 1, LIT)
    p.rect(48, 49, 3, 4, 'grey', .7); p.ball(74, 22, 10, 5, 'gold', lo=.15); p.ball(80, 21, 3, 3, 'ice'); p.rect(71, 15, 5, 3, 'gold', .5); p.poly([(64, 20), (59, 16), (59, 27)], 'gold', .3); [p.dot(56 - i * 3, 20 - i * 2 % 5, W) for i in range(4)]
    for x, y in ((12, 24), (19, 29), (10, 33)): p.ball(x, y, 3, 1.5, 'orange', lo=.5); p.dot(x - 4, y - 1, FIRE); p.dot(x - 4, y + 1, FIRE)
    for x in (82, 86): p.path([(x, 56), (x - 2, 48), (x + 1, 42), (x - 1, 36)], R['green'][3])
    return p

def Bioformatting():
    p = new(); mist(p, 0, 0, 96, 40); p.poly([(2, 60), (6, 40), (48, 36), (48, 63)], 'sand', .95, .6); p.poly([(48, 36), (90, 38), (94, 60), (48, 63)], 'lawn', .4, .9)
    for x, y in ((12, 48), (25, 44), (33, 54), (17, 57)): p.path([(x, y), (x + 5, y + 2), (x + 8, y - 1)], R['sand'][1]); p.line(x + 5, y + 2, x + 4, y + 6, R['sand'][1])
    for x, y, r in ((62, 47, 6), (80, 48, 8), (70, 58, 8), (88, 60, 5), (54, 58, 4)): tree(p, x, y, r, 6)
    p.ball(46, 12, 10, 5, 'white', lo=.2); p.rect(34, 10, 24, 2, 'red', .7); [p.dot(46 + a, 19 + b, R['green'][2]) for a, b in ((0, 0), (4, 4), (-3, 5), (7, 9), (1, 10), (9, 15), (5, 17), (-1, 16))]; p.poly([(44, 17), (49, 17), (47, 20)], 'grey', .3)
    return p

def BioplexEngineering():
    p = new(); mist(p, 6, 4, 84, 52); p.ball(48, 58, 42, 5, 'lawn', lo=.1)
    for x, y, r, h in ((26, 57, 13, 26), (68, 57, 12, 21), (47, 59, 15, 40)):
        p.tube(int(x - r * .45), y - h, int(r * .9), h, 'brown', .2, .9)
        for k in range(3): Y = y - h + k * h // 3; p.ball(x, Y, r * (1 - .12 * k), 6, 'green', lo=.1); p.ball(x + (3 if k % 2 else -4), Y + 6, 4, 3, 'teal', lo=.5); p.dot(x + (3 if k % 2 else -4), Y + 6, LIT)
        p.ball(x, y - h - 4, r * .5, 6, 'green', lo=.3)
    p.path([(28, 40), (36, 44), (44, 40)], R['brown'][3], 2); p.path([(52, 36), (60, 42), (67, 42)], R['brown'][3], 2)
    return p

def CanopyCultivation():
    p = new(); mist(p, 2, 2, 92, 50)
    for x, y in ((18, 63), (48, 63), (78, 63)): p.tube(x - 3, y - 36, 6, 36, 'brown'); [p.ball(x + a, y - 40 + b, 12, 7, 'green', lo=.1) for a, b in ((-8, 4), (8, 4), (0, -2))]
    p.rect(10, 24, 76, 2, 'brown', .8, .5); [p.rect(x, 16, 1, 9, 'brown', .6) for x in range(10, 87, 9)]; p.line(10, 17, 86, 17, R['brown'][4])
    for x, c in ((24, 'red'), (58, 'blue')): person(p, x, 24, c, s=.8)
    for x in (34, 40, 68, 74): p.ball(x, 22, 3, 2.5, 'green', lo=.4); p.dot(x, 21, FIRE); p.dot(x - 1, 23, FIRE)
    p.rect(44, 38, 9, 7, 'sand', .8, .5); p.line(48, 26, 48, 38, K)
    return p

def head(p, cx, cy, s, c='skin', flip=1):
    p.ball(cx, cy, 15 * s, 17 * s, c, lo=.25); f = flip; p.poly([(cx + f * 9 * s, cy - 6 * s), (cx + f * 15 * s, cy), (cx + f * 19 * s, cy + 5 * s), (cx + f * 14 * s, cy + 7 * s), (cx + f * 13 * s, cy + 16 * s), (cx + f * 5 * s, cy + 19 * s), (cx, cy + 10 * s)], c, .6 if f > 0 else .8); p.poly([(cx - 8 * s, cy + 10 * s), (cx + 7 * s, cy + 12 * s), (cx + 9 * s, cy + 27 * s), (cx - 11 * s, cy + 27 * s)], c, .65, .3)

def CollectiveMemory():
    p = new(); mist(p, 0, 0, 96, 62, 'purple', 1., .5)
    head(p, 20, 34, .9, 'skin', 1); head(p, 76, 34, .9, 'teal', -1); head(p, 48, 42, .75, 'grey', 1)
    for a, b in (((20, 26), (48, 8)), ((76, 26), (48, 8)), ((48, 34), (48, 8)), ((20, 26), (48, 34)), ((76, 26), (48, 34))): p.line(*a, *b, LIT)
    for x, y, r in ((20, 26, 3), (76, 26, 3), (48, 34, 3), (48, 9, 8)): p.ball(x, y, r, r, 'gold', lo=.5, hi=1.2)
    return p

def FutureTech():
    p = new(); mist(p, 0, 0, 96, 62, 'orange', 1., .35); p.poly([(4, 63), (4, 52), (92, 52), (92, 63)], 'purple', .3, .1)
    for x, h, w in ((14, 26, 8), (28, 40, 9), (46, 50, 11), (66, 36, 9), (80, 24, 8)): p.tube(x - w // 2, 57 - h, w, h, 'teal', .1, 1); p.cone(x, 57 - h - 9, 57 - h, w / 2, 'white'); p.ball(x, 57 - h * .55, w * .95, 3, 'white', lo=.2)
    for x, y in ((16, 14), (74, 10), (60, 24)): p.ball(x, y, 6, 2, 'red', lo=.3); p.ball(x, y - 1, 2.5, 2.5, 'ice', lo=.5); p.line(x - 13, y, x - 8, y, W)
    return p

def Geoplasticity():
    p = new(); mist(p, 0, 0, 96, 44); p.poly([(20, 58), (40, 22), (50, 12), (62, 24), (84, 58)], 'brown', 1, .3)
    p.poly([(38, 26), (50, 12), (61, 23), (55, 27), (47, 23)], 'lawn', .9, .4)
    for i in range(4): p.path([(38 - i * 5, 27 + i * 9), (50 - i, 31 + i * 8), (64 + i * 5, 28 + i * 9)], R['brown'][1])
    p.rect(3, 57, 90, 6, 'lawn', .8, .3)
    for x in (12, 84): p.poly([(x - 4, 50), (x - 4, 34), (x - 8, 34), (x, 23), (x + 8, 34), (x + 4, 34), (x + 4, 50)], 'orange', .8, .4)
    p.box(5, 60, 13, 5, 4, 'gold'); p.pipe(3, 59, 17, 4, 'dark', .1, .8); p.line(18, 52, 26, 58, R['grey'][2], 2)
    return p

def Globalism():
    p = new(); mist(p, 2, 2, 92, 58); globe(p, 48, 32, 22)
    for a, c in enumerate(('red', 'blue', 'gold', 'green', 'purple', 'orange', 'teal', 'skin', 'grey', 'brown')):
        t = math.radians(a * 36 - 90); x, y = 48 + 34 * math.cos(t), 33 + 25.5 * math.sin(t); p.ball(x, y, 3, 3, 'skin' if a % 3 else 'brown', lo=.35); p.poly([(x - 4, y + 7), (x - 3, y + 3), (x + 3, y + 3), (x + 4, y + 7)], c, .7, .4)
    p.line(33, 25, 60, 20, LIT); p.line(60, 20, 63, 40, LIT); p.line(33, 25, 48, 46, LIT); p.line(48, 46, 63, 40, LIT)
    return p

def Gravitics():
    p = new(); p.rect(4, 2, 88, 60, 'dark', .4, 0, 'y')
    def dip(x, y): r = math.hypot((x - 48) / 1.7, (y - 34)); return y + 20 * math.exp(-(r / 9) ** 2)
    for j in range(10, 58, 6): p.path([(x, dip(x, j)) for x in range(6, 91, 3)], R['teal'][3])
    for i in range(6, 91, 7): p.path([(i, dip(i, y)) for y in range(10, 58, 2)], R['teal'][2])
    p.ball(48, 42, 10, 10, 'orange', lo=.3, hi=1.1); p.ring(48, 42, 24, 7, 'white', .5, 0, 180, .8); p.ball(71, 40, 3, 3, 'blue', lo=.5); [p.dot(i * 31 % 86 + 5, i * 17 % 9 + 3, W) for i in range(14)]
    return p

def GravitonEngineering():
    p = new(); mist(p, 0, 0, 96, 60, 'purple', 1., .4); p.box(16, 60, 50, 6, 12, 'grey'); p.poly([(26, 53), (30, 45), (62, 45), (66, 53)], 'purple', .9, .5)
    for y, w in ((40, 14), (35, 18)): p.ring(46, y, w, 3, 'purple', .5, t0=.95)
    p.box(33, 28, 22, 14, 9, 'stone', front=(.8, .55)); p.path([(36, 17), (44, 21), (42, 27)], R['stone'][1])
    for x in (12, 80): p.tube(x - 3, 18, 6, 38, 'grey'); p.ball(x, 17, 5, 5, 'purple', lo=.4, hi=1.1); p.path([(x, 17), (x + (8 if x < 40 else -8), 14), (x + (12 if x < 40 else -10), 20), (x + (20 if x < 40 else -18), 17)], R['purple'][5])
    return p

def Hydroengineering():
    p = new(); mist(p, 0, 0, 96, 36); p.poly([(0, 44), (20, 22), (36, 38), (60, 18), (96, 42), (96, 63), (0, 63)], 'lawn', .9, .2)
    p.poly([(58, 24), (62, 24), (50, 38), (70, 46), (52, 63), (22, 63), (44, 47), (40, 38)], 'blue', .9, .4); [p.line(a, b, a + 5, b, R['blue'][5]) for a, b in ((52, 36), (50, 48), (40, 56), (56, 45), (34, 60))]
    p.poly([(64, 56), (92, 50), (92, 58), (66, 63)], 'stone', .8, .4); [p.rect(x, 53 - (x - 66) // 5, 3, 7, 'dark', .3) for x in (69, 77, 85)]
    p.box(8, 56, 14, 6, 5, 'gold'); p.pipe(6, 55, 19, 5, 'dark', .1, .8); p.path([(21, 47), (31, 38), (39, 46)], R['gold'][2], 2); p.poly([(36, 45), (42, 45), (41, 51), (35, 50)], 'grey', .5)
    return p

def MemeticProtocols():
    p = new(); mist(p, 0, 0, 96, 62)
    for x, y, c, s in ((14, 60, 'red', 1.1), (82, 60, 'blue', 1.1), (48, 62, 'green', 1.2), (31, 58, 'purple', .9), (66, 58, 'orange', .9)): person(p, x, y, c, s=s)
    def bubble(x, y, rx, ry, c): p.ball(x, y, rx, ry, c, lo=.75, hi=1.05); p.ring(x, y, rx, ry, 'dark', .5, t0=.5)
    bubble(16, 24, 13, 9, 'white'); bubble(80, 24, 13, 9, 'white'); bubble(48, 16, 16, 12, 'gold')
    for x, y, s in ((16, 24, 5), (80, 24, 5), (48, 16, 8)): p.ball(x, y - s * .3, s * .7, s * .7, 'gold', lo=.4); p.rect(x - s * .3, y + s * .3, s * .7, s * .5, 'grey', .4)
    p.line(29, 21, 32, 19, K); p.line(64, 19, 67, 21, K); p.dot(16, 38, K); p.dot(80, 38, K); p.dot(48, 34, K)
    return p

def NeuralInterface():
    p = new(); mist(p, 2, 0, 90, 62, 'teal', 1., .5); head(p, 34, 28, 1.25); p.ball(32, 20, 14, 11, 'red', lo=.55, hi=1.05)
    for pts in ([(20, 19), (26, 15), (30, 19), (36, 14), (43, 18)], [(21, 24), (28, 22), (32, 26), (40, 22)], [(32, 10), (31, 16), (34, 22)]): p.path(pts, R['red'][2])
    p.box(68, 58, 14, 38, 7, 'dark', front=(.8, .4), dark=(.2, 0)); [p.rect(70, y, 10, 2, 'green', 1, .6) for y in range(24, 56, 5)]
    for y0, y1 in ((14, 22), (18, 32), (24, 42)): p.path([(43, y0), (54, y0), (60, y1), (68, y1)], R['gold'][3]); p.ball(43, y0, 1.5, 1.5, 'gold')
    return p

def PlanetaryStewardship():
    p = new(); mist(p, 4, 0, 88, 54); globe(p, 48, 26, 19); tree(p, 48, 9, 5, 3)
    for f in (-1, 1): p.poly([(48 + f * 2, 62), (48 + f * 14, 60), (48 + f * 30, 44), (48 + f * 33, 28), (48 + f * 28, 28), (48 + f * 23, 41), (48 + f * 10, 47), (48 + f * 1, 50)], 'skin', .9 if f < 0 else .7, .5 if f < 0 else .3); [p.line(48 + f * (26 - 5 * i), 41 + 2 * i, 48 + f * (19 - 5 * i), 37 + 3 * i, R['skin'][3 - (f > 0)], 2) for i in range(3)]; p.rect(48 + f * 20 - 5 + (0 if f < 0 else 0), 57, 10, 7, 'blue', .5, .2)
    return p

def SyntheticEcology():
    p = new(); mist(p, 4, 2, 88, 56, 'ice', 1., .6); p.ball(48, 34, 27, 27, 'ice', lo=.55, hi=1.1); p.poly([(23, 44), (73, 44), (66, 54), (56, 60), (40, 60), (30, 54)], 'brown', .7, .2); p.poly([(23, 44), (35, 40), (60, 41), (73, 44)], 'lawn', .9, .4)
    tree(p, 38, 43, 7, 7); tree(p, 58, 43, 5, 5); p.ball(49, 48, 6, 2, 'blue', lo=.5); p.ring(48, 34, 27, 27, 'teal', 1, t0=.8, t1=.3); p.line(32, 17, 27, 25, W, 2); p.rect(40, 4, 16, 5, 'grey', .8, .3); p.rect(34, 60, 28, 4, 'grey', .8, .3)
    p.ball(48, 18, 4, 3, 'white', lo=.7); p.ball(53, 19, 4, 3, 'white', lo=.7); p.ball(82, 20, 5, 5, 'gold', lo=.6); p.line(76, 23, 71, 25, LIT)
    return p

def TransitConduit():
    p = new(); mist(p, 0, 0, 96, 60)
    for x in (16, 48, 80): p.tube(x - 2, 38, 5, 25, 'grey'); p.poly([(x - 7, 40), (x + 8, 40), (x + 3, 45), (x - 2, 45)], 'grey', .7, .3)
    p.pipe(3, 18, 90, 21, 'teal', .3, 1.15); p.pipe(24, 23, 46, 11, 'white', .3, 1.); p.poly([(70, 23), (80, 29), (70, 34)], 'white', .9, .5); [p.rect(x, 26, 5, 3, 'blue', .3) for x in (30, 40, 50, 60)]; p.pipe(24, 31, 46, 1, 'red', .6, .6)
    for x in (12, 44, 82): p.pipe(x, 16, 4, 25, 'grey')
    p.line(5, 21, 90, 21, W); [p.line(x, y, x + 8, y, R['teal'][5]) for x, y in ((8, 27), (10, 31), (16, 29))]
    return p

def Xenobiology():
    p = new(); mist(p, 2, 0, 92, 62, 'green', 1., .55)
    p.rect(14, 54, 40, 5, 'grey', .7, .3); p.tube(18, 10, 32, 44, 'teal', .55, 1.1); p.ball(34, 10, 16, 4, 'grey', lo=.3); p.ball(34, 26, 9, 10, 'purple', lo=.3); p.ball(30, 26, 2.5, 3.5, 'dark', lo=0); p.ball(38, 26, 2.5, 3.5, 'dark', lo=0); p.dot(30, 24, W); p.dot(38, 24, W)
    for i in range(5): x = 26 + 4 * i; p.path([(x, 34), (x + (i % 2) * 2 - 1, 40), (x + 1 - (i % 2) * 2, 46), (x, 50)], R['purple'][3], 2)
    p.line(21, 14, 21, 50, W); p.poly([(64, 60), (88, 60), (88, 56), (70, 56)], 'dark', .5, .1); p.line(84, 56, 84, 38, R['dark'][3], 3); p.line(84, 38, 74, 26, R['dark'][3], 3); p.line(66, 24, 75, 44, R['grey'][4], 5); p.line(67, 24, 75, 42, W); p.line(64, 20, 67, 26, K, 5); p.rect(68, 48, 14, 2, 'dark', .4); p.ball(75, 47, 3, 1.5, 'purple')
    return p

ALL = {n: f for n, f in list(globals().items()) if callable(f) and n[0].isupper() and getattr(f, '__module__', '') == __name__ and n != 'ALL' and n != 'Paint'}
