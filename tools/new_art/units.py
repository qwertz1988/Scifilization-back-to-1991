"""Portraits of Scifilization's own units for the Civilopedia, 128x60 on a torn patch of sky."""
from paint import *
from inventions import mist, tree

def new(c='ice', t0=1., t1=.45, ground=None):
    p = Paint(128, 60); mist(p, 0, 0, 128, 60, c, t0, t1)
    if ground:
        for y in range(48, 58):
            for x in range(6 + y % 3, 122 - y % 4): 
                if (x, y) in p.p: p.tone(x, y, .8 - .05 * (y - 48) + .08 * math.sin(x * .7 + y * 2), ground)
    return p

def sea(p, y0=44, c='blue'):
    for y in range(y0, 60):
        for x in range(128):
            if (x, y) in p.p: p.tone(x, y, .7 - .03 * (y - y0) + .2 * math.sin(x * .5 + y * 1.9), c)

def Explorer():
    p = new(ground='sand'); p.poly([(8, 48), (26, 26), (42, 40), (58, 48)], 'stone', .9, .5); tree(p, 104, 50, 8, 14)
    p.poly([(56, 30), (70, 30), (72, 43), (54, 43)], 'sand', .75, .35); p.rect(56, 42, 6, 11, 'sand', .5, .2); p.rect(65, 42, 6, 11, 'sand', .4, .1); p.rect(55, 52, 7, 4, 'brown', .4, .1); p.rect(65, 52, 8, 4, 'brown', .4, .1); p.rect(55, 41, 16, 2, 'brown', .2)
    p.poly([(48, 29), (56, 29), (56, 42), (48, 41)], 'green', .6, .2); p.ball(63, 23, 5, 6, 'skin', lo=.35); p.ball(63, 19, 9, 7, 'white', True, .4); p.rect(53, 18, 21, 2, 'white', .9, .4); p.dot(66, 23, K); p.rect(62, 27, 6, 3, 'brown', .4)
    p.path([(69, 32), (77, 36), (82, 31)], R['sand'][2], 3); p.ball(83, 31, 2, 2, 'skin'); p.line(83, 13, 83, 56, R['brown'][2], 2); p.poly([(33, 34), (47, 31), (48, 39), (34, 42)], 'sand', 1, .8); p.path([(36, 38), (40, 35), (45, 37)], R['red'][3])
    return p

def boat(p, y, x0, x1, c, d=9): p.poly([(x0, y - 6), (x0 + 9, y), (x1 - 9, y), (x1, y - 7), (x1 - 8, y + d), (x0 + 10, y + d)], c, .85, .3)

