"""Paints in the manner of the 1991 pictures: hard pixels, few colours, two tones mixed as a
chequered pattern, buildings seen from the front with one side running up to the right."""
import math
from PIL import Image

def rgb(h): return tuple(int(h[i:i+2], 16) for i in (0, 2, 4))
def ramp(s): return [rgb(h) for h in s.split()]

# Dark to light.
R = dict(
    grey=ramp('202020 484848 686868 8c8c8c b0b0b0 d0d0d0 f0f0f0'),
    white=ramp('8890a0 a8b0c0 c8d0dc dce4ec f0f4f8 fcfcfc'),
    stone=ramp('483c38 706058 8c7c74 a89890 c4b4a8 dcd0c4 ece4dc'),
    sand=ramp('5c3c14 8c6830 b08c50 ccac78 e0c898 f0e0bc'),
    red=ramp('400000 680000 900800 b82000 d04010 e86830'),
    orange=ramp('602000 903800 c05808 e07810 f09830 f8c070'),
    gold=ramp('6c4400 9c6c00 c89810 e8bc28 f8dc60 fcf4b0'),
    brown=ramp('281400 482808 6c4014 8c5c28 a87c48 c4a070'),
    green=ramp('103808 1c5010 306c20 488838 68a454 90c078'),
    lawn=ramp('387038 488448 5c9850 74a868'),
    teal=ramp('003840 005860 108088 30a0a4 68c4c0 a8e4e0'),
    blue=ramp('001858 003488 0058b8 2080e0 58a8f0 a0d4fc'),
    ice=ramp('5888a8 80a8c4 a4c8dc c4e0ec e0f0f8 fcfcfc'),
    purple=ramp('280840 481468 702c94 9850bc bc84d8 dcb8ec'),
    skin=ramp('6c3c24 a06840 c89068 e0b48c f0d0b0'),
    dark=ramp('080810 181820 282830 3c3c48 545460'),
)
K, W = (0, 0, 0), (252, 252, 252)
GLASS, LIT, FIRE = rgb('20404c'), rgb('fce468'), rgb('f88020')

