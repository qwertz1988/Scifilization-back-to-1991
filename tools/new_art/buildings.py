"""Buildings that the 1991 game did not have, 49x49 like its own."""
from paint import *

def new(lawn=True):
    p = Paint(49, 49)
    if lawn: p.grass()
    return p

def Harbour():
    p = new(False); p.water(0, 33, 49, 16)
    p.box(2, 39, 20, 9, 9, 'orange', 'red', front=(.7, .5)); p.windows(5, 32, 4, 1, 4, 4, 2, 3); p.side_windows(22, 32, 3, 1, 3, 1, 3)
    p.rect(0, 39, 33, 2, 'brown', .8, .6); p.windows(1, 41, 6, 1, 6, 1, 1, 6, R['brown'][1])
    p.poly([(25, 41), (47, 41), (43, 46), (28, 46)], 'brown', .7, .3); p.line(24, 40, 47, 40, R['sand'][4])
    p.line(36, 14, 36, 40, R['brown'][2]); p.poly([(37, 16), (47, 36), (37, 37)], 'white', 1, .6); p.poly([(35, 20), (35, 37), (27, 37)], 'white', .8, .5)
    return p

def Hospital():
    p = new(); p.box(3, 47, 28, 24, 12, 'white', 'white', front=(.95, .8), dark=(.45, .25))
    p.windows(5, 26, 3, 5, 4, 4, 2, 2); p.windows(21, 26, 3, 5, 4, 4, 2, 2); p.side_windows(31, 26, 5, 5, 2, 4, 2)
    p.rect(15, 27, 4, 12, 'red', .75); p.rect(11, 31, 12, 4, 'red', .75); p.rect(14, 42, 6, 5, GLASS); p.rect(12, 41, 10, 1, 'red', .6)
    p.ball(26, 17, 5, 2, 'grey'); p.line(24, 17, 28, 17, W)
    return p

def PoliceStation():
    p = new(); p.box(3, 47, 28, 18, 12, 'blue', 'grey', front=(.6, .45), dark=(.25, .1), top=(.8, .6))
    p.windows(5, 32, 7, 2, 4, 6, 2, 3, LIT); p.side_windows(31, 32, 5, 2, 2, 6, 3, LIT); p.rect(13, 41, 8, 6, K); p.rect(14, 42, 6, 5, 'sand', .8)
    p.rect(8, 29, 18, 2, 'white', 1); p.tube(20, 16, 3, 6, 'grey'); p.ball(21.5, 15, 3.5, 5, 'blue', True, .3); p.dot(20, 12, W); p.rect(18, 15, 7, 1, 'grey', .5)
    for x in (10, 23): p.ball(x, 42, 2, 2, 'gold'); p.line(x, 44, x, 46, K)
    return p

def SewerSystem():
    p = new(False)
    p.rect(0, 14, 49, 4, 'lawn', .7, .3); p.rect(0, 18, 49, 31, 'brown', .55, .25); 
    for i in range(0, 49, 7):
        for j in range(20, 49, 6): p.dot(i + j % 5, j, R['brown'][4])
    p.ball(25, 35, 17, 14, 'stone', lo=.25, hi=.9); p.ball(25, 35, 13, 10, 'dark', lo=.0, hi=.25)
    for a in range(0, 360, 24): p.line(25 + 13 * math.cos(math.radians(a)), 35 + 10 * math.sin(math.radians(a)), 25 + 16 * math.cos(math.radians(a)), 35 + 13 * math.sin(math.radians(a)), R['stone'][1])
    p.poly([(14, 40), (36, 40), (31, 45), (19, 45)], 'green', .9, .4); p.poly([(19, 45), (31, 45), (34, 49), (16, 49)], 'green', .7, .3)
    p.ball(25, 14, 6, 2, 'grey', lo=.3); p.box(3, 14, 6, 7, 3, 'orange', 'red'); p.box(35, 14, 7, 9, 3, 'sand', 'orange')
    return p

