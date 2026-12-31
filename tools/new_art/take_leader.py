"""python take_leader.py <picture> <out.png> [row rows [width]]: a drawn leader (three faces side by side on magenta) into resources/people.
Cuts out the magenta, lays the three faces exactly over each other and shrinks them to the 139x133 of 1991.
Width: the share of the cell to use, below 1 for a figure drawn smaller than the others."""
import sys
import numpy as np
from PIL import Image
from scipy import ndimage
W, H = 139, 133

def take(path, row=1, rows=1, part=1.0, colours=64):
    a = np.asarray(Image.open(path).convert('RGB')).astype(float); full = a.shape[0] / rows; a = a[round((row - 1) * full):round(row * full)]; h = a.shape[0]; w = a.shape[1] // 3
    pink = np.minimum(a[..., 0], a[..., 2]) - a[..., 1]
    # an outline mixed with magenta has as much red as blue, a purple robe has more blue
    parts, _ = ndimage.label((pink > 130) | (pink > 60) & (a[..., 0] > a[..., 2] - 15))
    solid = 1 - (np.isin(parts, np.unique(parts[pink > 200])) & (parts > 0)).astype(float)
    f = w * part / W; side = (w - W * f) / 2
    if h < H * f - 1: raise SystemExit('the picture is too low for its width')
    top = np.argmax((solid[:, :w].mean(1) > .01)) - 2 * f; top = min(max(top, 0), max(h - H * f, 0))  # spare height is cut off above the head first, then below
    def cell(dx, dy, n):
        # mean of the solid pixels only, so that no magenta gets into the outline
        x0 = n * w + dx; xs = np.clip(np.arange(x0, x0 + w), 0, a.shape[1] - 1); ys = np.clip(np.arange(dy, dy + h), 0, h - 1)
        m = solid[np.ix_(ys, xs)]; c = a[np.ix_(ys, xs)] * m[..., None]; box = (side, top, side + W * f, min(h, top + H * f))
        small = lambda p: np.asarray(Image.fromarray(p.astype(np.float32)).resize((W, H), Image.BOX, box=box))
        s = small(m); rgb = np.stack([small(c[..., i]) for i in range(3)], -1) / np.maximum(s, 1e-3)[..., None]
        return rgb, s > .5
    faces = [cell(0, 0, 0)]; r0, m0 = faces[0]
    for n in (1, 2):
        best = None
        for dy in range(-16, 17, 4):
            for dx in range(-16, 17, 4):
                r, m = cell(dx, dy, n); d = (m != m0).mean() * 200 + np.abs(r - r0)[m & m0].mean()
                if best is None or d < best[0]: best = (d, dx, dy)
        print(n, 'moved', best[1:], 'difference', round(best[0], 1)); faces.append(cell(best[1], best[2], n))
    rgb = np.concatenate([f[0] for f in faces], 1); m = np.concatenate([f[1] for f in faces], 1)
    im = Image.fromarray(np.where(m[..., None], rgb, 0).clip(0, 255).astype(np.uint8)); q = im.quantize(colours, Image.MEDIANCUT, kmeans=2, dither=Image.NONE).convert('RGBA')
    q.putalpha(Image.fromarray((m * 255).astype(np.uint8))); return q

if __name__ == '__main__': take(sys.argv[1], *map(int, sys.argv[3:5]), *map(float, sys.argv[5:6])).save(sys.argv[2], optimize=True)
