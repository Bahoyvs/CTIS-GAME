"""Gobluna pixel-art toolkit: palette-locked drawing + inverted green fire renderer."""
import math
import numpy as np
from PIL import Image, ImageDraw

HEX = dict(K='0A0A0D', S='16241A', D='0F5A2E', M='1FA34A', B='5CFF4E', L='C8FF9A', W='F2FFE6', G='2A2E2B')
C = {k: tuple(int(v[i:i + 2], 16) for i in (0, 2, 4)) + (255,) for k, v in HEX.items()}
C['.'] = (0, 0, 0, 0)
PALSET = set(C.values())


def new(w, h):
    return Image.new('RGBA', (w, h), (0, 0, 0, 0))


def px(img, x, y, k):
    if 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((int(x), int(y)), C[k])


def from_ascii(rows):
    h, w = len(rows), len(rows[0])
    im = new(w, h)
    for y, r in enumerate(rows):
        assert len(r) == w, (y, r)
        for x, ch in enumerate(r):
            if ch != '.':
                px(im, x, y, ch)
    return im


GLOW_ALPHAS = (150, 84, 40)


def check_palette(im):
    a = np.array(im.convert('RGBA')).reshape(-1, 4)
    for p in {tuple(v) for v in a}:
        # opaque palette pixels, or palette colours at one of the stepped glow alphas
        assert p[3] == 0 or (p[:3] + (255,) in PALSET and p[3] in (255,) + GLOW_ALPHAS), p
    return True


def up(im, k=2):
    return im.resize((im.width * k, im.height * k), Image.NEAREST)


# ---------- looping noise (sum of travelling sines, exactly periodic in t) ----------
def field(W, H, t, seed, scale=1.0, drift=(0, -1), octaves=4):
    rng = np.random.RandomState(seed)
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    vx, vy = drift
    n = math.hypot(vx, vy) or 1
    ux, uy = -vx / n, -vy / n  # pattern moves toward -u == toward drift
    a = xs * ux + ys * uy
    b = -xs * uy + ys * ux
    out = np.zeros((H, W))
    for _ in range(octaves):
        fa = rng.uniform(0.5, 1.2) * scale
        fb = rng.uniform(-1.0, 1.0) * scale
        k = rng.randint(1, 3)
        ph = rng.uniform(0, 6.283)
        out += np.sin(fa * a + fb * b + 6.283 * k * t + ph)
    return out / octaves * 1.6


def depth_of(mask, cap=12):
    d = np.zeros(mask.shape, int)
    cur = mask.copy()
    for i in range(1, cap):
        if not cur.any():
            break
        d[cur] = i
        p = np.pad(cur, 1)
        cur = cur & p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]
    return d


def soft(dist, r):
    """float shape field, 0.5 at dist==r (so threshold 0.5 draws radius r)."""
    return 0.5 + 0.35 * (r - dist)


def streak_field(W, H, head, tail, r_head, r_tail=0.6):
    """teardrop: fat at head, tapering to tail."""
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    hx, hy = head
    tx, ty = tail
    dx, dy = tx - hx, ty - hy
    L2 = dx * dx + dy * dy or 1
    s = np.clip(((xs - hx) * dx + (ys - hy) * dy) / L2, 0, 1)
    cx, cy = hx + s * dx, hy + s * dy
    dist = np.hypot(xs - cx, ys - cy)
    r = r_head + (r_tail - r_head) * s
    return soft(dist, r)


def fire(shape, t, seed=1, heal=False, drift=(0, -1), edge_amp=0.3, tongue=0.25, scale=1.0, bands=(2.3, 3.3, 4.3), rim2=False):
    """Render a field (>0.5 inside) as stepped inverted-green fire. Returns RGBA np array."""
    H, W = shape.shape
    n1 = field(W, H, t, seed, 1.0 * scale, drift)
    n2 = field(W, H, t, seed + 11, 0.45 * scale, drift)
    n1 = np.clip(n1, -1, 1)
    n2 = np.clip(n2, -1, 1)
    mask = (shape + edge_amp * n1) > 0.5
    dp = depth_of(mask)
    out = np.zeros((H, W, 4), np.uint8)
    b1, b2, b3 = bands
    for y in range(H):
        for x in range(W):
            d = dp[y, x]
            if d == 0:
                continue
            j = n1[y, x]
            if heal:
                if d == 1:
                    k = 'W' if j > 0.6 else 'L'
                elif d + 0.8 * j <= b1:
                    k = 'L' if j < 0.25 else 'B'
                elif d + 0.8 * j <= b2:
                    k = 'B' if j > -0.2 else 'L'
                else:
                    k = 'M' if j > 0.3 else 'B'
            else:
                dd = d + 0.9 * j
                if d == 1:
                    k = 'W' if j > 0.92 else ('L' if j > 0.45 else 'B')
                elif rim2 and d == 2 and j > -0.35:
                    k = 'B'
                elif d >= 2 and n2[y, x] > tongue and d >= 3:
                    k = 'K' if d >= 3 else 'S'
                elif dd <= b1:
                    k = 'M'
                elif dd <= b2:
                    k = 'D'
                elif dd <= b3:
                    k = 'S'
                else:
                    k = 'K'
                if d == 2 and n2[y, x] > tongue + 0.25:
                    k = 'S'
            out[y, x] = C[k]
    return out


def blit(img, arr, ox=0, oy=0):
    layer = Image.fromarray(arr, 'RGBA')
    img.alpha_composite(layer, (ox, oy))


def line(img, p0, p1, k, w=1):
    ImageDraw.Draw(img).line([p0, p1], fill=C[k], width=w)


def disc(img, cx, cy, r, k):
    ImageDraw.Draw(img).ellipse([cx - r, cy - r, cx + r, cy + r], fill=C[k])


def star4(img, cx, cy, n, k='L', core='W'):
    """4-point glint with arm length n."""
    for i in range(1, n + 1):
        for dx, dy in ((i, 0), (-i, 0), (0, i), (0, -i)):
            px(img, cx + dx, cy + dy, k if i > 1 else core)
    px(img, cx, cy, core)


def plus(img, cx, cy, k='L', core='W'):
    px(img, cx, cy, core)
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        px(img, cx + dx, cy + dy, k)
