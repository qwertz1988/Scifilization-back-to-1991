"""A soft brush for the pictures of inventions. The originals were painted in many muted tones and
then reduced: one object on the white page, rounded shading, at most a pale oval behind it. So this
paints four times as large, with the light from the upper left, and scales down to few colours."""
import math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

S = 4
def ramp(s): return np.array([[int(h[i:i+2], 16) for i in (0, 2, 4)] for h in s.split()], float)
R = dict(
    skin=ramp('5c3820 8c6040 b08460 cca484 e0c0a4 f0d8c4 fcece0'),
    dusk=ramp('281808 442c14 64401c 84582c a07448 bc946c d4b494'),
    stone=ramp('302820 584c40 7c6c5c 9c8c7c b8a898 d4c8bc ece4dc'),
    leaf=ramp('1c3410 2c5018 40702c 5c8c48 80a868 a8c490 ccdcb4'),
    pale=ramp('90a878 a4bc8c b8cca4 ccdcbc e0ecd4 f0f4e8'),
    sky=ramp('8cb8d0 a4c8dc b8d4e4 cce0ec dcecf4 f0f8fc'),
    blue=ramp('003054 005088 0c70b0 3c94d0 78b8e4 b0d8f0 e0f0fc'),
    teal=ramp('003c40 0c5c5c 1c7c7c 409c98 74bcb4 acdcd4 dcf4ec'),
    red=ramp('400400 701000 981800 b82800 d44818 ec7c50 f8b498'),
    gold=ramp('54380c 84601c b08430 d8a840 f0c85c f4dc98 fcf4d8'),
    brown=ramp('241404 482808 6c4014 8c5c28 ac7c4c c8a074 e4c8a8'),
    grey=ramp('0c0c0c 303030 545454 787878 a0a0a0 c8c8c8 f0f0f0'),
    steel=ramp('202428 444c54 68747c 909ca4 b4c0c8 d4dce4 f8fcfc'),
    coal=ramp('08080c 18181c 28282e 3c3c44 54545e 747480 a0a0ac'),
    ash=ramp('28262a 444046 605a60 7c767a 989296 b8b2b4'),
    violet=ramp('2c2038 4c3860 705888 947cac b8a4c8 d8cce0 f0e8f4'),
)
WHITE, BLACK, PAGE = (252, 252, 252), (12, 12, 12), 232

def curve(pts, closed=True, n=10):
    """A smooth line through the points."""
    p = [np.array(a, float) for a in pts]; m = len(p); out = []
    for i in range(m if closed else m - 1):
        a, b, c, d = (p[(i + k) % m] if closed else p[min(max(i + k, 0), m - 1)] for k in (-1, 0, 1, 2))
        for t in np.arange(n) / n: out.append(tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)))
    return out if closed else out + [tuple(p[-1])]

