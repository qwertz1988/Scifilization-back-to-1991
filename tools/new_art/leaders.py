"""Portraits for the leaders that the 1991 game did not have, in its manner: head and shoulders from
the front, broad shading, few tones. Painted from nothing; no photograph is used. Each has the three
faces of the originals: neutral, smiling, angry."""
from soft import *

R.update(fair=ramp('4c2418 844838 b8705c d8947c ecb49c f8d0bc fce8dc'), tan=ramp('381c0c 6c4020 9c6838 c08c54 d8ac74 ecc898 f8e4c4'), bronze=ramp('2c1008 5c2c18 8c4c2c b06c44 cc8c60 e0ac84 f0ccac'), dark=ramp('140804 341810 54301c 74482c 946444 b4845c d4a880'),
         black=ramp('040408 0c0c10 18181c 28282c 3c3c44 54545c 74747c'), white=ramp('606068 8c8c94 b0b0b4 ccccd0 e0e0e0 f0f0f0 fcfcfc'), green=ramp('081c0c 103418 1c5028 306c3c 509058 7cb480 b0d8ac'), purple=ramp('180420 340c44 541c6c 783898 9c60b8 c090d4 e4c4ec'), orange=ramp('401000 7c2c04 b05010 d87820 f0a040 f8c878 fce8c0'), khaki=ramp('201c10 403824 645838 887c50 a89c70 c8bc94 e4dcbc'))
C = 70.

