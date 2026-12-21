"""Gobluna Skill 2 (Green Fire) pixel effects. Fire is green outside with black tongues / void core inside."""
import math, random
import numpy as np
from gob_common import *


def tongue_field(W, H, bx, by, height, width, curl=0.0, phase=0.0, lean=0.0):
    """Flame-tongue shape field (>0.5 inside): wide at the base (bx,by), tapering & curling to a tip."""
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    v = (by - ys) / max(height, 1e-3)                          # 0 at base -> 1 at tip
    vc = np.clip(v, 0, 1)
    cx = bx + lean * height * vc + curl * width * np.sin(math.pi * vc * 1.1 + phase) * vc
    w = width * (1 - vc) ** 0.75 * (0.55 + 0.45 * np.sin(math.pi * np.clip(vc * 2.4, 0, 1) / 2))
    dist = np.abs(xs - cx)
    f = soft(dist, w)
    f = np.where(v < 0, soft(np.hypot(xs - bx, (ys - by) * 2.2), width * 0.8), f)   # rounded base
    f = np.where(v > 1, 0, f)
    return f


def union(*fs):
    out = fs[0]
    for f in fs[1:]:
        out = np.maximum(out, f)
    return out


def flame_arr(field, t, seed, bands=(2.2, 3.2, 4.2), tongue=0.15, edge=0.3, drift=(0, -1), scale=1.0):
    # green-dominant: widen the green bands and make the black tongues distinct streaks, not a fill
    b1, b2, b3 = bands
    bands = (b1 * 1.45 + 0.6, b2 * 1.45 + 0.8, b3 * 1.45 + 1.0)
    return fire(field, t, seed=seed, drift=drift, edge_amp=edge, tongue=max(0.42, tongue + 0.3), bands=bands,
                scale=scale, rim2=True)


def ember(im, x, y, bright=True):
    px(im, round(x), round(y), 'W' if bright else 'L')
    px(im, round(x), round(y) + 1, 'B')


def ell_ring(im, cx, cy, rx, ry, k, dots=1.0):
    tmp = new(im.width, im.height)
    ImageDraw.Draw(tmp).ellipse([cx - rx, cy - ry, cx + rx, cy + ry], outline=C[k])
    a = np.array(tmp)
    pts = list(zip(*np.nonzero(a[..., 3])))
    pts.sort(key=lambda p: math.atan2(p[0] - cy, p[1] - cx))
    n = len(pts); keep = int(round(n * dots))
    for i, (y, x) in enumerate(pts):
        if dots >= 1 or (i * keep) % max(n, 1) < keep:
            px(im, x, y, k)


# =====================================================================================
# S2-01  eruption unit 32x48, 8 frames
# =====================================================================================
def eruption(i, n=8):
    W, H = 32, 48
    im = new(W, H)
    by = 44
    hs = [9, 24, 37, 42, 40, 31, 18, 7]
    ws = [6.5, 8.0, 8.5, 8.0, 7.4, 6.4, 5.0, 3.2]
    cu = [0.0, 0.25, 0.45, 0.6, 0.75, 0.85, 0.7, 0.4]
    # ground flash at the base
    if i <= 2:
        ell_ring(im, 16, by + 1, 7 + i * 2, 2 + i * 0.6, 'M' if i else 'B')
    f = tongue_field(W, H, 16, by, hs[i], ws[i], curl=cu[i], phase=0.3)
    if 2 <= i <= 5:   # a second, smaller tongue curling the other way gives the burst character
        f = union(f, tongue_field(W, H, 12, by, hs[i] * 0.55, ws[i] * 0.55, curl=-0.9, phase=1.2, lean=-0.12))
    if i >= 5:        # collapse: the top tears off as a separate wisp
        f = union(f, tongue_field(W, H, 17 + (i - 5) * 2, by - hs[i] - 6 - (i - 5) * 4, 7 - (i - 5) * 2, 2.6 - (i - 5) * 0.6, curl=0.6))
    bands = (2.0, 3.0, 3.9)
    blit(im, flame_arr(f, i / n * 0.8, seed=7, bands=bands, tongue=0.1, edge=0.34, scale=1.15))
    # 2-3 embers flicking off
    for k, (sx, sy, vx, vy, t0) in enumerate(((16, 20, -1.6, -3.0, 2), (18, 14, 1.8, -3.4, 3), (15, 26, 2.2, -2.2, 4))):
        if i >= t0 and i < t0 + 4:
            d = i - t0
            ember(im, sx + vx * d, sy + vy * d + 0.4 * d * d, bright=d < 2)
    return im


