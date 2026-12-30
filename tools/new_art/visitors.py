"""The leaders who come from elsewhere, from Scifilization's own plates, coloured like the events."""
import scene
from scene import *

scene.W, scene.H = 139, 133
scene.PLATES = os.path.join(HERE, '../../runtime/sdl/Resources/defaults/data/leader_art'); F = 380 / 139
class V(Scene):
    def __init__(self, plate, **k): super().__init__(plate, (0, 0, 380), **k)
    def p(self, *pts, soft=.8): return self.poly(*[(x * F, y * F) for x, y in pts], soft=soft)
    def picture(self, colours=100, cut=None):
        W, H = scene.W, scene.H; c = self.c.reshape(H, K, W, K, 3).mean((1, 3)); gy, gx = np.mgrid[0:H, 0:W]; c = c + np.where((gx + gy) % 2, 4., -4.)[..., None]
        im = Image.fromarray(np.clip(c, 0, 255).astype('uint8')).quantize(colours, Image.MEDIANCUT, kmeans=2, dither=Image.NONE).convert('RGBA')
        a = getattr(self, 'cut', None)
        if a is not None: im.putalpha(Image.fromarray(((a.reshape(H, K, W, K).mean((1, 3)) > .5) * 255).astype('uint8')))
        else:   # who does not stand in a throne room appears in a gold frame
            im = im.convert('RGBA'); d = ImageDraw.Draw(im)
            for k, c in enumerate(((92, 56, 12), (236, 200, 96), (180, 132, 40), (92, 56, 12))): d.rectangle((k, k, W - 1 - k, H - 1 - k), outline=c)
        return im
def the_council():
    s = V('the_council', gamma=.8, blur=.8); s.cut = s.p((0, 133), (4, 104), (22, 92), (40, 88), (46, 74), (38, 60), (36, 46), (44, 36), (50, 24), (62, 24), (70, 30), (84, 30), (92, 22), (104, 24), (106, 38), (114, 48), (112, 62), (102, 76), (104, 88), (122, 94), (136, 106), (139, 133), soft=.5)
    s.put(s.all(), tone(.14 + .75 * s.L, 'teal')); s.put(s.p((36, 60), (34, 46), (44, 34), (50, 22), (62, 22), (70, 29), (84, 29), (92, 20), (106, 24), (108, 38), (116, 48), (114, 64), (102, 78), (74, 84), (48, 78)), tone(.24 + .66 * s.L, 'alien'))
    for x in (56, 98): s.put(s.ell(x * F, 32 * F, 4.6 * F, 4.2 * F, .4), (232, 184, 48)); s.put(s.ell(x * F, 32 * F, 3.2 * F, 1.5 * F, .3), (12, 12, 8)); s.put(s.ell((x - 1.2) * F, 30.6 * F, .8 * F, .8 * F, .2), (255, 255, 240))
    s.put(s.ell(58 * F, 109 * F, 5 * F, 5 * F), tone(.4 + .6 * s.L, 'gold')); return s
def skynet():
    s = V('skynet', gamma=.8); body = s.p((0, 133), (6, 110), (14, 92), (30, 76), (50, 70), (64, 62), (66, 44), (64, 32), (70, 22), (82, 20), (92, 26), (96, 36), (92, 52), (94, 64), (108, 72), (124, 80), (132, 100), (139, 133))
    fire = tone(.12 + .7 * s.L * (.5 + .7 * s.fbm(60, 3)), 'fire'); s.put(s.all(), fire); s.put(body * (1 - s.lum(.6, .85)), tone(.04 + 1.05 * s.L, 'steel'))
    for x in (74, 88): s.put(s.ell(x * F, 38 * F, 2.6 * F, 2 * F, .5), (255, 24, 16)); s.put(s.ell(x * F, 38 * F, 1 * F, .8 * F, .2), (255, 220, 200))
    return s
def the_commissioner():
    s = V('the_commissioner', gamma=.75); s.space(60); s.glow(124 * F, 14 * F, 40 * F, 'ffb040', .9).put(s.ell(126 * F, 12 * F, 12 * F, 12 * F, 1), (255, 252, 230))
    return s.tint(s.p((0, 60), (30, 44), (44, 8), (92, 8), (100, 44), (139, 60), (139, 92), (128, 118), (92, 133), (44, 133), (24, 110), (0, 90)) * s.lum(.03, .14), 'steel', 1.15)
def the_registry():
    s = V('the_registry', gamma=.7); s.space(80); s.tint(s.p((0, 20), (40, 12), (90, 24), (110, 48), (96, 70), (80, 133), (0, 133), soft=4) * s.lum(.05, .25), 'kraken', 1.4, .1); s.tint(s.lum(.5, .75), 'fire', 1.1); return s.glow(108 * F, 92 * F, 26 * F, 'ffe080', .8)
def the_thing():
    s = V('the_thing', gamma=.85); s.grad(s.all(), '0c1840 28488c 7098c8', 0, 1, .1); s.put(s.p((0, 133), (8, 104), (30, 84), (40, 60), (46, 30), (70, 14), (96, 30), (102, 60), (112, 84), (132, 104), (139, 133), soft=2), tone(.08 + .7 * s.L, 'brick')); s.put(s.lum(.6, .85), (255, 236, 160)); return s.glow(70 * F, 53 * F, 40 * F, 'ffc040', .8).glow(70 * F, 53 * F, 15 * F, 'ffffff')
ALL = [the_council, skynet, the_commissioner, the_registry, the_thing]
if __name__ == '__main__':
    import sys
    o = Image.new('RGB', (143 * 5, 135), (196, 160, 84))
    for i, f in enumerate(ALL): im = f().picture(); o.paste(im, (i * 143, 1), im.convert('RGBA'))
    o.resize((o.width * 2, 270), 0).save(sys.argv[1])
