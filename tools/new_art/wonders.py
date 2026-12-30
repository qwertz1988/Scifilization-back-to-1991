"""Wonders that the 1991 game did not have, or of which its sheets show only a corner."""
from fine import *

def smooth(p, pts):
    """The area inside a smooth line through the points."""
    return super(Fine, p).poly(pts, True)

def new(lawn=False):
    p = Paint(60, 56)
    if lawn: p.grass(44, 15)
    return p

def base(p, x=4, y=54, w=36, h=5, d=14, c='stone'): p.box(x, y, w, h, d, c, front=(.8, .55), dark=(.35, .15), top=(.95, .7))

def stars(p, n=26):
    p.rect(0, 0, 60, 56, 'night', .8, .1, 'y'); night = p.ell(30, 28, 28, 26)
    for i in range(n):
        x, y = i * 37 % 60, i * 23 % 53
        if night[int(y * 4 + 2), int(x * 4 + 2)] and night[int(y * 4 + 2), min(239, int(x * 4 + 10))]: p.dot(x, y, W if i % 3 else LIT)

def AdamSmithsTradingHouse():
    p = new(True); p.box(4, 54, 36, 24, 14, 'sand', 'brown', 'red', front=(.85, .65), dark=(.6, .3), top=(.7, .4))
    p.poly([(3, 30), (22, 18), (41, 30)], 'sand', 1, .7); p.line(3, 30, 22, 18, R['brown'][2]); p.line(22, 18, 41, 30, R['brown'][2]); p.ball(22, 25.5, 3, 3, 'gold')
    for x in range(6, 40, 6): p.tube(x, 32, 3, 20, 'white')
    p.rect(4, 52, 36, 2, 'stone', .8, .5); p.rect(18, 40, 8, 12, 'brown', .5); p.dot(22, 46, LIT); p.side_windows(40, 34, 4, 2, 3, 9, 4)
    for i in range(3): p.ball(50, 52 - 2 * i, 4, 2, 'gold')
    return p

def AuditAuthority():
    p = new(True); p.box(6, 54, 32, 34, 14, 'grey', 'stone', front=(.85, .6), dark=(.35, .15)); p.windows(9, 24, 7, 5, 4, 5, 2, 3); p.side_windows(38, 24, 5, 5, 3, 5, 3)
    p.rect(16, 47, 12, 7, 'brown', .6, .3); p.line(28, 0, 28, 13, R['gold'][2], 2); p.line(18, 3, 39, 3, R['gold'][3], 2)
    for x in (18, 39): p.line(x, 3, x - 4, 10, R['gold'][1]); p.line(x, 3, x + 4, 10, R['gold'][1]); p.ball(x, 10, 5, 3, 'gold', lo=.2)
    p.ball(28, 1, 2, 2, 'gold')
    return p

def CabinetNoir():
    p = new(); p.poly([(7, 38), (55, 38), (60, 50), (0, 50)], 'brown', .85, .5); p.rect(0, 50, 60, 5, 'brown', .45, .2)
    p.poly([(12, 37), (42, 34), (47, 50), (16, 53)], 'sand', 1, .75); p.path([(12, 37), (30, 45), (42, 34)], R['brown'][3]); p.ball(30, 45, 4.5, 4.5, 'red', lo=.35); p.dot(29, 44, R['red'][5])
    p.tube(49, 17, 5, 22, 'sand'); p.ball(51.5, 40, 6, 3, 'gold', lo=.2); p.ball(51.5, 12, 3, 5.5, 'orange', lo=.6); p.ball(51.5, 13, 1.5, 3, 'gold', lo=.9)
    p.ring(14, 15, 11, 11, 'gold', 2.5); p.ball(14, 15, 8.5, 8.5, 'ice', lo=.5); p.line(22, 23, 30, 32, R['brown'][3], 3); p.ball(14, 15, 5, 3, 'white', lo=.8); p.ball(14, 15, 2, 2.5, 'dark')
    return p