def Shipyard():
    p = new(False); p.water(0, 40, 49, 9)
    p.rect(0, 38, 49, 3, 'stone', .7, .4)
    p.poly([(5, 27), (44, 27), (39, 38), (10, 38)], 'grey', .65, .25); p.rect(6, 27, 38, 2, 'red', .7); p.box(17, 27, 12, 5, 4, 'white'); p.windows(18, 23, 4, 1, 3, 1, 1, 1)
    p.tube(22, 12, 3, 7, 'red'); 
    for x in (3, 43): p.line(x, 6, x, 38, R['gold'][2], 2)
    p.rect(1, 5, 47, 3, 'gold', .8, .5)
    for x in range(2, 47, 4): p.dot(x, 6, K)
    p.line(33, 8, 33, 20, K); p.rect(31, 20, 5, 3, 'orange', .7)
    for x in (12, 20, 28, 36): p.line(x, 38, x, 32, R['brown'][2])
    return p

def Observatory():
    p = new(); p.box(4, 47, 26, 13, 12, 'stone', 'stone', front=(.85, .65)); p.windows(7, 38, 3, 1, 9, 1, 3, 5); p.side_windows(30, 38, 3, 1, 4, 1, 4)
    p.tube(11, 22, 20, 7, 'white'); p.ball(21, 23, 12, 14, 'white', True, .2); p.poly([(20, 10), (24, 9), (28, 21), (23, 22)], 'dark', .4, .1)
    p.line(23, 16, 33, 5, R['grey'][3], 3); p.line(31, 5, 35, 8, K); p.line(23, 15, 32, 5, W)
    return p

def SamBattery():
    p = new(); p.box(6, 45, 24, 6, 10, 'green', front=(.6, .4), top=(.8, .5)); p.windows(8, 41, 5, 1, 5, 1, 3, 2, K)
    for i in range(3):
        x = 9 + i * 8; p.line(x, 34, x + 13, 13, R['grey'][1], 5); p.line(x + 1, 33, x + 13, 13, R['white'][4], 2); p.line(x + 13, 13, x + 16, 9, R['red'][3], 2); p.line(x - 2, 30, x + 1, 36, R['grey'][3], 2)
    p.line(6, 36, 34, 36, K); p.tube(38, 22, 2, 16, 'grey'); p.ball(39, 20, 5, 4, 'grey', lo=.2); p.dot(39, 19, FIRE)
    return p

def CivicMonument():
    p = new(); p.box(3, 47, 30, 4, 10, 'stone', front=(.8, .6)); p.box(7, 40, 23, 24, 7, 'white', 'stone', front=(.95, .75), dark=(.5, .3))
    p.rect(14, 25, 9, 15, 'dark', .3); p.ball(18.5, 26, 4.5, 6, 'dark', True, 0, .4); p.rect(6, 19, 25, 2, 'gold', .8, .5); p.rect(8, 23, 21, 1, 'stone', .4)
    p.windows(9, 26, 2, 1, 16, 1, 3, 11, R['stone'][4])
    p.ball(19, 12, 4, 3, 'gold', lo=.2); p.line(16, 14, 23, 14, R['gold'][1]); p.line(20, 4, 20, 9, R['gold'][3], 2); p.poly([(21, 5), (28, 2), (24, 8)], 'gold', .9, .4); p.poly([(20, 5), (13, 2), (17, 8)], 'gold', .9, .5)
    return p

def ResearchGrant():
    p = new(False)
    p.poly([(6, 6), (37, 3), (43, 40), (12, 44)], 'sand', 1, .75); p.poly([(37, 3), (39, 4), (45, 41), (43, 41)], 'brown', .6)
    for i in range(6): p.line(12 + i * .8, 12 + i * 4, 33 + i * .7, 10 + i * 4, R['brown'][2])
    p.ball(33, 36, 6, 6, 'red', lo=.3); p.ball(33, 36, 3, 3, 'red', lo=.6); p.poly([(29, 40), (33, 41), (30, 48), (28, 45)], 'red', .6); p.poly([(34, 41), (37, 40), (39, 47), (36, 46)], 'red', .4)
    p.poly([(4, 27), (11, 28), (10, 46), (5, 46)], 'ice', .9, .5); p.rect(5, 37, 6, 8, 'teal', .8, .4); p.rect(6, 20, 3, 8, 'ice', .9, .5); p.rect(5, 19, 5, 1, W)
    return p

