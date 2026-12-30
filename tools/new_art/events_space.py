"""The events among the stars."""
from scene import *

def AurigaAdrift():
    s = Scene('AurigaAdrift', (40, 2, 338), gamma=.7).space(); b = s.rgb[..., 2] - s.rgb[..., 0]
    s.put(step(b, 0, 60), tone(np.clip(s.rgb[..., 2] / 255, 0, 1), 'violet'))
    ship = s.poly((46, 142), (92, 118), (150, 88), (220, 58), (262, 42), (290, 56), (290, 78), (240, 102), (180, 128), (110, 160), (70, 184), (56, 178))
    s.tint(ship * s.lum(.02, .1), 'steel', 1.15); s.tint(s.poly((108, 100), (166, 82), (184, 104), (180, 140), (120, 148), (100, 126), soft=6) * s.lum(.35, .6), 'fire', 1.2)
    return s

def AurigaGasGiant():
    s = Scene('AurigaGasGiant', (38, 0, 336), gamma=.75).space()
    s.tint(s.ell(212, 98, 180, 116), 'jupiter', 1.05, .04)
    ship = s.poly((52, 142), (92, 116), (150, 92), (215, 66), (252, 48), (284, 62), (286, 82), (240, 100), (180, 128), (110, 160), (72, 184), (58, 176))
    s.tint(ship, 'steel', 1.35); s.tint(s.poly((110, 104), (166, 86), (184, 106), (180, 142), (122, 150), (102, 130), soft=6) * s.lum(.4, .7), 'fire', 1.2)
    return s

def AurigaThirdPlanet():
    s = Scene('AurigaThirdPlanet', (24, 0, 356), gamma=.7).space(140)
    ball = s.ell(162, 128, 86); b, r = s.rgb[..., 2], s.rgb[..., 0]
    s.tint(ball, 'ocean', 1.1, .06); s.put(ball * step(s.fbm(50, 12), .48, .58), tone(.35 + .35 * s.L, 'leaf'), .85); s.put(ball * step(s.fbm(44), .55, .75), (240, 248, 255), .75)
    d = ((s.x - 210) * .7 + (s.y - 80) * -.7) / 86; s.put(ball * step(-d, .2, 1.4), (0, 4, 24), .9)
    glass = s.poly((104, 24), (290, 24), (312, 44), (312, 158), (290, 180), (104, 180), (84, 158), (84, 44), soft=.6)
    return s.put(1 - glass, tone(.36 + .1 * (1 - s.v) + s.L * .55, 'steel'))

def AurigaLifeboats():
    s = Scene('AurigaLifeboats', (30, 0, 372), gamma=.7).space()
    s.tint(s.ell(293, 212, 76), 'ocean', 1.15, .1)
    s.tint(s.poly((44, 134), (100, 108), (180, 76), (226, 52), (262, 40), (288, 62), (282, 92), (230, 112), (150, 142), (84, 182), (54, 184), soft=1.5), 'steel', 1.35, .08)
    s.tint(s.poly((90, 108), (146, 90), (160, 130), (110, 156), soft=6) * s.lum(.45, .7), 'fire', 1.2)
    for a in ((262, 18, 346, 86), (262, 100, 290, 120), (212, 128, 246, 152), (156, 164, 204, 196), (240, 166, 272, 190)): s.tint(s.rect(*a) * s.lum(.25, .5), 'gold', 1.3, .1)
    return s

def AurigaCaches():
    s = Scene('AurigaCaches', (30, 0, 372), gamma=.75).space(); ball = s.ell(190, 268, 190, 190)
    land = step(s.rgb[..., 2], 150, 210) * ball
    s.put(ball, tone(.22 + .3 * (1 - s.v) + .1 * s.fbm(40), 'ocean')); s.put(land, tone(.45 + .3 * s.fbm(26), 'leaf')); s.put(ball * step(s.fbm(50, 9), .6, .8), (236, 246, 255), .7)
    s.put(ball * (1 - s.ell(190, 270, 188, 188, 3)), (150, 220, 255), .9)
    warm = step(s.rgb[..., 0] - s.rgb[..., 2], 30, 110); s.put(warm, tone(s.L * 1.1, 'fire'))
    return s.tint(s.poly((128, 28), (190, 14), (262, 4), (266, 30), (200, 46), (134, 52), soft=2) * s.lum(.05, .3), 'steel', 1.3, .15)

