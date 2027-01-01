"""Scifilization's own inventions for the Civilopedia: one emblem each, as the originals are."""
from soft import *

def land(p, cx, cy, r, inside=None):
    """Earth, with its continents."""
    p.ball(cx, cy, r, r, 'blue', .12, .92); disc = p.ell(cx, cy, r, r); k = r / 20
    for pts in ([(-16, -8), (-9, -15), (0, -14), (-2, -8), (-6, -3), (-9, 0), (-13, -2)], [(-6, 2), (0, 3), (3, 8), (-1, 14), (-4, 17), (-6, 10)], [(5, -15), (12, -13), (18, -6), (19, 2), (13, 3), (11, 10), (6, 8), (4, 0), (7, -5), (4, -9)]):
        m = p.poly([(cx + a * k, cy + b * k) for a, b in pts], True) * disc; u, v = (p.x - cx) / r, (p.y - cy) / r; p.put(m, p.tone(.7 - .32 * (u + v) + .16 * p.noise, 'leaf'))
    for y, x0, x1 in ((-11, -12, 8), (4, -17, -4), (9, 4, 15)): p.put(p.stroke([(cx + x0 * k, cy + y * k), (cx + (x0 + x1) / 2 * k, cy + (y - 2) * k), (cx + x1 * k, cy + y * k)], 1.6 * k) * disc, WHITE, .6)

def leaf(p, x, y, dx, dy, wide=.32, c='leaf', lo=.2, hi=1.):
    nx, ny = -dy * wide, dx * wide; m = p.poly([(x, y), (x + dx * .35 + nx, y + dy * .35 + ny), (x + dx * .7 + nx * .7, y + dy * .7 + ny * .7), (x + dx, y + dy), (x + dx * .7 - nx * .7, y + dy * .7 - ny * .7), (x + dx * .35 - nx, y + dy * .35 - ny)], True); p.round(m, c, 3, lo, hi); p.flat(p.stroke([(x, y), (x + dx * .85, y + dy * .85)], .5), c, .15)

def head(p, x, y, k, c, flip=1, lo=.1, hi=.98):
    """A profile that looks to the right, or to the left with flip -1; x, y is the middle of the skull."""
    pts = [(-4, -21), (6, -21), (14, -16), (17, -8), (17, -3), (22, 5), (18, 7), (19, 10), (17, 12), (18, 15), (15, 20), (7, 20), (5, 24), (7, 31), (-13, 31), (-11, 21), (-16, 12), (-18, 0), (-15, -13)]
    m = p.poly([(x + flip * a * k, y + b * k) for a, b in pts], True); p.round(m, c, 9 * k, lo, hi); return m

def AquaticColonization():
    p = Soft(); p.halo(52, 31, 45, 29, 'blue'); p.put(p.ell(52, 31, 45, 29), (184, 212, 228), .55)
    p.round(p.poly([(13, 52), (22, 46), (38, 48), (54, 45), (72, 48), (86, 45), (93, 53), (84, 60), (52, 63), (22, 60)], True), 'brown', 6, .1, .95)
    dome = p.ell(50, 48, 27, 30) * (p.y < 48); p.put(dome, (224, 240, 244), .55)
    for x, w, t in ((32, 7, 33), (41, 9, 25), (52, 8, 30), (61, 7, 36)):
        p.fade(p.box(x, t, w, 48 - t), 'stone', (x, 0), (x + w, 0), 1., .35); 
        for j in range(t + 2, 46, 4): p.flat(p.box(x + 1.5, j, 1.4, 1.6), 'blue', .15); p.flat(p.box(x + w - 3, j, 1.4, 1.6), 'blue', .15)
    p.edge(dome, (88, 140, 168), 1.); p.put(p.stroke([(30, 38), (33, 30), (40, 23)], 1.8), WHITE, .85); p.tube((22, 49), (79, 49), 4, 'steel')
    p.round(p.poly([(74, 17), (80, 13), (88, 15), (92, 18), (88, 21), (80, 22)], True), 'gold', 4); p.round(p.poly([(75, 18), (69, 13), (70, 23)], False), 'gold', 2, 0, .7); p.flat(p.ell(88, 17, .9, .9), 'grey', 0)
    for x, y, r in ((64, 14, 1.6), (68, 9, 1.2), (60, 9, 1)): p.edge(p.ell(x, y, r, r), WHITE, .7)
    return p

