"""python look.py <module> <output.png, outside the repo> [zoom] [columns]: all pictures of a module."""
import sys, importlib
from PIL import Image, ImageDraw
m = importlib.import_module(sys.argv[1]); k = int(sys.argv[3]) if len(sys.argv) > 3 else 4; cols = int(sys.argv[4]) if len(sys.argv) > 4 else 7
ps = [(n, f().picture()) for n, f in m.ALL.items()]; w = max(i.width for _, i in ps) + 4; h = max(i.height for _, i in ps) + 4
o = Image.new('RGB', (w * k * cols, (h * k + 14) * -(-len(ps) // cols)), (232, 232, 232)); d = ImageDraw.Draw(o)
for i, (n, p) in enumerate(ps):
    x, y = i % cols * w * k, i // cols * (h * k + 14); b = p.resize((p.width * k, p.height * k), 0); o.paste(b, (x + 8, y + 16), b); d.text((x + 8, y + 2), n, (0, 0, 0))
o.save(sys.argv[2]); print(len(ps), 'pictures')