def _evaluator(name, box, planet):
    s = Scene(name, box, gamma=.75).space(); planet(s)
    s.tint(s.poly((30, 78), (60, 70), (110, 48), (150, 34), (186, 12), (200, 34), (260, 46), (310, 74), (348, 84), (348, 108), (300, 118), (230, 134), (194, 156), (150, 136), (60, 116), (30, 104), soft=4) * s.lum(.03, .16), 'gold', 1.0)
    return s.tint(s.ell(192, 88, 46, 60, 12) * s.lum(.1, .3), 'glass', 1.1, .05).put(s.lum(.86, 1) * s.rect(30, 10, 348, 150, 6), (255, 252, 220))

def EvaluatorContact(): return _evaluator('EvaluatorContact', (24, 0, 360), lambda s: s.tint(s.ell(332, 36, 26), 'jupiter', 1.1, .06))
def EvaluatorConstruct():
    def earth(s): s.tint(s.ell(190, 330, 300, 206, 1), 'ocean', 1.2, .08); s.tint(s.ell(190, 330, 300, 206, 1) * s.lum(.45, .8) * step(s.fbm(30), .4, .6), 'leaf', 1., .1); s.put(s.ell(190, 330, 302, 208, 1.5) * (1 - s.ell(190, 332, 299, 204, 2)), (150, 220, 255), .8)
    return _evaluator('EvaluatorConstruct', (24, 0, 356), earth)

def FederationArrival():
    s = Scene('FederationArrival', (16, 0, 350), gamma=.7).space(); s.glow(264, 34, 90, 'ffb040', .8).glow(264, 34, 34, 'fff0a0').put(s.ell(264, 34, 11), (255, 255, 236))
    for p in ([(86, 72), (166, 12), (212, 12), (296, 70), (296, 112), (236, 130), (212, 186), (164, 186), (150, 130), (88, 112)], [(20, 128), (108, 112), (116, 150), (40, 190), (22, 176)], [(270, 112), (356, 130), (356, 186), (330, 180), (270, 140)], [(14, 60), (80, 66), (80, 120), (20, 124)], [(290, 60), (366, 62), (366, 122), (300, 120)]):
        s.tint(s.poly(*p, soft=3) * s.lum(.02, .12), 'steel', 1.2)
    return s.tint(s.poly((186, 86), (238, 80), (212, 150), (188, 150), soft=2) * s.lum(.3, .6), 'day', .9, .1)

def FederationContact():
    s = Scene('FederationContact', (40, 0, 350), gamma=.6).space(340)
    return s.tint(s.lum(.12, .3) * (1 - s.rect(340, 170, 380, 214, 3)), 'steel', 1.25, .08)

def Koan3():
    s = Scene('Koan3', (20, 4, 344), gamma=.6).space(); s.glow(57, 32, 60, 'ffb040', .8).put(s.ell(57, 32, 8), (255, 250, 220))
    s.tint(s.poly((20, 150), (90, 120), (150, 40), (250, 40), (300, 0), (350, 30), (310, 90), (270, 170), (150, 180), (60, 190), soft=4) * s.lum(.05, .16), 'steel', 1.25)
    for p in ([(8, 160), (88, 130), (96, 190), (30, 196)], [(244, 20), (300, -4), (352, 4), (352, 60), (270, 56)]): s.tint(s.poly(*p, soft=2) * s.lum(.05, .18), 'ocean', 1.6, .15)
    return s

def Koan4():
    s = Scene('Koan4', (30, 0, 348), gamma=.6).space(); s.glow(99, 38, 50, 'ffb040', .8).put(s.ell(99, 38, 7), (255, 250, 220))
    e = s.ell(188, 330, 272, 206, 1); s.put(e, tone(.12 + .35 * (1 - s.v) + .15 * s.fbm(36), 'ocean')); s.put(e * step(s.fbm(40, 4), .52, .62), tone(.35 + .2 * s.fbm(20), 'leaf'), .9); s.put(s.ell(188, 330, 274, 208, 1.5) * (1 - s.ell(188, 332, 271, 204, 2.5)), (170, 226, 255), .9)
    return s.tint(s.poly((120, 70), (170, 44), (246, 30), (246, 70), (190, 100), (130, 114), soft=3) * s.lum(.06, .2), 'steel', 1.4, .08)

