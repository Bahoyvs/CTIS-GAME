"""GOB-PS-01 passive pulse + GOB-HEAL-S/M/L heal-received overlays (palette-locked)."""
import math, random
from gob_common import *


def ring_px(img, cx, cy, rx, ry, k, dots=1.0, seed=0):
    """1px stepped ellipse ring; dots<1 keeps only a fraction of the pixels (fade by breaking up)."""
    tmp = new(img.width, img.height)
    ImageDraw.Draw(tmp).ellipse([cx - rx, cy - ry, cx + rx, cy + ry], outline=C[k])
    rnd = random.Random(seed)
    pts = [(x, y) for y in range(tmp.height) for x in range(tmp.width) if tmp.getpixel((x, y))[3]]
    # keep a regular, calm breakup (every Nth px along angle) rather than noise
    pts.sort(key=lambda p: math.atan2(p[1] - cy, p[0] - cx))
    n = len(pts)
    keep = int(round(n * dots))
    for i, (x, y) in enumerate(pts):
        if dots >= 1 or (i * keep) % n < keep:
            px(img, x, y, k)


# ---------------------------------------------------------------- GOB-PS-01
def passive_wave(i, n=5):
    im = new(24, 12)
    cx, cy = 11.5, 5.5
    rx = [2.5, 5.5, 8.5, 10.5, 11.5][i]
    ry = rx / 2
    k, dots = [('L', 1), ('L', 1), ('L', 1), ('L', 0.6), ('B', 0.3)][i]
    if i == 0:  # a tiny bright seed: 4 px
        for x, y in ((10, 5), (11, 5), (12, 5), (13, 5)):
            px(im, x, y, 'L')
        px(im, 11, 5, 'W'); px(im, 12, 5, 'W')
        return im
    ring_px(im, cx, cy, rx, ry, k, dots)
    return im


# ---------------------------------------------------------------- heal overlays
SHAPES = {
    1: ["L", "W", "B"],
    2: [".L", "LW", "BL"],
    3: [".L.", "LWL", "LWL", ".BL"],
}
DIM = {'W': 'L', 'L': 'B', 'B': 'M', 'M': 'M'}


def put_shape(im, x, y, sz, flip, dim=False):
    rows = SHAPES[sz]
    h = len(rows); w = len(rows[0])
    for r, row in enumerate(rows):
        for c, ch in enumerate(row):
            if ch == '.':
                continue
            cc = (w - 1 - c) if flip else c
            px(im, int(round(x)) - w // 2 + cc, int(round(y)) - h + r + 1, DIM[ch] if dim else ch)


def heal_frame(i, n, W, H, feet, motes, R, rise, shape, turns, ring=None, base=None, seed=1):
    im = new(W, H)
    cx, fy = W // 2, feet
    T = i / (n - 1)
    rnd = random.Random(seed)
    # ground ring / base (drawn first, behind the motes)
    if ring:
        r0, r1, kinds = ring
        t = min(1.0, i / max(1, ring_frames(n) - 1))
        if i < ring_frames(n):
            rx = r0 + (r1 - r0) * t
            k, dots = kinds[min(i, len(kinds) - 1)]
            ring_px(im, cx, fy, rx, rx / 2, k, dots)
    if base and i < 2:
        ring_px(im, cx, fy, base[0], base[0] / 2, 'L', 0.5 if i else 1.0)
    # rising twisting flame motes
    def pos(m_, s_):
        t0_, life_, th0_, dirn_ = m_
        th = th0_ + dirn_ * 6.283 * turns * s_
        r = R * (0.55 + 0.45 * math.sin(3.1416 * min(1, s_ * 1.2)))
        return cx + r * math.sin(th), fy - rise * (max(s_, 0) ** 0.85), th
    for m in range(len(motes)):
        mt = motes[m]
        s = (T - mt[0]) / mt[1]
        if s < 0 or s >= 1:
            continue
        x, y, theta = pos(mt, s)
        front = math.cos(theta) > -0.2
        # short helix trail behind the mote (it twists upward)
        for d, k in ((0.08, 'B'), (0.16, 'M')) if shape > 1 else ((0.1, 'B'),):
            if s - d > 0:
                tx, ty, _ = pos(mt, s - d)
                px(im, round(tx), round(ty), k if front else 'M')
        if s < 0.8:
            put_shape(im, x, y, shape, math.sin(theta) < 0, dim=not front)
        elif s < 0.92:
            px(im, round(x), round(y), 'W' if (i + m) % 2 == 0 else 'L')
            px(im, round(x), round(y) + 1, 'B')
        else:
            for dx, dy in ((-1, -1), (1, 0), (0, 1)):
                if (i + m + dx) % 2 == 0:
                    px(im, round(x) + dx * 2, round(y) + dy * 2, 'L')
            px(im, round(x), round(y), 'W')
    return im


def ring_frames(n):
    return max(3, int(n * 0.6))


def mk_motes(count, rnd, spread):
    out = []
    for m in range(count):
        t0 = (m / count) * spread
        life = 0.78 + rnd.uniform(-0.04, 0.06)
        th0 = rnd.uniform(0, 6.283)
        out.append((t0, life, th0, 1 if m % 2 == 0 else -1))
    return out


def heal_s(i):
    r = random.Random(11)
    return heal_frame(i, 5, 16, 24, 21, mk_motes(4, r, 0.22), R=4.5, rise=16, shape=1, turns=1.0,
                      base=(5, 0))


def heal_m(i):
    r = random.Random(22)
    return heal_frame(i, 6, 24, 32, 28, mk_motes(5, r, 0.22), R=6.5, rise=22, shape=2, turns=1.0,
                      ring=(3, 9, [('L', 1), ('L', 0.7), ('B', 0.4)]))


def heal_l(i):
    r = random.Random(33)
    return heal_frame(i, 8, 40, 56, 48, mk_motes(7, r, 0.22), R=11.0, rise=40, shape=3, turns=1.25,
                      ring=(5, 18, [('W', 1), ('L', 1), ('L', 0.8), ('L', 0.55), ('B', 0.35)]))
