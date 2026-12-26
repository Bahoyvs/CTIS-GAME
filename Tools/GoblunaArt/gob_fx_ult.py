"""Gobluna Ultimate (healing bounce blast) pixel effects."""
import math, random
import numpy as np
from gob_common import *
from gob_fx_s2 import flame_arr, union, ell_ring, tongue_field
from gob_refflame import ref_flame


def dither_out(im, level, seed=0):
    """remove a share of pixels in a checker/ordered pattern (level 0..3)."""
    if level <= 0:
        return im
    a = np.array(im)
    yy, xx = np.indices(a.shape[:2])
    bayer = np.array([[0, 2], [3, 1]])
    m = bayer[(yy + seed) % 2, xx % 2] < level
    a[m] = 0
    return Image.fromarray(a, 'RGBA')


# ------------------------------------------------------------------ crown (shared by U-01 / U-02 / U-08)
def crown(im, cx, cy, t, scale=1.0, n=5):
    """a small floating crown: n black-cored flames on a little ellipse, the middle tallest."""
    for k in range(n):
        u = (k - (n - 1) / 2) / ((n - 1) / 2)
        x = cx + u * 7 * scale
        bob = math.sin(6.283 * (t + k * 0.2)) * 0.6
        y = cy + abs(u) * 2.2 * scale + bob
        h = (9 - abs(u) * 3.5) * scale
        ref_flame(im, x, y, h, max(4.5, 5.6 * scale), t=(t + k * 0.37) % 1, sway=0.6, inner=False,
                  bumps=False, droplet=False, hook=1 if u >= 0 else -1, rim=1)
    # a band tying them together
    for x in range(int(cx - 7 * scale), int(cx + 7 * scale) + 1):
        u = (x - cx) / (7 * scale)
        px(im, x, round(cy + abs(u) * 2.2 * scale + 1), 'B')
    return im


# ------------------------------------------------------------------ U-02 aura (64x72, feet at (32,70))
AW, AH, AFX, AFY = 64, 72, 32, 70


def aura_back(i, n=8):
    t = i / n
    im = new(AW, AH)
    ref_flame(im, 14, 66, 36 + 3 * math.sin(6.283 * t), 18, t=(t + 0.5) % 1, hook=-1, phase=1.0)
    ref_flame(im, 50, 66, 40 + 3 * math.sin(6.283 * (t + 0.3)), 19, t=t, phase=2.0)
    ref_flame(im, 32, 50, 52 + 2 * math.sin(6.283 * (t + 0.6)), 26, t=(t + 0.25) % 1, phase=0.5)
    return im


def aura_front(i, n=8, with_crown=True):
    t = i / n
    im = new(AW, AH)
    for k, (x, h, w, ph, hk) in enumerate(((20, 10, 8, 0.0, -1), (27, 8, 7, 0.4, 1), (37, 9, 7, 0.7, -1), (44, 11, 8, 0.2, 1))):
        ref_flame(im, x, AFY, h + 1.5 * math.sin(6.283 * (t + ph)), w, t=(t + ph) % 1, sway=0.7, inner=False,
                  bumps=False, droplet=False, hook=hk)
    if with_crown:
        crown(im, AFX, 9 + math.sin(6.283 * t) * 1.0, t)
    return im


