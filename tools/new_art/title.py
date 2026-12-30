"""The two letters that SCIFILIZATION needs and CIVILIZATION lacks, drawn for the title.
Writes src/Original/TitleLetters.cs.  # face, o lit edge, x shaded edge, m and d the soft tones of the two.
Run: python -B tools/new_art/title.py"""
import math, os
from PIL import Image, ImageDraw
H, K = 57, 16          # rows of a letter (the first and last are overshoot), supersampling

def mask(w, paint):
    """How much of every pixel the shape covers, 0 to 1."""
    im = Image.new('L', (w * K, H * K)); paint(ImageDraw.Draw(im))
    im = im.resize((w, H), Image.BOX)
    return [[im.getpixel((x, y)) / 255 for x in range(w)] for y in range(H)]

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
    # Exactly as high as the I, so that no row has to be taken out of its slope.
    high = lambda pts: [(x, 1 + y * 55 / 57) for x, y in pts]
    pts = [(20.3, 13), (19.6, 6), (16.8, 1.4), (12.2, 1.4), (7, 1.4), (4.9, 7), (4.9, 13), (4.9, 23), (19.1, 32), (19.1, 43),
           (19.1, 50), (16.5, 55.6), (11.6, 55.6), (6.5, 55.6), (4.2, 50), (3.3, 43.5)]
    def width(t):
        return 2.6 + 5.3 * math.exp(-((t - 0.5) / 0.2) ** 4)
    curve(d, high(pts), width)
    poly(d, high([(20, 0), (22, 0), (22, 18), (20, 18), (19, 12)]))          # the beaks, as on the C
    poly(d, high([(1, 38), (3, 38), (4.4, 46), (4, 52), (3, 57), (1, 57)]))

def f(d):
    poly(d, [(0, 1), (26, 1), (26, 16), (24.4, 16), (22.6, 8.5), (18, 4), (13, 3.4), (12, 4), (12, 51), (16, 55), (16, 56), (0, 56), (0, 55), (5, 51), (5, 5), (0, 2)])
    poly(d, [(12, 26.2), (17, 26.2), (19.2, 21), (20, 21), (20, 35), (19.2, 35), (17, 29), (12, 29)])

def lit(m):
    h, w = len(m), len(m[0]); at = lambda x, y: m[y][x] if 0 <= x < w and 0 <= y < h else 0
    solid = lambda x, y: at(x, y) > 0.46
    rows = []
    for y in range(h):
        r = ''
        for x in range(w):
            # The light comes from the left and a little from above; the slope of the edge
            # decides, not the single step, or a slanting edge gets loose light pixels.
            dx = sum(k * (at(x + 1, y + j) - at(x - 1, y + j)) for j, k in ((-1, 1), (0, 2), (1, 1)))
            dy = sum(k * (at(x + j, y + 1) - at(x + j, y - 1)) for j, k in ((-1, 1), (0, 2), (1, 1)))
            light = dx + 0.8 * dy
            edge = not all(solid(x + i, y + j) for i, j in ((-1, 0), (1, 0), (0, -1), (0, 1)))
            if solid(x, y): r += '#' if not edge else 'o' if light > 0.5 else 'm' if light > -0.3 else 'x'
            elif at(x, y) > 0.2 and any(solid(x + i, y + j) for i, j in ((-1, 0), (1, 0), (0, -1), (0, 1))): r += 'm' if light > 0 else 'd'
            else: r += '.'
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