def Bioformatting():
    p = Soft(); top = [(20, 40), (32, 35), (50, 34), (70, 35), (84, 40), (72, 45), (50, 47), (32, 45)]
    p.round(p.poly([(20, 40), (84, 40), (80, 52), (66, 60), (50, 63), (36, 59), (25, 52)], True), 'brown', 7, .02, .85, .2); p.fade(p.poly(top, True), 'stone', (22, 36), (80, 46), .95, .55)
    green = p.poly(top, True) * p.poly([(47, 30), (54, 38), (49, 42), (55, 49), (90, 50), (90, 30)], True); p.fade(green, 'leaf', (50, 34), (82, 46), .85, .45, .2)
    for a in ([(26, 40), (32, 39), (36, 42), (43, 41)], [(32, 39), (35, 36)], [(36, 42), (35, 45)], [(41, 41), (45, 37)]): p.flat(p.stroke(a, .8, False), 'brown', .2)
    p.flat(p.stroke([(61, 41), (60, 30), (63, 20), (62, 12)], 2), 'leaf', .3); leaf(p, 61, 31, -20, -7); leaf(p, 62, 27, 21, -9); leaf(p, 63, 18, -15, -11); leaf(p, 62, 14, 11, -12)
    for x, y in ((74, 40), (78, 41), (55, 44), (68, 44)): leaf(p, x, y, -2, -5); leaf(p, x, y, 2.5, -5)
    return p

def BioplexEngineering():
    p = Soft(); p.halo(52, 31, 42, 28)
    p.round(p.poly([(42, 24), (62, 24), (62, 44), (68, 56), (78, 61), (62, 60), (52, 63), (41, 60), (27, 61), (37, 55), (42, 44)], True), 'brown', 8, .08, .95, .22)
    for x, y, rx, ry in ((32, 22, 15, 11), (72, 22, 15, 11), (40, 13, 14, 10), (64, 12, 15, 10), (52, 19, 17, 11), (52, 8, 13, 7)): p.ball(x, y, rx, ry, 'leaf', .08, .95, .28)
    p.flat(p.ell(52, 53, 4.6, 7) , 'brown', .02); p.round(p.ell(52, 54, 3.4, 6), 'red', 3, .1, .7); p.flat(p.ell(54, 54, .7, .7), 'gold', .8)
    for x, y, r in ((47, 36, 3.2), (57, 40, 2.8), (52, 28, 2.4)): p.flat(p.ell(x, y, r + 1, r + 1), 'brown', .02); p.fade(p.ell(x, y, r, r), 'gold', (x - r, y - r), (x + r, y + r), 1., .6); p.flat(p.box(x - .3, y - r, .7, 2 * r), 'brown', .15); p.flat(p.box(x - r, y - .3, 2 * r, .7), 'brown', .15)
    return p

def CanopyCultivation():
    p = Soft(); p.round(p.stroke([(8, 14), (34, 11), (62, 14), (96, 8)], 5), 'brown', 4, .05, .95, .2); p.round(p.stroke([(60, 14), (76, 20), (88, 27)], 3), 'brown', 3)
    for a in ((16, 13, -9, -9), (24, 12, 7, -11), (36, 11, -8, -9), (44, 12, 10, -10), (20, 14, -10, 11), (32, 13, -7, 13), (66, 13, 6, -11), (78, 11, 9, -9), (72, 14, 14, 8), (86, 10, 12, 6), (86, 26, 10, 9), (80, 22, -3, 13), (58, 14, -9, 10)): leaf(p, *a)
    p.flat(p.stroke([(50, 14), (50, 32)], 1, False), 'brown', .1); p.flat(p.stroke([(50, 26), (36, 42)], .9, False), 'brown', .15); p.flat(p.stroke([(50, 26), (64, 42)], .9, False), 'brown', .15)
    for x, y, c in ((40, 40, 'red'), (47, 38, 'gold'), (54, 38, 'red'), (60, 40, 'leaf'), (51, 41, 'red')): p.ball(x, y, 4.6, 4.6, c, .15, 1.)
    b = p.poly([(33, 41), (67, 41), (62, 61), (38, 61)]); p.fade(b, 'brown', (33, 41), (67, 60), 1., .35, .1)
    for j in range(5): p.flat(p.box(33, 44 + j * 3.6, 34, 1) * b, 'brown', .2)
    for i in range(8): p.flat(p.box(35 + i * 4, 42, .9, 19) * b, 'brown', .25)
    p.round(p.stroke([(33, 42), (67, 42)], 3), 'brown', 2, .2, 1); return p

