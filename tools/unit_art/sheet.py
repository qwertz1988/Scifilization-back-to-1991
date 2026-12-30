"""Draws the unit options on the original map, for choosing. Usage:
python tools/unit_art/sheet.py <Civ 1 folder> <output.png, OUTSIDE the repo> [options file] [columns]
The picture shows original art next to ours, so it must never be committed."""
import os, struct, sys
from PIL import Image, ImageDraw, ImageFont

def load(path):
    b = open(path, 'rb').read(); i = 0
    while i + 4 <= len(b):
        c, l = struct.unpack('<HH', b[i:i+4]); d = b[i+4:i+4+l]; i += 4 + l
        if c == 0x3058: w, h = struct.unpack('<HH', d[:4]); src = d[5:]
        if c == 0x304D: pal = d[2:]
    out = bytearray(); T = [bytes([k]) for k in range(256)] + [b'']; prev = None; v = n = 0
    for bit in (by >> k & 1 for by in src for k in range(8)):
        v |= bit << n; n += 1
        if len(T) >> n: continue
        c = v; v = n = 0
        if c == 256: break
        t = T[c] if c < len(T) else prev + prev[:1]
        out += t
        if prev is not None: T.append(prev + t[:1])
        prev = t
        if len(T) >= 2048: T = T[:257]; prev = None
    px = bytearray(); k = 0
    while k < len(out) and len(px) < w * h:
        if out[k] == 0x90 and k + 1 < len(out):
            px += bytes([0x90]) if out[k+1] == 0 else bytes([px[-1]]) * (out[k+1] - 1); k += 2
        else: px.append(out[k]); k += 1
    return px, pal

INK = dict(zip('.KWgdbsRrBncTYGeL1234567', (10, 5, 15, 7, 8, 6, 45, 4, 12, 1, 9, 11, 3, 14, 39, 38, 42, 17, 19, 21, 23, 25, 27, 29)))

def tile(rows, disc):
    """The drawing in its frame: 16x16 colour numbers, 0 is transparent."""
    w, h = len(rows[0]), len(rows); assert w <= 13 and h <= 13, rows
    assert all(len(r) == w for r in rows), [r for r in rows if len(r) != w]
    t = [[0] * 16 for _ in range(16)]
    if disc:
        inside = lambda x, y: (x - 8) ** 2 + (y - 8) ** 2 <= 50
        for y in range(1, 16):
            for x in range(1, 16):
                if not inside(x, y): continue
                edge = not all(inside(x + a, y + b) for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)))
                ink = rows[y-2][x-2] if 2 <= x <= 14 and 2 <= y <= 14 else '.'
                t[y][x] = (2 if x > y else 15) if edge and ink == '.' else INK[ink]
        return t
    x0, y0 = 1 + (13 - w) // 2, 1 + (13 - h) // 2
    for y in range(h + 2):
        for x in range(w + 2):
            t[y0+y][x0+x] = (15 if x == 0 or y == h + 1 else 2 if y == 0 or x == w + 1
                             else INK[rows[y-1][x-1]])
    return t

def read(path):
    units = []
    for line in open(path, encoding='utf-8'):
        line = line.rstrip('\n')
        if line.startswith('@'): units.append((line[2:], []))
        elif line and line[0] != '#': units[-1][1].append(line)
    return [(n, tile(r, n.endswith('round'))) for n, r in units]

def main():
    px, pal = load(os.path.join(sys.argv[1], 'SP257.PIC'))
    rgb = lambda k: tuple(v * 4 for v in pal[k*3:k*3+3])
    file = sys.argv[3] if len(sys.argv) > 3 else 'options.txt'
    units = read(os.path.join(os.path.dirname(os.path.abspath(__file__)), file))
    players = [(12, 4), (15, 7), (10, 2), (9, 1), (14, 10)]
    def put(im, at, t, player):
        light, dark = players[player]
        for y in range(16):
            for x in range(16):
                k = t[y][x]
                if k == 15 and light == 15: k = 11
                if k: im.putpixel((at[0] + x, at[1] + y), rgb(light if k == 10 else dark if k == 2 else k))
    def original(n):
        t = [[px[(160 + n // 20 * 16 + y) * 320 + n % 20 * 16 + x] for x in range(16)] for y in range(16)]
        t[0] = [0] * 16
        for r in t: r[0] = 0
        return t
    def grass(w, h):
        im = Image.new('RGB', (w, h))
        for y in range(h):
            for x in range(w): im.putpixel((x, y), rgb(px[(64 + y % 16) * 320 + x % 16]))
        return im
    font = ImageFont.load_default(20)
    cols = int(sys.argv[4]) if len(sys.argv) > 4 else 4
    rows = -(-len(units) // cols)
    out = Image.new('RGB', (1500, 60 + 210 * rows + 150), (240, 240, 240)); d = ImageDraw.Draw(out)
    d.text((20, 18), 'Each option large, then smaller.' + (' Red = barbarians, the only owners of the monsters' if any(n.endswith('barbarian') for n, _ in units) else ''), (0, 0, 0), font)
    for i, (n, t) in enumerate(units):
        x, y = 20 + i % cols * 370, 60 + i // cols * 210
        only_red = n.endswith('barbarian')
        d.text((x, y), n.removesuffix(', round').removesuffix(', barbarian'), (0, 0, 0), font)
        im = grass(20, 20); put(im, (2, 2), t, 0 if only_red else 2)
        out.paste(im.resize((160, 160), 0), (x, y + 30))
        im = grass(44, 40)
        for k, p in enumerate((0,) if only_red else (0, 1, 3, 4)): put(im, (5 + k % 2 * 18, 3 + k // 2 * 18), t, p)
        out.paste(im.resize((176, 160), 0), (x + 170, y + 30))
    y = 60 + 210 * rows
    d.text((20, y), 'For comparison, original units', (0, 0, 0), font)
    im = grass(290, 20)
    for i, n in enumerate((0, 1, 2, 3, 4, 6, 9, 11, 12, 14, 15, 16, 17, 18, 25, 26, 27)): put(im, (1 + i * 17, 2), original(n), i % 5)
    out.paste(im.resize((1450, 100), 0), (20, y + 30))
    out.save(sys.argv[2])

if __name__ == '__main__': main()
