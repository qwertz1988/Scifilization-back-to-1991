"""Full screens in the manner of 1991: 320x200, strong local colours, deep blue space, a grain of
two neighbouring tones. The drawing comes from Scifilization's amber plates (runtime/sdl/Resources/
defaults/data/event_art); the colours are painted area by area. Coordinates are those of the plate
scaled to a width of 380."""
import os, math
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
PLATES = os.path.join(HERE, '../../runtime/sdl/Resources/defaults/data/event_art')
W, H, K = 320, 200, 2   # visitors.py works on a smaller sheet

def ramp(s): return np.array([[int(h[i:i + 2], 16) for i in (0, 2, 4)] for h in s.split()], float)
R = {k: ramp(v) for k, v in dict(
    steel='080a12 20263a 465068 76849c a6b4c6 d6e0ea ffffff',
    warmsteel='0c0808 2c2628 58504c 8c8478 b8b0a0 e0dccc ffffff',
    olive='0a0c06 262c14 485028 707844 9ca068 ccd098 f4f4d0',
    fire='140404 581004 a82808 e46010 f8a020 fce070 fffff0',
    smoke='0c0a0c 282428 484248 6c666c 948e94 c0bcc0 ececec',
    jupiter='2c1408 6c3818 a86430 cc9058 e4b88c f4dcc0 fffcf0',
    saturn='201808 5c4420 94743c c8a460 e4cc90 f8ecc4 ffffff',
    ocean='000828 002c5c 0c5490 2c80b8 60acd8 a8d8f0 ffffff',
    sea='00101c 003040 0c5460 2c7c84 60a8a8 a8d8d0 f4fff8',
    teal='001818 003838 0c6460 2c9088 60bcb0 a0e4d4 f0fffc',
    moon='08080c 242428 4c4c50 7c7c7c a8a8a4 d4d4cc ffffff',
    violet='0c0414 2c1448 542c7c 8450b0 b484d8 dcbcf0 ffffff',
    flesh='1c0c08 542c1c 8c543c bc8460 dcac88 f0d0b4 fff4e8',
    alien='0c140c 1c3820 386438 60905c 94bc88 c8e0b8 f8fff0',
    kraken='10040c 3c1028 6c2444 9c4460 c87488 e8acb0 fff0ec',
    sand='201004 5c3414 945c2c c48c50 e0b880 f4dcb4 fffcec',
    brick='180804 4c1c10 803420 ac5c3c cc8c68 e8bc9c fff0e0',
    stone='100e10 383438 605c5c 8c8880 b4b0a4 dcd8cc ffffff',
    leaf='040c04 143014 2c5424 507c38 80a45c b8cc90 f0f8d8',
    glass='04141c 0c3c4c 20707c 50a4a8 8cd0cc c8f0e8 ffffff',
    gold='180c00 543004 946010 cc9424 ecc44c fce890 fffff0',
    red='180000 5c0404 9c1410 d03828 ec7050 f8b498 fff0e8',
    dusk='0c0820 2c1c4c 643468 a84c60 e07848 f8b458 fcec9c',
    day='2c64a0 4484bc 68a4d0 90c0e0 b8d8ec dcecf4 ffffff',
).items()}

def step(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)

def tone(t, c):
    c = R[c] if isinstance(c, str) else c
    t = np.clip(t, 0, 1) * (len(c) - 1); i = np.minimum(t.astype(int), len(c) - 2); f = (t - i)[..., None]
    return c[i] * (1 - f) + c[i + 1] * f