def CollectiveMemory():
    p = Soft(); head(p, 29, 32, .95, 'dusk', -1); head(p, 75, 32, .95, 'stone'); head(p, 52, 34, 1.02, 'skin')
    m = p.poly([(37, 23), (43, 15), (52, 14), (61, 16), (65, 23), (62, 30), (54, 31), (48, 34), (40, 31)], True); p.round(m, 'gold', 5, .3, 1.05)
    for a in ([(39, 24), (44, 20), (47, 24), (52, 18)], [(45, 30), (49, 26), (54, 28), (58, 23), (63, 25)], [(55, 16), (55, 21), (60, 19)], [(41, 28), (44, 26)]): p.flat(p.stroke(a, .9), 'gold', .22)
    for a in range(200, 341, 20): x, y = math.cos(math.radians(a)), math.sin(math.radians(a)); p.flat(p.stroke([(51 + 19 * x, 24 + 17 * y), (51 + 24 * x, 24 + 21 * y)], 1, False), 'gold', .62)
    return p

def FutureTech():
    p = Soft(); p.halo(52, 30, 46, 25); glass = p.ell(48, 27, 19, 17) * (p.y < 28); p.fade(glass, 'sky', (36, 12), (62, 28), 1., 0.); p.round(p.poly([(39, 29), (41, 23), (47, 23), (50, 29)], True), 'blue', 3); p.ball(45, 19, 3.6, 4.2, 'skin'); p.round(p.ell(44.4, 17.4, 4, 3.6) * (p.y < 18), 'brown', 2); p.edge(glass, (96, 128, 144), .9); p.put(p.stroke([(37, 20), (41, 14), (47, 12)], 1.5), WHITE, .9)
    p.round(p.poly([(64, 27), (88, 9), (95, 9), (89, 27)]), 'red', 5); p.round(p.poly([(5, 33), (16, 28), (40, 26), (68, 26), (90, 27), (94, 33), (84, 39), (52, 42), (20, 39)], True), 'red', 9, .05, 1.); p.put(p.stroke([(14, 32), (40, 30), (74, 30)], 1.2), (248, 200, 176), .8)
    p.round(p.stroke([(8, 35), (30, 37), (60, 38), (90, 34)], 1.8), 'steel', 2); p.ball(12, 32, 2.6, 2.2, 'gold', .5, 1.1)
    for x in (28, 70): p.round(p.ell(x, 42, 9, 4), 'steel', 4); p.fade(p.poly([(x - 7, 44), (x + 7, 44), (x + 4, 55), (x, 60), (x - 4, 55)], True), 'sky', (x, 44), (x, 60), .1, 1.)
    p.flat(p.ell(96, 30, 3, 3.6), 'gold', .7); return p

def Geoplasticity():
    p = Soft(); up = lambda x: 22 - 15 * math.exp(-((x - 50) / 11) ** 2)
    def band(d0, d1): return [(x, up(x) + d0) for x in range(16, 85, 2)] + [(x, max(up(x), 0) + d1 if d1 < 30 else 60) for x in range(84, 15, -2)]
    for d0, d1, c, t in ((3, 9, 'brown', .8), (9, 15, 'stone', .65), (15, 21, 'red', .55), (21, 27, 'gold', .5), (27, 99, 'stone', .3)): m = p.poly(band(d0, d1)); p.fade(m, c, (16, 20), (84, 50), min(1, t + .15), t - .15, .14); p.flat(p.stroke([(x, up(x) + d0) for x in range(16, 85, 2)], .7), 'brown', .1, .8)
    p.fade(p.poly([(84, 24), (94, 17), (94, 52), (84, 60)]), 'brown', (84, 20), (94, 56), .4, .1, .2)
    p.fade(p.poly([(x, up(x) + 3) for x in range(16, 85, 2)] + [(94, 17)] + [(x + 10, up(x) - 4) for x in range(84, 15, -2)]), 'leaf', (24, 10), (90, 24), .9, .45, .22)
    for x in (8, 100): p.flat(p.stroke([(x, 48), (x, 26)], 1.2, False), 'grey', .15); p.flat(p.stroke([(x - 3, 30), (x, 25), (x + 3, 30)], 1.2, False), 'grey', .15)
    return p

