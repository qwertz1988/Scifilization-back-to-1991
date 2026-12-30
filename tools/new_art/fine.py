"""The brush for buildings, wonders and landscapes. The originals keep hard edges and windows there,
but paint walls, roofs and domes in many close tones with a fine grain. Same calls as paint.py, so
one unit is one pixel of the finished picture; underneath it paints four times as large (soft.py)."""
import math
import numpy as np
from PIL import Image, ImageFilter
from soft import Soft, S

def rgb(h): return tuple(int(h[i:i+2], 16) for i in (0, 2, 4))
def ramp(s): return [rgb(h) for h in s.split()]
# As many steps as in paint.py, in the more faded tones of the originals.
R = dict(
    grey=ramp('1c1c20 40424a 62646c 868890 aaacb0 ccccce ecece8'),
    white=ramp('748494 98a8b4 bccad2 d8e2e6 ecf0ee fafaf4'),
    stone=ramp('3c3028 64544a 88766a a8988a c4b4a6 dcd0c2 f0e8dc'),
    sand=ramp('583c1c 86683a ac8c5a ccb07c e2cc9e f4e8c8'),
    red=ramp('300800 5c1408 861e0c ac3414 c8542c e08860'),
    orange=ramp('501c04 803408 ac4c14 cc6c28 e0944c f0c08c'),
    gold=ramp('583808 8c6014 ba8a28 dcb044 f0d078 fcf0c0'),
    brown=ramp('241408 442c14 684624 8c6438 ac8658 ccb088'),
    green=ramp('14300c 28481c 40682c 5c8848 80a468 a8c490'),
    lawn=ramp('34603a 447448 5c8c58 7ca470'),
    teal=ramp('083438 185858 307c7c 58a09c 88c0b8 bce0d8'),
    blue=ramp('0c2050 1c4080 2c68ac 4c90cc 80b4e0 b8dcf0'),
    ice=ramp('6088a4 88acc4 a8c8d8 c8e0ea e2eff4 fafcfa'),
    purple=ramp('281c40 483464 6c5088 9074ac b49ccc d8c8e4'),
    skin=ramp('6c4028 9c6c48 c49870 dcb898 f0d8c0'),
    night=ramp('080a18 10142c 1c2444 2c3860'),
    dark=ramp('0c0c14 1c1c26 2c2e3a 424654 5c6070'),
)
K, W = (16, 14, 16), (252, 252, 248)
GLASS, LIT, FIRE = rgb('2c4858'), rgb('f8dc7c'), rgb('ec8838')