def InfrastructureBond():
    p = new(False)
    p.poly([(3, 12), (42, 8), (46, 33), (7, 38)], 'green', .95, .6); p.path([(5, 14), (41, 10), (44, 32), (8, 36), (5, 14)], R['green'][1])
    p.ball(24, 23, 8, 8, 'sand', lo=.4); p.poly([(18, 26), (31, 25), (31, 19), (18, 20)], 'orange', .6, .3); p.path([(16, 26), (20, 18), (24, 25), (28, 17), (32, 24)], R['red'][2]); p.line(16, 26, 32, 25, R['red'][1])
    for x, y in ((9, 16), (38, 14), (11, 32), (39, 29)): p.ball(x, y, 2.5, 2.5, 'gold')
    for i in range(4): p.ball(12, 45 - i * 2, 7, 3, 'gold', lo=.1)
    for i in range(6): p.ball(36, 45 - i * 2, 7, 3, 'gold', lo=.1)
    return p

def SurplusDepot():
    p = new(); p.box(18, 46, 15, 15, 10, 'red', 'brown', front=(.8, .6)); p.poly([(17, 31), (25, 24), (34, 31)], 'grey', .8, .5); p.poly([(25, 24), (35, 14), (45, 21), (34, 31)], 'grey', .6, .3)
    p.rect(22, 37, 7, 9, 'brown', .7); p.path([(22, 37), (28, 45)], W); p.path([(28, 37), (22, 45)], W)
    for x in (3, 11): p.tube(x, 17, 8, 30, 'white'); p.ball(x + 4, 18, 4, 5, 'grey', True); [p.line(x, y, x + 7, y, R['white'][1]) for y in range(23, 46, 5)]
    for x, y in ((33, 45), (38, 45), (35, 41)): p.ball(x + 2, y, 3, 3, 'sand', lo=.2); p.dot(x + 2, y - 3, R['brown'][1])
    return p

def CarbonCapture():
    p = new(); p.box(2, 46, 32, 20, 11, 'grey', 'grey', 'white', front=(.7, .55))
    for i in range(3): x = 8 + i * 10; p.ball(x, 36, 4.6, 7.5, 'dark', lo=.1, hi=.6); p.line(x - 3, 31, x + 3, 41, R['grey'][4]); p.line(x + 3, 31, x - 3, 41, R['grey'][4]); p.ball(x, 36, 1.5, 1.5, 'grey')
    for i in range(4): p.tube(9 + i * 8, 13, 5, 7, 'teal')
    p.path([(36, 40), (43, 40), (43, 48)], R['green'][3], 2); p.poly([(5, 13), (9, 3), (16, 4), (13, 10)], 'green', .9, .4); p.line(5, 13, 13, 5, R['green'][1])
    return p

def SeaPlatform():
    p = new(False); p.water(0, 38, 49, 11)
    for x in (8, 19, 30, 40): p.tube(x, 30, 3, 13, 'grey')
    p.line(9, 41, 21, 31, R['grey'][2]); p.line(31, 41, 42, 31, R['grey'][2]); p.box(3, 32, 34, 4, 9, 'orange', front=(.8, .5), top=(.7, .4))
    p.ball(16, 28, 9, 13, 'teal', True, .25); p.line(16, 15, 16, 27, R['teal'][5]); p.path([(8, 22), (24, 22)], R['teal'][1]); p.box(27, 28, 7, 11, 5, 'white'); p.windows(28, 19, 3, 3, 2, 3, 1, 1)
    p.line(41, 4, 41, 24, R['red'][3]); [p.dot(41, y, W) for y in range(5, 24, 4)]; p.ball(6, 44, 3, 1.5, 'green'); p.ball(26, 46, 4, 1.5, 'green')
    return p

def MissionControl():
    p = new(); p.box(2, 47, 26, 12, 11, 'white', 'white', front=(.9, .75), dark=(.4, .2)); p.windows(4, 38, 8, 2, 3, 4, 2, 2)
    p.line(20, 28, 15, 17, R['grey'][2], 2); p.ball(12, 13, 10, 8, 'white', lo=.15); p.ball(10, 11, 7, 5, 'grey', lo=.2, hi=.7); p.line(10, 11, 3, 4, R['red'][3]); p.dot(3, 4, FIRE)
    p.tube(38, 14, 5, 27, 'white'); p.cone(40.5, 5, 14, 2.6, 'red'); p.rect(38, 24, 5, 2, 'blue', .5); p.poly([(38, 34), (35, 41), (38, 41)], 'red', .6); p.poly([(43, 34), (46, 41), (43, 41)], 'red', .4)
    p.ball(40.5, 43, 5, 3, 'orange', lo=.5)
    return p

