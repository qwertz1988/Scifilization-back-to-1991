"""Civilopedia pictures of the five units of 2026-12-30."""
from soft import *

def line(p, pts, c, t=.2, wide=.8, smooth=False): p.flat(p.stroke(pts, wide, smooth), c, t)
def ground(p, y=54): p.fade(p.sky * (p.y > y + 1.2 * np.sin(p.x / 9)), 'leaf', (0, y), (0, 58), .75, .5, .15)

def wheel(p, x, y, r=6):
    p.ball(x, y, r, r, 'coal', .0, .75); p.ball(x, y, r * .55, r * .55, 'leaf', .0, .9); p.flat(p.ell(x, y, 1.1, 1.1), 'grey', .1)

def missile(p, a, b, wide=3.4):
    """Points from a to b."""
    dx, dy = b[0] - a[0], b[1] - a[1]; n = math.hypot(dx, dy); u, v = dx / n, dy / n; q = lambda f, s: (a[0] + u * f - v * s, a[1] + v * f + u * s)
    for s in (-1, 1): p.round(p.poly([q(0, 0), q(0, s * wide * 1.15), q(7, s * wide * .4)]), 'steel', 2, .0, .8); p.round(p.poly([q(n * .55, 0), q(n * .55, s * wide), q(n * .55 + 6, s * wide * .4)]), 'steel', 2, .0, .8)
    p.tube(a, b, wide, 'stone', .15, 1.1); p.round(p.poly([q(n - .3, -wide / 2), q(n - .3, wide / 2), q(n + 7, 0)]), 'red', 2, .15, .9); p.put(p.stroke([q(9, -wide / 2), q(9, wide / 2)], .8, False), (72, 60, 48), .8)

def MobileSam():
    """A tracked launcher with three long missiles and a radar."""
    p = Portrait(21); ground(p); p.shadow(76, 55.6, 56, 2, alpha=.7)
    track = p.poly([(22, 42), (128, 42), (136, 45), (131, 53), (122, 55.6), (32, 55.6), (22, 53), (17, 46)], True); p.round(track, 'coal', 5, .0, .6); [line(p, [(x, 53.6), (x + 1.5, 55.8)], 'grey', .55, .7) for x in range(30, 126, 4)]
    for x in range(33, 125, 15): p.ball(x, 49.4, 5, 5, 'grey', .05, .85); p.ball(x, 49.4, 2.4, 2.4, 'leaf', .0, .9)
    p.round(p.poly([(16, 38), (24, 33), (112, 32), (139, 39), (134, 45), (20, 45)]), 'leaf', 6, .0, .85, .14); line(p, [(24, 33.6), (112, 32.6), (138, 39)], 'leaf', .95, .8); [line(p, [(x, 35), (x, 43)], 'leaf', .05, .6) for x in (40, 62, 98)]; p.flat(p.poly([(112, 34.6), (122, 37), (122, 39), (112, 37)]), 'coal', .05); p.ball(133, 40.4, 1.6, 1.4, 'gold', .5, 1.1)
    p.round(p.poly([(56, 26), (86, 26), (92, 34), (50, 34)], True), 'leaf', 5, .0, .85); p.round(p.poly([(64, 18), (74, 18), (78, 28), (60, 28)]), 'grey', 3, .0, .8)
    for d in (-6, 1, 8): x = -d * .5; line(p, [(32 + x, 26 + d), (100 + x, 15 + d)], 'coal', .15, 1.8); missile(p, (26 + x, 24 + d), (114 + x, 11 + d), 4.4)
    line(p, [(118, 33), (118, 25)], 'grey', .15, 1.8); d = p.ell(121, 21, 4, 8, 14); p.round(d, 'steel', 4, .0, 1.); p.edge(d, (40, 52, 60), .6); line(p, [(121, 21), (129, 19.6)], 'grey', .15, .8); p.ball(129, 19.6, 1.3, 1.3, 'red', .2, .9); return p

def tilt(q, deg):
    """The whole layer turned about its middle, nose down when positive."""
    turn = lambda z: np.array(Image.fromarray(z.astype('float32')).rotate(-deg, Image.BICUBIC), float); q.c = np.clip(np.stack([turn(q.c[..., i] * q.a) for i in range(3)], 2), 0, 255); q.a = np.clip(turn(q.a), 0, 1); q.c = np.clip(q.c / np.maximum(q.a, .02)[..., None], 0, 255); return q