def Globalism():
    p = Soft(); p.round(p.ell(52, 60, 19, 4.5), 'brown', 5, .1, .95); p.tube((52, 50), (52, 60), 5, 'brown'); land(p, 52, 28, 21); p.round(p.ring(52, 28, 26, 26, 2.6, 0) * (1 - p.poly([(52, 28), (20, -8), (20, 34)])), 'gold', 2.4, .1, 1.05)
    for a in (63, 243): p.ball(52 + 25 * math.cos(math.radians(a)), 28 + 25 * math.sin(math.radians(a)), 2.6, 2.6, 'gold')
    for x, y, c, d in ((14, 18, 'red', 1), (20, 34, 'blue', 1), (90, 18, 'gold', -1), (84, 34, 'leaf', -1)):
        p.flat(p.stroke([(x, y - 9), (x + d * 7, y + 24)], 1.1, False), 'brown', .2); p.round(p.poly([(x, y - 9), (x - d * 5, y - 10), (x - d * 11, y - 7), (x - d * 9, y + 2), (x - d * 4, y + 1), (x + d * 2, y + 2)], True), c, 4, .15, .95)
    return p

def Gravitics():
    p = Soft()
    for y, a in ((50, .16), (40, .3)): p.put(p.ell(52, y - 4, 13, 12.5), (216, 160, 140), a)
    p.flat(p.box(28, 62, 48, 1.4), 'grey', .15); p.put(p.ell(52, 62, 16, 1.6), (120, 120, 120), .5)
    a = p.poly([(52, 12), (60, 8), (68, 13), (69, 22), (64, 32), (57, 36), (52, 34), (47, 36), (40, 32), (35, 22), (36, 13), (44, 8)], True); p.round(a, 'red', 11, .08, 1.02); p.put(p.ell(43, 16, 2.6, 4, 30), (252, 220, 204), .8)
    p.flat(p.stroke([(52, 13), (53, 7), (56, 3)], 1.5), 'brown', .3); leaf(p, 54, 7, 14, -4)
    for y in range(40, 62, 5): p.flat(p.box(51.4, y, 1.3, 3), 'grey', .05)
    for x in (18, 86): p.flat(p.stroke([(x, 52), (x, 24)], 1.2, False), 'grey', .2); p.flat(p.stroke([(x - 3, 29), (x, 23), (x + 3, 29)], 1.2, False), 'grey', .2)
    return p

def GravitonEngineering():
    p = Soft(); p.halo(52, 28, 34, 27); p.round(p.poly([(38, 63), (42, 58), (62, 58), (66, 63)]), 'brown', 3); p.tube((52, 50), (52, 59), 4, 'gold')
    back = p.y < 28
    p.round(p.ring(52, 28, 25, 25, 3), 'gold', 2.6, .1, 1.); p.round(p.ring(52, 28, 22, 8, 2.4, -24) * p.poly([(20, 42), (84, 14), (70, -10), (20, 0)]), 'steel', 2.2, .0, .75)
    p.ball(52, 28, 10, 10, 'violet', .1, 1.05); p.put(p.ell(48.5, 24, 3, 2.4), WHITE, .8)
    p.round(p.ring(52, 28, 22, 8, 2.4, -24) * (1 - p.poly([(20, 42), (84, 14), (70, -10), (20, 0)])), 'steel', 2.2, .1, 1.05); p.round(p.ring(52, 28, 8, 22, 2.2, -20) * (p.x < 52), 'gold', 2, .2, 1.05)
    p.tube((52, 0), (52, 5), 3, 'steel'); p.tube((52, 51), (52, 54), 5, 'steel')
    for x in (16, 88): p.flat(p.stroke([(x, 16), (x + (4 if x < 50 else -4), 28), (x, 40)], .9), 'violet', .45); p.flat(p.stroke([(x + (-6 if x < 50 else 6), 12), (x + (-1 if x < 50 else 1), 28), (x + (-6 if x < 50 else 6), 44)], .9), 'violet', .65)
    return p