def Koan5():
    s = Scene('Koan5', (20, 0, 340), gamma=.6).space(380); s.glow(20, 104, 80, 'ffa030', .9).glow(16, 104, 30, 'fff4c0')
    s.put(s.ell(192, 100, 46), (6, 8, 26)); s.put(s.ell(123, 146, 16), (6, 8, 26))
    s.tint(s.ell(192, 100, 48) * s.lum(.12, .3), 'ocean', 1.2, .12); return s.tint(s.ell(123, 146, 17) * s.lum(.12, .3), 'moon', 1.3)

def OlvirInSpace():
    s = Scene('OlvirInSpace', (0, 10, 330), gamma=.75).space(420)
    hull = s.poly((52, 38), (130, 40), (190, 62), (240, 80), (262, 98), (220, 92), (256, 122), (274, 152), (210, 132), (150, 112), (100, 112), (78, 130), (84, 156), (124, 182), (70, 170), (34, 140), (22, 110), (36, 82), (84, 60), soft=1.2)
    return s.tint(hull, 'teal', 1.1, .06).tint(hull * s.lum(.75, .95), 'gold', 1.0)

def OthersApproach():
    s = Scene('OthersApproach', (20, 0, 350), gamma=.62).space(180)
    s.tint(s.poly((196, 82), (360, 10), (366, 30), (250, 92), soft=3) * s.lum(.18, .4), 'saturn', 1.1); s.tint(s.ell(258, 60, 46), 'saturn', 1.2, .05)
    beast = s.lum(.34, .5) * (1 - s.ell(258, 58, 47)) * (1 - s.poly((262, 52), (360, 10), (370, 30), (300, 80), soft=2)) * step(s.y, 40, 70); s.tint(beast, 'alien', 1.25, .05)
    s.tint(s.poly((150, 80), (180, 62), (210, 62), (244, 86), (246, 130), (196, 164), (146, 130), soft=3) * s.lum(.14, .3), 'alien', 1.35, .05)
    return s.put(beast * s.lum(.86, .97), (255, 230, 120))

def OthersAtLuna():
    s = Scene('OthersAtLuna', (20, 8, 356), gamma=.62).space(180)
    s.put(s.ell(121, 103, 85), (10, 10, 24)); s.tint(s.ell(121, 103, 85) * step(-s.x, -190, -130), 'moon', 1.25, .03)
    beast = s.lum(.36, .52) * np.maximum(step(s.x, 196, 214), s.poly((130, 84), (220, 60), (220, 150), (140, 140), soft=5)); s.tint(beast, 'alien', 1.25, .05)
    s.tint(s.poly((236, 60), (280, 34), (310, 52), (314, 80), (270, 110), (240, 92), soft=3) * s.lum(.05, .16), 'alien', 1.35, .05)
    return s.put(beast * s.lum(.86, .97), (255, 230, 120))

def OthersIntercept():
    s = Scene('OthersIntercept', (16, 6, 350), gamma=.7).space(300)
    s.tint(s.poly((204, 70), (226, 30), (290, 6), (366, 0), (366, 100), (300, 160), (250, 172), (238, 120), (212, 104), soft=5) * s.lum(.08, .3), 'kraken', 1.35, .12)
    s.glow(114, 146, 60, 'f07010', .8).glow(114, 146, 34, 'ffe880').put(s.ell(114, 146, 11, 11, 3), (255, 255, 250))
    s.put(s.line((116, 146), (232, 112), wide=5, soft=2), (255, 150, 40), .8).put(s.line((116, 146), (232, 112), wide=1.6), (255, 255, 200))
    s.tint(s.poly((44, 160), (66, 142), (100, 138), (104, 156), (70, 168), soft=1.5) * s.lum(.05, .25), 'steel', 1.3, .15); s.tint(s.rect(54, 122, 84, 144) * s.lum(.1, .3), 'ocean', 1.3, .2)
    return s.tint(s.ell(114, 146, 48, 48, 4) * s.lum(.5, .8), 'fire', 1.1)