# =====================================================================================
# S2-02  scorch decal 32x16, 3 variants + 6-frame fade (per variant)
# =====================================================================================
def scorch(variant, fade=-1):
    """fade=-1: the steady decal; fade 0..5: fade-out frames."""
    W, H = 32, 16
    rnd = random.Random(100 + variant)
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    th = np.arctan2((ys - 7.5) * 2, xs - 15.5)
    rr = 1 + 0.12 * np.sin(3 * th + variant * 1.7) + 0.08 * np.sin(5 * th + variant)
    shrink = 1.0 if fade < 3 else [1, 1, 1, 0.9, 0.78, 0.62][fade]
    e = np.hypot((xs - 15.5) / (14.5 * rr * shrink), (ys - 7.5) / (6.8 * rr * shrink))
    inside = e < 1
    im = new(W, H)
    for y in range(H):
        for x in range(W):
            if not inside[y, x]:
                continue
            edge = e[y, x] > 0.8
            if fade >= 4 and (x + y + fade) % 2:
                continue
            if fade == 5 and (x * 3 + y) % 3:
                continue
            px(im, x, y, 'S' if edge or fade >= 4 else 'K')
    # dark-green glowing cracks: random walks from the centre
    if fade < 4:
        ck = 'M' if fade < 1 else ('D' if fade < 3 else 'S')
        for c in range(4 + variant % 2):
            x, y = 15.5 + rnd.uniform(-3, 3), 7.5 + rnd.uniform(-1.5, 1.5)
            ang = rnd.uniform(0, 6.283)
            for step in range(rnd.randint(6, 10)):
                ang += rnd.uniform(-0.6, 0.6)
                x += math.cos(ang) * 1.3; y += math.sin(ang) * 0.65
                xi, yi = round(x), round(y)
                if 0 <= xi < W and 0 <= yi < H and inside[yi, xi]:
                    px(im, xi, yi, 'D' if step % 3 else ck)
    # a few pale lime embers dying out
    if fade < 2:
        for k in range(3):
            x, y = rnd.randint(8, 23), rnd.randint(4, 11)
            if inside[y, x] and (fade == -1 or k < 2 - fade):
                px(im, x, y, 'L' if k else 'W')
    return im


# =====================================================================================
# S2-03  cast flare 48x48, 6 frames (drawn pointing right, pivot at the hands (14,26))
# =====================================================================================
HX, HY = 14, 26


def cast_flare(i):
    W = H = 48
    im = new(W, H)
    if i == 0:   # finger-snap blink
        for r, k in ((1, 'W'), (2, 'L'), (3, 'B')):
            for a in range(0, 360, 45):
                px(im, round(HX + math.cos(math.radians(a)) * r), round(HY + math.sin(math.radians(a)) * r * 0.8), k)
        px(im, HX, HY, 'W')
        ell_ring(im, HX, HY, 6, 4, 'M', 0.5)
        return im
    if i == 1:   # hands ignite
        f = tongue_field(W, H, HX, HY + 3, 13, 4.5, curl=0.4)
        blit(im, flame_arr(f, 0.1, 3, bands=(1.8, 2.7, 3.5)))
        return im
    heads = {2: (28, 24, 5.6), 3: (39, 23, 4.8), 4: (43, 22, 3.6), 5: (45, 21, 2.2)}
    hx, hy, r = heads[i]
    if i <= 3:   # sweeps forward and stretches
        f = streak_field(W, H, (hx, hy), (HX, HY), r, 1.2)
        blit(im, flame_arr(f, i * 0.2, 9, bands=(1.9, 2.8, 3.7), drift=(HX - hx, HY - hy), scale=1.2))
    else:        # snaps off: a detached head + a thin see-through (dithered) trail
        f = streak_field(W, H, (hx, hy), (hx - 6, hy + 1), r, 0.6)
        blit(im, flame_arr(f, i * 0.2, 9, bands=(1.6, 2.4, 3.2), drift=(-1, 0.1)))
        for x in range(HX + 2, hx - 6):
            s = (x - HX) / max(1, hx - HX)
            y = round(HY + (hy - HY) * s)
            if (x + i) % (2 if i == 4 else 3) == 0:
                px(im, x, y, 'D' if i == 4 else 'S')
            if i == 4 and x % 4 == 0:
                px(im, x, y - 1, 'M')
    return im


