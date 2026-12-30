"""The two letters that SCIFILIZATION needs and CIVILIZATION lacks, drawn for the title.
Writes src/Original/TitleLetters.cs.  # face, o lit edge, x shaded edge.
Run: python -B tools/new_art/title.py"""
import math, os
from PIL import Image, ImageDraw
H, K = 57, 16          # rows of a letter (the first and last are overshoot), supersampling

def mask(w, paint):
    im = Image.new('L', (w * K, H * K)); paint(ImageDraw.Draw(im))
    im = im.resize((w, H), Image.BOX)
    return [[im.getpixel((x, y)) > 118 for x in range(w)] for y in range(H)]

def poly(d, pts): d.polygon([(x * K, y * K) for x, y in pts], fill=255)

def curve(d, pts, width):
    """A round pen along Bezier pieces; width(t) over the whole way."""
    n = (len(pts) - 1) // 3
    for i in range(n):
        a, b, c, e = pts[3 * i:3 * i + 4]
        for s in range(400):
            t = s / 400; u = 1 - t
            x, y = (u**3 * a[k] + 3 * u * u * t * b[k] + 3 * u * t * t * c[k] + t**3 * e[k] for k in (0, 1))
            r = width((i + t) / n) / 2
            d.ellipse([(x - r) * K, (y - r) * K, (x + r) * K, (y + r) * K], fill=255)

def s(d):
    pts = [(21.2, 13), (20.5, 6), (17, 1.4), (12.2, 1.4), (7, 1.4), (4.6, 7), (4.6, 13), (4.6, 23), (19.4, 32), (19.4, 43),
           (19.4, 50), (16.5, 55.6), (11.6, 55.6), (6.5, 55.6), (3.2, 50), (2.4, 42.5)]
    def width(t):
        return 2.6 + 5.3 * math.exp(-((t - 0.5) / 0.2) ** 4)
    curve(d, pts, width)
    poly(d, [(20.4, 0.6), (22.2, 0.6), (22.2, 18), (20.8, 18), (20, 9)])          # the beaks, as on the C
    poly(d, [(1.4, 38.5), (2.8, 38.5), (3.8, 48), (3.2, 56.4), (1.4, 56.4)])

def f(d):
    poly(d, [(0.4, 1), (25.6, 1), (25.6, 16), (24.4, 16), (22.6, 8.5), (18, 4), (13, 3.4), (12, 4), (12, 51), (16, 55), (16, 56), (0.4, 56), (0.4, 55), (4.6, 51), (4.6, 5), (0.4, 2)])
    poly(d, [(12, 26.2), (17, 26.2), (19.2, 21), (20.4, 21), (20.4, 35), (19.2, 35), (17, 29), (12, 29)])

def lit(m):
    h, w = len(m), len(m[0]); at = lambda x, y: 0 <= x < w and 0 <= y < h and m[y][x]
    rows = []
    for y in range(h):
        r = ''
        for x in range(w):
            if not m[y][x]: r += '.'
            elif not at(x - 1, y) or not at(x, y - 1): r += 'o'
            elif not at(x + 1, y) or not at(x, y + 1): r += 'x'
            else: r += '#'
        rows.append(r)
    return rows

out = '''// Scifilization, original-graphics fork. GPL-3.0-or-later, see LICENSE and NOTICE.
// Written by tools/new_art/title.py; change the drawing there.

namespace CivOne.Original
{
	internal static class TitleLetters
	{
'''
for name, w, paint in (('S', 24, s), ('F', 26, f)):
    out += f'		internal static readonly string[] {name} =\n		{{\n' + ''.join(f'			"{r}",\n' for r in lit(mask(w, paint))) + '		};\n'
out += '	}\n}\n'
open(os.path.join(os.path.dirname(os.path.abspath(__file__)), '../../src/Original/TitleLetters.cs'), 'w', encoding='utf-8', newline='\n').write(out)
