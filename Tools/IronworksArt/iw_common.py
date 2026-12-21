"""Ironworks pixel-art toolkit: palette-locked drawing, stepped hextech glow, outline and dither helpers."""
import math
import numpy as np
from PIL import Image, ImageDraw

# Palette from the Ironworks style brief (nothing outside it is ever drawn).
HEX = dict(
    W='FFFFFF',   # core
    L='C9FBFF',   # pale cyan
    C='5FE4FF',   # hextech cyan
    B='2E8BFF',   # arcane blue
    R='2A3F9E',   # royal blue
    N='151A33',   # deep navy shadow
    Q='FFF1C2',   # cream
    G='F4C65A',   # royal gold
    Z='C98A2B',   # brass
    Y='7A4A1A',   # dark bronze
    P='E9EEF6',   # pearl white
    S='9FB3CF',   # steel
)
C = {k: tuple(int(v[i:i + 2], 16) for i in (0, 2, 4)) + (255,) for k, v in HEX.items()}
C['.'] = (0, 0, 0, 0)
PALSET = set(C.values())

GLOW_ALPHAS = (150, 84, 84)          # 3 stepped halo bands; the outermost one is checker-dithered
OK_ALPHAS = (255, 150, 84)

BAYER = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]])


def new(w, h):
    return Image.new('RGBA', (w, h), (0, 0, 0, 0))


def px(img, x, y, k):
    x, y = int(round(x)), int(round(y))
    if 0 <= x < img.width and 0 <= y < img.height:
        img.putpixel((x, y), C[k])


def get(img, x, y):
    x, y = int(round(x)), int(round(y))
    if 0 <= x < img.width and 0 <= y < img.height:
        return img.getpixel((x, y))
    return (0, 0, 0, 0)


def from_ascii(rows):
    h, w = len(rows), max(len(r) for r in rows)
    im = new(w, h)
    for y, r in enumerate(rows):
        for x, ch in enumerate(r):
            if ch not in '. ':
                px(im, x, y, ch)
    return im


def check_palette(im):
    a = np.array(im.convert('RGBA')).reshape(-1, 4)
    for p in {tuple(int(c) for c in v) for v in a}:
        assert p[3] == 0 or (p[:3] + (255,) in PALSET and p[3] in OK_ALPHAS), p
    return True


def bres(x0, y0, x1, y1):
    x0, y0, x1, y1 = (int(round(v)) for v in (x0, y0, x1, y1))
    pts = []
    dx, dy = abs(x1 - x0), -abs(y1 - y0)
    sx, sy = (1 if x0 < x1 else -1), (1 if y0 < y1 else -1)
    err = dx + dy
    while True:
        pts.append((x0, y0))
        if x0 == x1 and y0 == y1:
            break
        e2 = 2 * err
        if e2 >= dy:
            err += dy
            x0 += sx
        if e2 <= dx:
            err += dx
            y0 += sy
    return pts


def line(img, p0, p1, k):
    for x, y in bres(p0[0], p0[1], p1[0], p1[1]):
        px(img, x, y, k)


def disc(img, cx, cy, r, k):
    ImageDraw.Draw(img).ellipse([cx - r, cy - r, cx + r, cy + r], fill=C[k])


def ellipse_fill(img, cx, cy, rx, ry, k):
    ImageDraw.Draw(img).ellipse([cx - rx, cy - ry, cx + rx, cy + ry], fill=C[k])


def ellipse_pts(W, H, cx, cy, rx, ry):
    tmp = Image.new('L', (W, H), 0)
    ImageDraw.Draw(tmp).ellipse([cx - rx, cy - ry, cx + rx, cy + ry], outline=255)
    a = np.array(tmp)
    ys, xs = np.nonzero(a)
    return list(zip(xs.tolist(), ys.tolist()))


def hexpoly(img, cx, cy, rx, ry, fill, outline=None):
    """flat-top hexagon squashed for the iso floor."""
    pts = [(cx + rx, cy), (cx + rx / 2, cy + ry), (cx - rx / 2, cy + ry),
           (cx - rx, cy), (cx - rx / 2, cy - ry), (cx + rx / 2, cy - ry)]
    ImageDraw.Draw(img).polygon(pts, fill=C[fill], outline=C[outline] if outline else None)


def dither_keep(im, keep):
    """Ordered-dither fade: drops opaque pixels (hard edges, no alpha ramp)."""
    if keep >= 1:
        return im
    a = np.array(im)
    H, W = a.shape[:2]
    ys, xs = np.mgrid[0:H, 0:W]
    drop = BAYER[ys % 4, xs % 4] >= keep * 16
    a[drop] = (0, 0, 0, 0)
    return Image.fromarray(a, 'RGBA')


def outline(im, k='N'):
    """1px dark outline around opaque pixels (solid objects only)."""
    a = np.array(im)
    solid = a[..., 3] == 255
    p = np.pad(solid, 1)
    nb = p[:-2, 1:-1] | p[2:, 1:-1] | p[1:-1, :-2] | p[1:-1, 2:]
    edge = nb & (a[..., 3] == 0)
    a[edge] = C[k]
    return Image.fromarray(a, 'RGBA')