def Hydroengineering():
    p = Soft(); p.round(p.poly([(58, 34), (76, 34), (77, 46), (82, 56), (88, 61), (66, 63), (48, 61), (55, 54), (58, 44)], True), 'blue', 7, .2, 1.05, .25)
    for x in (62, 67, 72): p.put(p.stroke([(x, 35), (x, 46), (x + (x - 67) * .5, 57)], 1), WHITE, .55)
    for x, y in ((46, 55), (92, 54), (43, 60), (95, 60), (88, 49)): p.ball(x, y, 1.5, 1.8, 'blue', .4, 1.1)
    p.tube((4, 23), (60, 23), 15, 'steel'); p.round(p.poly([(56, 15.5), (68, 16), (76, 24), (76, 35), (58, 35), (58, 31), (56, 30.5)], True), 'steel', 9, .05, 1.); p.round(p.box(55, 33, 24, 4.5), 'steel', 2.5, .1, 1.)
    for x in (4, 26): p.round(p.box(x, 13, 5, 20), 'steel', 3, .05, .95); [p.flat(p.ell(x + 2.5, y, .9, .9), 'grey', .1) for y in (16, 23, 30)]
    p.tube((44, 8), (44, 17), 4.5, 'gold'); p.round(p.ring(44, 7, 14, 5, 2.4), 'red', 2.4, .1, 1.); p.flat(p.stroke([(32, 7), (56, 7)], 1.5, False), 'red', .4); p.flat(p.stroke([(40, 3), (48, 11)], 1.5, False), 'red', .35); p.ball(44, 7, 2.8, 2.2, 'gold')
    return p

def MemeticProtocols():
    p = Soft(); a = np.maximum(p.ell(36, 24, 29, 19), p.poly([(18, 34), (12, 55), (34, 40)])); b = np.maximum(p.ell(70, 34, 28, 18), p.poly([(74, 46), (94, 62), (88, 42)]))
    p.fade(a, 'gold', (12, 8), (56, 42), 1., .78); p.edge(a, (84, 60, 24), .9); p.put(b, (184, 212, 228), .85); p.edge(b, (12, 80, 120), .9); both = a * b; p.put(both, (240, 232, 196), .5)
    ink = 'brown'
    for i, w in enumerate((18, 22, 15)): p.flat(p.stroke([(15 + i % 2, 16 + i * 6.5), (15 + w, 16 + i * 6.5)], 1.5, False), ink, .25)
    for x, y in ((76, 28), (84, 30), (78, 38), (86, 38)): p.flat(p.ring(x, y, 2.8, 2.8, 1), 'blue', .15); p.flat(p.ell(x + 2.4, y - 2, 1, 1), 'blue', .15)
    p.ball(52.5, 26, 7.6, 8, 'gold', .55, 1.05); p.edge(p.ell(52.5, 26, 7.6, 8), (132, 96, 28), .6); p.flat(p.stroke([(50, 27), (51.5, 24), (53.5, 27), (55, 24)], .8, False), 'red', .4); p.round(p.box(49.5, 33, 6, 5.5), 'grey', 2, .1, .9); [p.flat(p.box(49.5, y, 6, .7), 'grey', .1) for y in (35, 37)]
    return p

def NeuralInterface():
    p = Soft(); m = head(p, 58, 31, 1.08, 'skin'); p.flat(p.stroke([(70, 27), (74, 26.5)], 1.2), 'brown', .1); p.flat(p.stroke([(70, 23.5), (75, 23)], 1.1), 'brown', .3); p.flat(p.stroke([(73, 45), (76, 44.5)], .9), 'red', .3); p.round(p.ell(54, 33, 3.2, 5, -10), 'skin', 3, 0, .8)
    c = p.poly([(43, 22), (48, 13), (58, 10), (68, 13), (72, 19), (66, 24), (56, 25), (48, 28)], True); p.fade(c, 'leaf', (44, 12), (70, 26), .55, .2); p.edge(c, (40, 56, 28), .7)
    for a in ([(45, 22), (51, 22), (54, 18), (62, 18)], [(49, 16), (56, 14), (64, 14)], [(48, 25), (57, 23), (62, 21), (69, 20)]): p.flat(p.stroke(a, .8, False), 'gold', .7); p.ball(*a[-1], 1.3, 1.3, 'gold', .5, 1.1)
    p.round(p.box(55, 16, 5, 5), 'grey', 1.5, .05, .7); p.round(p.box(33, 18, 9, 8), 'steel', 3, .1, 1.); p.flat(p.box(41, 19.5, 4, 1.3), 'gold', .5); p.flat(p.box(41, 23, 4, 1.3), 'gold', .5); p.round(p.stroke([(33, 22), (22, 22), (17, 32), (23, 42), (18, 53), (6, 58)], 2.6), 'grey', 2.4, .02, .75)
    return p

