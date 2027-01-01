"""python pack_scenes.py [names]: the events into resources/scenes, the visitors into resources/people.
The human leaders come from take_leader.py."""
import os, sys
from concurrent.futures import ProcessPoolExecutor
from PIL import Image
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, '..', '..', 'resources')

def draw(job):
    kind, module, name = job; m = __import__(module)
    im = next(f for f in m.ALL if f.__name__ == name)().picture()
    folder = os.path.join(OUT, kind); os.makedirs(folder, exist_ok=True); path = os.path.join(folder, name + '.png'); im.save(path, optimize=True); return os.path.getsize(path)

if __name__ == '__main__':
    import events_space, events_earth, events_war, visitors
    jobs = [('scenes', m.__name__, f.__name__) for m in (events_space, events_earth, events_war) for f in m.ALL] + [('people', 'visitors', f.__name__) for f in visitors.ALL]
    if len(sys.argv) > 1: jobs = [j for j in jobs if j[2] in sys.argv[1:]]
    with ProcessPoolExecutor(4) as pool: sizes = list(pool.map(draw, jobs))
    print(len(jobs), 'pictures,', sum(sizes) // 1024, 'KB')