class Paint:
    def __init__(self, w, h):
        self.w, self.h, self.p = w, h, {}

    def dot(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h: self.p[int(x), int(y)] = c

    def tone(self, x, y, t, colours):
        """Position t (0-1) on the ramp; between two tones they alternate."""
        if isinstance(colours, str): colours = R[colours]
        if isinstance(colours, tuple): return self.dot(x, y, colours)
        v = min(max(t, 0), 1) * (len(colours) - 1); i = int(v); f = v - i
        if f > .67 or f > .33 and (int(x) + int(y)) % 2: i += 1
        self.dot(x, y, colours[min(i, len(colours) - 1)])

    def poly(self, pts, c, t0=.6, t1=None, along='x'):
        """Filled; the tone runs from t0 to t1 along x or y."""
        t1 = t0 if t1 is None else t1
        xs, ys = [a for a, _ in pts], [b for _, b in pts]
        span = (max(xs) - min(xs) if along == 'x' else max(ys) - min(ys)) or 1
        for y in range(math.floor(min(ys)), math.ceil(max(ys))):
            hits = []
            for (x0, y0), (x1, y1) in zip(pts, pts[1:] + pts[:1]):
                if (y0 <= y + .5) != (y1 <= y + .5): hits.append(x0 + (y + .5 - y0) * (x1 - x0) / (y1 - y0))
            hits.sort()
            for a, b in zip(hits[::2], hits[1::2]):
                for x in range(math.ceil(a - .5), math.ceil(b - .5)):
                    u = (x - min(xs)) / span if along == 'x' else (y - min(ys)) / span
                    self.tone(x, y, t0 + (t1 - t0) * u, c)

    def rect(self, x, y, w, h, c, t0=.6, t1=None, along='x'):
        self.poly([(x, y), (x + w, y), (x + w, y + h), (x, y + h)], c, t0, t1, along)

    def line(self, x0, y0, x1, y1, c, wide=1):
        n = int(max(abs(x1 - x0), abs(y1 - y0))) or 1
        for i in range(n + 1):
            x, y = round(x0 + (x1 - x0) * i / n), round(y0 + (y1 - y0) * i / n)
            for a in range(wide):
                self.dot(x + (a if abs(y1 - y0) >= abs(x1 - x0) else 0), y + (a if abs(y1 - y0) < abs(x1 - x0) else 0), c)

    def path(self, pts, c, wide=1):
        for (a, b), (d, e) in zip(pts, pts[1:]): self.line(a, b, d, e, c, wide)

    def ball(self, cx, cy, rx, ry, c, top=False, lo=0., hi=1., light=(-.45, -.6, .66)):
        """Shaded ellipse; top keeps only the upper half: a dome."""
        for y in range(math.floor(cy - ry), math.ceil(cy + ry) + 1):
            for x in range(math.floor(cx - rx), math.ceil(cx + rx) + 1):
                u, v = (x + .5 - cx) / rx, (y + .5 - cy) / ry
                if u * u + v * v > 1 or top and y >= cy: continue
                n = math.sqrt(max(0, 1 - u * u - v * v))
                self.tone(x, y, lo + (hi - lo) * max(0, u * light[0] + v * light[1] + n * light[2]), c)

    def ring(self, cx, cy, rx, ry, c, wide=1.5, a0=0, a1=360, t0=.6, t1=None):
        t1 = t0 if t1 is None else t1
        n = int(8 * max(rx, ry))
        for i in range(n + 1):
            a = math.radians(a0 + (a1 - a0) * i / n)
            for k in range(max(1, round(wide * 2))):
                r = 1 - k * .5 / max(rx, ry)
                self.tone(math.floor(cx + rx * r * math.cos(a)), math.floor(cy + ry * r * math.sin(a)), t0 + (t1 - t0) * (.5 - .5 * math.cos(a - math.pi / 4)), c)

    def tube(self, x, y, w, h, c, lo=.15, hi=1.):
        """Upright cylinder, light from the left."""
        for i in range(w):
            u = (i + .5) / w
            t = lo + (hi - lo) * max(0, 1 - abs(u - .3) / .72)
            for j in range(h): self.tone(x + i, y + j, t, c)

    def pipe(self, x, y, w, h, c, lo=.15, hi=1.):
        """Lying cylinder, light from above."""
        for j in range(h):
            t = lo + (hi - lo) * max(0, 1 - abs((j + .5) / h - .28) / .74)
            for i in range(w): self.tone(x + i, y + j, t, c)

    def cone(self, cx, top, base, half, c, lo=.1, hi=.95):
        for y in range(top, base):
            r = half * (y + 1 - top) / (base - top)
            for x in range(math.ceil(cx - r - .5), math.ceil(cx + r - .5)):
                u = (x + .5 - cx + r) / (2 * r) if r else .3
                self.tone(x, y, lo + (hi - lo) * max(0, 1 - abs(u - .28) / .75), c)

    def box(self, x, base, w, h, d, c, roof=None, side=None, front=(.75, .6), dark=(.38, .22), top=(.95, .8)):
        """Front w x h with its lower left corner at x, base; the side runs d right and d up."""
        side, roof, t = side or c, roof or c, base - h
        self.poly([(x, t), (x + d, t - d), (x + w + d, t - d), (x + w, t)], roof, *top)
        for i in range(d):
            for j in range(h): self.tone(x + w + i, t - i - 1 + j + 1, dark[0] + (dark[1] - dark[0]) * i / max(1, d), side)
        self.rect(x, t, w, h, c, *front)

    def windows(self, x, y, nx, ny, sx, sy, w=1, h=2, c=GLASS):
        for i in range(nx):
            for j in range(ny): self.rect(x + i * sx, y + j * sy, w, h, c)

    def side_windows(self, x, y, nx, ny, sx, sy, h=2, c=GLASS):
        """On a side wall whose front edge is at x; y is the height at that edge."""
        for i in range(nx):
            for j in range(ny):
                for k in range(h): self.dot(x + 1 + i * sx, y - 1 - i * sx + j * sy + k, c)

    def grass(self, w=36, d=13, base=None):
        b = self.h if base is None else base
        self.poly([(0, b), (d, b - d), (w + d, b - d), (w, b)], 'lawn', .2, .8)

    def water(self, x, y, w, h, c='blue'):
        for j in range(h):
            for i in range(w):
                self.tone(x + i, y + j, .55 + .3 * math.sin((i + 3 * j) * .9) * math.cos(j * 1.7 + i * .35), c)

    def picture(self):
        im = Image.new('RGBA', (self.w, self.h), (0, 0, 0, 0))
        for at, c in self.p.items(): im.putpixel(at, (*c, 255))
        return im