class Fine(Soft):
    def __init__(self, w, h):
        super().__init__(w, h); self.ground = np.zeros_like(self.x)
        self.grain = np.random.default_rng(3).normal(0, 1, (h, w)).repeat(S, 0).repeat(S, 1)   # one grain is one pixel

    def col(self, c, t):
        """Colours for the field of positions t; c is a ramp, its name or one plain colour."""
        if isinstance(c, str): c = R[c]
        if isinstance(c, tuple): return np.broadcast_to(np.array(c, float), t.shape + (3,))
        return self.tone(t, np.array(c, float))
    def at(self, x, y, w, h): return (slice(max(0, round(y * S)), max(0, round((y + h) * S))), slice(max(0, round(x * S)), max(0, round((x + w) * S))))
    def shade(self, m, by, rgb=(20, 18, 30)):
        """Darkens (or tints) what is already painted there."""
        k = (m * by * (self.a > .5))[..., None]; self.c = self.c * (1 - k) + np.array(rgb, float) * k

    def dot(self, x, y, c):
        s = self.at(math.floor(x), math.floor(y), 1, 1); self.c[s] = c; self.a[s] = 1
    def tone(self, *a):   # tone(t, colours) as in Soft, tone(x, y, t, colours) as in Paint
        if len(a) == 2: return Soft.tone(self, a[0], np.array(R[a[1]], float) if isinstance(a[1], str) else a[1])
        x, y, t, c = a; c = R[c] if isinstance(c, str) else c; self.dot(x, y, c if isinstance(c, tuple) else Soft.tone(self, np.array([[t]], float), np.array(c, float))[0, 0])
    def poly(self, pts, c=None, t0=.6, t1=None, along='x', grain=.018):
        m = Soft.poly(self, [(x - .06, y - .06) for x, y in pts])
        if c is None or isinstance(c, bool): return m
        t1 = t0 if t1 is None else t1; v, k = (self.x, 0) if along == 'x' else (self.y, 1); lo, hi = min(p[k] for p in pts), max(p[k] for p in pts)
        o, ko = (self.y, 1) if along == 'x' else (self.x, 0); a, b = min(p[ko] for p in pts), max(p[ko] for p in pts); u = (v - lo) / ((hi - lo) or 1); q = (o - a) / ((b - a) or 1)
        self.put(m, self.col(c, t0 + (t1 - t0) * u + .05 - .1 * q + .035 * self.noise + grain * self.grain))
        return m
    def rect(self, x, y, w, h, c, t0=.6, t1=None, along='x', grain=.018):
        if w <= 0 or h <= 0: return
        s = self.at(x, y, w, h); t1 = t0 if t1 is None else t1; u, q = (self.x[s] - x) / w, (self.y[s] - y) / h
        if along == 'y': u, q = q, u
        self.c[s] = self.col(c, t0 + (t1 - t0) * u + .05 - .1 * q + .035 * self.noise[s] + grain * self.grain[s]); self.a[s] = 1
    def line(self, x0, y0, x1, y1, c, wide=1):
        x0, y0, x1, y1 = (round(v) for v in (x0, y0, x1, y1))
        if x0 == x1 or y0 == y1:
            s = self.at(min(x0, x1), min(y0, y1), abs(x1 - x0) + (wide if x0 == x1 else 1), abs(y1 - y0) + (wide if y0 == y1 and x0 != x1 else 1)); self.c[s] = c; self.a[s] = 1; return
        steep = abs(y1 - y0) >= abs(x1 - x0); d = wide / 2; a, b = (d, .5) if steep else (.5, d); m = Soft.stroke(self, [(x0 + a, y0 + b), (x1 + a, y1 + b)], wide * .95, False); self.put(m, c)
        if wide > 1: self.put(Soft.stroke(self, [(x0 + a - .3 * d, y0 + b - .5 * d), (x1 + a - .3 * d, y1 + b - .5 * d)], wide * .3, False) * m, (252, 252, 248), .3)
    def path(self, pts, c, wide=1):
        for a, b in zip(pts, pts[1:]): self.line(*a, *b, c, wide)

    def ball(self, cx, cy, rx, ry, c, top=False, lo=0., hi=1., light=None):
        u, v = (self.x - cx) / rx, (self.y - cy) / ry; r2 = u * u + v * v; m = (r2 <= 1).astype(float)
        if top: m = m * (self.y < cy)
        n = np.sqrt(np.clip(1 - r2, 0, 1)); d = np.clip(-.45 * u - .6 * v + .66 * n, 0, 1); shine = np.clip(-.36 * u - .5 * v + .79 * n, 0, 1) ** 24
        self.put(m, self.col(c, lo + (hi - lo) * (.06 + .9 * d) + .16 * shine * (hi - lo) + .05 * np.clip(u + v - .9, 0, 1) + .03 * self.noise + .012 * self.grain))
    def ring(self, cx, cy, rx, ry, c, wide=1.5, a0=0, a1=360, t0=.6, t1=None):
        t1 = t0 if t1 is None else t1; wide = max(wide, .8); cx, cy = cx + .3, cy + .3; m = self.ell(cx, cy, rx, ry) * (1 - self.ell(cx, cy, max(.1, rx - wide), max(.1, ry - wide)))
        a = np.degrees(np.arctan2((self.y - cy) / ry, (self.x - cx) / rx)) % 360; m = m * ((a >= a0) & (a <= a1)) if a1 - a0 < 360 else m
        k = (np.hypot((self.x - cx) / rx, (self.y - cy) / ry) - 1) * max(rx, ry) / wide + .5; self.put(m, self.col(c, t0 + (t1 - t0) * (.5 - .5 * np.cos(np.radians(a) - math.pi / 4)) + .22 * k * np.sign(-np.sin(np.radians(a)) + .01)))
    def tube(self, x, y, w, h, c, lo=.15, hi=1.):
        s = self.at(x, y, w, h); u = (self.x[s] - x) / w; self.c[s] = self.col(c, lo + (hi - lo) * np.clip(1 - np.abs(u - .3) / .76, 0, 1) ** .9 + .07 * np.clip(u - .85, 0, 1) + .03 * self.noise[s] + .012 * self.grain[s]); self.a[s] = 1
    def pipe(self, x, y, w, h, c, lo=.15, hi=1.):
        s = self.at(x, y, w, h); u = (self.y[s] - y) / h; self.c[s] = self.col(c, lo + (hi - lo) * np.clip(1 - np.abs(u - .28) / .76, 0, 1) ** .9 + .03 * self.noise[s] + .012 * self.grain[s]); self.a[s] = 1
    def cone(self, cx, top, base, half, c, lo=.1, hi=.95):
        r = half * (self.y - top) / (base - top); m = ((self.y >= top) & (self.y < base) & (np.abs(self.x - cx) <= r)).astype(float); u = (self.x - cx + r) / np.maximum(2 * r, .01); self.put(m, self.col(c, lo + (hi - lo) * np.clip(1 - np.abs(u - .28) / .76, 0, 1) + .04 * self.noise + .015 * self.grain))

    def box(self, x, base, w, h, d, c, roof=None, side=None, front=(.75, .6), dark=(.38, .22), top=(.95, .8)):
        side, roof, t = side or c, roof or c, base - h
        self.shade(self.ground * Soft.poly(self, [(x + w, base), (x + w + d, base - d), (x + w + d + 5, base - d + 1), (x + w + 5, base + 1)]), .42)
        self.poly([(x, t), (x + d, t - d), (x + w + d, t - d), (x + w, t)], roof, *top)
        m = self.poly([(x + w, t), (x + w + d, t - d), (x + w + d, base - d), (x + w, base)], side, *dark); self.shade(m * np.clip((self.y + self.x - x - w - base + 5) / 5, 0, 1), .22)
        self.rect(x, t, w, h, c, *front); f = np.zeros_like(self.x); f[self.at(x, t, w, h)] = 1; self.shade(f * np.clip((self.y - base + 4) / 4, 0, 1), .16)
        if h > 5 and w > 6:   # light catches the edges, the eaves throw a thin shadow
            self.put(f * (self.y < t + .5), W, .55); self.put(f * (self.x > x + w - .5), W, .3); self.shade(f * ((self.y >= t + .5) & (self.y < t + 1.5)), .14)
            self.put(m * (self.y < t - (self.x - x - w) + .8), W, .28)

    def pane(self, x, y, w, h, c):
        s = self.at(x, y, w, h); q = np.clip((self.y[s] - y) / h, 0, 1); u = (self.x[s] - x) / w; c = np.array(c, float); k = (.82 + .4 * q + .12 * (u < .4))[..., None]; self.c[s] = np.clip(c * k, 0, 255); self.a[s] = 1
        if h > 1:   # sill and jamb
            for r, v in ((self.at(x, y + h, w, .5), .32), (self.at(x + w, y, .25, h), .22)): self.c[r] = self.c[r] * (1 - v) + 252 * v
    def windows(self, x, y, nx, ny, sx, sy, w=1, h=2, c=GLASS):
        for i in range(nx):
            for j in range(ny):
                if isinstance(c, tuple): self.pane(x + i * sx, y + j * sy, w, h, c)
                else: self.rect(x + i * sx, y + j * sy, w, h, c, .8, .6)
    def side_windows(self, x, y, nx, ny, sx, sy, h=2, c=GLASS):
        for i in range(nx):
            for j in range(ny): self.pane(x + 1 + i * sx, y - 1 - i * sx + j * sy, 1, h, tuple(.85 * v for v in c))

    def grass(self, w=36, d=13, base=None):
        b = self.h if base is None else base; self.ground = self.poly([(0, b), (d, b - d), (w + d, b - d), (w, b)], 'lawn', .3, .85, grain=.07)
    def water(self, x, y, w, h, c='blue'):
        s = self.at(x, y, w, h); q = (self.y[s] - y) / h; X, Y = self.x[s], self.y[s]; wave = np.sin(X * .55 + 2.2 * np.sin(Y * .9) + Y * 1.9) * np.sin(Y * 2.3 + X * .12)
        self.c[s] = self.col(c, .62 - .22 * q + .13 * wave + .03 * self.grain[s]); self.a[s] = 1; rng = np.random.default_rng(int(w * h))
        for _ in range(int(w * h / 26)):
            l = rng.uniform(2, 6); a, b = rng.uniform(x, x + w - l), rng.integers(y, y + h); r = self.at(a, b, l, .6); self.c[r] = self.c[r] * .45 + 252 * .55

    def patch(self, c, t0, t1, x=1, y=1, w=None, h=None, seed=1):
        """A patch of sky or night with a torn rim, like behind the original units."""
        w, h = w or self.w - 2, h or self.h - 2; rng = np.random.default_rng(seed); f = lambda n, k: np.interp(np.arange(n * S) / S, np.linspace(0, n, 12), rng.uniform(0, k, 12)); l, r, t, b = f(self.h, 5), f(self.h, 5), f(self.w, 3), f(self.w, 3)
        corner = 5 * np.abs((self.y - y - h / 2) / (h / 2)) ** 6; m = ((self.x > x + l[:, None] + corner) & (self.x < x + w - r[:, None] - corner) & (self.y > y + t[None]) & (self.y < y + h - b[None])).astype(float); self.put(m, self.col(c, t0 + (t1 - t0) * (self.y - y) / h + .04 * self.noise)); return m
    def trim(self, oval=False, seed=2):
        """Takes the corners off a scene, so that it sits on the page like the originals."""
        if oval: self.a *= self.ell(self.w / 2, self.h / 2, self.w / 2 - .5, self.h / 2 - .5); return
        keep = self.a.copy(); col = self.c.copy(); m = self.patch('ice', 1, 1, 0, 0, self.w, self.h, seed); self.c = col; self.a = keep * m
    def picture(self, colours=56): return Soft.picture(self, colours)

Paint = Fine
__all__ = ['math', 'np', 'R', 'K', 'W', 'GLASS', 'LIT', 'FIRE', 'Fine', 'Paint', 'rgb', 'ramp']