def gunship(p):
    c = 'ash'
    p.round(p.poly([(16, 12), (22, 11), (31, 25), (24, 28)]), c, 3, .0, .7); p.round(p.poly([(20, 25), (64, 23), (66, 34), (24, 30)]), c, 5, .0, .8, .1); p.round(p.poly([(14, 25), (27, 25.6), (27, 28), (13, 27.6)]), c, 2, .1, .9)
    p.put(p.ell(18, 14, 7, 7), (150, 160, 164), .45); line(p, [(13, 9), (23, 19)], 'coal', .1, 1.1); line(p, [(23, 9), (13, 19)], 'coal', .1, 1.1); p.ball(18, 14, 1.4, 1.4, 'grey', .3, 1.)
    p.round(p.poly([(78, 12), (84, 12), (87, 20), (74, 20)]), 'coal', 3, .0, .75)
    body = p.poly([(58, 23), (70, 18), (92, 18), (104, 22), (116, 27), (128, 30), (133, 34), (126, 37.6), (98, 38), (70, 37), (58, 32)], True); p.round(body, c, 7, .0, .95, .1)
    for g in ([(92, 18.6), (98, 15), (105, 19), (107, 25), (93, 25)], [(107, 24.4), (112, 23), (119, 27), (120, 31), (108, 31)]): m = p.poly(g); p.fade(m, 'teal', g[1], g[3], .95, .15); p.edge(m, (24, 24, 28), .7)
    p.round(p.poly([(62, 17), (84, 16.6), (87, 24), (63, 25)], True), c, 4, .1, 1.); p.flat(p.ell(64, 21, 2, 2.6), 'coal', .05); [p.put(p.stroke([(x, 24), (x, 36)], .5, False) * body, (32, 30, 36), .6) for x in (72, 90)]
    p.ball(131, 34, 3.4, 3, 'coal', .1, .9); p.flat(p.ell(133, 33.6, 1, 1), 'teal', .9); p.round(p.box(108, 37, 7, 3), 'coal', 2, .1, .8); line(p, [(112, 39.6), (128, 41)], 'coal', .1, 1.5)
    p.round(p.poly([(74, 27), (92, 27), (90, 31), (72, 31)]), c, 3, .2, 1.1); p.tube((68, 34.6), (84, 34.6), 6.4, 'coal', .15, 1.); [p.flat(p.ell(84.2, y, .9, .9), 'coal', 0) for y in (33, 36)]
    for y in (32.6, 36.6): p.tube((87, y), (101, y), 2.8, 'stone', .1, 1.05); p.ball(101.4, y, 2, 1.4, 'red', .1, .9)
    line(p, [(90, 38), (95, 45)], 'coal', .15, 1.7); p.ball(96, 46, 3.6, 3.6, 'coal', .0, .8); p.ball(96, 46, 1.6, 1.6, 'grey', .3, 1.)
    p.put(p.ell(81, 11, 60, 2), (120, 130, 136), .45); line(p, [(22, 11.6), (140, 10.4)], 'coal', .1, 1.2); p.ball(81, 11, 5, 2, 'grey', .05, .8)

def AttackHelicopter():
    p = Portrait(22); p.shadow(72, 55, 40, 1.6, 'stone', .4, .4); q = p.layer(); gunship(q); p.over(tilt(q, 6), dx=-2, dy=3)
    p.fade(p.poly([(105, 43), (126, 48.4), (125, 50), (104, 45)]), 'stone', (105, 44), (126, 49), .7, 1.1, .2); p.tube((126, 49.2), (136, 51.8), 2.4, 'stone', .1, 1.); p.ball(137, 52, 2, 1.3, 'red', .2, .9); p.ball(125, 49, 3, 1.6, 'gold', .5, 1.1); return p

def helmet(p, x, y):
    p.round(p.poly([(x - 4, y + 1), (x + 4, y + 1), (x + 4.4, y + 8), (x + 2, y + 11), (x - 2, y + 11), (x - 4, y + 7)], True), 'skin', 4, .1, 1.); p.flat(p.box(x + 1.6, y + 4.6, 1.5, 1), 'grey', 0); p.ball(x + 4.6, y + 6.6, 1.1, 1.1, 'skin', .3, 1.); line(p, [(x + 1.6, y + 9), (x + 3.8, y + 8.8)], 'skin', .0, .6)
    p.round(np.maximum(p.ell(x, y + 2, 5.4, 4.6) * (p.y < y + 2.6), p.ell(x, y + 2.4, 8, 1.6)), 'stone', 3.4, .05, .9)