class Face(Soft):
    def __init__(self, mood='neutral'):
        super().__init__(139, 133); self.mood = mood; self.half = 23
    def shoulders(self, c, wide=60, top=94, lo=.1, hi=.8):
        m = self.poly([(C - wide - 4, 140), (C - wide, 118), (C - wide * .72, top + 10), (C - 22, top), (C - 10, top - 4), (C + 10, top - 4), (C + 22, top), (C + wide * .72, top + 10), (C + wide, 118), (C + wide + 4, 140)], True); self.cloth = m; self.round(m, c, 24, lo, hi * .92, .12)
        for x in (-34, -22, 26, 38): self.put(self.stroke([(C + x, top + 14), (C + x * 1.1, top + 26), (C + x * 1.05, 134)], .9) * m, self.tone(np.full_like(self.x, .12), c), .5)
        return self
    def head(self, skin, half=23, top=26, chin=90, jaw=.72, neck=13, ears=True, age=0):
        self.skin, self.half, self.top, self.chin = skin, half, top, chin; e = self.eye = top + (chin - top) * .47
        self.round(self.poly([(C - neck, 78), (C + neck, 78), (C + neck + 3, 98), (C, 106), (C - neck - 3, 98)]), skin, 9, .05, .55)
        if ears:
            for d in (-1, 1): self.round(self.ell(C + d * (half + 1.5), e + 4, 4.6, 8, d * 8), skin, 5, .1, .8); self.put(self.ell(C + d * (half + 2), e + 4, 1.8, 4.6), self.tone(np.full_like(self.x, .22), skin), .6)
        self.face = m = self.poly([(C, top), (C + half * .7, top + 3), (C + half, e - 14), (C + half, e + 4), (C + half * .92, e + 17), (C + half * jaw, chin - 8), (C + half * .3, chin), (C - half * .3, chin), (C - half * jaw, chin - 8), (C - half * .92, e + 17), (C - half, e + 4), (C - half, e - 14), (C - half * .7, top + 3)], True)
        self.round(m, skin, 20, .2, .84, .07); T = lambda t: self.tone(np.full_like(self.x, t), skin)
        self.put(m * np.clip((self.x - C) / half - .25, 0, 1), T(.12), .42)                                       # the far cheek in shade
        soft = lambda cx, cy, rx, ry: np.clip(1.25 - np.hypot((self.x - cx) / rx, (self.y - cy) / ry), 0, 1)
        for d in (-1, 1): self.put(m * soft(C + d * 9.5, e - 1, 8.4, 5.6), T(.2), .62); self.put(m * soft(C + d * 13, e + 13, 7, 6), T(.86 if d < 0 else .62), .5)
        self.put(m * soft(C - 5, top + 13, 13, 7), T(.98), .45); self.put(m * soft(C, chin - 5, 7, 4), T(.9), .4)
        self._features(T, soft, age); return self
    def _features(self, T, soft, age):
        e, mood = self.eye, self.mood; dark = self.tone(np.full_like(self.x, .03), self.skin)
        for d in (-1, 1):
            x = C + d * 9.6; open_ = {'neutral': 1.8, 'smile': 1.5, 'angry': 1.6}[mood]; w = self.ell(x, e, 5.2, open_ + .4)
            self.put(w, (222, 214, 200)); self.put(self.ell(x + .3, e, 2.3, 2.7) * w, self.iris if hasattr(self, 'iris') else (64, 36, 16)); self.put(self.ell(x + .3, e, 1.2, 1.5) * w, (8, 8, 8)); self.put(self.ell(x - .5, e - .7, .5, .5), (255, 255, 255), .8)
            self.put(self.stroke([(x - 5.8, e + .8), (x - 2, e - open_ - .3), (x + 3, e - open_ - .1), (x + 5.8, e + .7)], 1.5), dark, .9); self.put(self.stroke([(x - 5.4, e - 1.2), (x - 1, e - open_ - 2.4), (x + 5.4, e - 1.4)], 1.7), T(.5), .8); self.put(self.stroke([(x - 5.6, e - 2.6), (x - 1, e - open_ - 3.8), (x + 5.6, e - 2.8)], .8), T(.14), .6); self.put(self.stroke([(x - 4.6, e + 2.4), (x, e + open_ + 1.2), (x + 4.8, e + 2.2)], .8), T(.24), .7)
            self.put(self.stroke([(x - 5, e + 5.6), (x, e + 6.8), (x + 5, e + 5.4)], .9), T(.3), .35 + .3 * age)
        n = e + 15; self.put(self.stroke([(C - 1.4, e - 2), (C - 1.8, e + 6), (C - 2, n - 2)], 2.6), T(.97), .6); self.put(self.stroke([(C + 3, e), (C + 3.6, e + 7), (C + 5, n - 1)], 2.2), T(.24), .5)
        self.put(soft(C - .5, n - 1, 5.4, 4), T(.86), .7); self.put(self.stroke([(C - 6, n - 1), (C - 5, n + 2), (C - 1, n + 2.6), (C + 3, n + 2.4), (C + 6, n - 1)], 1.2), T(.12), .75)
        for d in (-1, 1): self.put(self.ell(C + d * 3.3, n + 1.6, 1.5, .9), dark, .85); self.put(self.stroke([(C + d * 7.6, n), (C + d * 10.5, n + 5), (C + d * 11.6, n + 10)], 1.), T(.26), (.22 if mood == 'neutral' else .8) + .2 * age)
        self.mouth = u = n + 10
        lip = self.tone(np.full_like(self.x, .42), 'red') * .5 + T(.36) * .5
        if mood == 'smile':
            self.put(self.poly([(C - 9.5, u - 2.6), (C, u - .4), (C + 9.5, u - 2.6), (C + 5, u + 3), (C, u + 4), (C - 5, u + 3)], True), dark); self.put(self.poly([(C - 8, u - 1.8), (C, u - .2), (C + 8, u - 1.8), (C + 5, u + 1.4), (C - 5, u + 1.4)]), (244, 240, 228)); self.put(self.stroke([(C - 7, u + 2.6), (C, u + 5), (C + 7, u + 2.6)], 1.6), lip)
        elif mood == 'angry':
            self.put(self.poly([(C - 8.5, u + 2.6), (C - 4, u - 1.8), (C + 4, u - 1.8), (C + 8.5, u + 2.6), (C + 4, u + 3), (C - 4, u + 3)]), dark); self.put(self.box(C - 5.6, u - .6, 11.2, 2.4), (232, 226, 208)); self.put(self.stroke([(C - 8, u + 3.6), (C, u + 3.8), (C + 8, u + 3.6)], 1.4), lip)
            for d in (-1, 1): self.put(self.stroke([(C + d * 2.2, e - 9), (C + d * 2.8, e - 4)], 1.1), T(.12), .7)
        else: self.put(self.stroke([(C - 8.4, u - .7), (C - 3, u - .1), (C, u + .4), (C + 3, u - .1), (C + 8.4, u - .7)], 1.3), dark, .9); self.put(self.stroke([(C - 5.6, u + 2.2), (C, u + 3), (C + 5.6, u + 2.2)], 2.2), lip, .75)
        self.put(self.stroke([(C - 5, u + 6), (C, u + 6.8), (C + 5, u + 6)], 1.), T(.3), .5)
        for i in range(int(age * 3)): self.put(self.stroke([(C - 13, self.top + 9 + i * 4.5), (C, self.top + 7.6 + i * 4.5), (C + 13, self.top + 9 + i * 4.5)], .8) * self.face, T(.32), .55)
    def brows(self, c='black', wide=2.4, t=.3):
        e = self.eye - 6.6; tilt = {'neutral': (.6, 0.), 'smile': (.8, -1.6), 'angry': (3.4, .2)}[self.mood]
        for d in (-1, 1): self.put(self.stroke([(C + d * 4, e + tilt[0]), (C + d * 9, e - 1.4 + tilt[1]), (C + d * 15.6, e + 1.2 + tilt[1])], wide), self.tone(t + .3 * self.noise, c), .95)
        return self
    def hairs(self, m, c, r=7, lo=.05, hi=.85, seed=2, down=True):
        self.round(m, c, r, lo, hi, .3); rng = np.random.default_rng(seed); lines = [(rng.uniform(20, 120), rng.uniform(4, 125), rng.uniform(6, 14)) for _ in range(150)]
        def strands(shift): return self._draw(lambda d: [d.line([((x + shift) * S, y * S), ((x + shift + (x - C) * .06) * S, (y + l) * S)], fill=255, width=2) for x, y, l in lines])
        s = strands(0); self.put(m * strands(1.1), self.tone(np.full_like(self.x, lo), c), .55)
        self.put(m * s, self.tone(np.full_like(self.x, hi), c), .4); return self
    def cap(self, c, up=6, low=-6, side=3, **k):
        """Hair close to the head, down to the line of the forehead."""
        h, t, e = self.half, self.top, self.eye
        m = self.poly([(C - h - side, e + low + 8), (C - h - side, e - 14), (C - h * .7, t - up), (C, t - up - 3), (C + h * .7, t - up), (C + h + side, e - 14), (C + h + side, e + low + 8), (C + h - 1, e + low), (C + h - 3, e - 12), (C + h * .5, t + 7), (C, t + 5), (C - h * .5, t + 7), (C - h + 3, e - 12), (C - h + 1, e + low)], True); return self.hairs(m, c, **k)
    def moustache(self, c, wide=11, drop=3, thick=3.4, curl=0, **k):
        u = self.mouth - 3.6; return self.hairs(np.maximum(*(self.stroke([(C + d * .6, u - .4), (C + d * wide * .5, u), (C + d * wide, u + drop), (C + d * (wide + abs(curl)), u + drop - curl * 1.6)], thick) for d in (-1, 1))), c, 3, **k)
    def beard(self, c, long=14, side=True, wide=1., gap=True, **k):
        h, e, u = self.half, self.eye, self.mouth; s = (h + 1) if side else h * .55; y0 = e + 4 if side else u + 4
        m = self.poly([(C - s, y0), (C - s * wide, u + 2), (C - s * .72 * wide, self.chin + long * .5), (C - 4 * wide, self.chin + long), (C + 4 * wide, self.chin + long), (C + s * .72 * wide, self.chin + long * .5), (C + s * wide, u + 2), (C + s, y0), (C + s * .78, y0 + 2), (C + s * .66, u - 5), (C + 6, u - 7), (C - 6, u - 7), (C - s * .66, u - 5), (C - s * .78, y0 + 2)], True)
        if gap: m = m * (1 - self.ell(C, u + .8, 9.6, 4.6 if self.mood != 'neutral' else 3.4))
        self.hairs(m, c, 7, **k); return self
    def collar(self, c, y=96, wide=16, deep=16):
        for d in (-1, 1): self.round(self.poly([(C, y + deep), (C + d * wide, y - 6), (C + d * (wide + 7), y + 2), (C + d * 7, y + deep + 6)]), c, 4, .2, .9)
        return self
    def trim(self, pts, wide, c, t0=.3, t1=1.): self.round(self.stroke(pts, wide), c, wide * .8, t0, t1, .02); return self
    def gem(self, x, y, r, c): self.ball(x, y, r + 1, r + 1, 'gold'); self.ball(x, y, r, r, c, .2); return self