def OthersSighted():
    s = Scene('OthersSighted', (36, 8, 344), gamma=.66).space(300)
    s.tint(s.poly((160, 160), (206, 130), (330, 104), (352, 110), (340, 134), (250, 168), (180, 176), soft=3) * s.lum(.2, .45), 'saturn', 1., .1)
    s.tint(s.ell(259, 143, 56), 'saturn', 1.3, .1)
    head = s.poly((120, 60), (134, 24), (170, 12), (226, 12), (250, 40), (258, 74), (240, 100), (226, 132), (214, 104), (190, 110), (164, 158), (158, 110), (132, 100), soft=1.5)
    s.tint(head, 'kraken', 1.3, .1); return s.put(head * s.lum(.75, .92), (255, 232, 90))

def TheOthersArrive():
    s = Scene('TheOthersArrive', (32, 4, 346), gamma=.75).space(260)
    ground = s.poly((30, 180), (90, 160), (160, 138), (240, 118), (350, 106), (350, 230), (30, 230), soft=2); s.put(ground, tone(.12 + .42 * s.fbm(24) * (1.1 - s.v * .6), 'ocean')); s.put(ground * step(s.fbm(40, 6), .5, .6), tone(.25 + .25 * s.fbm(14), 'leaf'))
    s.tint(step(s.y, 6, 12) * step(-s.y, -112, -84) * s.lum(.2, .45), 'alien', 1.3, .1)
    fire = s.lum(.5, .8); s.tint(fire, 'fire', 1.)
    for x, y in ((83, 168), (177, 139), (265, 118)): s.glow(x, y, 46, 'ff7010', .8).glow(x, y, 22, 'ffe070').glow(x, y, 11, 'fffff0')
    return s

def spaceshiplaunched():
    s = Scene('spaceshiplaunched', (36, 6, 346), gamma=.72).space(420); ship = s.poly((94, 114), (100, 100), (124, 84), (170, 78), (172, 32), (236, 46), (236, 92), (238, 96), (238, 128), (180, 132), (98, 128), soft=1.5)
    s.tint(ship, 'steel', 1.35, .06); s.tint(s.poly((172, 32), (236, 46), (234, 92), (174, 84)), 'ocean', 1.3, .2)
    for y in (104, 120): s.glow(244, y, 50, '4090ff', .8).put(s.line((240, y), (310, y), wide=3, soft=2), (190, 224, 255), .9).glow(240, y, 18, 'ffffff')
    return s

def spaceshipintercepted():
    s = Scene('spaceshipintercepted', (26, 6, 352), gamma=.7).space(420)
    s.tint(s.poly((206, 64), (226, 30), (290, 4), (352, 0), (352, 90), (300, 130), (250, 150), (236, 110), (210, 92), soft=5) * s.lum(.06, .3), 'kraken', 1.5, .14)
    s.put(s.rect(200, 20, 320, 130, 9) * s.lum(.8, .95), (255, 232, 90))
    s.tint(s.poly((40, 134), (74, 108), (92, 112), (92, 126), (112, 128), (112, 148), (50, 148), soft=1.5) * s.lum(.05, .2), 'steel', 1.4, .12)
    return s.glow(122, 138, 34, '4090ff', .8).glow(118, 138, 12, 'ffffff')

def ScavengerContact():
    s = Scene('ScavengerContact', (60, 8, 350), gamma=.65).space(320)
    s.put(s.ell(118, 122, 60, 40, 14) * s.fbm(50), tone(.75 * s.L + .25, 'violet'), .8); s.tint(s.ell(127, 128, 34, 22, 4) * s.lum(.25, .6), 'day', 1.1)
    a, b, c, d = (192, 22), (338, 22), (264, 108), (264, 54)
    for p, t in (((a, b, d), .8), ((a, d, c), .5), ((b, d, c), .28)): s.put(s.poly(*p, soft=.5), tone(t + .18 * s.L, 'teal'))
    for p in ((a, b), (a, c), (b, c), (a, d), (b, d), (c, d)): s.put(s.line(*p, wide=1), (200, 255, 236))
    return s.glow(264, 54, 60, '60ffe0', .35)

ALL = [AurigaAdrift, AurigaGasGiant, AurigaThirdPlanet, AurigaLifeboats, AurigaCaches, EvaluatorContact, EvaluatorConstruct, FederationArrival, FederationContact, Koan3, Koan4, Koan5,
       OlvirInSpace, OthersApproach, OthersAtLuna, OthersIntercept, OthersSighted, TheOthersArrive, spaceshiplaunched, spaceshipintercepted, ScavengerContact]
