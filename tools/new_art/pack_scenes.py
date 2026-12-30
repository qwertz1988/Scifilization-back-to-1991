"""python pack_scenes.py [names]: the events into resources/scenes, the leaders into resources/people.
A leader's sheet holds the three faces side by side: neutral, smiling, angry."""
import os, sys
from concurrent.futures import ProcessPoolExecutor
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, '..', '..', 'resources')

def draw(job):
    kind, module, name = job; m = __import__(module)
    if kind == 'scenes': im = next(f for f in m.ALL if f.__name__ == name)().picture()
    elif module == 'visitors': im = next(f for f in m.ALL if f.__name__ == name)().picture()
    else:
        faces = [m.ALL[name](mood).picture(60).convert('RGBA') for mood in m.MOODS]; im = Image.new('RGBA', (139 * 3, 133))
        for i, f in enumerate(faces): im.paste(f, (139 * i, 0))
        # one palette for the three, 0 is see-through
        flat = Image.new('RGB', im.size); flat.paste(im, mask=im.getchannel('A')); q = flat.quantize(120, Image.MEDIANCUT, kmeans=2, dither=Image.NONE).convert('RGBA'); q.putalpha(im.getchannel('A')); im = q
    folder = os.path.join(OUT, kind); os.makedirs(folder, exist_ok=True); path = os.path.join(folder, name.replace('al__', 'al-') + '.png'); im.save(path, optimize=True); return os.path.getsize(path)

if __name__ == '__main__':
    import events_space, events_earth, leaders, visitors
    jobs = [('scenes', m.__name__, f.__name__) for m in (events_space, events_earth) for f in m.ALL] + [('people', 'visitors', f.__name__) for f in visitors.ALL] + [('people', 'leaders', n) for n in leaders.ALL]
    if len(sys.argv) > 1: jobs = [j for j in jobs if j[2] in sys.argv[1:]]
    with ProcessPoolExecutor(4) as pool: sizes = list(pool.map(draw, jobs))
    print(len(jobs), 'pictures,', sum(sizes) // 1024, 'KB')