def _long(s, c, bottom=112, wide=6, **k):
    h = s.half; s.hairs(np.maximum(*(s.poly([(C + d * (h - 4), 34), (C + d * (h + wide), 44), (C + d * (h + wide + 3), 76), (C + d * (h + wide), bottom), (C + d * (h - 4), bottom - 2), (C + d * (h - 1), 78), (C + d * (h - 1), 54)], True) for d in (-1, 1))), c, 6, **k); return s

def Attila(m):
    s = Face(m); s.shoulders('brown'); _long(s, 'black', 108); s.head('tan', 24, 28, 90, .8, 15, age=.6); s.hairs(s.poly([(20, 140), (24, 112), (48, 98), (70, 108), (92, 98), (116, 112), (120, 140), (92, 120), (70, 124), (48, 120)], True), 'khaki', 8, .1, .9)
    s.brows('black', 3); s.beard('black', 8, False); s.moustache('black', 11, 7); s.round(s.poly([(43, 46), (44, 30), (56, 16), (70, 11), (84, 16), (96, 30), (97, 46), (84, 40), (56, 40)], True), 'steel', 14, .05, .95); s.hairs(s.poly([(40, 49), (42, 38), (56, 34), (84, 34), (98, 38), (100, 49), (84, 44), (56, 44)], True), 'brown', 5, .1, .9); s.round(s.poly([(67, 14), (70, -1), (73, 14)]), 'gold', 3); return s
