"""Stepped glow halo: three hard-edged bands of palette colour at fixed alphas (no smooth gradient)."""
import numpy as np
from gob_common import *

BRIGHT = [C[k][:3] for k in ('M', 'B', 'L', 'W')]


def glow(im, heal=False, radii=(1.5, 3.0, 4.6), cols=None):
    a = np.array(im.convert('RGBA'))
    H, W = a.shape[:2]
    src = np.zeros((H, W), bool)
    for c in BRIGHT:
        src |= (a[..., 3] == 255) & np.all(a[..., :3] == c, axis=-1)
    if not src.any():
        return im
    R = int(np.ceil(radii[-1]))
    dist = np.full((H, W), 99.0)
    ys, xs = np.nonzero(src)
    for dy in range(-R, R + 1):
        for dx in range(-R, R + 1):
            d = (dx * dx + dy * dy) ** 0.5
            if d > radii[-1]:
                continue
            y2, x2 = ys + dy, xs + dx
            m = (y2 >= 0) & (y2 < H) & (x2 >= 0) & (x2 < W)
            np.minimum.at(dist, (y2[m], x2[m]), d)
    cols = cols or (('L', 'B', 'M') if heal else ('B', 'M', 'D'))
    out = a.copy()
    empty = a[..., 3] == 0
    prev = 0
    for r, k, al in zip(radii, cols, GLOW_ALPHAS):
        band = empty & (dist <= r) & (dist > prev - 1e-6 if prev else True)
        band &= out[..., 3] == 0
        rgb = C[k][:3]
        out[band] = (rgb[0], rgb[1], rgb[2], al)
        prev = r
    return Image.fromarray(out, 'RGBA')


def pad(im, p):
    o = new(im.width + 2 * p, im.height + 2 * p)
    o.alpha_composite(im, (p, p))
    return o