# =====================================================================================
# S2-04  ignite pop 24x24, 5 frames
# =====================================================================================
def ignite(i):
    W = H = 24
    im = new(W, H)
    by = 21
    hs = [5, 15, 19, 11, 6]
    ws = [3.5, 4.6, 5.0, 4.0, 3.0]
    if i <= 1:
        ell_ring(im, 12, by + 1, 5 + i * 2, 1.6 + i * 0.5, 'B' if i == 0 else 'M')
    f = tongue_field(W, H, 12, by, hs[i], ws[i], curl=0.5, phase=0.6 * i)
    blit(im, flame_arr(f, i / 5, 21, bands=(1.7, 2.6, 3.4), tongue=0.2))
    if i == 2:
        px(im, 12, by - hs[i] - 2, 'L'); px(im, 9, by - 12, 'L')
    if i == 3:
        px(im, 15, by - 16, 'B')
    return im


# =====================================================================================
# S2-05  burning overlay (loop 8), sizes XS/S/M/L
# =====================================================================================
BURN = {'XS': (12, 16), 'S': (24, 32), 'M': (40, 48), 'L': (64, 80)}


def burn(size, i, n=8):
    W, H = BURN[size]
    t = i / n
    im = new(W, H)
    by = H - 2
    s = W / 24.0
    if size == 'XS':
        tongues = [(0.25, 0.42, 0.18, 0.0), (0.75, 0.36, 0.17, 0.5)]
    else:
        tongues = [(0.12, 0.42, 0.13, 0.0), (0.30, 0.30, 0.12, 0.35), (0.50, 0.20, 0.11, 0.7),
                   (0.70, 0.32, 0.12, 0.15), (0.88, 0.44, 0.13, 0.55)]
    fs = []
    for (fx, fh, fw, ph) in tongues:
        h = H * fh * (0.82 + 0.18 * math.sin(6.283 * (t + ph)))
        curl = 0.5 * math.sin(6.283 * (t + ph * 0.7))
        fs.append(tongue_field(W, H, fx * W, by, h, W * fw, curl=curl, phase=ph * 3))
    if size != 'XS':   # edge licks climbing the sides (body edges)
        for (fx, fy, ph, side) in ((0.05, 0.62, 0.2, 1), (0.95, 0.58, 0.6, -1)):
            h = H * 0.2 * (0.8 + 0.2 * math.sin(6.283 * (t + ph)))
            fs.append(tongue_field(W, H, fx * W, fy * H, h, W * 0.07, curl=0.3 * side, lean=0.1 * side))
    f = union(*fs)
    # keep the middle clear so the silhouette and face read
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    hole = np.hypot((xs - W / 2) / (W * 0.27), (ys - H * 0.42) / (H * 0.36)) < 1
    f = np.where(hole, np.minimum(f, 0.3), f)
    bands = (1.6, 2.3, 3.0) if size == 'XS' else ((1.8, 2.7, 3.6) if size == 'S' else (2.2, 3.2, 4.4))
    blit(im, flame_arr(f, t, seed=60, bands=bands, tongue=0.25 if size == 'XS' else 0.12,
                       edge=0.18 if size == 'XS' else 0.28, scale=1.6 / max(1, s ** 0.5)))
    if size != 'XS':
        # one ember rising per loop (seamless)
        ex = W * 0.62 + math.sin(6.283 * t) * s * 1.5
        ey = by - H * 0.25 - t * H * 0.55
        px(im, round(ex), round(ey), 'L' if i % 2 else 'W')
        # occasional black smoke wisp (frames 3-6 of 8)
        if 3 <= i <= 6:
            k = i - 3
            wx, wy = W * 0.3 - k * s * 0.6, H * 0.45 - k * H * 0.08
            for dx, dy in ((0, 0), (1, 0), (1, -1), (2, -1))[: (4 if k < 2 else 2)]:
                px(im, round(wx + dx * max(1, s * 0.6)), round(wy + dy), 'G' if k > 0 else 'K')
    return im


# =====================================================================================
# S2-06  Step-2 ready cue 48x64: FLASH (6) + LOOP (6). Hands at (15,40) and (33,40)
# =====================================================================================
RH = [(15, 40), (33, 40)]