def Charlemagne(m):
    s = Face(m); s.iris = (52, 92, 140); s.shoulders('red'); _long(s, 'brown', 92, 5, lo=.3, hi=1.); s.head('fair', 24, 30, 91, .78, age=.6); s.brows('brown', 2.6, .55); s.beard('stone', 22, lo=.2, hi=1.); s.moustache('stone', 11, 5, lo=.3, hi=1.)
    s.trim([(44, 100), (58, 112), (70, 117), (82, 112), (96, 100)], 6, 'gold').gem(70, 117, 3.4, 'blue'); s.round(s.poly([(45, 40), (45, 20), (57, 26), (70, 14), (83, 26), (95, 20), (95, 40), (70, 37)]), 'gold', 6, .2, 1.); s.trim([(45, 39), (70, 36), (95, 39)], 4.6, 'gold')
    for x, y, c in ((54, 33, 'red'), (70, 29, 'blue'), (86, 33, 'red')): s.gem(x, y, 2.6, c)
    s.round(s.box(68.6, 3, 2.8, 12), 'gold', 2); s.round(s.box(64.6, 6, 10.8, 2.8), 'gold', 2); return s
def Cyrus(m):
    s = Face(m); s.shoulders("purple")
    _long(s, 'black', 96, 8); s.head('tan', 23, 30, 90, .75, age=.3); s.brows('black', 3); s.beard('black', 26, wide=1.05); s.moustache('black', 11, 4)
    for y in range(92, 114, 5):
        for x in range(56, 86, 5): s.put(s.ring(x + (y % 2) * 2.5, y, 2.4, 2.2, .8) * s.poly([(52, 90), (88, 90), (78, 116), (62, 116)]), (92, 92, 104), .55)
    s.trim([(38, 104), (52, 114), (60, 134)], 6, 'gold'); s.trim([(102, 104), (88, 114), (80, 134)], 6, 'gold'); s.round(s.poly([(45, 41), (42, 12), (56, 8), (70, 7), (84, 8), (98, 12), (95, 41), (70, 38)]), 'gold', 12, .15, .95)
    for x in range(48, 96, 7): s.put(s.stroke([(x, 13), (C + (x - C) * .93, 36)], 1.), (108, 68, 12), .7)
    return s
def Deng(m):
    s = Face(m); s.shoulders('steel', lo=.05, hi=.55); s.head('tan', 25, 25, 88, .86, 14, age=.8); s.cap('black', 3, -10, 1); s.brows('black', 2, .5); s.collar('steel', 97, 14, 12); s.put(s.stroke([(70, 110), (70, 134)], .9), (20, 24, 30))
    for y in (114, 126): s.ball(72.5, y, 1.8, 1.8, 'steel')
    for x in (42, 98): s.put(s.ring(x, 122, 10, 7, .9) * (s.y > 121) + s.box(x - 10, 120, 20, 1), (24, 28, 34), .8)
    return s