def MachineGunners():
    p = Portrait(23); ground(p, 50); p.shadow(76, 55, 56, 2, alpha=.6); c = 'dusk'
    p.round(p.poly([(17, 47), (40, 41), (48, 47), (46, 54), (20, 55)], True), c, 6, .0, .8); p.round(p.stroke([(30, 45), (46, 40), (50, 53)], 7), c, 5, .05, .95); p.round(p.poly([(46, 50), (52, 50), (57, 56), (45, 56)], True), 'brown', 3, .0, .6)
    p.round(p.poly([(24, 24), (34, 20), (43, 24), (44, 36), (38, 47), (24, 47), (21, 36)], True), c, 8, .05, 1.); line(p, [(28, 23), (38, 43)], 'brown', .2, 1.6); p.round(p.box(24, 40, 17, 2.6), 'brown', 2, .1, .7); p.round(p.poly([(32, 17), (39, 17), (41, 24), (30, 24)], True), 'skin', 3, .0, .75); helmet(p, 36, 9.4)
    p.round(p.stroke([(33, 27), (42, 34), (56, 31)], 5.4), c, 4, .05, 1.); p.ball(57.6, 30.6, 2.7, 2.5, 'skin', .1, 1.)
    line(p, [(80, 33), (62, 54)], 'grey', .2, 2.2); line(p, [(82, 33), (106, 54)], 'grey', .25, 2.2); line(p, [(81, 33), (84, 55)], 'grey', .1, 2.2); p.round(p.box(74, 31, 14, 5), 'grey', 3, .0, .8)
    p.round(p.poly([(58, 24), (84, 23), (84, 32), (58, 32)]), 'grey', 4, .0, .85); line(p, [(58, 27), (55, 27)], 'grey', .2, 1.4); line(p, [(56, 23.6), (56, 32)], 'brown', .3, 1.8); p.tube((84, 27), (124, 26), 8, 'steel', .0, .95); [p.put(p.box(x, 22.6, .8, 8.2), (32, 40, 44), .55) for x in range(89, 123, 5)]; p.tube((124, 26), (133, 25.8), 3.4, 'grey', .0, .8); line(p, [(114, 22), (114, 18.6)], 'grey', .1, 1.); line(p, [(66, 23), (66, 18)], 'grey', .1, 1.2)
    p.ball(139, 25.8, 6.5, 3.6, 'gold', .5, 1.1); p.ball(137, 25.8, 3, 1.8, 'pale', .8, 1.2)
    p.round(p.poly([(72, 32), (77, 32), (80, 45), (74, 45)]), 'stone', 2, .3, 1.); [line(p, [(72.6 + i * .5, 33 + i * 2), (77.6 + i * .5, 33 + i * 2)], 'gold', .3, .9) for i in range(6)]; p.round(p.box(68, 44, 16, 9), 'leaf', 3, .0, .8); p.edge(p.box(68, 44, 16, 9), (28, 40, 16), .6)
    for x, y in ((102, 53), (117, 53), (132, 53), (109, 47), (124, 47)): p.round(p.ell(x, y, 8.4, 3.6), 'stone', 3.4, .1, .95, .2); line(p, [(x - 6, y - .6), (x - 4.4, y + .8)], 'stone', .1, .6)
    return p

def pikeman(p, x):
    X = lambda pts: [(x + a, b) for a, b in pts]
    line(p, X([(17, 57), (13, 6)]), 'brown', .45, 1.7); p.round(p.poly(X([(11, 7), (12.4, 0), (15, 7), (13, 9)])), 'steel', 2, .1, 1.1)
    for a, c in ((-5, 'red'), (4, 'gold')): p.round(p.poly(X([(a - 3.4, 32), (a + 4, 32), (a + 4.6, 41), (a - 3, 42)]), True), c, 4, .1, .9); p.round(p.poly(X([(a - 2, 41), (a + 3, 41), (a + 2.6, 54), (a - 1.6, 54)]), True), 'red' if c == 'gold' else 'gold', 3, .1, .9); p.round(p.poly(X([(a - 2, 53), (a + 3, 53), (a + 6, 57), (a - 2, 57)])), 'brown', 2, .0, .7)
    p.round(p.stroke(X([(-8, 18), (-12, 25), (-8, 31)]), 6), 'red', 4, .1, .9); p.ball(x - 7.6, 32, 2.3, 2.3, 'skin', .1, 1.)
    t = p.poly(X([(-8, 15), (0, 12.6), (8, 15), (9, 24), (6, 34), (-6, 34), (-9, 24)]), True); p.round(t, 'steel', 7, .0, 1.05); line(p, X([(0, 14), (.6, 31)]), 'steel', .15, .7); p.round(p.poly(X([(-7, 31), (7, 31), (9, 37), (-9, 37)])), 'steel', 3, .0, .9); line(p, X([(-7, 31.6), (7, 31.6)]), 'brown', .2, 1.6)
    p.round(p.stroke(X([(8, 17), (11, 24), (14.6, 25)]), 6), 'gold', 4, .1, .9); [line(p, X([(7 + k * 3, 15.6 + k * 4), (11 + k * 2, 14.6 + k * 4)]), 'red', .3, 1.) for k in (0, 1, 2)]; p.ball(x + 15, 25.6, 2.5, 2.5, 'skin', .1, 1.)
    p.round(p.poly(X([(-4, 4), (4, 4), (4.6, 9), (2.6, 13.6), (-2, 13.6), (-4, 10)]), True), 'skin', 4, .15, 1.05); p.flat(p.poly(X([(0, 11), (4.6, 10.6), (3.6, 14.6), (0, 14)]), True), 'brown', .35); p.flat(p.box(x + 1.8, 7.2, 1.4, 1), 'grey', 0); p.ball(x + 4.8, 8.8, 1, 1, 'skin', .4, 1.)
    p.round(p.poly(X([(-8, 6), (-4.4, 3), (0, -.4), (4.4, 3), (9, 6), (4, 6), (-3, 6)]), False), 'steel', 3.4, .05, 1.1)