def PlanetaryStewardship():
    p = Soft(); p.halo(52, 26, 36, 25); land(p, 52, 22, 19)
    for f in (-1, 1):
        X = lambda a: 52 + f * a; lo, hi = (.12, 1.) if f < 0 else (.05, .85)
        p.round(p.poly([(X(3), 47), (X(10), 43), (X(17), 37), (X(22), 28), (X(26), 21), (X(29), 22), (X(29), 30), (X(33), 34), (X(33), 42), (X(26), 52), (X(20), 60), (X(5), 60)], True), 'skin', 7, lo, hi)
        for a, b in (((27, 39), (21, 21)), ((22, 43), (15, 32)), ((17, 46), (9, 38))): p.round(p.stroke([(X(a[0]), a[1]), (X((a[0] + b[0]) / 2 + 1.5), (a[1] + b[1]) / 2 + 1), (X(b[0]), b[1])], 4.6), 'skin', 4, lo, hi)
        p.flat(p.stroke([(X(24), 42), (X(17), 49), (X(10), 51)], .8), 'skin', .22); p.round(p.poly([(X(2), 57), (X(24), 55), (X(27), 65), (X(3), 65)]), 'teal' if f > 0 else 'blue', 5, .1, .9)
    return p

def Stealth():
    """A radar dish whose beam slides off a dark flying wing."""
    p = Soft(); p.halo(60, 26, 42, 24, 'blue')
    for r in (17, 25, 33): p.put(p.stroke([(27 + r * np.cos(a), 44 - r * np.sin(a)) for a in np.linspace(.12, 1.0, 9)], 1.3), (76, 148, 196), .85)
    w = p.poly([(50, 11), (97, 8), (90, 15), (98, 21), (86, 22), (86, 30), (76, 26), (71, 34)]); p.round(w, 'grey', 5, .0, .5, .1); p.edge(w, (16, 16, 24), .8)
    p.fade(p.poly([(50, 11), (71, 34), (74, 27), (62, 14)]), 'steel', (50, 11), (73, 32), .75, .3); p.fade(p.poly([(60, 15), (68, 16), (67, 21), (63, 19)], True), 'teal', (60, 15), (68, 20), 1., .3)
    p.round(p.poly([(10, 62), (15, 52), (25, 52), (30, 62)]), 'steel', 3, .1, .9); p.flat(p.stroke([(20, 53), (21, 46)], 3), 'grey', .3)
    d = p.ell(21, 40, 14, 7, 48); p.round(d, 'steel', 5, .2, 1.1); p.fade(p.ell(23, 39, 11.5, 4.6, 48), 'grey', (14, 30), (30, 48), .35, .95); p.flat(p.stroke([(22, 40), (31, 32)], 1), 'grey', .1); p.ball(31, 32, 1.9, 1.9, 'red', .3, 1.)
    return p

def SyntheticEcology():
    p = Soft(); jar = p.poly([(46, 12), (46, 22), (32, 32), (27, 45), (32, 57), (44, 61), (60, 61), (72, 57), (77, 45), (72, 32), (58, 22), (58, 12)], True); p.fade(jar, 'sky', (30, 20), (74, 58), 1., .25); p.fade(jar * (p.y > 47 + np.sin(p.x * .3)), 'brown', (28, 48), (74, 62), .75, .2, .25); p.fade(jar * p.ell(52, 48, 24, 3), 'leaf', (30, 46), (74, 50), .85, .45, .2)
    p.round(p.stroke([(50, 48), (51, 40), (49, 33)], 2.8), 'brown', 2.4)
    for x, y, r in ((42, 35, 6.5), (57, 34, 7), (49, 29, 7.5), (50, 36, 6)): p.ball(x, y, r, r * .85, 'leaf', .12, .98, .25)
    p.fade(p.ell(66, 48, 5, 1.5), 'blue', (61, 48), (71, 48), .9, .5); p.ball(38, 47, 2, 1.6, 'red'); p.flat(p.stroke([(38, 50), (38, 48)], .8, False), 'stone', .9)
    p.edge(jar, (92, 128, 140), 1.1); p.put(p.stroke([(33, 48), (33, 40), (38, 32)], 1.7), WHITE, .85); p.round(p.box(43, 9, 18, 3.4), 'sky', 2, 0, 1.); p.round(p.poly([(46, 1), (58, 1), (57, 10), (47, 10)]), 'brown', 4, .25, 1., .3)
    for x, y in ((84, 14), (90, 22)): p.edge(p.ell(x, y, 3.4, 3.4), (116, 188, 180), 1.1)
    p.flat(p.stroke([(86, 17), (88, 19)], 1, False), 'teal', .5); p.edge(p.ell(82, 24, 2.2, 2.2), (92, 140, 72), 1.); p.flat(p.stroke([(84, 23), (87, 22.5)], 1, False), 'leaf', .5); return p