def ready_flash(i):
    W, H = 48, 64
    im = new(W, H)
    cx, cy = 24, 40
    rx = [5, 9, 13, 17, 20, 22][i]
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    e = np.hypot((xs - cx) / rx, (ys - cy) / (rx * 0.5))
    band = 2.6 - i * 0.3
    f = soft(np.abs(e - 1) * rx, band)
    # flame licks up off the ring
    f = np.maximum(f, np.where((ys < cy) & (np.abs(e - 1) * rx < band + 3), 0.45, 0))
    arr = flame_arr(f, i / 6, 30, bands=(1.6, 2.4, 3.2), tongue=0.2, edge=0.4)
    if i >= 4:  # break up as it fades
        arr[((np.indices((H, W)).sum(0) + i) % 2) == 0] = 0
    blit(im, arr)
    if i <= 1:
        for hx, hy in RH:
            px(im, hx, hy, 'W'); px(im, hx + 1, hy, 'L'); px(im, hx, hy - 1, 'L')
    return im


def ready_loop(i, n=6):
    W, H = 48, 64
    im = new(W, H)
    fs = [tongue_field(W, H, hx, hy + 2, 11 + 2 * math.sin(6.283 * (i / n + k * 0.5)), 3.4,
                       curl=0.5 * math.sin(6.283 * (i / n + k * 0.3)), phase=k) for k, (hx, hy) in enumerate(RH)]
    blit(im, flame_arr(union(*fs), i / n, 44, bands=(1.6, 2.4, 3.2), tongue=0.25, edge=0.25))
    return im


# =====================================================================================
# S2-07  detonate cast ring 96x48, 7 frames
# =====================================================================================
def detonate(i):
    W, H = 96, 48
    im = new(W, H)
    cx, cy = 47.5, 23.5
    if i == 0:   # fist clench: a tight hard flash
        disc(im, cx, cy, 3, 'B'); disc(im, cx, cy, 2, 'K'); px(im, 47, 23, 'W')
        ell_ring(im, cx, cy, 7, 3.5, 'L')
        return im
    rx = [0, 12, 22, 31, 38, 43, 46][i]
    ry = rx / 2
    th = 2 if i < 5 else 1
    # sharp black shock band
    for k in range(th):
        ell_ring(im, cx, cy, rx - k, ry - k * 0.5, 'K', 1.0 if i < 5 else 0.6)
    # green fire on the outer edge
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    e = np.hypot((xs - cx) / (rx + 1.5), (ys - cy) / (ry + 1.0))
    f = soft(np.abs(e - 1) * (rx + 1.5), 1.3 if i < 5 else 0.9)
    f = np.where(e < 0.99, 0, f)
    arr = flame_arr(f, i / 7, 70, bands=(1.4, 2.0, 2.6), tongue=0.6, edge=0.45, scale=1.4)
    if i >= 5:
        arr[((np.indices((H, W)).sum(0) + i) % 2) == 0] = 0
    blit(im, arr)
    if i in (1, 2):
        ell_ring(im, cx, cy, rx * 0.5, ry * 0.5, 'D', 0.4)
    return im


# =====================================================================================
# S2-08  consume burst (S 32 / L 64), 8 frames
# =====================================================================================
def consume(size, i):
    W = H = 32 if size == 'S' else 64
    s = W / 32.0
    im = new(W, H)
    cx, cy = W / 2 - 0.5, H / 2 - 0.5
    angs = [math.radians(a) for a in range(0, 360, 45)]
    if i <= 2:   # fire sucked inward toward a black core
        R = (13 - i * 4) * s
        fs = []
        for k, a in enumerate(angs):
            rr = R * (1.0 if k % 2 == 0 else 0.8)
            ox, oy = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.85
            fs.append(streak_field(W, H, (cx + math.cos(a) * 2 * s, cy + math.sin(a) * 2 * s), (ox, oy), (2.4 - i * 0.4) * s, 0.5))
        blit(im, flame_arr(union(*fs), i / 8, 81, bands=(1.6, 2.4, 3.2), tongue=0.2, edge=0.25, drift=(1, 0)))
        disc(im, cx, cy, (2 + i) * s, 'K')
    elif i == 3:  # the tense hold: a dense void core, thin green rim
        disc(im, cx, cy, 5 * s, 'B'); disc(im, cx, cy, 4.2 * s, 'K')
        px(im, round(cx - 2 * s), round(cy - 2 * s), 'D')
    else:         # burst: sharp shards + sparks
        k = i - 4
        for j, a in enumerate(angs + [a + math.radians(22.5) for a in angs]):
            long_ = j < 8
            r0 = (2 + k * 3.2) * s * (1 if long_ else 0.8)
            ln = (5.5 - k * 1.2) * s * (1 if long_ else 0.6)
            if ln < 1:
                continue
            for q in range(int(ln) + 1):
                x = cx + math.cos(a) * (r0 + q); y = cy + math.sin(a) * (r0 + q) * 0.9
                px(im, round(x), round(y), 'L' if q >= ln - 1 else ('B' if q > ln * 0.4 else 'M'))
        if k <= 1:
            disc(im, cx, cy, (3.4 - k * 1.6) * s, 'K')
        for j in range(5):  # pale lime sparks
            a = j * 1.3 + 0.4
            r = (5 + k * 3.6) * s
            if k >= 1:
                px(im, round(cx + math.cos(a) * r), round(cy + math.sin(a) * r * 0.9), 'W' if (j + k) % 3 == 0 else 'L')
    return im