def ExchangeCenter():
    p = new(); p.box(3, 47, 28, 10, 12, 'stone', front=(.85, .7)); p.windows(6, 39, 4, 1, 6, 1, 4, 8, R['dark'][1])
    p.ball(21, 27, 15, 14, 'purple', True, .3); p.ring(21, 27, 15, 14, 'gold', 1, 180, 360, .8); p.line(21, 13, 21, 26, R['gold'][3])
    p.ball(14, 22, 2.5, 3, 'skin'); p.rect(12, 25, 5, 3, 'blue', .6); p.ball(27, 20, 3, 4, 'teal', lo=.4); p.dot(26, 20, K); p.dot(28, 20, K); p.rect(25, 24, 5, 4, 'green', .7); p.line(17, 25, 24, 24, LIT)
    return p

def NeuralLab():
    p = new(); p.box(3, 47, 28, 14, 12, 'teal', 'teal', 'white', front=(.55, .4), dark=(.25, .1)); p.windows(5, 36, 9, 2, 3, 5, 2, 3, R['teal'][5]); p.side_windows(31, 35, 5, 2, 2, 5, 3, R['teal'][3])
    p.ball(21, 17, 12, 10, 'red', lo=.45, hi=1.05)
    for pts in ([(11, 15), (15, 12), (18, 15), (22, 12), (26, 15), (31, 13)], [(12, 20), (17, 18), (20, 21), (25, 18), (30, 21)], [(21, 8), (20, 12), (22, 17), (20, 26)]): p.path(pts, R['red'][2])
    for x, y in ((8, 10), (34, 9), (37, 20), (6, 22)): p.line(x, y, 21 + (x - 21) * .7, 17 + (y - 17) * .7, R['gold'][3]); p.ball(x, y, 2, 2, 'gold')
    return p

def Xenolab():
    p = new(); p.box(2, 47, 30, 11, 12, 'white', 'white', front=(.9, .7), dark=(.4, .2)); p.windows(4, 39, 9, 1, 3, 1, 2, 4, R['green'][2])
    p.rect(13, 25, 14, 3, 'grey', .5); p.tube(14, 6, 12, 20, 'green', .55, 1.); p.ball(20, 6, 6, 3, 'grey', lo=.3); p.ball(20, 14, 3.5, 4, 'purple', lo=.4); p.dot(18, 14, K); p.dot(21, 14, K)
    p.path([(18, 18), (17, 23)], R['purple'][3]); p.path([(20, 18), (20, 24)], R['purple'][3]); p.path([(22, 18), (23, 23)], R['purple'][3]); p.line(16, 8, 16, 23, W)
    p.tube(33, 22, 5, 8, 'ice'); p.ball(35.5, 30, 5, 5, 'purple', lo=.3); p.line(34, 17, 36, 21, R['ice'][3])
    return p

def BreedingShrine():
    p = new(False); p.ball(24, 40, 23, 8, 'stone', lo=.3); p.ball(24, 39, 19, 6, 'teal', lo=.2, hi=.95)
    for x in (5, 42): p.tube(x, 10, 3, 30, 'stone')
    p.poly([(2, 10), (24, 2), (47, 10), (47, 13), (2, 13)], 'purple', .8, .3); p.line(2, 13, 46, 13, R['gold'][3])
    for x, y in ((14, 22), (24, 27), (34, 21)):
        p.line(x, 13, x, y - 6, K); p.ball(x, y, 4.5, 6, 'gold', lo=.45, hi=1.1); p.ball(x, y + 1, 2, 2.5, 'orange', lo=.3); p.rect(x - 2, y - 7, 4, 1, 'brown', .5)
    for x, y in ((12, 40), (30, 42), (22, 38)): p.line(x, y, x + 4, y, R['teal'][5])
    return p