class Scene:
    def __init__(self, plate, box, lo=2, hi=99.5, gamma=.8, blur=0, seed=1, dx=0):
        """box: the part of the plate to show, left, top, right; the height follows from 320x200."""
        im = Image.open(os.path.join(PLATES, plate + '.png')).convert('RGB'); self.s = 380 / im.width
        l, t, r = box; b = t + (r - l) * H / W; self.box = l, t, (r - l) / (W * K)
        im = im.crop([round(v / self.s) for v in (l, t, r, b)]).resize((W * K, H * K), Image.LANCZOS)
        if blur: im = im.filter(ImageFilter.GaussianBlur(blur))
        self.rgb = np.array(im, float); g = self.rgb @ (.4, .45, .15); a, z = np.percentile(g, (lo, hi))
        self.L = np.clip((g - a) / max(1, z - a), 0, 1) ** gamma
        self.y, self.x = np.mgrid[0:H * K, 0:W * K].astype(float); self.x = l + self.x * self.box[2]; self.y = t + self.y * self.box[2]
        self.box = l - dx, t, (r - l) / (W * K); self.x -= dx; self.v = (self.y - t) / (b - t); self.u = (self.x + dx - l) / (r - l)
        self.rng = np.random.default_rng(seed); self.c = np.zeros((H * K, W * K, 3))

    # ── areas, 0 to 1 ──
    def area(self, draw, soft):
        im = Image.new('L', (W * K, H * K)); draw(ImageDraw.Draw(im), lambda p: [((x - self.box[0]) / self.box[2], (y - self.box[1]) / self.box[2]) for x, y in p])
        if soft: im = im.filter(ImageFilter.GaussianBlur(soft * K))
        return np.array(im, float) / 255
    def poly(self, *p, soft=1.): return self.area(lambda d, t: d.polygon(t(p), fill=255), soft)
    def ell(self, cx, cy, rx, ry=None, soft=.7): return self.area(lambda d, t: d.ellipse(t([(cx - rx, cy - (ry or rx)), (cx + rx, cy + (ry or rx))]), fill=255), soft)
    def rect(self, l, t, r, b, soft=1.): return self.poly((l, t), (r, t), (r, b), (l, b), soft=soft)
    def line(self, *p, wide=2, soft=.6): return self.area(lambda d, t: d.line(t(p), fill=255, width=max(1, round(wide / self.box[2]))), soft)
    def lum(self, a, b): return step(self.L, a, b)
    def sil(self, m, t=.3, close=5):
        """Within m, what stands dark before the light, its lit windows included."""
        d = Image.fromarray(((self.L < t) * 255).astype('uint8')); n = 2 * close + 1
        d = d.filter(ImageFilter.MedianFilter(5)).filter(ImageFilter.MaxFilter(n)).filter(ImageFilter.MinFilter(n)).filter(ImageFilter.GaussianBlur(.6)); return m * np.array(d, float) / 255
    def skyline(self, l, r, base, high, seed=1, shape=lambda u: 1.):
        rng = np.random.default_rng(seed); m = np.zeros_like(self.L); x = l
        while x < r: w = rng.uniform(4, 11); h = high * shape((x - l) / (r - l)) * rng.uniform(.35, 1); m = np.maximum(m, self.rect(x, base - h, min(x + w, r), base, .3)); m = np.maximum(m, self.rect(x + w / 2 - .5, base - h - rng.choice([0, 5]), x + w / 2 + .5, base, .3)); x += w - .5
        return m
    def all(self): return np.ones_like(self.L)
    def fbm(self, size=60, seed=None, stretch=1.):
        rng = np.random.default_rng(seed) if seed else self.rng; out = np.zeros_like(self.L); k = 1.
        while size > 3:
            n = rng.random((int(H * K / size * stretch) + 2, int(W * K / size) + 2)); out += k * np.array(Image.fromarray((n * 255).astype('uint8')).resize((W * K, H * K), Image.BICUBIC), float) / 255; size /= 2; k *= .55
        return (out - out.min()) / (out.max() - out.min())

    # ── paint ──
    def put(self, m, c, alpha=1.):
        m = np.clip(m * alpha, 0, 1)[..., None]; self.c = self.c * (1 - m) + np.asarray(c, float) * m; return self
    def tint(self, m, c, gain=1., lift=0., alpha=1.): return self.put(m, tone(self.L * gain + lift, c), alpha)
    def flat(self, m, rgb, alpha=1.): return self.put(m, ramp(rgb)[0], alpha)
    def ink(self, m, c, t=.6, dark=.75, vary=.12):
        """For plates that are glowing lines on black: the lines become the dark contours of coloured areas."""
        base = tone(np.clip(t + vary * (self.fbm(24) - .5) * 2, 0, 1), c); return self.put(m, base * (1 - dark * np.clip(self.L * 1.25, 0, 1))[..., None])
    def grad(self, m, colours, a=0., b=1., noise=0., alpha=1.):
        return self.put(m, tone((self.v - a) / (b - a) + noise * (self.fbm(70, stretch=3) - .5), ramp(colours) if ' ' in colours else colours), alpha)
    def glow(self, cx, cy, r, rgb, alpha=1., power=2.):
        d = np.hypot(self.x - cx, self.y - cy) / r; return self.put(np.clip(1 - d, 0, 1) ** power, ramp(rgb)[0], alpha)
    def space(self, stars=260, nebula='0c1c50 101058 281058', seed=5):
        n = self.fbm(120, seed); self.c = tone(n * .9, ramp('000008 00000c 000418 04082c 080c48 0c1460'))
        rng = np.random.default_rng(seed)
        for _ in range(stars):
            x, y = rng.integers(0, W) * K, rng.integers(0, H) * K; b = rng.choice([.35, .5, .7, 1.], p=[.4, .3, .2, .1]); hue = [(200, 220, 255), (255, 255, 255), (255, 220, 170), (120, 170, 255)][rng.integers(4)]
            self.c[y:y + K, x:x + K] = np.array(hue) * b
        return self
    def cover(self, c, lo, hi, *rects):
        """Paints over the lettering of the plate."""
        for a in rects: self.put(self.rect(*a, soft=2), tone(lo + (hi - lo) * self.fbm(18, 5), c))
        return self
    def smoke(self, m, c='smoke', size=40, lo=.1, hi=.8, alpha=1., seed=None): n = self.fbm(size, seed); return self.put(m * step(n, .15, .5), tone(lo + (hi - lo) * n, c), alpha)

    def picture(self, colours=128, sharp=.6):
        c = self.c.reshape(H, K, W, K, 3).mean((1, 3))
        near = np.array(Image.fromarray(np.clip(c, 0, 255).astype('uint8')).filter(ImageFilter.GaussianBlur(1.)), float); c = c + sharp * (c - near)
        gy, gx = np.mgrid[0:H, 0:W]; grain = np.where((gx + gy) % 2, 5., -5.) + np.where((gx // 2 + gy // 2) % 2, 1.5, -1.5)
        c = c + (grain * np.clip(c.mean(2) / 60, .15, 1))[..., None]
        return Image.fromarray(np.clip(c, 0, 255).round().astype('uint8')).quantize(colours, Image.MEDIANCUT, kmeans=2, dither=Image.NONE)