def _dist_to(src, R):
    H, W = src.shape
    dist = np.full((H, W), 99.0)
    ys, xs = np.nonzero(src)
    for dy in range(-R, R + 1):
        for dx in range(-R, R + 1):
            d = (dx * dx + dy * dy) ** 0.5
            if d > R:
                continue
            y2, x2 = ys + dy, xs + dx
            m = (y2 >= 0) & (y2 < H) & (x2 >= 0) & (x2 < W)
            np.minimum.at(dist, (y2[m], x2[m]), d)
    return dist


CYAN = ({'W', 'L', 'C'}, ('C', 'B', 'R'))
GOLD = ({'Q', 'G'}, ('G', 'Z', 'Y'))


def glow(im, groups=(CYAN, GOLD), radii=(1.5, 3.0, 4.6)):
    """3 hard-edged halo rings per light source: white-hot -> cyan -> blue (gold -> brass -> bronze)."""
    a = np.array(im.convert('RGBA'))
    H, W = a.shape[:2]
    R = int(math.ceil(radii[-1]))
    best = np.full((H, W), 99.0)
    bidx = np.zeros((H, W), int)
    for gi, (keys, _) in enumerate(groups):
        src = np.zeros((H, W), bool)
        for k in keys:
            src |= (a[..., 3] == 255) & np.all(a[..., :3] == np.array(C[k][:3]), axis=-1)
        if not src.any():
            continue
        d = _dist_to(src, R)
        upd = d < best
        best = np.where(upd, d, best)
        bidx = np.where(upd, gi, bidx)
    out = a.copy()
    ys, xs = np.mgrid[0:H, 0:W]
    empty = a[..., 3] == 0
    prev = 0.0
    for bi, r in enumerate(radii):
        band = empty & (best <= r) & (best > prev)
        if bi == len(radii) - 1:
            band &= ((xs + ys) % 2 == 0)
        for gi, (_, cols) in enumerate(groups):
            m = band & (bidx == gi)
            rgb = C[cols[bi]][:3]
            out[m] = (rgb[0], rgb[1], rgb[2], GLOW_ALPHAS[bi])
        prev = r
    return Image.fromarray(out, 'RGBA')


def sparkle(img, cx, cy, n=3, k='L', core='W'):
    """tiny lens-flare cross: arms of length n."""
    px(img, cx, cy, core)
    for i in range(1, n + 1):
        kk = k if i < n else 'C'
        for dx, dy in ((i, 0), (-i, 0), (0, i), (0, -i)):
            px(img, cx + dx, cy + dy, kk if i > 1 else core)


def plus(img, cx, cy, k='Q', core='W'):
    px(img, cx, cy, core)
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        px(img, cx + dx, cy + dy, k)


def ray(img, cx, cy, dx, dy, L, w0=1, tip='B', body='L', core='W', flank='C'):
    """tapered light ray (dx,dy in {-1,0,1}); width w0 at the base shrinking to a single-pixel tip."""
    for i in range(1, L + 1):
        t = 1 - i / L
        half = int(round((w0 - 1) * t))
        x, y = cx + dx * i, cy + dy * i
        kk = core if i <= L * 0.35 else (body if i <= L * 0.75 else tip)
        px(img, x, y, kk)
        for j in range(1, half + 1):
            if dx and dy:                      # diagonal: fill the stair-step corners
                px(img, x - dx, y, flank)
                px(img, x, y - dy, flank)
            elif dx:
                px(img, x, y + j, flank)
                px(img, x, y - j, flank)
            else:
                px(img, x + j, y, flank)
                px(img, x - j, y, flank)


DIM1 = {'W': 'L', 'L': 'C', 'C': 'B', 'B': 'R', 'R': 'N', 'Q': 'G', 'G': 'Z', 'Z': 'Y', 'P': 'S', 'S': 'R'}


def dim(im, levels=1):
    """Fade by shifting every palette colour one step darker (no alpha ramp, no dither mesh)."""
    a = np.array(im)
    for _ in range(levels):
        out = a.copy()
        for src, dst in DIM1.items():
            m = np.all(a[..., :3] == np.array(C[src][:3]), axis=-1) & (a[..., 3] == 255)
            out[m] = C[dst]
        a = out
    return Image.fromarray(a, 'RGBA')


def lens_streak(img, x0, y0, L, hw, tip='B'):
    """horizontal lens-shaped flare to the right: thin at the origin, widest ~1/3 along, tapering to a point."""
    for dx in range(0, L + 1):
        t = dx / max(1, L)
        half = hw * math.sin(math.pi * min(1.0, t ** 0.55 * 0.999)) if t < 1 else 0
        half = max(half, 0.0)
        n = int(round(half))
        for dy in range(-n, n + 1):
            r = abs(dy) / max(0.5, half)
            if r < 0.28:
                k = 'W'
            elif r < 0.55:
                k = 'L'
            elif r < 0.85:
                k = 'C'
            else:
                k = 'B'
            if t > 0.8 and k == 'W':
                k = 'L'
            if t > 0.9 and k == 'L':
                k = 'C'
            px(img, x0 + dx, y0 + dy, k)


def safe_over(dst, src):
    """Composite src onto dst without ever blending colours: opaque src pixels overwrite; stepped-glow (semi-alpha)
    pixels only land on pixels that are still emptier than they are."""
    d = np.array(dst)
    s = np.array(src)
    opaque = s[..., 3] == 255
    d[opaque] = s[opaque]
    semi = (s[..., 3] > 0) & ~opaque & (d[..., 3] < s[..., 3])
    d[semi] = s[semi]
    return Image.fromarray(d, 'RGBA')
