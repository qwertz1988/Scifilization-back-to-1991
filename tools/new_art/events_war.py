"""The pictures in the newspapers of a nuclear war, painted without a plate. The paper shows the rows 61 to 145."""
from scene import *
import math

def blank():
    s = Scene('nuclearbombdetonation', (0, 0, 320)); s.rng = np.random.default_rng(7)
    s.x, s.y = s.u * 320, s.v * 200; s.box = 0, 0, 1 / K   # plain picture coordinates
    return s

def NuclearStrike():
    s = blank()
    s.grad(s.all(), '0c1030 1c2458 503468 a04c54 e88848 f8d080', .2, .74, .14)
    for x, y in s.rng.integers((0, 50), (320, 92), (70, 2)): s.flat(s.ell(x, y, .5), 'd0d8ff', .7)
    # one more is on its way
    for x0, y0, x1, y1 in ((330, 58, 250, 108),):
        for i in range(40):
            f = i / 39; x, y = x0 + (x1 - x0) * f, y0 + (y1 - y0) * f ** 1.5
            s.flat(s.ell(x, y, 2.6 - 1.7 * f, soft=1.2), 'f0d8c8', .1 + .5 * f)
        a = math.atan2((y1 - y0) * 1.5, x1 - x0); dx, dy = math.cos(a), math.sin(a)
        s.put(s.line((x1, y1), (x1 + 7 * dx, y1 + 7 * dy), wide=2.6, soft=.4), (232, 236, 244)); s.put(s.line((x1 + 5 * dx, y1 + 5 * dy), (x1 + 8 * dx, y1 + 8 * dy), wide=1.8, soft=.4), (200, 40, 30))
        s.glow(x1 - dx, y1 - dy, 6, 'ffe080', .9)
    def cloud(cx, base, r, seed):
        s.glow(cx, base - r * .6, r * 3.2, 'ffb050', .7)
        top = base - r * 2.3; n = s.fbm(r * .9, seed)
        stem = s.poly((cx - r * .3, top + r * .4), (cx + r * .3, top + r * .4), (cx + r * .26, base - r * .4), (cx + r * .8, base), (cx - r * .8, base), (cx - r * .26, base - r * .4), soft=r * .07)
        cap = np.maximum.reduce([s.ell(cx + dx * r, top + dy * r, q * r, q * r * .78, soft=r * .06) for dx, dy, q in ((0, -.1, .8), (-.62, .12, .5), (.62, .12, .5), (-.32, -.34, .5), (.34, -.3, .5))])
        ring = s.ell(cx, top + r * .95, r * .62, r * .13, soft=r * .05)
        fire = ramp('481810 8c2c14 d05818 f09830 fcd868 fffce0')
        for m, lift in ((stem, .1), (ring, .25), (cap, 0)):
            light = .62 - .45 * np.abs(s.x - cx) / r + .5 * (n - .5) + lift + (.34 * (s.y - top) / r if m is cap else .25 * (s.y - top) / (base - top) - .1)
            s.put(m, tone(np.clip(light, 0, 1), fire))
    cloud(132, 145, 24, 6)
    # the dark city before the fires, some windows still lit
    g = np.random.default_rng(12)
    for base, lo, hi, rgb in ((146, 5, 15, '3c2038'), (150, 6, 24, '140c1c')):
        x = -4
        while x < 324:
            w, h = g.integers(6, 15), g.integers(lo, hi); s.flat(s.rect(x, base - h, x + w, base + 2, soft=.3), rgb)
            if g.random() < .25: s.flat(s.rect(x + w / 2 - .5, base - h - 6, x + w / 2 + .5, base - h, soft=.3), rgb)
            if rgb[0] == '1':
                for wy in range(int(base - h + 2), base - 1, 3):
                    for wx in range(int(x + 2), int(x + w - 1), 3):
                        if g.random() < .2: s.flat(s.rect(wx, wy, wx + 1, wy + 1, soft=.2), 'f8c860')
            x += w + g.integers(0, 2)
    s.grad(s.rect(-2, 149, 322, 204), '140c1c 402028 180c18', .74, 1., .3)
    return s

# Rough coasts, as longitude and latitude.
LAND = (
    ((-165, 62), (-155, 71), (-125, 70), (-95, 72), (-82, 68), (-93, 59), (-80, 52), (-78, 62), (-65, 59), (-56, 52), (-66, 48), (-61, 46), (-70, 42), (-75, 36), (-81, 31), (-80, 25), (-84, 30), (-97, 28),
     (-97, 20), (-88, 21), (-88, 16), (-83, 10), (-78, 8), (-85, 10), (-105, 20), (-114, 31), (-124, 40), (-124, 48), (-135, 58), (-152, 60)),
    ((-78, 8), (-60, 9), (-50, 0), (-35, -6), (-40, -22), (-70, -30), (-80, -5)),
    ((-55, 60), (-43, 60), (-22, 70), (-18, 80), (-60, 82), (-70, 77)), ((-24, 64), (-14, 65), (-16, 67), (-24, 66)), ((-5, 50), (1, 51), (0, 54), (-3, 59), (-6, 57), (-4, 54)), ((-10, 52), (-6, 52), (-6, 55), (-10, 54)),
    ((-9, 37), (-9, 43), (-1, 44), (-4, 48), (4, 52), (9, 54), (10, 58), (5, 60), (14, 68), (28, 71), (42, 67), (70, 73), (110, 76), (170, 69), (140, 50), (120, 30), (80, 8), (70, 22), (55, 25), (48, 30), (36, 31), (36, 36), (27, 37),
     (30, 41), (23, 40), (19, 42), (13, 45), (18, 40), (16, 38), (9, 44), (3, 43), (0, 39), (-5, 36)),
    ((-6, 35), (10, 37), (11, 33), (20, 32), (33, 31), (43, 12), (51, 11), (40, -5), (35, -25), (18, -34), (12, -10), (9, 4), (-8, 4), (-17, 14), (-16, 24)), ((-84, 22), (-75, 20), (-78, 23)))