def Edenshaw(m):
    s = Face(m); s.shoulders('blue', lo=.05, hi=.5); s.head('bronze', 24, 28, 90, .82, 14, age=.6); s.cap('black', 4, -6, 2); s.brows('black', 2.6); s.moustache('black', 9, 2, 2.6)
    s.round(s.poly([(30, 108), (48, 97), (62, 134), (34, 134)], False), 'red', 7); s.round(s.poly([(110, 108), (92, 97), (78, 134), (106, 134)]), 'red', 7)
    for x in (46, 94):
        for y in (110, 118, 126): s.ball(x, y, 2., 2., 'white')
    s.round(s.poly([(40, 38), (46, 20), (58, 8), (82, 8), (94, 20), (100, 38), (70, 34)], True), 'khaki', 10, .2, 1.); s.put(s.stroke([(47, 24), (70, 20), (93, 24)], 2.6), (160, 28, 20)); s.put(s.ell(70, 28, 6, 4), (16, 16, 20)); s.put(s.ell(70, 28, 3, 2), (200, 40, 28))
    for y in (8, 3): s.round(s.box(62, y - 3, 16, 5), 'khaki', 4, .3, 1.)
    return s
def HaileSelassie(m):
    s = Face(m); s.shoulders('khaki'); s.head('dark', 21, 24, 90, .68, 12, age=.4); s.cap('black', 7, -8, 3); s.brows('black', 2.6); s.beard('black', 9, wide=.95); s.moustache('black', 9, 3, 2.6); s.collar('red', 96, 12, 8)
    for d in (-1, 1):
        s.round(s.poly([(C + d * 32, 104), (C + d * 58, 112), (C + d * 60, 120), (C + d * 34, 111)]), 'gold', 4)
        for k in range(5): s.put(s.stroke([(C + d * (40 + 5 * k), 114 + k), (C + d * (40 + 5 * k), 122 + k)], 1.5), (216, 160, 48))
    s.trim([(98, 104), (70, 124), (56, 136)], 7, 'green')
    for i, c in enumerate(('red', 'gold', 'blue', 'gold')): s.round(s.box(86 + 7 * i, 118, 5, 5), c, 2); s.ball(88.5 + 7 * i, 127, 3, 3, 'gold')
    return s
def Harun(m):
    s = Face(m); s.shoulders('blue'); s.head('tan', 23, 32, 90, .74, age=.3); s.brows('black', 3); s.beard('black', 20); s.moustache('black', 11, 4); s.trim([(44, 100), (62, 116), (66, 136)], 5, 'gold'); s.trim([(96, 100), (78, 116), (74, 136)], 5, 'gold')
    s.round(s.poly([(38, 40), (36, 22), (50, 8), (70, 4), (90, 8), (104, 22), (102, 40), (86, 34), (70, 36), (54, 34)], True), 'white', 12, .1, 1.)
    for a in ([(38, 34), (60, 20), (92, 9)], [(41, 40), (68, 26), (101, 18)], [(102, 34), (84, 24), (62, 12)]): s.put(s.stroke(a, 1.2), (128, 128, 140), .7)
    s.gem(70, 24, 4, 'red'); s.hairs(s.poly([(68, 20), (66, 4), (72, -4), (75, 6), (73, 20)], True), 'green', 3); return s
def Hiawatha(m):
    s = Face(m); s.shoulders('brown', lo=.3, hi=1.); s.head('bronze', 23, 24, 90, .76, 14, age=.3); s.cap('black', 2, -8, 1); s.brows('black', 2.6); s.trim([(50, 100), (60, 110), (70, 114), (80, 110), (90, 100)], 4, 'white')
    for x in range(26, 118, 5): s.put(s.stroke([(x, 124), (x + 1, 134)], 1.2), (92, 56, 24), .8)
    for i, x in enumerate((-16, -8, 0, 8, 16)): s.round(s.poly([(C + x * .8 - 2.4, 26), (C + x * 1.5 - 3.6, 4), (C + x * 1.7, -4), (C + x * 1.5 + 3.6, 4), (C + x * .8 + 2.4, 26)], True), 'white', 4, .3, 1.); s.put(s.poly([(C + x * 1.5 - 3.4, 4), (C + x * 1.7, -5), (C + x * 1.5 + 3.4, 4)]), (28, 24, 28))
    s.round(s.poly([(46, 38), (48, 24), (70, 19), (92, 24), (94, 38), (70, 33)]), 'red', 6, .3, .9)
    for x in range(51, 92, 8): s.put(s.poly([(x - 3, 30), (x, 25), (x + 3, 30), (x, 34)]), (240, 232, 208))
    for d in (-1, 1): s.ball(C + d * 26, 72, 3, 3, 'blue'); s.put(s.stroke([(C + d * 10, 66), (C + d * 20, 69)], 2.) * s.face, (176, 36, 24), .8)
    return s