def CascadeCathedral():
    p = new(); p.box(16, 46, 16, 22, 11, 'stone', 'stone', 'teal', front=(.8, .6), dark=(.45, .25))
    for x in (9, 31): p.tube(x, 14, 6, 33, 'stone'); p.cone(x + 3, 2, 14, 3.6, 'teal'); p.windows(x + 2, 18, 1, 3, 1, 6, 2, 3, R['blue'][1])
    p.poly([(15, 25), (23, 14), (31, 25)], 'stone', .9, .6); p.ball(23, 29, 5, 5, 'blue', lo=.4); p.ring(23, 29, 5, 5, 'gold', 1)
    for x, w in ((21, 4), (5, 3), (38, 3)):
        for y in range(31 if x == 21 else 16, 46): [p.tone(x + i + (y // 9 if x > 30 else -(y // 14) if x < 9 else 0), y, .6 + .4 * ((i + y) % 3 == 0), 'blue') for i in range(w)]
    p.ball(23, 46, 21, 3.5, 'blue', lo=.5, hi=1.1)
    return p

def Palace():
    p = new(); p.box(3, 47, 32, 14, 10, 'white', 'red', 'stone', front=(.95, .8), dark=(.6, .35), top=(.75, .5)); p.windows(5, 37, 10, 2, 3, 5, 1, 3)
    p.box(13, 47, 12, 18, 4, 'white', 'stone', front=(1, .85), dark=(.5, .4)); p.poly([(11, 29), (19, 23), (27, 29)], 'white', 1, .6); [p.line(x, 30, x, 46, R['stone'][3]) for x in (14, 17, 20, 23)]; p.rect(18, 40, 2, 7, 'brown', .4)
    for x in (4, 31): p.tube(x, 24, 5, 10, 'white'); p.ball(x + 2.5, 24, 3.5, 6, 'gold', True, .2); p.line(x + 2, 15, x + 2, 18, R['gold'][2])
    p.line(19, 10, 19, 23, K); p.poly([(20, 10), (28, 12), (20, 15)], 'red', .7)
    return p

def SSStructural():
    p = new(False)
    for y in (13, 33): p.pipe(1, y, 47, 4, 'grey')
    for x in range(2, 46, 11): p.line(x, 17, x + 11, 33, R['grey'][4]); p.line(x + 11, 17, x, 33, R['grey'][2]); p.tube(x, 14, 2, 22, 'white')
    p.tube(45, 14, 2, 22, 'white'); p.rect(19, 21, 10, 9, 'gold', .8, .4); p.rect(21, 23, 6, 5, 'gold', .3)
    return p

def SSComponent():
    p = new(False); p.pipe(12, 14, 24, 20, 'white'); p.rect(16, 14, 2, 20, 'red', .6); p.rect(30, 14, 2, 20, 'grey', .3); p.ball(37, 24, 6, 10, 'grey')
    p.poly([(12, 19), (4, 12), (4, 36), (12, 29)], 'grey', .2, .7); p.ball(3, 24, 4, 9, 'orange', lo=.6)
    p.poly([(20, 14), (24, 3), (31, 3), (27, 14)], 'blue', .7, .3); p.poly([(20, 34), (24, 46), (31, 46), (27, 34)], 'blue', .5, .2)
    return p

def SSModule():
    p = new(False); p.pipe(6, 16, 32, 18, 'white'); p.ball(38, 25, 7, 9, 'white', lo=.2); p.ball(7, 25, 4, 9, 'grey'); 
    for x in (12, 19, 26): p.ball(x + 2, 25, 2.5, 2.5, 'blue', lo=.3)
    p.rect(9, 18, 1, 14, 'red', .6); p.rect(33, 18, 1, 14, 'red', .6)
    for y in (2, 38): p.rect(12, y, 20, 8, 'blue', .5, .2); [p.line(x, y, x, y + 7, R['ice'][2]) for x in range(12, 33, 4)]; p.line(12, y + 4, 31, y + 4, R['ice'][2])
    p.line(22, 10, 22, 15, K); p.line(22, 34, 22, 38, K); p.ring(41, 25, 4, 5, 'grey', 1)
    return p

ALL = {n: f for n, f in list(globals().items()) if callable(f) and n[0].isupper() and getattr(f, '__module__', '') == __name__ and n != 'ALL'}