def Pikemen():
    p = Portrait(24); q = p.layer(); pikeman(q, 75); [p.shadow(x, 56.4, 16, 1.6) for x in (41, 111)]; p.over(q, .42, .4, -35, 0); p.over(q, .42, .4, 35, 0); p.shadow(77, 56.6, 22, 1.8, alpha=.7); p.over(q); return p

def leg(p, pts, w=4.4, hi=.8, coat='brown'):
    """Thigh to hoof: thick above the knee, thin below it."""
    a, b, c = pts; p.round(p.stroke([a, b], w, False), coat, 3, .0, hi); p.round(p.stroke([b, c], w * .55, False), coat, 2, .0, hi); p.round(p.poly([(c[0] - 1.8, c[1] - .6), (c[0] + 1.6, c[1] - .6), (c[0] + 2.8, c[1] + 2.4), (c[0] - 2, c[1] + 2.4)]), 'coal', 2, .0, .7)

def dragoon(coat, mane):
    p = Portrait(25); ground(p); p.shadow(76, 55.4, 44, 2, alpha=.65)
    leg(p, [(52, 38), (42, 45), (30, 50)], 6, .5, coat); leg(p, [(98, 38), (112, 40), (118, 49)], 5, .5, coat)
    for d in (0, 2.4, 4.6): p.round(p.stroke([(46, 28 + d * .3), (34, 26 + d), (24, 32 + d), (17, 38 + d)], 2.8), mane, 2, .0, .7)
    p.round(p.poly([(44, 30), (52, 25), (74, 27), (94, 25), (104, 30), (103, 39), (92, 43), (70, 43), (56, 43), (45, 39)], True), coat, 9, .0, .92)
    p.round(p.poly([(90, 28), (102, 17), (112, 9), (119, 12), (112, 24), (105, 37), (94, 38)], True), coat, 7, .0, .95)
    p.round(p.poly([(110, 9), (118, 7), (125, 12), (134, 20), (133, 24), (128, 25), (119, 20), (111, 18)], True), coat, 5, .02, 1.); p.round(p.poly([(112, 10), (113, 3), (117, 8)]), coat, 2, .1, .9)
    for i in range(7): x, y = 112 - i * 3.3, 8 + i * 3.1; p.round(p.poly([(x + 2, y - 1), (x - 6, y + 2), (x - 3, y + 6), (x + 1, y + 4)], True), mane, 2, .0, .75)
    p.flat(p.ell(120, 12.6, 1.1, .9), 'grey', 0); p.flat(p.ell(131.6, 21, .8, .7), 'grey', 0); line(p, [(127, 14), (124.6, 22.4)], 'coal', .1, .9); line(p, [(114, 10), (126, 19)], 'coal', .1, .8); line(p, [(126, 21), (108, 26), (88, 22)], 'coal', .1, .8, True)
    leg(p, [(54, 38), (50, 47), (39, 53)], 6.6, .9, coat); leg(p, [(96, 39), (107, 45), (102, 52)], 5.4, .9, coat)
    p.round(p.poly([(58, 25), (82, 25), (84, 35), (58, 36)], True), 'blue', 4, .0, .7); line(p, [(58.6, 35), (83.4, 34)], 'gold', .6, 1.3); line(p, [(72, 34), (73, 43)], 'coal', .1, 1.4)
    p.round(p.stroke([(70, 25), (81, 31), (78, 41)], 5.6), 'stone', 4, .3, 1.1); p.round(p.poly([(75, 34), (82, 34), (81, 44), (86, 47), (76, 47)], True), 'coal', 3, .0, .75)
    p.round(p.poly([(64, 11), (71, 9), (78, 12), (79, 20), (76, 28), (64, 28), (62, 19)], True), 'leaf', 6, .0, .8); p.round(p.poly([(73, 11), (78.6, 13), (78.6, 21), (75, 24)], True), 'red', 3, .15, .9); [p.ball(76, y, .9, .9, 'gold', .5, 1.1) for y in (14, 17.4, 20.8)]; line(p, [(65, 12), (76, 26)], 'stone', .95, 1.6); p.round(p.box(64, 26, 13, 2), 'stone', 2, .4, 1.1); p.ball(66.6, 12, 3.2, 1.8, 'gold', .2, 1.)
    p.round(p.poly([(68, 2), (75, 2), (76, 7), (74, 10.4), (70, 10.4), (68, 7)], True), 'skin', 3, .15, 1.05); p.flat(p.box(73.4, 4.8, 1.2, .9), 'grey', 0); line(p, [(73, 7.4), (75.6, 7.2)], 'brown', .2, .8)
    p.round(p.poly([(66, 4), (67, 0), (72, -1), (76, 1), (77.6, 4)], True), 'gold', 3, .1, 1.); p.round(p.stroke([(73, 0), (67, .8), (62, 5), (60.6, 11)], 2.8), 'red', 2, .1, .8)
    line(p, [(74, 14), (80, 11.6)], 'brown', .3, 3); line(p, [(80, 11.4), (94, 7.4)], 'brown', .35, 2.2); line(p, [(82, 9.8), (109, 2.4)], 'steel', .12, 1.5); line(p, [(84, 8.8), (108, 2)], 'steel', .75, .5); p.flat(p.box(80, 8, 2, 2), 'grey', .1)
    p.round(p.stroke([(68, 14), (74, 19), (80, 14)], 4), 'leaf', 3, .0, .85); p.ball(81, 13, 2, 1.9, 'skin', .2, 1.); p.round(p.stroke([(76, 15), (84, 16), (90, 10.4)], 3.6), 'leaf', 3, .05, .95); p.ball(91, 9.6, 2, 1.8, 'skin', .2, 1.); return p