# =====================================================================================
# S2-09  stun halo 24x12, 6 frames loop (3 black wisps orbit 120 deg over the loop)
# =====================================================================================
def stun(i, n=6):
    W, H = 24, 12
    im = new(W, H)
    cx, cy, rx, ry = 11.5, 6.5, 9, 3
    ell_ring(im, cx, cy, rx, ry, 'D', 0.5)
    base = 6.283 * (i / n) / 3
    items = []
    for k in range(3):
        a = base + k * 6.283 / 3
        items.append((math.sin(a), 'wisp', a))
        a2 = a + 6.283 / 6
        items.append((math.sin(a2), 'spark', a2))
    for depth, kind, a in sorted(items):
        x, y = cx + math.cos(a) * rx, cy + math.sin(a) * ry
        front = depth > 0
        if kind == 'wisp':   # tiny black flame: dark core, green edge
            px(im, round(x), round(y), 'K'); px(im, round(x), round(y) - 1, 'K')
            px(im, round(x) + 1, round(y) - 2, 'K' if front else 'S')
            px(im, round(x) - 1, round(y), 'B' if front else 'D')
            px(im, round(x) + 1, round(y), 'M' if front else 'D')
        else:
            px(im, round(x), round(y), ('W' if i % 2 else 'L') if front else 'B')
    return im


# =====================================================================================
# S2-10  death puff 32x32, 7 frames
# =====================================================================================
def death(i):
    W = H = 32
    im = new(W, H)
    by = 28
    rnd = random.Random(5)
    if i <= 2:
        hs = [18, 24, 11][i]; ws = [6.5, 7.5, 6.0][i]
        f = tongue_field(W, H, 16, by, hs, ws, curl=0.5, phase=i)
        blit(im, flame_arr(f, i / 7, 90, bands=(2.0, 2.9, 3.8), tongue=0.15))
    # ash flakes (black) + grey-green smoke drifting up
    if i >= 2:
        k = i - 2
        for j in range(7):
            x0 = 9 + j * 2.4 + rnd.uniform(-1, 1)
            y0 = by - 8 - rnd.uniform(0, 6)
            x = x0 + math.sin(j + k * 0.9) * 1.5
            y = y0 - k * (2.2 + j % 3)
            if k >= 3 and (j + k) % 2:
                continue
            px(im, round(x), round(y), 'K')
            if j % 3 == 0 and k < 3:
                px(im, round(x) + 1, round(y), 'S')
        for j in range(3):
            sx = 12 + j * 4; sy = by - 12 - k * 3.2 - j * 2
            r = 1.4 + k * 0.5
            if k >= 4 and j == 0:
                continue
            for dy in range(-1, 2):
                for dx in range(-2, 3):
                    if abs(dx) + abs(dy) <= r and (dx + dy + k) % 2 == 0:
                        px(im, round(sx + dx), round(sy + dy), 'G')
    return im


# =====================================================================================
# range border flash: 16x4 segment (tiled along the arc), 5 frames
# =====================================================================================
def range_edge(i):
    im = new(16, 4)
    for x in range(16):
        if i == 0:
            px(im, x, 1, 'L'); px(im, x, 2, 'K')
            if x % 4 == 0: px(im, x, 1, 'W')
        elif i == 1:
            px(im, x, 1, 'B'); px(im, x, 2, 'K')
        elif i == 2:
            px(im, x, 1, 'M' if x % 3 else 'B'); px(im, x, 2, 'K' if x % 2 == 0 else 'S')
        elif i == 3:
            if x % 2 == 0: px(im, x, 1, 'D')
            if x % 3 == 0: px(im, x, 2, 'K')
        else:
            if x % 5 == 0: px(im, x, 2, 'S')
    return im