def Jayavarman(m):
    s = Face(m); s.shoulders('bronze', 56); s.head('bronze', 25, 28, 90, .88, 15); s.brows('black', 2, .2); s.moustache('black', 7, .8, 1.4)
    s.trim([(42, 100), (54, 112), (70, 118), (86, 112), (98, 100)], 9, 'gold'); s.gem(70, 118, 4, 'red')
    for x in (52, 88): s.gem(x, 111, 2.4, 'green')
    s.round(s.poly([(43, 40), (44, 28), (56, 24), (84, 24), (96, 28), (97, 40), (70, 35)]), 'gold', 6, .2, 1.)
    for i in range(4): w = 19 - 4.6 * i; s.round(s.poly([(C - w, 26 - 7 * i), (C - w + 3, 18 - 7 * i), (C + w - 3, 18 - 7 * i), (C + w, 26 - 7 * i)], True), 'gold', 5, .15, 1.)
    for d in (-1, 1): s.round(s.ell(C + d * 27, 74, 4, 11), 'gold', 4); s.gem(C + d * 17, 32, 2, 'green')
    s.gem(70, 31, 3, 'red'); return s
def Trotsky(m):
    s = Face(m); s.shoulders('coal'); s.round(s.poly([(56, 96), (84, 96), (76, 134), (64, 134)]), 'white', 6, .3, 1.); s.round(s.poly([(66, 104), (74, 104), (76, 134), (64, 134)]), 'red', 4, .1, .6); s.head('fair', 22, 25, 88, .62, 12, age=.3); s.collar('coal', 100, 18, 24)
    s.hairs(s.poly([(46, 58), (42, 40), (44, 22), (56, 10), (72, 7), (88, 12), (98, 26), (97, 44), (93, 58), (92, 42), (84, 31), (70, 33), (56, 30), (49, 42)], True), 'black', 8, hi=1.); s.brows('black', 2.4); s.moustache('black', 9, 2, 3); s.beard('black', 12, False)
    for d in (-1, 1): s.put(s.ring(C + d * 9.6, s.eye, 7.4, 6.8, 1.), (24, 24, 28))
    s.put(s.stroke([(67.6, s.eye - 1), (72.4, s.eye - 1)], 1.), (24, 24, 28)); return s
def MansaMusa(m):
    s = Face(m); s.shoulders('white', lo=.2); s.head('dark', 24, 30, 90, .82, 14); s.brows('black', 2.8); s.beard('black', 10); s.moustache('black', 10, 3, 2.6); s.trim([(40, 102), (54, 116), (70, 122), (86, 116), (100, 102)], 8, 'gold'); s.gem(70, 122, 4.4, 'red')
    s.round(s.poly([(45, 41), (42, 14), (54, 24), (60, 8), (70, 22), (80, 8), (86, 24), (98, 14), (95, 41), (70, 37)]), 'gold', 6, .2, 1.)
    for x, y in ((42, 13), (60, 7), (80, 7), (98, 13)): s.ball(x, y, 3, 3, 'gold')
    for x, c in ((54, 'red'), (70, 'green'), (86, 'red')): s.gem(x, 32, 2.6, c)
    for d in (-1, 1): s.put(s.ring(C + d * 27, 74, 4, 5.4, 1.6), (236, 184, 64))
    return s
def Pachacuti(m):
    s = Face(m); s.shoulders('red')
    for i in range(9):
        for j in range(3): s.round(s.box(24 + 10.4 * i, 107 + 10 * j, 9, 8.6) * s.cloth, ('gold', 'black', 'white')[(i + j * 2) % 3], 3, .3, .9)
    s.head('bronze', 24, 28, 90, .82, 14); s.brows('black', 2.6); s.cap('black', 1, 2, 3); s.round(s.poly([(44, 40), (46, 28), (70, 23), (94, 28), (96, 40), (70, 35)]), 'red', 5, .3, .9); s.round(s.poly([(58, 32), (56, 12), (70, 7), (84, 12), (82, 32)]), 'gold', 8, .2, 1.); s.gem(70, 20, 4, 'green')
    for x in range(59, 83, 3): s.put(s.stroke([(x, 34), (x, 43)], 1.8), (196, 40, 24))
    for d in (-1, 1): s.ball(C + d * 28, 72, 6.6, 6.6, 'gold'); s.hairs(s.poly([(C + d * 4, 10), (C + d * 5, -4), (C + d * 10, -4), (C + d * 9, 11)]), 'white', 3)
    return s
