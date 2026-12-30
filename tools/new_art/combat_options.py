"""Draws the possibilities for the Combat Analysis window to choose from: ten pictures of the
strengths and rolls, ten marks for winner and loser. Usage:
python combat_options.py <civ 1 folder> <battle_1991_most.ppm of CombatAnalysisTests> <output folder>"""
import math, sys
from PIL import Image, ImageDraw

SRC, SHOT, OUT = sys.argv[1:4]
raw = open(SRC + '/FONTS.CV', 'rb').read()
shot = Image.open(SHOT).convert('RGB')
GREEN, RED, INK, DIM, LIGHT = (40, 121, 0), (150, 28, 20), (0, 0, 0), (84, 84, 84), (208, 208, 208)
PALE_G, PALE_R, BLUE, GOLD, WHITE = (150, 178, 136), (190, 142, 138), (56, 80, 184), (206, 158, 40), (244, 244, 244)
A, D, RA, RD = 128, 216, 51, 10          # the battle in the picture: Cannon wins
W, H, Z = 176, 74, 3

off = raw[2] | raw[3] << 8
first, last, per, top, bottom = raw[off - 8], raw[off - 7], raw[off - 6], raw[off - 5], raw[off - 4]
rows, letters = 1 + bottom - top, 1 + last - first
def text(im, x, y, s, c=INK, right=False, centre=False):
    ws = [raw[off - 8 - letters + ord(ch) - first] + 1 for ch in s]
    if right: x -= sum(ws)
    if centre: x -= sum(ws) // 2
    for ch, w in zip(s, ws):
        k = ord(ch) - first
        for j in range(rows):
            for i in range(w - 1):
                if raw[off + (j * letters + k) * per + i // 8] & 0x80 >> i % 8 and 0 <= x + i < im.width and 0 <= y + j < im.height:
                    im.putpixel((x + i, y + j), c)
        x += w

patch = shot.crop((236, 155, 284, 171))
def stone(w=W, h=H):
    im = Image.new('RGB', (w, h))
    for y in range(0, h, 16):
        for x in range(0, w, 48): im.paste(patch, (x, y))
    d = ImageDraw.Draw(im); d.rectangle((0, 0, w - 1, h - 1), outline=DIM)
    return im, d
cannon, musket = shot.crop((31, 51, 47, 67)), shot.crop((163, 51, 179, 67))
grey = lambda im: im.convert('L').convert('RGB')

def head(im, y=6):
    im.paste(cannon, (6, y)); im.paste(musket, (6, y + 32))

def bars(im, d):
    head(im)
    for y, s, r, c in ((8, A, RA, GREEN), (40, D, RD, RED)):
        n = s * 120 // 216
        d.rectangle((28, y, 28 + n, y + 9), fill=LIGHT, outline=INK)
        m = 28 + r * 120 // 216
        d.rectangle((29, y + 1, m, y + 8), fill=c); d.line((m, y - 3, m, y + 12), fill=INK)
        text(im, m, y + 13, str(r), c, centre=True); text(im, 172, y + 1, str(s), right=True)
def ruler(im, d):
    d.line((12, 38, 164, 38), fill=INK)
    for v in range(0, 217, 27):
        x = 12 + v * 152 // 216; d.line((x, 35, x, 41), fill=INK)
    for v, s in ((0, '0'), (128, '128'), (216, '216')): text(im, min(160, max(14, 12 + v * 152 // 216)), 44, s, centre=True)
    for r, u, c in ((RA, cannon, GREEN), (RD, musket, RED)):
        x = 12 + r * 152 // 216; im.paste(u, (x - 8, 8)); d.polygon(((x - 3, 27), (x + 3, 27), (x, 33)), fill=c)
        text(im, x + 10, 12, str(r), c)
    text(im, 88, 60, 'The higher roll wins', centre=True)
def tug(im, d):
    im.paste(cannon, (6, 26)); im.paste(musket, (154, 26))
    m = 26 + 124 * 29 // 100
    d.rectangle((26, 28, 150, 40), fill=RED, outline=INK); d.rectangle((27, 29, m, 39), fill=GREEN)
    d.line((m, 24, m, 44), fill=WHITE); text(im, 27, 14, '29%', GREEN); text(im, 150, 14, '71%', RED, right=True)
    text(im, 88, 50, 'Chance before the battle', centre=True)
def pie(im, d):
    d.pieslice((56, 6, 116, 66), 0, 360, fill=RED, outline=INK); d.pieslice((56, 6, 116, 66), -90, -90 + 104, fill=GREEN, outline=INK)
    im.paste(musket, (16, 14)); im.paste(cannon, (140, 14)); text(im, 24, 36, '71%', RED, centre=True); text(im, 148, 36, '29%', GREEN, centre=True)
def columns(im, d):
    for x, s, r, u, c in ((44, A, RA, cannon, GREEN), (112, D, RD, musket, RED)):
        h = s * 56 // 216; f = max(1, r * 56 // 216)
        d.rectangle((x, 66 - h, x + 16, 66), fill=LIGHT, outline=INK); d.rectangle((x + 1, 66 - f, x + 15, 65), fill=c)
        im.paste(u, (x - 22, 50)); text(im, x + 20, 66 - h, str(s)); text(im, x + 20, 58, str(r), c)
def scale(im, d):
    d.polygon(((80, 68), (96, 68), (90, 60), (86, 60)), fill=GOLD, outline=INK); d.line((88, 60, 88, 14), fill=INK, width=2)
    d.line((42, 28, 134, 10), fill=INK, width=2)
    for x, y, u, r, c in ((42, 28, cannon, RA, GREEN), (134, 10, musket, RD, RED)):
        d.line((x, y, x - 14, y + 24), fill=DIM); d.line((x, y, x + 14, y + 24), fill=DIM)
        d.chord((x - 16, y + 16, x + 16, y + 32), 0, 180, fill=GOLD, outline=INK); im.paste(u, (x - 8, y + 8)); text(im, x + 20 if x > 88 else x - 34, y + 14, str(r), c)
def dice(im, d):
    for x, r, u, c in ((30, RA, cannon, GREEN), (106, RD, musket, RED)):
        d.polygon(((x, 20), (x + 8, 12), (x + 42, 12), (x + 34, 20)), fill=WHITE, outline=INK)
        d.polygon(((x + 34, 20), (x + 42, 12), (x + 42, 46), (x + 34, 54)), fill=(160, 160, 160), outline=INK)
        d.rectangle((x, 20, x + 34, 54), fill=(228, 228, 220), outline=INK)
        text(im, x + 18, 34, str(r), c, centre=True); im.paste(u, (x - 22, 38))
    text(im, 48, 60, 'of 128', centre=True); text(im, 124, 60, 'of 216', centre=True)
def icons(im, d):
    head(im)
    for y, s, r, c in ((6, A, RA, GREEN), (38, D, RD, RED)):
        for k in range(s // 8):
            x, v = 28 + k % 14 * 9, y + k // 14 * 12; f = c if k * 8 < r else (176, 176, 176)
            if y == 6:
                d.line((x + 1, v + 8, x + 6, v + 1), fill=INK if f != c else c, width=2); d.line((x, v + 5, x + 4, v + 9), fill=INK)
            else: d.polygon(((x, v), (x + 6, v), (x + 6, v + 5), (x + 3, v + 9), (x, v + 5)), fill=f, outline=INK)
        text(im, 172, y + 4, str(r), c, right=True)
def dials(im, d):
    for x, s, r, u, c in ((46, A, RA, cannon, GREEN), (130, D, RD, musket, RED)):
        d.pieslice((x - 32, 8, x + 32, 72), 180, 360, fill=WHITE, outline=INK)
        for k in range(7):
            a = math.pi * k / 6; d.line((x - 28 * math.cos(a), 40 - 28 * math.sin(a), x - 31 * math.cos(a), 40 - 31 * math.sin(a)), fill=INK)
        a = math.pi * r / 216; d.line((x, 40, x - 26 * math.cos(a), 40 - 26 * math.sin(a)), fill=c, width=2)
        e = math.pi * s / 216; d.line((x - 22 * math.cos(e), 40 - 22 * math.sin(e), x - 31 * math.cos(e), 40 - 31 * math.sin(e)), fill=BLUE, width=2)
        im.paste(u, (x - 26, 48)); text(im, x - 4, 52, str(r), c)
def stacked(im, d):
    head(im)
    for y, parts, r, c in ((8, ((64, BLUE), (64, GOLD)), RA, GREEN), (40, ((24, BLUE), (24, (96, 140, 60)), (96, (136, 104, 84)), (72, GOLD)), RD, RED)):
        x = 28
        for n, col in parts:
            w = n * 120 // 216; d.rectangle((x, y, x + w, y + 9), fill=col, outline=INK); x += w
        m = 28 + r * 120 // 216; d.polygon(((m - 3, y + 15), (m + 3, y + 15), (m, y + 11)), fill=c); text(im, m + 6, y + 12, str(r), c)
        text(im, 172, y + 1, str(A if y == 8 else D), right=True)

def side(im, d, x, won, unit=None, name=INK, number=None):
    u, n, s, r = (cannon, 'Cannon', A, RA) if x < 80 else (musket, 'Musketeers', D, RD)
    im.paste(unit or u, (x + 4, 8)); text(im, x + 22, 13, n, name)
    text(im, x + 4, 34, 'Strength'); text(im, x + 80, 34, str(s), right=True)
    text(im, x + 4, 50, 'Rolled'); text(im, x + 80, 50, str(r), number or (GREEN if won else RED), right=True)
def both(im, d, **k): side(im, d, 2, True, **k); side(im, d, 90, False, **k)
def box(d, x, y, x2, y2, c, w=2): d.rectangle((x, y, x2, y2), outline=c, width=w)
def m_frame(im, d):
    side(im, d, 2, True); side(im, d, 90, False, unit=grey(musket), name=DIM); box(d, 2, 3, 85, 86, GREEN); box(d, 89, 3, 173, 86, RED)
def m_unit(im, d): both(im, d); box(d, 4, 6, 23, 25, GREEN); box(d, 92, 6, 111, 25, RED)
def m_number(im, d): both(im, d); box(d, 64, 46, 85, 60, GREEN); box(d, 152, 46, 173, 60, RED)
def m_ground(im, d):
    d.rectangle((2, 3, 86, 86), fill=PALE_G); d.rectangle((89, 3, 173, 86), fill=PALE_R); both(im, d)
def m_name(im, d):
    d.rectangle((2, 6, 86, 25), fill=GREEN); d.rectangle((89, 6, 173, 25), fill=RED); both(im, d, name=WHITE)
def m_tick(im, d):
    both(im, d)
    d.line((36, 72, 42, 79), fill=GREEN, width=3); d.line((42, 79, 56, 66), fill=GREEN, width=3)
    d.line((124, 68, 136, 80), fill=RED, width=3); d.line((136, 68, 124, 80), fill=RED, width=3)
def m_wreath(im, d):
    both(im, d)
    for k in range(-3, 4):
        for _ in (0,):
            a = math.radians(90 + k * 40); x, y = 44 + 10 * math.cos(a), 73 + 10 * math.sin(a); d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=GREEN, outline=(20, 86, 0))
    x = 132; d.ellipse((x - 6, 66, x + 6, 76), fill=WHITE, outline=INK); d.rectangle((x - 3, 75, x + 3, 79), fill=WHITE, outline=INK)
    d.rectangle((x - 4, 70, x - 2, 72), fill=INK); d.rectangle((x + 2, 70, x + 4, 72), fill=INK); d.line((x, 76, x, 79), fill=INK)
def stamp(im, x, y, s, c):
    t = Image.new('RGBA', (74, 16), (0, 0, 0, 0)); d = ImageDraw.Draw(t); w = sum(raw[off - 8 - letters + ord(ch) - first] + 1 for ch in s)
    d.rectangle((0, 0, w + 7, 14), outline=c + (255,), width=2)
    g = Image.new('RGB', t.size, (1, 2, 3)); text(g, 4, 4, s, c)
    for j in range(16):
        for i in range(74):
            if g.getpixel((i, j)) != (1, 2, 3): t.putpixel((i, j), c + (255,))
    t = t.rotate(12, expand=True); im.paste(t, (x, y), t)
def m_stamp(im, d): both(im, d); stamp(im, 14, 58, 'VICTORY', GREEN); stamp(im, 98, 58, 'DEFEATED', RED)
def m_relief(im, d):
    d.rectangle((2, 3, 86, 86), fill=(172, 172, 172)); d.rectangle((89, 3, 173, 86), fill=(112, 112, 112))
    for x, a, b in ((2, WHITE, (60, 60, 60)), (89, (50, 50, 50), LIGHT)):
        for i in (0, 1): d.line((x + i, 86 - i, x + i, 3 + i, x + 84 - i, 3 + i), fill=a); d.line((x + i, 86 - i, x + 84 - i, 86 - i, x + 84 - i, 3 + i), fill=b)
    both(im, d)
def m_flag(im, d):
    both(im, d)
    for x, c in ((40, (0, 200, 216)), (128, WHITE)):
        y = 64; d.line((x, y, x, y + 18), fill=INK, width=1); d.polygon(((x + 1, y), (x + 13, y + 2), (x + 12, y + 9), (x + 1, y + 8)), fill=c, outline=INK)

def sheet(name, options):
    rows_ = (len(options) + 1) // 2; ch = 14
    o = Image.new('RGB', (2 * W + 18, rows_ * (H + ch + 4) + 6), (24, 24, 32))
    for k, (label, draw) in enumerate(options):
        im, d = stone(W, H); draw(im, d); x, y = 6 + k % 2 * (W + 6), 4 + k // 2 * (H + ch + 4)
        text(o, x, y + 3, label, WHITE); o.paste(im, (x, y + ch))
    o.resize((o.width * Z, o.height * Z), 0).save(f'{OUT}/{name}.png')
sheet('combat_numbers', [('1  Two bars', bars), ('2  One ruler', ruler), ('3  Tug-of-war', tug), ('4  Pie', pie), ('5  Columns', columns),
    ('6  Balance scale', scale), ('7  Dice', dice), ('8  Swords and shields', icons), ('9  Dials', dials), ('10  Bonuses stacked', stacked)])
H = 90
sheet('combat_winner', [('A  Frame around the side', m_frame), ('B  Frame around the unit', m_unit), ('C  Frame around the roll', m_number), ('D  Coloured ground', m_ground),
    ('E  Coloured name', m_name), ('F  Tick and cross', m_tick), ('G  Wreath and skull', m_wreath), ('H  Stamps', m_stamp), ('I  Raised and sunken', m_relief), ('J  Flags', m_flag)])