def globe(p, cx, cy, r):
    p.ball(cx, cy, r, r, 'blue', lo=.05, hi=.95); X, Y = p.x, p.y; u, v = (X - cx) / r, (Y - cy) / r; inside = u * u + v * v < .97; z = np.sqrt(np.clip(1 - u * u - v * v, 0, 1))
    rough = .3 * np.sin(u * 11 + v * 7) + .22 * np.sin(v * 17 - u * 9) + .15 * np.sin(u * 29 + 2)
    land = np.zeros_like(X, bool)
    for dx, dy, a, b in ((-.4, -.42, .4, .24), (-.28, -.16, .14, .16), (-.16, .28, .2, .34), (.42, -.3, .28, .26), (.44, .14, .2, .3), (.05, -.72, .22, .1)): land |= ((u - dx) / a) ** 2 + ((v - dy) / b) ** 2 < 1 + rough
    light = np.clip(-.45 * u - .6 * v + .66 * z, 0, 1); p.put((land & inside).astype(float), p.col('green', .12 + .72 * light + .05 * p.noise))
    for dx, dy, a in ((-.3, -.62, .4), (.15, .02, .42), (-.4, .5, .3), (.4, .55, .3)): p.put((((u - dx) / a) ** 2 + ((v - dy + .08 * np.sin(u * 9)) / .045) ** 2 < 1) * inside, W, .5)