def Dragoons(): return dragoon('grey', 'coal')   # the user's choice of three coats

def StealthBomber():
    """A black flying wing over the clouds, banking."""
    p = Portrait(26); q = p.layer()
    wing = q.poly([(84, 45), (143, 21), (137, 15), (112, 25), (101, 18), (83, 27), (64, 17), (52, 24), (17, 12), (11, 18)]); q.round(wing, 'ash', 6, .0, .62, .12); q.edge(wing, (16, 16, 22), .8)
    q.fade(q.poly([(84, 45), (11, 18), (14, 16.6), (84, 41)]), 'grey', (11, 18), (84, 45), .9, .3); q.fade(q.poly([(84, 45), (143, 21), (140.6, 19), (84, 41)]), 'grey', (143, 21), (84, 45), .7, .25)
    q.round(q.poly([(84, 42), (94, 34), (91, 25), (83, 27), (74, 25), (73, 33)], True), 'ash', 6, .1, 1.); q.fade(q.poly([(84, 40.6), (90, 36), (84, 34), (78, 35.6)], True), 'teal', (80, 35), (89, 40), .95, .2)
    for x, y in ((67, 29), (101, 29)): q.round(q.ell(x, y, 5.4, 2.8), 'ash', 3, .0, .9); q.flat(q.ell(x + (1 if x < 84 else -1), y + 1.6, 3.4, 1.1), 'coal', .0)
    [q.put(q.stroke(s, .6, False) * wing, (14, 14, 18), .6) for s in ([(52, 24), (60, 36)], [(112, 25), (106, 35)], [(30, 17), (34, 26)], [(127, 19), (124, 28)])]
    for x, y, r in ((30, 50, 22), (64, 54, 26), (104, 52, 24), (136, 50, 18)): p.put(p.ell(x, y, r, 6), (226, 230, 236), .6)
    p.over(q); return p

ALL = {n: f for n, f in list(globals().items()) if n in ('StealthBomber', 'MobileSam', 'AttackHelicopter', 'MachineGunners', 'Pikemen', 'Dragoons')}