def TransitConduit():
    p = Soft(); g = p.poly([(4, 45), (90, 9), (99, 31), (13, 65)]); p.fade(g, 'sky', (47, 27), (56, 48), 1., .15)
    p.round(p.ring(52, 37, 6, 13.5, 3, -22), 'steel', 3, .05, 1.)
    c = p.poly([(28, 41), (62, 26.5), (72, 25), (79, 29), (77, 34), (68, 39), (35, 52), (28, 50), (26, 45)], True); p.round(c, 'red', 9, .08, 1.03); p.put(p.stroke([(32, 42), (62, 29.5)], 1.2, False), (252, 212, 192), .7)
    for x, y in ((38, 43), (47, 39), (56, 35.5)): p.fade(p.ell(x, y, 3, 2.4, -22), 'blue', (x, y - 3), (x, y + 3), .15, .6); p.edge(p.ell(x, y, 3, 2.4, -22), (240, 240, 240), .6)
    p.fade(p.poly([(68, 27), (75, 26.5), (77, 30), (71, 33)], True), 'blue', (68, 26), (76, 32), .9, .3); p.put(p.stroke([(10, 46), (88, 13.5)], 2.2, False), WHITE, .75)
    for a in ([(8, 58), (22, 52)], [(12, 52), (23, 47.5)], [(16, 62), (26, 57)]): p.put(p.stroke(a, .9, False), (72, 152, 192), .8)
    for x, y in ((8, 55), (93, 20)):
        p.round(p.ring(x, y, 6, 13.5, 3, -22), 'steel', 3, .05, 1.)
    return p

def Xenobiology():
    p = Soft(); jar = p.poly([(27, 12), (24, 18), (24, 56), (28, 61), (58, 61), (62, 56), (62, 18), (59, 12)], True); p.fade(jar, 'pale', (24, 14), (62, 60), 1., .1)
    for i, (x, b) in enumerate(((33, 52), (38, 57), (43, 55), (48, 58), (53, 52))): p.round(p.stroke([(43 + (x - 43) * .5, 36), (x + (2 if i % 2 else -2), 44), (x, 50), (x + (-2 if i % 2 else 2), b)], 3), 'violet', 3, .1, .95)
    p.round(p.poly([(43, 18), (53, 22), (55, 32), (49, 41), (43, 43), (37, 41), (31, 32), (33, 22)], True), 'violet', 9, .1, 1.05)
    for x, t in ((38, 20), (48, -20)): p.flat(p.ell(x, 32, 3, 4.4, -t), 'grey', 0); p.put(p.ell(x - 1, 30, 1, 1.2), WHITE)
    p.edge(jar, (108, 136, 96), 1.1); p.put(p.stroke([(28, 20), (28, 50)], 1.9, False), WHITE, .8); p.round(p.box(25, 5, 36, 8), 'gold', 4, .15, 1.)
    p.round(p.box(51, 47, 10, 8), 'stone', 1.5, .5, 1.); [p.flat(p.box(52.5, y, w, .8), 'grey', .2) for y, w in ((49, 7), (51, 5), (53, 6))]
    p.round(p.stroke([(84, 45), (95, 61)], 4.6, False), 'brown', 4, .1, 1.); lens = p.ell(76, 34, 13, 13); p.put(lens, (212, 232, 240), .8); p.round(p.ring(76, 34, 13.6, 13.6, 2.6), 'steel', 2.4, .05, 1.); p.put(p.stroke([(68, 33), (70, 27), (76, 24)], 1.6), WHITE, .9)
    cell = p.ell(77, 36, 6.4, 5.6, 20); p.round(cell, 'violet', 5, .4, 1.05); p.ball(78, 37, 2.4, 2.2, 'violet', 0, .6); return p

ALL = {n: f for n, f in list(globals().items()) if callable(f) and n[0].isupper() and getattr(f, '__module__', '') == __name__ and n not in ('ALL', 'S', 'R')}