# ------------------------------------------------------------------ U-01 activation (96x96, feet at (48,92))
def activation(i, n=10):
    W = H = 96
    fx, fy = 48, 92
    im = new(W, H)
    if i <= 1:
        ell_ring(im, fx, fy, 10 + i * 8, 3 + i * 2.5, 'L' if i == 0 else 'B')
        ell_ring(im, fx, fy, 6 + i * 6, 2 + i * 2, 'M', 0.6)
    # rising spiral of fire: a helix ribbon wound around her, flames riding it (back half drawn first)
    if 1 <= i <= 6:
        grow = [0, 0.35, 0.65, 0.9, 1.0, 1.0, 1.0][i]
        rot = i * 1.1
        pts = []
        for q in range(160):
            u = q / 159
            if u > grow:
                break
            a = 6.283 * 2.3 * u + rot
            R = 24 - 12 * u
            pts.append((u, a, fx + R * math.cos(a), fy - 3 - u * 66 + R * 0.38 * math.sin(a)))
        for front in (False, True):
            ys, xs = np.mgrid[0:H, 0:W].astype(float)
            f = np.zeros((H, W))
            for (u, a, x, y) in pts:
                if (math.sin(a) > 0) != front:
                    continue
                r = 3.0 - 1.6 * u
                f = np.maximum(f, soft(np.hypot(xs - x, ys - y), r))
            arr = flame_arr(f, i / n + front * 0.3, 101, bands=(1.2, 1.8, 2.4), tongue=0.1, edge=0.3, scale=1.4)
            if not front:   # the far side reads darker
                m = arr[..., 3] > 0
                arr[m & (arr[..., 1] > 200)] = C['M']
            if i == 6:
                arr = np.array(dither_out(Image.fromarray(arr, 'RGBA'), 2, i))
            blit(im, arr)
            if i < 6:   # flame tongues riding the front of the helix
                for k, (u, a, x, y) in enumerate(pts[::14]):
                    if (math.sin(a) > 0) == front and front:
                        ref_flame(im, x, y + 1, 10 - 4 * u, 6.5 - 2 * u, t=(i / n + k * 0.3) % 1, sway=0.6,
                                  inner=False, bumps=False, droplet=False, hook=1 if k % 2 else -1, rim=1)
    # crown forms at the peak and settles into the aura
    if i >= 5:
        sc = {5: 0.6, 6: 1.25, 7: 1.1, 8: 1.0, 9: 1.0}[i]
        crown(im, fx, 29 + (i - 5) * 0.5, (i - 5) / 8, scale=sc)
        if i == 5:
            for a in range(0, 360, 45):
                px(im, round(fx + math.cos(math.radians(a)) * 10), round(30 + math.sin(math.radians(a)) * 5), 'L')
    if i >= 7:   # settle: aura front + back silhouettes fade in at the feet
        sub = aura_front(i - 7, with_crown=False)
        im.alpha_composite(dither_out(sub, 2 if i == 7 else 0, i), (fx - AFX, fy - AFY))
    return im


# ------------------------------------------------------------------ U-03 blast orb (32x32, loop 8)
def blast(i, n=8):
    W = H = 32
    t = i / n
    im = new(W, H)
    cx, cy, R = 21.5, 15.5, 9.4
    # comet tail (flows backward = left)
    tail = streak_field(W, H, (cx - 5, cy), (0.5, cy + 0.5), 8.0, 1.6)
    arr = flame_arr(tail, t, 120, bands=(1.6, 2.4, 3.2), tongue=0.1, edge=0.35, drift=(-1, 0), scale=1.2)
    blit(im, arr)
    a = np.array(im)
    for y in range(H):
        for x in range(W):
            dx, dy = x - cx, y - cy
            rho = math.hypot(dx, dy)
            if rho > R + 1:
                continue
            th = math.atan2(dy, dx)
            if rho > R:
                k = 'K'
            elif rho > R - 1.2:
                k = 'W' if (th < -1.9 and th > -2.6) else 'L'
            elif rho > R - 2.4:
                k = 'B'
            else:
                # black tongues spiral around the void core (3 arms; one loop = 1/3 turn)
                sw = math.sin(3 * (th - 6.283 * t / 3) + rho * 0.75)
                core = 3.6 + 0.5 * math.sin(6.283 * t)
                if rho < core:
                    k = 'K'
                elif sw > 0.35:
                    k = 'K'
                elif sw > -0.1:
                    k = 'S' if rho < R - 4 else 'D'
                else:
                    k = 'M' if rho > R - 4.5 else 'D'
            a[y, x] = C[k]
    im = Image.fromarray(a, 'RGBA')
    # core glint swirling
    ga = 6.283 * t
    px(im, round(cx + math.cos(ga) * 2), round(cy + math.sin(ga) * 2), 'D')
    return im