def Peter(m):
    s = Face(m); s.iris = (52, 84, 120); s.shoulders('green'); _long(s, 'brown', 96, 7, hi=.8); s.head('fair', 23, 27, 88, .8, 13); s.hairs(s.poly([(42, 60), (40, 34), (52, 18), (70, 14), (88, 18), (100, 34), (98, 60), (93, 44), (82, 37), (70, 31), (58, 37), (47, 44)], True), 'brown', 8, hi=.8); s.brows('brown', 2.6, .2); s.moustache('brown', 9, 1, 2.6, 1.4)
    s.collar('red', 97, 15, 12); s.round(s.poly([(62, 98), (78, 98), (80, 118), (70, 124), (60, 118)], True), 'white', 5, .3, 1.); s.trim([(102, 104), (78, 126), (70, 136)], 8, 'blue')
    for y in (112, 122, 131): s.ball(50, y, 2.3, 2.3, 'gold')
    for k in range(8): s.put(s.stroke([(40, 122), (40 + 8 * math.cos(k * math.pi / 4), 122 + 8 * math.sin(k * math.pi / 4))], 1.6, False), (228, 220, 196))
    s.gem(40, 122, 3, 'blue'); return s
def Sepe(m):
    s = Face(m); s.shoulders('white', 56, lo=.25); _long(s, 'black', 104); s.head('bronze', 23, 26, 90, .78, 14); s.cap('black', 4, -4, 2); s.brows('black', 2.6); s.trim([(47, 38), (70, 33), (93, 38)], 5, 'red', .3, .9); s.round(s.poly([(92, 36), (103, 44), (106, 58), (100, 50), (96, 60), (92, 42)]), 'red', 3)
    s.round(s.poly([(56, 98), (84, 98), (70, 122)], False), 'bronze', 7, .15, .7); s.round(s.poly([(96, 98), (120, 110), (126, 140), (100, 140), (84, 126)], True), 'red', 10); s.round(s.box(68.8, 110, 2.6, 13), 'gold', 2); s.round(s.box(65.4, 113, 9.4, 2.6), 'gold', 2); return s
def SittingBull(m):
    s = Face(m); s.shoulders('khaki', lo=.25, hi=1.); s.head('bronze', 25, 25, 90, .88, 15, age=1.); s.cap('black', 3, 0, 2); s.put(s.stroke([(70, 19), (70, 30)], 1.2), s.tone(np.full_like(s.x, .5), 'bronze')); s.brows('black', 2.2, .4)
    for d in (-1, 1):
        s.hairs(s.poly([(C + d * 23, 60), (C + d * 31, 66), (C + d * 32, 122), (C + d * 24, 124), (C + d * 23, 90)], True), 'black', 5)
        for y in (84, 90, 112, 118): s.round(s.box(C + d * 28 - 4.6, y, 9.2, 4), 'red', 3, .3, .9)
    s.round(s.poly([(66, 22), (69, -4), (76, -5), (77, 6), (73, 22)], True), 'white', 5, .3, 1.); s.put(s.poly([(69, 1), (70, -5), (77, -5), (77, 4)]), (32, 24, 24))
    for i in range(6): s.round(s.box(56, 104 + 5 * i, 28, 3.6), 'white', 3, .4, 1.)
    s.put(s.box(69, 103, 2, 31), (120, 72, 36)); return s
def Suleiman(m):
    s = Face(m); s.shoulders('green'); s.head('tan', 21, 34, 91, .62, 12, age=.3); s.brows('black', 2.2); s.beard('brown', 8, lo=.05, hi=.5, wide=.95); s.moustache('brown', 12, 3, 2.6, lo=.05, hi=.5); s.round(s.poly([(30, 110), (50, 96), (66, 136), (34, 136)]), 'brown', 9, .1, .7); s.round(s.poly([(110, 110), (90, 96), (74, 136), (106, 136)]), 'brown', 9, .1, .7)
    s.round(s.poly([(40, 44), (28, 28), (34, 8), (54, -4), (70, -6), (86, -4), (106, 8), (112, 28), (100, 44), (84, 40), (56, 40)], True), 'white', 20, .05, 1.)
    for x in (-32, -20, -8, 8, 20, 32): s.put(s.stroke([(C + x * .62, 41), (C + x * 1.08, 20), (C + x * .7, -4)], 1.), (136, 136, 148), .6)
    s.round(s.poly([(62, 8), (60, -6), (80, -6), (78, 8)]), 'red', 5); s.gem(70, 34, 3.6, 'red'); s.hairs(s.poly([(68, 30), (64, 10), (72, 2), (76, 12), (72, 30)], True), 'coal', 3); return s