def DomePowerCore():
    p = new(); base(p, 5, 55, 38, 5, 11, 'grey'); 
    for y in (40, 32, 24, 16): p.ball(29, y, 19, 6, 'grey', lo=.2); p.ball(29, y - 3, 14, 4, 'teal', lo=.4)
    p.tube(24, 2, 10, 38, 'teal', .5, 1.2); p.tube(27, 2, 4, 38, 'white', .8, 1); p.ball(29, 3, 10, 3, 'grey')
    for x in (9, 47): p.path([(x, 44), (x, 20), (29 + (x - 29) // 3, 6)], R['orange'][3], 2)
    return p

def DomeSensorNet():
    p = new(); globe(p, 30, 34, 19)
    for r, t in ((27, .7), (23, .5)): p.ring(30, 34, r, r * .95, 'gold', .5, 190, 350, t)
    pts = [(4, 27), (10, 13), (22, 6), (38, 6), (50, 13), (56, 27)]
    p.path(pts, R['gold'][2])
    for a, b in zip(pts, pts[1:]): p.line(*a, 30, 18, R['gold'][1]); 
    for x, y in pts: p.rect(x - 3, y - 1, 7, 3, 'blue', .6, .3); p.ball(x + .5, y + .5, 2, 2.5, 'white')
    return p

def DomeCommandHub():
    p = new(True); p.box(3, 54, 38, 13, 14, 'grey', 'grey', 'grey', front=(.6, .4), dark=(.25, .1)); p.rect(5, 44, 34, 4, 'orange', .9, .6); p.windows(8, 44, 8, 1, 4, 1, 1, 4, K)
    p.ball(28, 35, 17, 21, 'blue', True, .15); p.ring(28, 35, 17, 21, 'ice', 1, 180, 360, .7); p.ring(28, 35, 8, 21, 'ice', .5, 180, 360, .5); p.line(14, 25, 42, 25, R['blue'][4]); p.line(28, 4, 28, 15, R['grey'][1]); p.ball(28, 4, 2, 2, 'red', lo=.5)
    return p

def DomeKineticRing():
    p = new(); globe(p, 30, 30, 17); p.ring(30, 31, 29, 9, 'grey', 3, 0, 180, .8, .3); p.ring(30, 31, 29, 9, 'grey', 2, 180, 204, .5); p.ring(30, 31, 29, 9, 'grey', 2, 336, 360, .5)
    for x in (6, 17, 30, 43, 54): 
        y = 31 + 9 * math.sqrt(max(0, 1 - ((x - 30) / 29) ** 2)); p.rect(x - 2, y - 3, 5, 5, 'red', .7, .4); p.line(x, y - 4, x + (x - 30) // 5, y - 13, R['gold'][3], 2)
    return p

def DomeEmitterArray():
    p = new(); globe(p, 30, 48, 14)
    for r, t in ((28, .55), (26, .8), (24, 1)): p.ring(30, 50, r * 1.05, r * 1.6, 'orange', .5, 180, 360, t)
    for x, d in ((8, 1), (52, -1)): p.poly([(x - 4, 55), (x + 4, 55), (x + 1, 38), (x - 1, 38)], 'grey', .9, .3); p.ball(x, 36, 4, 4, 'gold', lo=.4); p.line(x, 34, 30, 12, LIT); 
    p.ball(30, 11, 6, 6, 'gold', lo=.6, hi=1.2)
    return p

def EverNormalGranary():
    p = new(True)
    for x, y, s in ((38, 45, 9), (14, 47, 10), (30, 53, 11)):
        p.tube(x - s, y - 20, 2 * s, 20, 'sand'); p.line(x - s, y - 12, x + s - 1, y - 12, R['brown'][3]); p.cone(x, y - 34, y - 18, s + 4, 'brown'); p.ball(x, y - 34, 1.5, 2, 'red', lo=.6); p.rect(x - 2, y - 8, 4, 8, 'brown', .2)
        for i in range(-s, s, 4): p.line(x, y - 33, x + i, y - 19, R['brown'][1])
    p.cone(50, 45, 54, 6, 'gold')
    return p

def FusionCore():
    p = new(); base(p, 6, 55, 36, 6, 11, 'grey'); p.ball(29, 31, 27, 17, 'grey', lo=.15); p.ball(29, 30, 19, 10, 'dark', lo=0, hi=.5)
    p.ring(29, 30, 17, 8.5, 'purple', 3, 0, 360, .9, .6); p.ring(29, 30, 15, 7, 'orange', 1.5, 0, 360, 1, .8); p.ball(29, 30, 6, 4, 'white', lo=.8)
    for i in range(8): a = math.radians(i * 45 + 22); x, y = 29 + 24 * math.cos(a), 31 + 14.5 * math.sin(a); p.rect(x - 2, y - 4, 5, 9, 'orange', .7, .3)
    p.tube(26, 2, 6, 14, 'teal')
    return p

def HagiaSofia():
    p = new(True); p.box(7, 54, 32, 16, 12, 'orange', 'stone', 'stone', front=(.85, .6), dark=(.4, .2)); p.windows(10, 42, 7, 2, 4, 6, 2, 3)
    p.box(13, 40, 22, 6, 6, 'orange', 'stone', 'stone', front=(.9, .7)); p.ball(26, 33, 15, 15, 'grey', True, .3, 1.05); p.ball(13, 41, 6, 6, 'grey', True, .3); p.ball(38, 39, 6, 6, 'grey', True, .3); p.line(26, 14, 26, 18, R['gold'][3]); p.dot(25, 14, R['gold'][4]); p.windows(15, 31, 6, 1, 4, 1, 1, 2)
    for x, b in ((2, 54), (43, 54), (13, 42), (52, 42)): p.tube(x, b - 34, 3, 34, 'white'); p.cone(x + 1.5, b - 42, b - 34, 2, 'grey'); p.rect(x - 1, b - 25, 5, 1, 'stone', .3)
    p.rect(20, 46, 6, 8, 'brown', .3)
    return p

def TajMahal():
    p = new(); p.water(12, 50, 36, 6); base(p, 1, 51, 50, 4, 8, 'white'); p.box(12, 47, 30, 17, 5, 'white', 'white', front=(1, .75), dark=(.45, .3))
    p.ball(28, 26, 10.5, 15, 'white', True, .25, 1.1); p.ball(28, 25, 11, 7, 'white', lo=.25, hi=1.1); p.cone(28, 6, 13, 2, 'gold'); p.rect(20, 29, 16, 2, 'white', .4, .2)
    for x in (16, 40): p.ball(x, 28, 4, 6, 'white', True, .2); p.line(x, 20, x, 22, R['gold'][2])
    p.rect(21, 32, 14, 15, 'white', .5, .3); p.ball(28, 39, 5, 6, 'ice', True, 0, .3); p.rect(23, 39, 10, 8, 'ice', .1); p.ball(28, 42, 2, 3, 'dark', True); p.rect(26, 42, 4, 5, 'dark', .3)
    for x in (14, 38): p.windows(x, 34, 1, 2, 1, 7, 3, 4, R['white'][0])
    for x in (2, 51): p.tube(x, 14, 4, 34, 'white'); p.ball(x + 2, 14, 3, 4, 'white', True, .3); p.rect(x - 1, 23, 6, 1, 'white', .1); p.rect(x - 1, 34, 6, 1, 'white', .1)
    return p

def MarcoPoloVoyage():
    p = new(); area = lambda pts: smooth(p, pts); p.ball(47, 10, 8, 8, 'gold', lo=.55, hi=1.)
    p.put(area([(-4, 44), (12, 35), (30, 39), (46, 31), (64, 36), (64, 62), (-4, 62)]), p.col('sand', .95 - p.x / 130 + .05 * p.noise)); p.put(area([(-4, 52), (14, 47), (34, 50), (64, 44), (64, 62), (-4, 62)]), p.col('sand', .8 - p.x / 150 + .06 * p.noise))
    def camel(dx, dy, k, c, lo, hi, rider):
        f = lambda pts: [(dx + x * k, dy + y * k) for x, y in pts]; r = lambda m, col, a=lo, b=hi, w=4: p.round(m, col, w * k, a, b, .08)
        for x, bend in ((-7.5, -1), (9, 1.4)): r(p.stroke(f([(x, 6), (x + bend, 13), (x - .6, 20)]), 1.9 * k), c, lo, hi * .6)
        r(area(f([(-13, 1), (-11, -5), (-7, -11), (-2, -6), (3, -6), (7, -11), (11, -4), (13, 2), (10, 7), (0, 8), (-10, 7)])), c)
        for x, bend in ((-10.5, 1), (6.5, -1.2)): r(p.stroke(f([(x, 5), (x + bend, 13), (x, 21)]), 2.3 * k), c); p.flat(p.ell(*f([(x - .6, 21)])[0], 1.7 * k, .9 * k), 'sand', .2)
        r(p.stroke(f([(-11, 1), (-17, 1), (-19, -6), (-18.5, -13)]), 3.4 * k), c); r(area(f([(-17, -16), (-21, -15.6), (-25.4, -12.8), (-24.4, -11), (-19, -11.4), (-16.6, -13)])), c, lo, hi, 2.5); p.flat(p.ell(*f([(-20, -14)])[0], .5 * k, .5 * k), 'grey', 0)
        r(area(f([(-5.6, -8), (0, -6.4), (5.6, -8), (6.4, 5), (0, 6), (-6, 5)])), 'red', .15, .9); [p.put(p.stroke(f([(-6, y), (0, y + 1), (6.2, y)]), .8 * k), (220, 176, 84)) for y in (-1, 3.2)]
        if rider:
            r(area(f([(-4, -5), (-4.4, -14), (-1, -17.4), (3, -16), (5, -8), (4.4, -4), (0, -3)])), 'blue', .1, .95); r(p.stroke(f([(2, -5), (-1, 0), (-.6, 5)]), 3 * k), 'blue', .05, .8); r(p.stroke(f([(-2.4, -13), (-6, -9), (-9, -9.4)]), 1.9 * k), 'blue', .2, 1.)
            p.ball(*f([(-.8, -19.6)])[0], 2.3 * k, 2.6 * k, 'skin', lo=.2); r(area(f([(-4, -21), (-3, -24.4), (1, -25), (3, -22.6), (2, -20.6)])), 'red', .3, 1.); p.put(p.stroke(f([(-9, -9.4), (-18, -11.6)]), .5 * k, False), (72, 48, 28)); r(p.ell(*f([(9, -1)])[0], 3.4 * k, 4 * k), 'gold', .1, .8)
    camel(49, 36, .5, 'sand', .1, .85, False); p.shade(p.ell(28, 53, 18, 2) * (p.a > .5), .3); camel(28, 32, 1., 'brown', .15, 1., True); p.trim()
    return p

def junk(p, x, y, s, c='red'):
    p.poly([(x - 22 * s, y - 8 * s), (x + 24 * s, y - 11 * s), (x + 19 * s, y + 4 * s), (x - 16 * s, y + 4 * s)], 'brown', .85, .35)
    p.box(int(x + 11 * s), int(y - 8 * s), int(11 * s), int(6 * s), 2, 'brown', c)
    for mx, h, w in ((-11, 26, 9), (3, 38, 12), (17, 24, 7)):
        X = int(x + mx * s); p.line(X, y - 8 * s, X, y - h * s - 8 * s, R['brown'][1])
        for i in range(5):
            t = y - (h + 5) * s + i * h * s / 5; p.poly([(X - w * s * (.7 + .06 * i), t + 2 * s), (X + w * s * .8, t), (X + w * s * .85, t + h * s / 5 - 1), (X - w * s * (.76 + .06 * i), t + h * s / 5 + 1 * s)], c, .9, .4)

def ZhengHeVoyage():
    p = new(); p.water(0, 44, 60, 12, 'teal'); junk(p, 48, 41, .4, 'orange'); junk(p, 26, 48, .95)
    for i in range(4, 48, 5): p.dot(i, 50, W); p.dot(i + 1, 50, W)
    return p

def LeonardosWorkshop():
    p = new(); p.rect(0, 44, 60, 12, 'brown', .6, .3); 
    for x in range(0, 60, 9): p.line(x, 44, x - 5, 55, R['brown'][1])
    p.poly([(29, 21), (58, 4), (52, 18), (43, 27)], 'sand', .95, .6); p.poly([(27, 21), (0, 4), (5, 18), (14, 27)], 'sand', 1, .7)
    for a, b in (((29, 21), (57, 4)), ((30, 22), (52, 17)), ((30, 23), (43, 26)), ((27, 21), (1, 4)), ((26, 22), (6, 17)), ((26, 23), (14, 26))): p.line(*a, *b, R['brown'][2])
    p.rect(26, 15, 4, 18, 'brown', .8, .4); p.line(28, 0, 28, 15, R['brown'][3])
    p.box(6, 53, 24, 3, 8, 'brown'); [p.line(x, 53, x, 55, K) for x in (7, 28)]; p.ring(16, 42, 6, 6, 'gold', 2); [p.line(16, 42, 16 + 6 * math.cos(a), 42 + 6 * math.sin(a), R['gold'][1]) for a in (0, 1.05, 2.1, 3.14, 4.2, 5.2)]
    p.poly([(40, 32), (55, 32), (57, 48), (38, 48)], 'sand', 1, .8); p.line(40, 54, 44, 29, R['brown'][2]); p.line(55, 54, 51, 29, R['brown'][2]); p.ring(47.5, 40, 6, 6, 'brown', .5, t0=.5); p.line(47, 35, 47, 45, R['brown'][1]); p.line(43, 38, 52, 38, R['brown'][1])
    return p

def SunTzusWarAcademy():
    p = new(True); base(p, 3, 54, 40, 4, 12, 'stone'); p.box(9, 50, 28, 12, 9, 'red', front=(.7, .5)); p.windows(12, 41, 4, 1, 7, 1, 4, 9, 'sand')
    def roof(y, l, r, h): p.poly([(l, y), (l + 7, y - h), (r - 7, y - h), (r, y)], 'teal', .75, .3); p.line(l - 1, y, r, y, R['gold'][3]); p.dot(l - 2, y - 1, R['gold'][3]); p.dot(r + 1, y - 1, R['gold'][3]); p.dot(l - 3, y - 2, R['gold'][3]); p.dot(r + 2, y - 2, R['gold'][3])
    roof(38, 4, 50, 7); p.box(16, 31, 18, 7, 5, 'red', front=(.7, .5)); p.windows(18, 25, 4, 1, 4, 1, 2, 5, 'sand'); roof(24, 10, 44, 7); p.rect(24, 11, 5, 6, 'gold', .7, .3); roof(12, 18, 36, 5)
    for x, a in ((3, 1), (52, -1)): p.line(x, 24, x, 53, R['brown'][3]); p.poly([(x, 25), (x + 7 * a, 27), (x + 7 * a, 40), (x, 38)], 'red', .8, .4)
    return p

def Stonehenge():
    p = new(); p.poly([(0, 40), (60, 38), (60, 56), (0, 56)], 'lawn', .9, .2)
    def trilith(x, y, w, h, t): p.rect(x, y - h, 5 * w // 14, h, 'stone', t + .15, t - .15); p.rect(x + w - 5 * w // 14, y - h, 5 * w // 14, h, 'stone', t + .1, t - .25); p.box(x - 1, y - h, w + 2, max(3, h // 5), 3, 'stone', front=(t + .3, t), top=(1, .8), dark=(.2, .1))
    trilith(12, 38, 13, 15, .55); trilith(34, 38, 13, 15, .5); trilith(22, 43, 16, 24, .65); trilith(2, 49, 16, 21, .75); trilith(41, 50, 16, 21, .6)
    p.box(24, 53, 14, 4, 4, 'stone'); p.poly([(8, 53), (18, 51), (20, 54), (10, 55)], 'stone', .8, .4)
    return p

def Oracle():   # Scifilization's Angkor Wat
    p = new(); p.water(0, 48, 60, 8, 'teal'); p.box(1, 49, 46, 6, 10, 'sand', front=(.7, .45)); p.box(8, 43, 34, 7, 8, 'sand', front=(.75, .5)); p.windows(10, 38, 11, 1, 3, 1, 1, 4, K)
    def tower(x, y, w, h):
        for i in range(h): f = 1 - (i / h) ** 2.2; r = max(1, w * f - (i % 4 == 0)); [p.tone(x + k, y - i, .85 - .55 * (k + r) / (2 * r) - .15 * (i % 4 == 0), 'sand') for k in range(-round(r), round(r) + 1)]
        p.dot(x, y - h, R['gold'][3])
    tower(47, 33, 5, 18); tower(17, 34, 5, 19); tower(40, 37, 5, 21); tower(9, 38, 5, 22); tower(27, 36, 8, 33); p.poly([(21, 49), (24, 38), (31, 38), (34, 49)], 'sand', 1, .7); [p.line(22, y, 33, y, R['sand'][1]) for y in range(40, 49, 2)]
    for x in (3, 54): p.line(x, 38, x, 50, R['brown'][2]); p.ball(x, 37, 4, 3, 'green', lo=.3)
    return p

def Pyramids():
    p = new(); p.rect(0, 46, 60, 10, 'sand', .9, .55, 'y'); p.poly([(37, 48), (50, 22), (54, 48)], 'gold', .85, .7); p.poly([(50, 22), (60, 44), (60, 48), (54, 48)], 'brown', .6, .3); p.poly([(1, 51), (27, 5), (34, 51)], 'gold', 1, .7); p.poly([(27, 5), (52, 46), (34, 51)], 'brown', .7, .35)
    face = p.poly([(1, 51), (27, 5), (34, 51)]); [p.shade(face * (np.abs(p.y - y) < .3), .35, (110, 70, 20)) for y in range(9, 51, 3)]; [p.shade(face * (np.abs(p.x - x) < .25) * (p.y > y) * (p.y < y + 3), .3, (110, 70, 20)) for y in range(9, 48, 3) for x in range(4 + y % 4, 34, 5)]
    p.rect(27, 46, 4, 5, K); p.line(47, 47, 47, 53, R['brown'][1]); [p.line(47, 47, 47 + a, 47 + b, R['green'][3]) for a, b in ((4, 1), (-4, 1), (3, -2), (-3, -2), (0, -3))]
    return p

def GreatWall():
    p = new(); p.rect(0, 0, 60, 40, 'ice', .35, 1, 'y'); p.put(smooth(p, [(-4, 30), (10, 15), (24, 21), (40, 9), (54, 13), (66, 24), (66, 60), (-4, 60)]), p.col('ice', .3 + .1 * p.noise)); p.put(smooth(p, [(-4, 34), (14, 24), (30, 28), (46, 14), (66, 24), (66, 60), (-4, 60)]), p.col('green', .95 - (p.x + p.y * .6) / 110 + .06 * p.noise + .03 * p.grain))
    pts = [(58, 14), (45, 12), (36, 24), (22, 23), (16, 33), (34, 40), (30, 55)]
    for (a, b), (c, d) in zip(pts, pts[1:]):
        for i in range(40): 
            t = i / 39; x, y = a + (c - a) * t, b + (d - b) * t; s = 2 + y / 8; p.rect(x - s / 2, y - s, s, s + 2, 'stone', .75, .3); p.rect(x - s / 2, y - s, s, 1, 'stone', 1)
            if i % 5 == 0: p.rect(x - s / 2, y - s - 1, max(1, s / 3), 1, 'stone', .9)
    for x, y, s in ((45, 14, 7), (21, 25, 9), (32, 44, 14)): p.box(x - s // 2, y + s // 2, s, s, s // 3, 'stone', front=(.95, .7)); p.rect(x - 1, y, max(2, s // 5), max(2, s // 4), K); [p.rect(k, y - s // 2 - 2, 2, 2, 'stone', .9) for k in range(x - s // 2, x + s // 2, 4)]
    p.trim()
    return p

def HumanGenomeProject():
    p = new(); base(p, 8, 55, 32, 6, 11, 'white')
    for i in range(96):
        y = 1 + i * .5; a = i * .13; x0, x1 = 28 + 14 * math.cos(a), 28 - 14 * math.cos(a)
        if i % 6 == 0: [p.dot(x, y, R['gold'][3] if x < 28 else R['green'][4]) for x in range(int(min(x0, x1)), int(max(x0, x1)))]
        for x, c in (((x1, 'blue'), (x0, 'red')) if math.sin(a) > 0 else ((x0, 'red'), (x1, 'blue'))): p.ball(x, y, 2.4, 1.5, c, lo=.4)
    return p

def KyotoAccord():
    p = new(); p.poly([(8, 34), (52, 34), (60, 50), (0, 50)], 'brown', .9, .5); p.rect(0, 50, 60, 5, 'brown', .4, .2); globe(p, 30, 16, 14); p.ring(30, 17, 20, 16, 'green', 1.5, 20, 160, .8)
    for a in range(20, 161, 14): x, y = 30 + 21 * math.cos(math.radians(a)), 17 + 17 * math.sin(math.radians(a)); p.ball(x, y, 2.5, 1.5, 'green', lo=.4)
    p.poly([(20, 37), (40, 37), (44, 48), (17, 48)], 'white', 1, .85); [p.line(22 - i, 39 + 2 * i, 38 + i, 39 + 2 * i, R['grey'][3]) for i in range(3)]; p.ball(39, 46, 2, 2, 'red', lo=.6); p.line(33, 47, 45, 38, R['blue'][1], 2)
    for x, c in ((5, 'red'), (11, 'blue'), (48, 'gold'), (54, 'green')): p.line(x, 24, x, 40, R['grey'][1]); p.rect(x + 1, 24, 5, 4, c, .7)
    return p

def NanobotFactory():
    p = new(True); p.box(3, 54, 32, 14, 13, 'grey', 'white', 'white', front=(.65, .45)); p.rect(6, 44, 26, 7, 'teal', .3); p.windows(7, 45, 7, 1, 4, 1, 2, 5, R['teal'][5])
    def bot(x, y, s): 
        for a in (-1, 1): [p.path([(x, y + k * s * .4), (x + a * s * 1.7, y + k * s * .5 - s * .5), (x + a * s * 2.2, y + k * s * .7 + s * .9)], R['grey'][1]) for k in (-1, 0, 1)]
        p.ball(x, y, s, s, 'grey', lo=.1); p.ball(x - s * .2, y - s * .1, s * .4, s * .4, 'red', lo=.6)
    bot(26, 19, 9); bot(8, 8, 3); bot(50, 11, 3.5); bot(47, 31, 3); bot(8, 27, 3)
    return p

def SouthPoleExpedition():
    p = new(); p.rect(0, 0, 60, 30, 'blue', .9, .7, 'y'); p.poly([(0, 30), (12, 14), (22, 26), (36, 10), (52, 26), (60, 20), (60, 36), (0, 36)], 'ice', .9, .3); p.poly([(0, 33), (60, 30), (60, 56), (0, 56)], 'white', 1, .75)
    p.box(5, 46, 20, 9, 8, 'red', 'white'); p.windows(7, 39, 4, 1, 5, 1, 2, 3, LIT); p.ball(39, 42, 8, 8, 'orange', True, .2); p.rect(37, 38, 4, 4, K); [p.line(x, 46, x, 48, K) for x in (7, 14, 22)]
    p.line(48, 20, 48, 48, R['red'][3]); [p.dot(48, y, W) for y in range(21, 48, 4)]; p.poly([(49, 20), (57, 22), (49, 26)], 'orange', .8); p.ball(48, 19, 2, 2, 'gold'); p.box(24, 54, 12, 4, 4, 'orange'); p.rect(23, 54, 14, 2, K); p.windows(26, 51, 2, 1, 5, 1, 3, 1)
    p.trim()
    return p

def Starlab():
    p = new(); stars(p); p.ball(6, 62, 34, 20, 'blue', lo=.3); p.ring(31, 25, 25, 13, 'white', 3, 180, 360, .5, .3); p.line(8, 25, 54, 25, R['grey'][3], 2); p.line(30, 13, 32, 37, R['grey'][3], 2); p.ball(31, 25, 7, 7, 'white', lo=.15); p.ball(29, 24, 2, 2, 'blue', lo=.6)
    p.ring(31, 25, 25, 13, 'white', 4, 0, 180, .95, .5)
    for a in range(12, 172, 12): p.dot(31 + 23.6 * math.cos(math.radians(a)), 25 + 11.8 * math.sin(math.radians(a)), R['blue'][3])
    p.rect(27, 2, 9, 8, 'blue', .6, .3); p.line(31, 10, 31, 18, R['grey'][4]); p.rect(27, 41, 9, 8, 'blue', .6, .3); p.line(31, 32, 31, 40, R['grey'][4])
    p.trim(True)
    return p

def TheInternet():
    p = new(); globe(p, 30, 28, 21); n = [(30, 5), (9, 16), (52, 14), (4, 37), (56, 38), (18, 50), (43, 51), (24, 24), (39, 30)]
    for i, a in enumerate(n):
        for b in n[i + 1:]:
            if (a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2 < 760: p.line(*a, *b, R['gold'][3])
    for x, y in n[:7]: p.box(x - 4, y + 3, 7, 6, 2, 'white'); p.rect(x - 3, y - 2, 5, 4, 'teal', .3, .7)
    for x, y in n[7:]: p.ball(x, y, 2, 2, 'gold', lo=.5)
    return p

def ThePortal():
    p = new(); base(p, 3, 55, 42, 5, 11, 'grey'); p.box(13, 50, 28, 3, 6, 'grey'); p.ball(29, 25, 23, 24, 'grey', lo=.15, hi=.95); p.ball(29, 25, 18, 19, 'purple', lo=0, hi=.5)
    for i in range(150): a = i * .22; r = i / 150; p.tone(29 + 17 * r * math.cos(a), 25 + 18 * r * math.sin(a), 1.1 - .6 * r, 'purple'); p.tone(29 + 17 * r * math.cos(a + 3.1), 25 + 18 * r * math.sin(a + 3.1), 1.1 - .5 * r, 'blue')
    p.ball(29, 25, 3, 3, 'white', lo=.9)
    for i in range(9): a = math.radians(i * 40 - 90); p.rect(29 + 20.5 * math.cos(a) - 1, 25 + 21.5 * math.sin(a) - 1, 3, 3, 'orange', .9, .6)
    return p

def TheReprocessor():
    p = new(); [p.ball(x, y, a, b, 'grey', lo=.12, hi=.75) for x, y, a, b in ((47, 5, 11, 5), (36, 7, 10, 5), (24, 4, 9, 4), (12, 8, 7, 4), (38, 11, 6, 3), (51, 9, 8, 4))]; p.poly([(0, 56), (15, 41), (59, 41), (47, 56)], 'brown', .5, .2)
    p.box(3, 53, 36, 14, 14, 'grey', 'dark', front=(.35, .15), dark=(.1, 0), top=(.45, .3)); 
    for x, t in ((6, 12), (18, 8), (30, 14)): p.poly([(x, 40), (x + 2, t), (x + 7, t), (x + 9, 40)], 'grey', .55, .05); p.rect(x + 2, t, 5, 2, 'orange', .8)
    p.windows(6, 43, 8, 2, 4, 5, 2, 2, FIRE); p.ball(48, 38, 5, 5, 'dark', lo=.2); p.ball(47, 37, 2, 2, 'red', lo=.8)
    return p

def TheVessel():
    p = new(); stars(p, 20); p.ball(30, 28, 26, 14, 'red', lo=.05, hi=.75); p.ball(16, 24, 12, 11, 'red', lo=.1, hi=.85); p.ball(43, 25, 11, 9, 'purple', lo=.1, hi=.7)
    for a, b, c in ((12, 38, 7), (22, 41, 12), (33, 41, 9), (44, 38, 13)): p.path([(a, b), (a - 3, b + c // 2), (a + 1, b + c)], R['red'][3], 2)
    for x, y, r in ((14, 22, 4), (30, 25, 3), (43, 24, 4), (24, 33, 2), (38, 34, 2)): p.ball(x, y, r, r, 'gold', lo=.5); p.ball(x, y, r / 2.5, r / 1.5, 'dark')
    for x in range(8, 52, 6): p.line(x, 18 + abs(x - 30) // 6, x + 3, 12 + abs(x - 30) // 4, R['stone'][4])
    p.trim(True)
    return p

def InterstellarProbe():
    p = new(); stars(p); p.ball(24, 24, 18, 16, 'white', lo=.15); p.ball(22, 22, 13, 11, 'white', lo=.4, hi=.9); p.line(22, 22, 8, 10, R['grey'][4]); p.ball(8, 10, 2, 2, 'red', lo=.5); p.box(27, 42, 13, 10, 5, 'gold'); p.line(42, 34, 59, 26, R['grey'][4], 2); p.rect(53, 23, 6, 6, 'orange', .6); p.line(30, 43, 20, 54, R['grey'][3])
    p.trim(True)
    return p

ALL = {n: f for n, f in list(globals().items()) if callable(f) and n[0].isupper() and getattr(f, '__module__', '') == __name__ and n != 'ALL'}