# ------------------------------------------------------------------ U-04 trail puff (16x16, 5)
def puff(i):
    im = new(16, 16)
    hs = [13, 11, 8, 6, 4]
    ws = [9, 8, 6.5, 5, 4]
    ref_flame(im, 8, 14, hs[i], ws[i], t=i / 5, sway=0.5, inner=False, bumps=False, droplet=False, rim=1)
    return dither_out(im, [0, 0, 1, 2, 3][i], i)


# ------------------------------------------------------------------ U-05 send + self heal (64x64, feet (32,62), hands (32,36))
def send(i):
    W = H = 64
    hx, hy = 32, 36
    im = new(W, H)
    rnd = random.Random(7)
    # heal-light motes surging up her body
    for k in range(12):
        x0 = 22 + rnd.random() * 20
        sp = 5 + rnd.random() * 4
        y = 62 - (i + 1) * sp + rnd.random() * 6 - k % 3 * 3
        if i - k * 0.35 < 0 or y < 4:
            continue
        x = x0 + math.sin(i * 0.9 + k) * 2
        kk = 'W' if (k + i) % 4 == 0 else 'L'
        px(im, round(x), round(y), kk)
        if i < 5:
            px(im, round(x), round(y) + 1, 'L' if kk == 'W' else 'B')
    # damage-dark flare at the hands
    if i <= 4:
        r = [3, 6, 9, 8, 5][i]
        for a in range(0, 360, 30):
            long_ = (a // 30) % 2 == 0
            rr = r * (1.3 if long_ else 0.8)
            for q in range(int(rr) + 1):
                x = hx + math.cos(math.radians(a)) * q
                y = hy + math.sin(math.radians(a)) * q * 0.8
                k = 'K' if q < rr * 0.45 else ('M' if q < rr * 0.8 else 'B')
                if i >= 3 and q < rr * 0.5:
                    continue
                px(im, round(x), round(y), k)
        if i <= 2:
            disc(im, hx, hy, 2 + i * 0.8, 'K')
            px(im, hx, hy - 3 - i, 'L')
    if i == 0:
        px(im, hx, hy, 'W')
    return im


# ------------------------------------------------------------------ U-06 arrival on an ally (48x48, centre)
def petal(im, cx, cy, ang, length, width, fill='L', edge='W', outline='D'):
    W, H = im.size
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    ux, uy = math.cos(ang), math.sin(ang) * 0.8
    px_ = (xs - cx) * ux + (ys - cy) * uy
    py_ = -(xs - cx) * uy + (ys - cy) * ux
    u = px_ / max(length, 1e-3)
    w = width * np.sin(np.clip(u, 0, 1) * math.pi) ** 0.8
    d = np.abs(py_) - w
    inside = (u > 0) & (u < 1) & (d < 0)
    ring = (u > -0.08) & (u < 1.08) & (d < 1) & ~inside
    a = np.array(im)
    a[ring & (a[..., 3] == 0)] = C[outline]
    a[inside] = C[fill]
    a[inside & (d > -1)] = C[edge]
    im.paste(Image.fromarray(a, 'RGBA'))


def arrival(i):
    W = H = 48
    cx, cy = 23.5, 25.5
    im = new(W, H)
    if i == 0:
        disc(im, cx, cy, 5, 'L'); disc(im, cx, cy, 3, 'W')
        ell_ring(im, cx, cy, 9, 7, 'B', 0.5)
        return im
    L = [0, 7, 12, 15, 17, 14, 10][i]
    Wd = [0, 2.6, 3.6, 4.0, 3.6, 2.6, 1.6][i]
    rot = 0.25 * i
    for k in range(6):
        petal(im, cx, cy, k * 1.0472 + rot, L, Wd, fill='L', edge='W' if i < 4 else 'L', outline='D' if i < 5 else 'B')
    if i <= 3:
        disc(im, cx, cy, [0, 4, 3.4, 2.6][i], 'W')
    if i >= 4:   # rebound: petals lift away as motes
        for k in range(6):
            a = k * 1.0472 + rot + 0.5
            r = L + 3 + (i - 4) * 3
            px(im, round(cx + math.cos(a) * r), round(cy + math.sin(a) * r * 0.8), 'W' if k % 2 else 'L')
        if i == 6:
            im = dither_out(im, 2, i)
    return im


# ------------------------------------------------------------------ U-07 pass-through damage (24x24, 5)
def pass_hit(i):
    W = H = 24
    im = new(W, H)
    a0, a1 = (3, 19), (21, 5)
    if i == 0:
        line(im, a0, a1, 'B')
        return im
    if i <= 2:
        f = streak_field(W, H, (a1[0] - 2, a1[1] + 2), (a0[0] + 2, a0[1] - 2), 3.4 if i == 1 else 2.6, 2.0)
        blit(im, flame_arr(f, i * 0.3, 140, bands=(1.4, 2.0, 2.6), tongue=0.1, edge=0.4, drift=(-1, 1), scale=1.3))
        # black streaks across
        for q in range(4):
            s0 = 0.15 + q * 0.2
            x = a0[0] + (a1[0] - a0[0]) * s0; y = a0[1] + (a1[1] - a0[1]) * s0
            line(im, (round(x - 1), round(y - 1)), (round(x + 2), round(y - 3 + (q % 2))), 'K')
        if i == 1:
            line(im, a0, a1, 'L')
        return im
    # black smoke
    rnd = random.Random(3)
    for k in range(5):
        x = 6 + k * 3 + rnd.randint(-1, 1)
        y = 15 - k * 2 - (i - 3) * 3
        r = 1.6 + (i - 3) * 0.6
        for yy in range(-2, 3):
            for xx in range(-2, 3):
                if xx * xx + yy * yy <= r * r and (i == 3 or (xx + yy + k) % 2 == 0):
                    px(im, x + xx, y + yy, 'K' if i == 3 and (xx + yy) % 2 == 0 else 'G')
    return im


# ------------------------------------------------------------------ U-08 end (64x72, 6)
def ult_end(i):
    im = new(AW, AH)
    im.alpha_composite(aura_back(0))
    im.alpha_composite(aura_front(0))
    cut = [0, 14, 28, 42, 56, 72][i]     # everything above this row has burned out
    a = np.array(im)
    a[:cut] = 0
    a = Image.fromarray(a, 'RGBA')
    a = dither_out(a, [0, 0, 1, 1, 2, 3][i], i)
    rnd = random.Random(11 + i)
    # grey-green smoke band where it is guttering
    for x in range(8, 56, 2):
        y = cut - 2 - rnd.randint(0, 4)
        if 0 <= y < AH and i < 5:
            px(a, x + (i % 2), y, 'G'); px(a, x + (i % 2) + 1, y - 2, 'G')
    # smoke rising from what already burned out
    for k in range(6):
        y = cut - 8 - k * 7
        x = 20 + (k * 7) % 26
        if 0 <= y < AH and i >= 1:
            for dx, dy in ((0, 0), (1, 0), (1, -1)):
                if (x + dy + i) % 2 == 0 or i < 4:
                    px(a, x + dx, y + dy, 'G')
    # a few falling black embers
    for k in range(5):
        x = 14 + k * 9
        y = 10 + i * 10 + (k * 13) % 20
        if y < AH - 2 and i >= 1:
            px(a, x, y, 'K'); px(a, x, y - 1, 'S')
    return a