def TeRauparaha(m):
    s = Face(m); s.shoulders('brown', lo=.2, hi=.95); s.head('bronze', 24, 26, 90, .8, 14, age=.4); s.cap('black', 6, -6, 3); s.brows('black', 2.4); ink = (24, 40, 52)
    for d in (-1, 1):
        for a in ([(4, 30), (9, 36), (18, 38)], [(3, 34), (8, 40), (18, 43)], [(13, 66), (19, 70), (17, 78), (11, 76), (13, 71)], [(8, 70), (12, 80), (7, 86)], [(16, 60), (21, 64), (21, 74)], [(3, 84), (8, 88), (12, 85)]): s.put(s.stroke([(C + d * x, y) for x, y in a], 1.1) * s.face, ink, .8)
        s.round(s.ell(C + d * 26, 76, 2.4, 7), 'green', 3, .3, 1.)
    s.round(s.poly([(82, 20), (92, -4), (99, -4), (92, 24)], True), 'white', 4, .3, 1.); s.put(s.poly([(89, 3), (92, -5), (100, -5), (97, 6)]), (28, 24, 28))
    for i in range(24): x = 14 + i * 4.8; s.put(s.stroke([(x, 108 + abs(x - C) * .16), (x + 1.5, 126)], 1.) * s.cloth, (232, 220, 188), .6)
    s.round(s.poly([(66, 106), (74, 106), (77, 116), (70, 124), (63, 116)], True), 'green', 4, .3, 1.); return s
def Tokugawa(m):
    s = Face(m); s.shoulders('coal', 64, lo=.1, hi=.6); s.head('tan', 26, 27, 91, .92, 15, age=.5); s.brows('black', 2.4, .4); s.moustache('black', 9, 2.4, 1.6); s.beard('black', 5, False); s.collar('white', 98, 13, 14); s.collar('coal', 100, 17, 22)
    for x in (32, 108):
        s.put(s.ring(x, 118, 8, 8, 1.2), (220, 196, 128))
        for k in range(3): s.put(s.ell(x + 3.4 * math.sin(k * 2.094), 118 - 3.4 * math.cos(k * 2.094), 2.6, 2.6), (220, 196, 128))
    s.cap('black', -1, -6, 1); s.round(s.poly([(48, 34), (52, 16), (58, 4), (82, 4), (88, 16), (92, 34), (70, 29)], True), 'black', 10, .15, 1.); s.trim([(49, 33), (70, 28), (91, 33)], 2, 'black', .4, 1.)
    for d in (-1, 1): s.put(s.stroke([(C + d * 23, 34), (C + d * 22, 60), (C + d * 14, 86), (C, 95)], 1.1), (236, 232, 220))
    return s

ALL = dict(atilla=Attila, charlemagne=Charlemagne, cyrus_the_great=Cyrus, deng_xiaoping=Deng, edenshaw=Edenshaw, haile_selassie=HaileSelassie, harun_al__rashid=Harun, hiawatha=Hiawatha, jayavarman_vii=Jayavarman, leon_trotsky=Trotsky, mansa_musa=MansaMusa,
           pachacuti=Pachacuti, peter_the_great=Peter, sepe_tiaraju=Sepe, sitting_bull=SittingBull, suleiman=Suleiman, te_rauparaha=TeRauparaha, tokugawa=Tokugawa)
MOODS = 'neutral', 'smile', 'angry'
if __name__ == '__main__':
    import sys
    from PIL import ImageDraw
    from concurrent.futures import ProcessPoolExecutor
def one(a): return ALL[a[0]](a[1]).picture(60)
if __name__ == '__main__':
    todo = [(n, m) for n in ALL for m in (MOODS if sys.argv[2] == 'all' else [MOODS[int(sys.argv[2])]])]; cols = 9 if sys.argv[2] == 'all' else 6
    with ProcessPoolExecutor(4) as pool: done = list(pool.map(one, todo))
    o = Image.new('RGB', (cols * 143, -(-len(todo) // cols) * 136), (196, 160, 84))
    for i, im in enumerate(done): o.paste(im, (i % cols * 143, i // cols * 136 + 2), im)
    k = 1 if len(todo) > 20 else 2; o.resize((o.width * k, o.height * k), 0).save(sys.argv[1])