SEAS = (((12, 54), (20, 55), (24, 60), (22, 65), (17, 61), (17, 57)), ((28, 41), (41, 41), (38, 46), (31, 46)))
BOMBS = ((-74, 41), (-87, 42), (-77, 37), (-95, 30), (-105, 40), (-118, 36), (-80, 27), (-73, 47), (-97, 50), (-122, 48), (0, 52), (2, 46), (13, 52), (-4, 40), (12, 42), (18, 59), (37, 56), (30, 51), (-7, 33), (29, 40), (31, 30), (-82, 22), (55, 58), (-99, 20))

def NuclearWar():
    """The Earth from space, with a cloud over every large city."""
    s = blank(); s.space(stars=240, nebula='0c1c50 101058 281058', seed=11)
    cx, cy, r, lat0, lon0 = 160, 226, 152, math.radians(14), math.radians(-32)
    X, Y = (s.x - cx) / r, (cy - s.y) / r; d = np.hypot(X, Y); inside = d < 1; Z = np.sqrt(np.clip(1 - d * d, 0, 1))
    lat = np.arcsin(np.clip(Z * math.sin(lat0) + Y * math.cos(lat0), -1, 1)); lon = lon0 + np.arctan2(X, Z * math.cos(lat0) - Y * math.sin(lat0))
    chart = Image.new('L', (1440, 720)); pen = ImageDraw.Draw(chart)
    at = lambda poly: [((a + 180) * 4, (90 - b) * 4) for a, b in poly]
    for a in LAND: pen.polygon(at(a), fill=255)
    for a in SEAS: pen.polygon(at(a), fill=0)
    wobble = (s.fbm(14, 2) - .5) * .09
    chart = np.array(chart.filter(ImageFilter.GaussianBlur(1.2)), float) / 255
    row = np.clip(((math.pi / 2 - lat - wobble * .5) / math.pi * 720), 0, 719).astype(int); col = np.clip((lon + wobble + math.pi) / (2 * math.pi) * 1440, 0, 1439).astype(int)
    land = step(chart[row, col], .35, .6)
    s.put(step(1.07 - d, 0, .09) * (d > .985), (90, 150, 255), .8)   # the air
    light = np.clip(.18 + .62 * Z + .28 * X + .3 * (s.fbm(30, 4) - .5), 0, 1); disc = step(1 - d, 0, .006)
    s.put(disc, tone(light, ramp('040820 0c1c58 1838a0 3068d0 68a8f0')))
    ice = step(np.degrees(lat), 60, 67)
    s.put(disc * land, tone(light, ramp('101408 283818 486028 788840 b0a860'))); s.put(disc * ice * land, tone(light, ramp('404868 8090b0 d0dcec f8fcfc')))
    s.put(disc * step(s.fbm(46, 9, stretch=2.5), .56, .74), (200, 210, 230), .38)
    def spot(a, b, up=0.):
        a, b = math.radians(a) - lon0, math.radians(b); x = math.cos(b) * math.sin(a); y = math.sin(b) * math.cos(lat0) - math.cos(b) * math.cos(a) * math.sin(lat0); z = math.sin(b) * math.sin(lat0) + math.cos(b) * math.cos(a) * math.cos(lat0)
        return cx + x * r * (1 + up), cy - y * r * (1 + up), z
    for a, b in (((-97, 50), (37, 56)), ((-74, 41), (13, 52)), ((-95, 30), (-4, 40)), ((55, 58), (-122, 48)), ((-82, 22), (-7, 33)), ((30, 51), (-77, 37))):
        for i in range(90):   # the paths over the ocean
            f = i / 89; x, y, z = spot(a[0] + (b[0] - a[0]) * f, a[1] + (b[1] - a[1]) * f, .17 * math.sin(math.pi * f))
            s.flat(s.ell(x, y, .75, soft=.4), 'f8e8d0', .22 + .5 * f)
    fire = ramp('701c10 c04018 f08828 fcd060 fffce8')
    for i, (a, b) in enumerate(sorted(BOMBS, key=lambda q: -q[1])):
        x, y, z = spot(a, b)
        if z < .04: continue
        q = (5.4, 4.2, 4.8, 3.6)[i % 4]; ux, uy = (x - cx) / r, (y - cy) / r; n = math.hypot(ux, uy); ux, uy = (ux / n * .8, uy / n * .8 - .2)
        s.glow(x, y, q * 3.6, 'ff9838', .85); s.flat(s.ell(x, y, q * .8, q * .42, soft=.4), 'fff0a8')
        tx, ty = x + ux * q * 2, y + uy * q * 2
        s.flat(s.line((x, y), (tx, ty), wide=q * .6, soft=.4), 'fcc858')
        m = np.maximum.reduce([s.ell(tx + dx * q, ty + dy * q, q * k, q * k * .75, soft=.5) for dx, dy, k in ((0, -.1, .8), (-.6, .1, .5), (.6, .1, .5))])
        s.put(m, tone(np.clip(.72 - .5 * np.hypot(s.x - tx + q * .2, s.y - ty - q * .3) / q + .5 * (s.fbm(5, 20 + i) - .3), 0, 1), fire))
    return s

ALL = [NuclearStrike, NuclearWar]
