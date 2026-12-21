import sys
from PIL import Image
import numpy as np
sys.path.insert(0, '.')
from iw_fx_ult import silhouette

def hero(w, h, fx, fy):
    m = silhouette(w, h, fx - 4, fy)
    im = Image.new('RGBA', (w, h), (0, 0, 0, 0))
    a = np.array(im)
    for y in range(h):
        for x in range(w):
            if m[y, x]:
                a[y, x] = (159, 179, 207, 255) if (x + y) % 5 else (233, 238, 246, 255)
    return Image.fromarray(a, 'RGBA')

def board(frames, fx, fy, cols, scale, out, with_hero=True):
    w, h = frames[0].size
    rows = (len(frames) + cols - 1) // cols
    B = Image.new('RGBA', (cols * w, rows * h), (34, 36, 48, 255))
    hr = hero(w, h, fx, fy)
    for i, f in enumerate(frames):
        cell = Image.new('RGBA', (w, h), (34, 36, 48, 255))
        if with_hero: cell.alpha_composite(hr)
        cell.alpha_composite(f)
        B.paste(cell, ((i % cols) * w, (i // cols) * h))
    B.resize((B.width * scale, B.height * scale), Image.NEAREST).save(out)