def Longboat():
    p = new(); sea(p); p.line(62, 8, 62, 42, R['brown'][1], 2); 
    for i in range(9): p.poly([(38 + i * 6, 11 + (i % 2)), (44 + i * 6, 11 + (i % 2)), (45 + i * 6 + i // 4, 34 + (2 if 1 < i < 7 else 0)), (39 + i * 6 + i // 4, 34 + (2 if 1 < i < 7 else 0))], 'red' if i % 2 else 'white', .9 - i * .04, .7 - i * .05)
    p.line(36, 10, 93, 10, R['brown'][2], 2); boat(p, 42, 18, 108, 'brown'); p.path([(108, 36), (113, 26), (111, 19), (117, 18)], R['brown'][3], 3); p.dot(114, 18, FIRE); p.path([(18, 36), (13, 27), (17, 23)], R['brown'][3], 3)
    for i in range(9): p.ball(33 + i * 8, 43, 3.5, 3.5, ('gold', 'red', 'blue')[i % 3], lo=.25); p.dot(33 + i * 8, 43, W); p.line(33 + i * 8, 47, 28 + i * 8, 56, R['sand'][2])
    return p

def Dirigible():
    p = new(ground='lawn'); p.ball(62, 24, 48, 15, 'white', lo=.1); 
    for r in (.3, .62, .88): p.ring(62, 24, 48, 15 * r, 'grey', .5, 190, 352, .55); p.ring(62, 24, 48, 15 * r, 'grey', .5, 10, 170, .35)
    p.poly([(20, 20), (6, 8), (6, 18), (16, 24)], 'red', .8, .5); p.poly([(20, 28), (6, 40), (6, 30), (16, 24)], 'red', .5, .2); p.rect(4, 23, 16, 3, 'red', .6)
    p.box(50, 45, 24, 5, 3, 'brown'); p.windows(53, 41, 6, 1, 4, 1, 2, 2, LIT); p.line(52, 38, 50, 41, K); p.line(74, 38, 76, 40, K); p.ball(40, 41, 4, 2, 'grey'); p.line(36, 37, 36, 45, K); p.line(40, 36, 40, 40, K)
    return p

def HydroEngineer():
    p = new(); sea(p); p.poly([(18, 38), (104, 38), (98, 50), (26, 50)], 'red', .7, .2); p.rect(18, 36, 86, 3, 'grey', .9, .5); p.box(24, 36, 16, 14, 6, 'white'); p.windows(26, 25, 4, 1, 4, 1, 2, 3); p.tube(33, 8, 5, 9, 'gold')
    p.line(60, 36, 60, 12, R['gold'][2], 4); p.line(60, 12, 100, 6, R['gold'][3], 3); p.line(60, 12, 46, 20, R['gold'][1], 2); p.line(62, 24, 80, 10, R['gold'][1]); p.line(98, 8, 98, 26, K); p.poly([(92, 26), (104, 26), (101, 33), (95, 33)], 'grey', .7, .2); p.poly([(94, 34), (102, 34), (106, 46), (90, 46)], 'sand', .8, .4); p.ball(104, 52, 16, 4, 'sand', lo=.3)
    return p

def CruiseMissile():
    p = new(); sea(p, 48); p.pipe(26, 21, 74, 10, 'white', .1, 1.05); p.ball(100, 26, 12, 5, 'white', lo=.15); p.poly([(56, 26), (74, 26), (54, 42), (47, 42)], 'grey', .8, .35); p.poly([(62, 21), (72, 21), (58, 12), (53, 12)], 'grey', .7, .5)
    p.poly([(26, 21), (40, 21), (28, 8), (20, 8)], 'grey', .9, .5); p.poly([(26, 31), (40, 31), (28, 42), (20, 42)], 'grey', .5, .2); p.rect(23, 22, 4, 8, 'grey', .2); p.poly([(23, 22), (23, 30), (6, 28), (10, 26), (6, 24)], 'orange', .4, 1); p.rect(20, 24, 4, 4, 'gold', 1)
    p.poly([(66, 31), (80, 31), (76, 35), (68, 35)], 'grey', .3, .1); p.rect(92, 21, 2, 10, 'red', .7, .3); p.rect(44, 21, 1, 10, 'grey', .4); p.rect(80, 21, 1, 10, 'grey', .4)
    return p

def FusionInf():
    p = new(ground='brown')
    def man(x, y, s):
        p.rect(x - 6 * s, y - 16 * s, 5 * s, 16 * s, 'grey', .6, .2); p.rect(x + 1 * s, y - 16 * s, 5 * s, 16 * s, 'grey', .5, .1); p.rect(x - 8 * s, y - 2 * s, 7 * s, 3 * s, 'dark', .6); p.rect(x + 1 * s, y - 2 * s, 8 * s, 3 * s, 'dark', .6)
        p.poly([(x - 8 * s, y - 33 * s), (x + 8 * s, y - 33 * s), (x + 6 * s, y - 15 * s), (x - 6 * s, y - 15 * s)], 'grey', .95, .3); p.ball(x - 9 * s, y - 31 * s, 4 * s, 4 * s, 'grey', lo=.3); p.ball(x + 9 * s, y - 31 * s, 4 * s, 4 * s, 'grey', lo=.1); p.ball(x, y - 38 * s, 5.5 * s, 6 * s, 'grey', lo=.25); p.rect(x - 2 * s, y - 40 * s, 7 * s, 3 * s, 'teal', .9, .6); p.ball(x, y - 25 * s, 2.5 * s, 2.5 * s, 'teal', lo=.7)
        p.line(x + 8 * s, y - 29 * s, x + 11 * s, y - 23 * s, R['grey'][3], round(4 * s)); p.pipe(int(x - 6 * s), int(y - 24 * s), int(32 * s), round(4 * s), 'dark', .3, 1); p.rect(x + 24 * s, y - 24 * s, 3 * s, 3 * s, 'teal', 1)
    man(32, 53, .8); man(92, 53, .8); man(60, 57, 1.2)
    return p

def HoverTank():
    p = new(ground='sand'); p.ball(62, 52, 46, 4, 'ice', lo=.5); p.poly([(16, 40), (34, 30), (92, 30), (112, 40), (102, 47), (24, 47)], 'grey', .9, .2); p.rect(22, 46, 82, 3, 'dark', .5, .1); [p.ball(x, 50, 6, 3, 'blue', lo=.6, hi=1.1) for x in (32, 52, 72, 92)]
    p.poly([(16, 40), (112, 40), (102, 47), (24, 47)], 'grey', .55, .1); p.poly([(40, 30), (47, 19), (74, 19), (84, 30)], 'grey', .95, .35); p.pipe(80, 22, 36, 4, 'grey', .1, .9); p.rect(113, 21, 4, 6, 'dark', .6); p.rect(54, 23, 12, 3, 'teal', .9, .5); p.line(50, 19, 46, 6, K); p.rect(60, 16, 8, 3, 'grey', .5)
    return p

def ReaperDrone():
    p = new('orange', 1., .45); p.pipe(26, 26, 62, 8, 'dark', .3, 1.1); p.ball(90, 28, 16, 7, 'dark', lo=.3, hi=1.1); p.ball(96, 33, 4, 4, 'red', lo=.4); p.poly([(50, 28), (70, 28), (52, 50), (42, 52)], 'dark', 1, .5); p.poly([(52, 26), (68, 26), (60, 10), (54, 10)], 'dark', .8, .4)
    p.poly([(26, 26), (36, 27), (28, 12), (22, 12)], 'dark', 1, .5); p.poly([(26, 32), (36, 32), (26, 42), (20, 42)], 'dark', .7, .3); p.line(22, 20, 22, 40, R['grey'][4]); p.dot(22, 30, W); p.line(72, 24, 98, 23, R['grey'][3])
    for x, y in ((52, 41), (58, 36)): p.pipe(x, y, 18, 3, 'white', .2, 1); p.rect(x + 16, y, 3, 3, 'red', .7)
    return p

def Harvester():
    p = new('ice', 1., .3); sea(p, 46, 'teal'); 
    for i in range(24): w = 6 + i * .75; [p.tone(62 + k, 28 + i, .95 - .3 * abs(k) / w + .1 * ((i + k) % 3 == 0), 'blue') for k in range(-int(w), int(w) + 1)]
    p.ball(62, 13, 17, 12, 'teal', True, .3, 1.1); p.ball(62, 20, 50, 9, 'grey', lo=.15); p.ball(62, 17, 34, 5, 'grey', lo=.4); p.ball(62, 13, 15, 10, 'teal', True, .4, 1.1); p.ball(62, 10, 3, 4, 'green', lo=.4)
    [p.ball(62 + 42 * math.cos(math.radians(a)), 21 + 6 * math.sin(math.radians(a)), 2, 1.6, 'orange', lo=.7) for a in range(10, 171, 20)]; p.rect(54, 27, 17, 3, 'dark', .5, .2); p.ball(62, 53, 30, 3, 'ice', lo=.6)
    return p

def Leviathan():
    p = new('ice', .9, .3); sea(p, 40)
    for x, r in ((44, 13), (76, 11), (101, 8)): p.ring(x, 46, r, r * 1.35, 'green', r * .5, 180, 360, .9, .3); [p.poly([(x + r * math.cos(math.radians(a)) - 2, 46 + r * 1.35 * math.sin(math.radians(a))), (x + r * 1.3 * math.cos(math.radians(a)), 45 + r * 1.75 * math.sin(math.radians(a))), (x + r * math.cos(math.radians(a)) + 2, 47 + r * 1.35 * math.sin(math.radians(a)))], 'red', .7) for a in range(210, 331, 24)]
    for i in range(34): t = i / 33; p.ball(24 - 7 * math.sin(t * 3), 46 - 32 * t, 6 - t, 4, 'green', lo=.15)
    p.ball(28, 12, 12, 6, 'green', lo=.2); p.poly([(30, 14), (43, 14), (38, 19), (28, 18)], 'red', .4); [p.dot(x, 14, W) for x in range(31, 41, 2)]; p.ball(27, 9, 2, 2, 'gold', lo=.7); p.dot(27, 9, K); p.poly([(14, 16), (12, 3), (20, 9)], 'red', .7, .4)
    for x in (24, 44, 76, 101): [p.line(x - 14 + 5 * k, 47 + k % 2, x - 11 + 5 * k, 47 + k % 2, W) for k in range(6)]
    p.box(108, 45, 8, 3, 2, 'brown'); p.line(112, 32, 112, 42, K); p.poly([(113, 32), (119, 40), (113, 41)], 'white', .9)
    return p

def Gozira():
    p = new('orange', 1., .3); sea(p, 46, 'dark'); [p.box(x, 48, w, h, 4, 'dark', front=(.8, .3)) or p.windows(x + 1, 50 - h, w // 3, h // 4, 3, 4, 1, 2, LIT) for x, w, h in ((8, 10, 20), (100, 9, 26), (90, 8, 14), (22, 8, 13))]
    p.poly([(44, 58), (48, 30), (56, 18), (72, 18), (80, 32), (86, 58)], 'green', .75, .1); p.ball(66, 46, 13, 14, 'sand', lo=.1, hi=.6); [p.line(56, y, 76, y, R['green'][1]) for y in range(36, 58, 4)]
    p.ball(66, 13, 13, 9, 'green', lo=.15); p.poly([(66, 11), (86, 12), (84, 17), (66, 18)], 'green', .6, .4); p.poly([(68, 18), (84, 17), (80, 22), (66, 23)], 'red', .4); [p.dot(x, 18, W) for x in range(70, 84, 2)]; p.ball(68, 9, 2.5, 2, 'gold', lo=.7); p.dot(69, 9, K)
    for x, y, s in ((53, 6, 6), (47, 16, 8), (42, 29, 10), (40, 43, 9)): p.poly([(x + 5, y - s // 2), (x - s, y - 3), (x + 4, y + s)], 'stone', .9, .4)
    p.path([(56, 28), (50, 36), (54, 41)], R['green'][1], 4); p.path([(78, 30), (88, 33), (91, 28)], R['green'][2], 4); [p.line(91 + k, 27, 92 + k, 24, W) for k in (0, 2)]
    [p.line(36 + 6 * k, 56 + k % 2, 40 + 6 * k, 56 + k % 2, R['ice'][3]) for k in range(9)]
    return p

def HengeGuardian():
    p = new(ground='lawn'); 
    for x, h in ((18, 28), (34, 28), (92, 26), (108, 26)): p.rect(x, 52 - h, 7, h, 'stone', .8, .3)
    p.box(16, 25, 27, 5, 3, 'stone'); p.box(90, 27, 27, 5, 3, 'stone')
    p.box(56, 57, 8, 14, 3, 'grey'); p.box(70, 57, 8, 14, 3, 'grey'); p.poly([(50, 18), (84, 18), (81, 44), (55, 44)], 'grey', .9, .25); p.ball(67, 12, 9, 9, 'grey', lo=.2); p.rect(61, 10, 5, 2, 'gold', 1); p.rect(69, 10, 5, 2, 'gold', 1); p.rect(63, 16, 9, 1, K)
    for x, f in ((48, -1), (86, 1)): p.ball(x, 21, 7, 6, 'grey', lo=.2); p.rect(x - 4, 24, 8, 12, 'grey', .8, .3); p.ball(x + f, 40, 6, 7, 'grey', lo=.15)
    p.path([(58, 22), (62, 29), (59, 36), (64, 42)], R['grey'][1]); p.path([(76, 20), (73, 27), (78, 32)], R['grey'][1]); [p.ball(x, y, 3, 1.5, 'green', lo=.4) for x, y in ((52, 18), (80, 19), (66, 4), (87, 18))]
    return p

ALL = {n: f for n, f in list(globals().items()) if callable(f) and n[0].isupper() and getattr(f, '__module__', '') == __name__ and n != 'ALL' and n != 'Paint'}
