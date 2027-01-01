"""python vesta.py: Vesta, the guide, as an advisor's portrait of 1991 (40 x 60) into resources/people/vesta.png.
The keeper of the hearth under a white veil with a gold band, the night sky behind her."""
import os
import numpy as np
import soft
from soft import Soft, ramp
soft.S = S = 8
NIGHT = ramp('04081c 0c1438 182458 2c4080 4868a8')
CLOTH = ramp('50486c 7c7498 a8a4c0 ccc8dc e8e4f0 f8f8fc')
HAIR = ramp('180804 38140a 602810 8c4418 b46828')
SKIN = ramp('50281c 7c4830 a86c4c c89070 e0b090 f0ccb0 fce4d0')
LINE = (48, 20, 16)

def vesta():
    s = Soft(40, 60); every = s.box(0, 0, 40, 60)
    s.fade(every, NIGHT, (0, 0), (12, 60), .15, .85, .05)
    for x, y, big in ((4, 5, 1), (9, 12, 0), (34, 4, 0), (36, 15, 1), (3, 21, 0), (31, 9, 0), (6, 30, 0), (37, 26, 0), (13, 3, 0)):
        s.put(s.box(x, y, 1, 1), (252, 252, 252) if big else (150, 176, 224))
    veil = s.poly([(20, 4), (28, 7), (32, 15), (33, 26), (34, 36), (38, 44), (40, 52), (40, 62), (0, 62), (0, 52), (2, 44), (6, 36), (7, 26), (8, 15), (12, 7)], True)
    s.round(veil, CLOTH, 7, .0, 1.); s.edge(veil, (60, 52, 96), .6)
    hair = s.poly([(20, 8), (26, 10.5), (29, 17), (29, 28), (27.5, 35), (12.5, 35), (11, 28), (11, 17), (14, 10.5)], True); s.round(hair, HAIR, 5, .1, .9)
    neck = s.poly([(16.6, 30), (23.4, 30), (23.8, 38), (27, 42), (20, 46), (13, 42), (16.2, 38)], True); s.round(neck, SKIN, 5, .05, .75)
    s.flat(s.ell(20.5, 34.6, 4.4, 2.2), SKIN, .18, .6)
    face = s.poly([(20, 12.4), (25, 14.4), (27, 20), (26.5, 26), (24, 31.4), (20, 34.2), (16, 31.4), (13.5, 26), (13, 20), (15, 14.4)], True)
    s.round(face, SKIN, 9, .34, 1.12, .02); s.flat(s.ell(25.4, 26, 2.6, 7) * face, SKIN, .5, .5)
    # parted hair over the forehead, and the gold band with its flame
    for m in (-1, 1): s.round(s.poly([(20, 10.6), (20 + m * 5, 11.6), (20 + m * 7.8, 17), (20 + m * 7.6, 24), (20 + m * 6.3, 20), (20 + m * 3.6, 15.6), (20, 13.8)], True), HAIR, 3, .2, 1.)
    s.stroke_ = s.stroke([(11.6, 15.4), (15, 11.6), (20, 10.2), (25, 11.6), (28.4, 15.4)], 1.9); s.round(s.stroke_, 'gold', 2, .2, 1.)
    s.put(s.poly([(20, 5.2), (22, 8.6), (21.4, 11.4), (18.6, 11.4), (18, 8.6)], True), (232, 96, 24)); s.put(s.poly([(20, 7.4), (21, 9.6), (20, 11.2), (19, 9.6)], True), (252, 224, 96))
    for m in (-1, 1):   # brows, lids, eyes
        x = 20 + m * 3.3
        s.put(s.stroke([(x - m * 1.7, 19.9), (x + m * .2, 19), (x + m * 2, 19.9)], .75), (72, 32, 20))
        s.put(s.ell(x, 21.8, 1.9, 1.05), (248, 244, 240)); s.put(s.ell(x, 21.7, .95, 1.05), (40, 88, 136)); s.put(s.ell(x, 21.7, .5, .6), (8, 12, 24))
        s.put(s.stroke([(x - 1.9, 21.5), (x, 20.6), (x + 1.9, 21.5)], .6), LINE)
    s.flat(s.stroke([(20.7, 21), (21.1, 25), (20.9, 26.6)], .8), SKIN, .55, .7); s.flat(s.ell(19.9, 25.6, .7, 1), SKIN, 1., .6); s.put(s.stroke([(18.9, 27), (20, 27.4), (21.1, 27)], .5), (168, 104, 80))
    s.put(s.poly([(16.8, 29.5), (19, 28.5), (20, 28.9), (21, 28.5), (23.2, 29.5), (20, 31.4)], True), (196, 52, 52)); s.put(s.stroke([(17.3, 29.6), (20, 29.8), (22.7, 29.6)], .45), (120, 20, 28))
    s.flat(s.ell(16, 26.6, 1.8, 1.4), 'red', .8, .22); s.flat(s.ell(24, 26.6, 1.8, 1.4), 'red', .8, .22)
    # the veil falls over the shoulders, with a purple hem, over a white gown
    gown = s.poly([(13, 42), (20, 47), (27, 42), (33, 47), (35, 62), (5, 62), (7, 47)], True); s.round(gown, CLOTH, 6, .15, 1.05)
    for a, b in (((14, 45), (12, 60)), ((18, 48), (17.4, 60)), ((23, 48), (23.4, 60)), ((27, 45), (29, 60))): s.flat(s.stroke([a, b], .9), CLOTH, .25, .55)
    for m in (-1, 1): s.round(s.stroke([(20 + m * 9.6, 34), (20 + m * 10.2, 42), (20 + m * 12.4, 49), (20 + m * 13, 61)], 1.5), 'violet', 2, .0, .6)
    s.round(s.ring(20, 45.6, 3, 3, 1), 'gold', 2, .2, 1.); s.put(s.poly([(20, 43.4), (21.3, 46), (20, 47.4), (18.7, 46)], True), (240, 120, 32))
    return s

if __name__ == '__main__':
    im = vesta().picture(90)
    im.putalpha(255)
    for x in range(40):
        for y in range(60):
            if x in (0, 39) or y in (0, 59): im.putpixel((x, y), (132, 48, 4, 255))   # the frame of the others
    im.save(os.path.join(os.path.dirname(__file__), '../../resources/people/vesta.png'), optimize=True)
