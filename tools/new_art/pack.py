"""python pack.py: draws everything into resources/new_art.png, with the places in new_art.txt."""
import os
from PIL import Image
import buildings, wonders, inventions, units, units_new, terrains, icons, mapart
here = os.path.dirname(os.path.abspath(__file__)); out = os.path.join(here, '..', '..', 'resources')
items = [(f'{kind} {n}', f().picture()) for kind, m in (('book', buildings), ('book', wonders), ('book', inventions), ('book', units), ('book', units_new), ('book', terrains), ('icon', icons), ('map', mapart)) for n, f in m.ALL.items()]
assert len({n for n, _ in items}) == len(items)
items.sort(key=lambda i: (-i[1].height, i[0]))
W, x, y, row, places = 512, 0, 0, 0, []
for n, im in items:
    if x + im.width > W: x, y, row = 0, y + row, 0
    places.append((n, im, x, y)); x += im.width; row = max(row, im.height)
sheet = Image.new('RGBA', (W, y + row), (0, 0, 0, 0))
for n, im, x, y in places: sheet.paste(im, (x, y))
sheet.save(os.path.join(out, 'new_art.png'), optimize=True)
with open(os.path.join(out, 'new_art.txt'), 'w', newline='\n') as f:
    for n, im, x, y in places: f.write(f'{n} {x} {y} {im.width} {im.height}\n')
print(len(items), 'pictures', sheet.size, os.path.getsize(os.path.join(out, 'new_art.png')), 'bytes; most colours in one:', max(len(im.getcolors(9999)) for _, im in items))