class Soft:
    def __init__(self, w=104, h=66):
        self.w, self.h = w, h; self.c = np.full((h * S, w * S, 3), float(PAGE)); self.a = np.zeros((h * S, w * S)); self.y, self.x = np.mgrid[0:h * S, 0:w * S] / S
        rng = np.random.default_rng(7); n = Image.fromarray((rng.random((h * S, w * S)) * 255).astype('uint8'))
        # Brush strokes: noise drawn out along one direction.
        b = np.array(n.rotate(28).resize((w * S // 14, h * S // 3)).resize((w * S, h * S), Image.BICUBIC), float); self.noise = (b - b.mean()) / 128

    # ── areas ──
    def _draw(self, f):
        im = Image.new('L', (self.w * S, self.h * S)); f(ImageDraw.Draw(im)); return np.array(im, float) / 255
    def poly(self, pts, smooth=False): return self._draw(lambda d: d.polygon([(x * S, y * S) for x, y in (curve(pts) if smooth else pts)], fill=255))
    def ell(self, cx, cy, rx, ry, turn=0):
        t = math.radians(turn); u = (self.x - cx) * math.cos(t) + (self.y - cy) * math.sin(t); v = -(self.x - cx) * math.sin(t) + (self.y - cy) * math.cos(t)
        return ((u / rx) ** 2 + (v / ry) ** 2 <= 1).astype(float)
    def ring(self, cx, cy, rx, ry, wide, turn=0): return self.ell(cx, cy, rx, ry, turn) * (1 - self.ell(cx, cy, rx - wide, ry - wide, turn))
    def box(self, x, y, w, h): return self.poly([(x, y), (x + w, y), (x + w, y + h), (x, y + h)])
    def stroke(self, pts, wide, smooth=True):
        pts = curve(pts, False) if smooth and len(pts) > 2 else pts; r = wide * S / 2
        def f(d):
            d.line([(x * S, y * S) for x, y in pts], fill=255, width=max(1, round(wide * S)))
            for x, y in pts: d.ellipse((x * S - r, y * S - r, x * S + r, y * S + r), fill=255)
        return self._draw(f)

    # ── paint ──
    def put(self, m, rgb, alpha=1.):
        m = (m * alpha)[..., None]; self.c = self.c * (1 - m) + np.asarray(rgb, float) * m; self.a = np.maximum(self.a, m[..., 0])
    def tone(self, t, c):
        c = R[c] if isinstance(c, str) else c; t = np.clip(t, 0, 1) * (len(c) - 1); i = np.minimum(t.astype(int), len(c) - 2); f = (t - i)[..., None]; return c[i] * (1 - f) + c[i + 1] * f
    def flat(self, m, c, t=.6, alpha=1.): self.put(m, self.tone(np.full_like(self.x, t), c), alpha)
    def fade(self, m, c, a, b, t0=1., t1=.2, streak=.04):
        """From point a to point b."""
        dx, dy = b[0] - a[0], b[1] - a[1]; u = np.clip(((self.x - a[0]) * dx + (self.y - a[1]) * dy) / (dx * dx + dy * dy), 0, 1); self.put(m, self.tone(t0 + (t1 - t0) * u + streak * self.noise, c))
    def round(self, m, c, r=5., lo=.05, hi=.95, streak=.09, inside=None):
        """Swells like clay: the wider r, the softer the edge."""
        im = Image.fromarray((m * 255).astype('uint8')); h = np.array(im.filter(ImageFilter.GaussianBlur(r * S / 2)), float) / 255 * .6 + np.array(im.filter(ImageFilter.GaussianBlur(r * S / 5)), float) / 255 * .4
        gy, gx = np.gradient(h); k = r * S * 1.25; nx, ny = -gx * k, -gy * k; d = (-.5 * nx - .62 * ny + .6) / np.sqrt(nx * nx + ny * ny + 1)
        self.put(m if inside is None else m * inside, self.tone(lo + (hi - lo) * np.clip(d, 0, 1) + streak * self.noise, c))
    def ball(self, cx, cy, rx, ry, c, lo=.02, hi=1., streak=.05, inside=None, alpha=1.):
        u, v = (self.x - cx) / rx, (self.y - cy) / ry; r2 = u * u + v * v; m = (r2 <= 1).astype(float); d = -.48 * u - .6 * v + .64 * np.sqrt(np.clip(1 - r2, 0, 1)); self.put(m if inside is None else m * inside, self.tone(lo + (hi - lo) * np.clip(d, 0, 1) ** .85 + streak * self.noise, c), alpha)
    def tube(self, a, b, wide, c, lo=.05, hi=1., streak=.03):
        dx, dy = b[0] - a[0], b[1] - a[1]; n = math.hypot(dx, dy); u = ((self.x - a[0]) * dx + (self.y - a[1]) * dy) / n; v = ((self.x - a[0]) * -dy + (self.y - a[1]) * dx) / n / (wide / 2)
        side = -1 if dx >= abs(dy) * -.2 else 1; v = v * (1 if side < 0 else -1); m = ((u >= 0) & (u <= n) & (abs(v) <= 1)).astype(float); self.put(m, self.tone(lo + (hi - lo) * np.clip(1 - abs(v + .35) / 1.3, 0, 1) + streak * self.noise, c))
    def halo(self, cx, cy, rx, ry, c='sky'):
        """The pale oval behind many originals: light at the upper left, darker to the lower right."""
        u, v = (self.x - cx) / rx, (self.y - cy) / ry; self.put(self.ell(cx, cy, rx, ry), self.tone(.72 - .5 * (u * .5 + v * .65) + .03 * self.noise, c))
    def edge(self, m, c=BLACK, wide=1., alpha=1.):
        im = Image.fromarray((m * 255).astype('uint8')); small = np.array(im.filter(ImageFilter.MinFilter(2 * max(1, round(wide * S / 1.6)) + 1)), float) / 255; self.put(m * (1 - small), c, alpha)

    def picture(self, colours=56):
        w = self.a.reshape(self.h, S, self.w, S); a = w.mean((1, 3)); c = (self.c.reshape(self.h, S, self.w, S, 3) * w[..., None]).sum((1, 3)) / np.maximum(w.sum((1, 3)), 1e-6)[..., None]
        page = np.array([PAGE] * 3, float); soft = np.clip(a * 1.15, 0, 1)[..., None]; c = c * soft + page * (1 - soft)          # the rim runs into the page
        # Crisper edges, and the chequered grain between two tones that the originals show.
        near = np.array(Image.fromarray(np.clip(c, 0, 255).astype('uint8')).filter(ImageFilter.GaussianBlur(1.1)), float); c = c + .75 * (c - near)
        gy, gx = np.mgrid[0:self.h, 0:self.w]; c = c + np.where((gx + gy) % 2, 4.5, -4.5)[..., None]
        im = Image.fromarray(np.clip(c, 0, 255).round().astype('uint8')).quantize(colours, Image.MEDIANCUT, kmeans=2, dither=Image.NONE).convert('RGB').convert('RGBA'); im.putalpha(Image.fromarray(((a > .3) * 255).astype('uint8'))); return im

class Portrait(Soft):
    """A unit as the originals show it: on a patch of pale sky with torn ends."""
    def __init__(self, seed=1, w=156, h=58, sky=True):
        super().__init__(w, h)
        if not sky: return
        rng = np.random.default_rng(seed); left, right = (np.interp(np.arange(h * S) / S, np.linspace(0, h, 12), rng.uniform(1, 9, 12)) + 9 * np.abs(np.linspace(-1, 1, h * S)) ** 7 for _ in 'lr')
        top, bottom = (np.interp(np.arange(w * S) / S, np.linspace(0, w, 9), rng.uniform(0, 2.4, 9)) for _ in 'tb')
        m = ((self.x > left[:, None]) & (self.x < w - right[:, None]) & (self.y > top[None]) & (self.y < h - bottom[None])).astype(float)
        self.sky = m; self.put(m, self.tone(.98 - .78 * (self.y / h) ** .9 + .04 * self.noise, 'sky'))
    def layer(self): return Portrait(w=self.w, h=self.h, sky=False)
    def over(self, q, alpha=1., grey=0., dx=0, dy=0, flip=None):
        """Another painting on top, faded like companions further away, or mirrored at the line y = flip."""
        c, a = q.c, q.a
        if flip is not None:
            line = int(flip * S); c, a = np.zeros_like(c), np.zeros_like(a); n = min(self.h * S - line, line); k = np.minimum((np.arange(n) * 1.6).astype(int), line - 1); c[line:line + n] = q.c[line - 1 - k]; a[line:line + n] = q.a[line - 1 - k]
            shift = np.round(2.2 * np.sin(np.arange(self.h * S) / S * 2.1) * S / 2).astype(int); c, a = (np.stack([np.roll(r, s, 0) for r, s in zip(z, shift)]) for z in (c, a))
        c, a = (np.roll(z, (int(dy * S), int(dx * S)), (0, 1)) for z in (c, a)); c = c * (1 - grey) + c.mean(2, keepdims=True) * grey
        old = self.a.copy(); self.put(a, c, alpha); self.a = np.maximum(old, a)
    def shadow(self, cx, cy, rx, ry, c='stone', t=.25, alpha=.55): self.flat(self.ell(cx, cy, rx, ry), c, t, alpha)
    def waves(self, y, x0, x1, n=9, seed=3):
        rng = np.random.default_rng(seed)
        for _ in range(n): x, d, l = rng.uniform(x0, x1), rng.uniform(0, 9), rng.uniform(6, 20); m = self.box(x, y + d, l, .8) * self.sky; self.put(m, (WHITE if rng.random() < .5 else (72, 140, 176)), .7)
