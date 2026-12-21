import math, os, sys
import numpy as np
from PIL import Image, ImageDraw
from gob_common import *

# =====================================================================
# GOB-UI-01  ability icons (32x32)
# =====================================================================
def plate():
    im = new(32, 32)
    d = ImageDraw.Draw(im)
    d.rounded_rectangle([0, 0, 31, 31], radius=5, fill=C['S'], outline=C['K'], width=1)
    # lit from top-left: inner highlight top/left, inner shade bottom/right
    for i in range(5, 27):
        px(im, i, 1, 'D'); px(im, 1, i, 'D')
        px(im, i, 30, 'K'); px(im, 30, i, 'K')
    return im


def clip_to_plate(content):
    p = np.array(plate())
    c = np.array(content)
    inner = np.zeros((32, 32), bool)
    inner[1:31, 1:31] = True
    c[~inner | (p[..., 3] == 0)] = 0
    return Image.fromarray(c, 'RGBA')


def dotted(img, pts, ks, step=2):
    for i, (x, y) in enumerate(pts):
        if i % step == 0:
            px(img, round(x), round(y), ks[(i // step) % len(ks)])


def bez(p0, p1, p2, t):
    a = (1 - t) ** 2; b = 2 * (1 - t) * t; c = t * t
    return (a * p0[0] + b * p1[0] + c * p2[0], a * p0[1] + b * p1[1] + c * p2[1])


def orb(img, cx, cy, r):
    for y in range(int(cy - r - 2), int(cy + r + 3)):
        for x in range(int(cx - r - 2), int(cx + r + 3)):
            dx, dy = x - cx, y - cy
            dist = math.hypot(dx, dy)
            if dist > r + 0.4:
                continue
            l = (-dx * 0.707 - dy * 0.707) / (dist or 1)
            if dist > r - 1.3:
                k = 'L' if l > 0.55 else 'B' if l > -0.1 else 'M' if l > -0.65 else 'D'
            else:
                k = 'K'
                if dist > r - 3.2 and l > 0.6:
                    k = 'S'
            px(img, x, y, k)
    px(img, round(cx - r * 0.55), round(cy - r * 0.62), 'W')


def icon_primary():
    im = new(32, 32)
    # bounce path: incoming arc (dim) -> impact -> outgoing arc (bright)
    inc = [(2 + 8 * s, 6 + 19 * s * s) for s in np.linspace(0, 1, 18)]
    dotted(im, inc, ['M', 'D'], 1)
    for x, y in inc[::3]:
        px(im, round(x), round(y), 'M')
    # impact on the ground
    ImageDraw.Draw(im).ellipse([6, 25, 15, 28], outline=C['B'])
    px(im, 10, 24, 'L'); px(im, 8, 24, 'B'); px(im, 12, 24, 'B')
    out = [bez((12, 24), (13, 17), (15, 20), s) for s in np.linspace(0, 1, 8)]
    dotted(im, [(12 + 0.5 * i, 25 - 1.6 * i) for i in range(1, 6)], ['L', 'B'], 1)
    orb(im, 20, 14, 8)
    return im


def icon_feature():
    im = new(32, 32)
    # healing ring on the ground (light palette)
    d = ImageDraw.Draw(im)
    d.ellipse([11, 20, 30, 29], outline=C['L'])
    d.ellipse([15, 22, 26, 27], outline=C['B'])
    px(im, 20, 24, 'W'); px(im, 21, 24, 'W'); px(im, 20, 23, 'L'); px(im, 21, 25, 'L')
    # leap arc
    P0, P1, P2 = (4, 22), (11, -5), (20, 24)
    pts = [bez(P0, P1, P2, s) for s in np.linspace(0, 1, 30)]
    dotted(im, pts, ['M', 'D'], 1)
    for x, y in pts[2::4]:
        px(im, round(x), round(y), 'B')
    # leaping green-black flame
    head = bez(P0, P1, P2, 0.58)
    tail = bez(P0, P1, P2, 0.24)
    sh = streak_field(32, 32, head, tail, 5.6, 0.7)
    drift = (tail[0] - head[0], tail[1] - head[1])
    blit(im, fire(sh, 0.15, seed=21, drift=drift, edge_amp=0.35, tongue=0.2, bands=(2.4, 3.4, 4.6)))
    return im


def ally(img, x, y):
    # tiny ally marker: head + shoulders inside a pale ring
    disc(img, x, y, 4, 'L'); disc(img, x, y, 3, 'S')
    disc(img, x, y - 1, 1, 'L'); px(img, x, y - 1, 'W')
    for dx in range(-2, 3):
        px(img, x + dx, y + 2, 'B')
    for dx in range(-1, 2):
        px(img, x + dx, y + 1, 'B')


def icon_passive():
    im = new(32, 32)
    # impact burst (dark/green: damage side)
    cx, cy = 8, 23
    for ang in range(0, 360, 45):
        a = math.radians(ang)
        ln = 6 if ang % 90 == 0 else 4
        for i in range(2, ln + 1):
            x, y = cx + math.cos(a) * i, cy + math.sin(a) * i
            px(im, round(x), round(y), 'L' if i == ln else 'B' if i > 2 else 'M')
    disc(im, cx, cy, 2, 'B'); disc(im, cx, cy, 1, 'K')
    px(im, cx - 1, cy - 1, 'S')
    # healing motes (light) rising towards two ally markers
    A1, A2 = (14, 9), (25, 18)
    for tgt, c in ((A1, (10, 18)), (A2, (13, 22))):
        pts = [bez(c, (c[0] + (tgt[0] - c[0]) * 0.1, tgt[1] + 6), (tgt[0], tgt[1] + 4), s) for s in np.linspace(0, 1, 9)]
        for i, (x, y) in enumerate(pts):
            if i % 2 == 0:
                px(im, round(x), round(y), 'W' if i % 4 == 0 else 'L')
                px(im, round(x) + 1, round(y), 'L'); px(im, round(x), round(y) + 1, 'L')
    ally(im, *A1); ally(im, *A2)
    plus(im, 21, 8)
    return im


def dart_dirs():
    return [math.radians(a) for a in (72, 46, 20)]


def icon_darts():
    im = new(32, 32)
    O = (6, 27)
    for a in dart_dirs():
        dx, dy = math.cos(a), -math.sin(a)
        p0 = (O[0] + dx * 8, O[1] + dy * 8)
        p1 = (O[0] + dx * 22, O[1] + dy * 22)
        # flame tail behind the dart
        tail = (p0[0] - dx * 11, p0[1] - dy * 11)
        sh = streak_field(32, 32, p0, tail, 3.0, 0.5)
        blit(im, fire(sh, a, seed=int(a * 10) + 3, drift=(-dx, -dy), edge_amp=0.12, bands=(1.8, 2.6, 3.4)))
        # slim black body
        nx, ny = dy, -dx  # normal; upper-left lit side
        if nx + ny > 0:
            nx, ny = -nx, -ny
        n = 16
        for i in range(n + 1):
            s = i / n
            x = p0[0] + (p1[0] - p0[0]) * s; y = p0[1] + (p1[1] - p0[1]) * s
            w = 1.0 if s < 0.8 else 0.55
            for o in (-0.7, 0.0, 0.7):
                px(im, round(x + nx * o * 1.6), round(y + ny * o * 1.6), 'K')
            px(im, round(x), round(y), 'K')
            if i % 1 == 0 and s < 0.85:
                px(im, round(x + nx * 1.2), round(y + ny * 1.2), 'B')
        px(im, round(p1[0]), round(p1[1]), 'L')
        px(im, round(p1[0] + dx), round(p1[1] + dy), 'W')
    return im


def dome_shape(W, H, cx, cy, rx, ry, lobes=6, lob=0.14, phase=0.4):
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    th = np.arctan2(ys - cy, xs - cx)
    ryE = ry * (1 + lob * np.cos(lobes * th + phase))
    e = np.hypot((xs - cx) / rx, (ys - cy) / ryE)
    return soft((e - 1) * 14, 0)


TONGUES = [3.5, 6.0, 4.5, 7.5, 5.0, 8.5, 5.5, 7.0, 4.0, 6.5, 3.5]


def fan_fire(im, cx, cy, R, phase=0.0, spread=1.0, curl=0.075, step=None):
    """Half-circle fan of green fire: pointed, curling tongues; black void core + black tongues inside."""
    n = len(TONGUES)
    d = math.pi / n
    for y in range(0, cy + 1):
        for x in range(0, 32):
            dx, dy = x - cx + 0.5, cy - y + 0.5
            r = math.hypot(dx, dy)
            if r < 0.5:
                continue
            th = math.atan2(dy, dx)  # 0..pi on the upper half; 0 = right
            th = math.pi - th  # 0 = left, pi = right (sweep goes left -> right)
            thc = th - curl * max(r - R * 0.5, 0) * spread
            idx = int(math.floor(thc / d))
            fr = thc / d - idx
            if idx < 0 or idx >= n:
                continue
            tri = 1 - abs(fr - 0.5) * 2
            tip = TONGUES[idx] * tri ** 0.85 * spread
            Ro = R + tip * 0.9
            if r > Ro:
                continue
            e = Ro - r
            if e < 0.9 and tip > 3.0:
                k = 'L'
            elif e < 1.7:
                k = 'B'
            elif e < 5.2:
                k = 'M'
            elif e < 7.4:
                k = 'D'
            else:
                k = 'S'
            inner = r < R * 0.5
            streak = math.sin(thc * 13 + r * 0.8 + phase) > 0.5 and e > 2.2
            if inner or (streak and e > 3.2):
                k = 'K'
            elif e >= 7.4 and not inner:
                k = 'K' if math.sin(thc * 9 - r * 0.6 + phase) > -0.3 else 'S'
            px(im, x, y, k)


def icon_ignite():
    im = new(32, 32)
    for i, ang in enumerate(np.linspace(-180, 0, 74)):  # the half-circle reach (sweep, brighter toward the right)
        a = math.radians(ang)
        x, y = round(16 + math.cos(a) * 15.2), round(27 + math.sin(a) * 19.5)
        px(im, x, y, 'L' if i > 52 else 'B' if i > 20 else 'M')
    px(im, 30, 25, 'W'); px(im, 29, 22, 'L')
    fan_fire(im, 16, 27, 10.5, curl=0.03)
    for x in range(2, 30):
        px(im, x, 28, 'D' if x % 2 else 'S')
    px(im, 12, 28, 'M'); px(im, 20, 28, 'M')
    for x, y in ((27, 8), (5, 6), (29, 15)):
        px(im, x, y, 'L')
    px(im, 25, 4, 'W')
    return im


def icon_detonate():
    im = new(32, 32)
    # ghost of the ignite half-circle (same composition -> reads as an upgrade)
    for ang in np.linspace(180, 360, 90):
        a = math.radians(ang)
        px(im, round(16 + math.cos(a) * 15.2), round(27 + math.sin(a) * 19.5), 'D')
    cores = [(8, 22, 2.6), (16, 17, 3.3), (24, 22, 2.6)]
    rays = {0: [-150, -110, -75, 180, -30], 1: [-125, -90, -55, -160, -20], 2: [-105, -70, -30, 0, -150]}
    for ci, (cx, cy, r) in enumerate(cores):
        for ang in rays[ci]:
            a = math.radians(ang)
            ln = 8 if ang in (-90, -110, -70) else 6
            for i in range(int(r) + 1, ln + 1):
                px(im, round(cx + math.cos(a) * i), round(cy + math.sin(a) * i), 'L' if i >= ln - 1 else 'B' if i > r + 2 else 'M')
        disc(im, cx, cy, r + 1, 'B')
        disc(im, cx, cy, r - 0.3, 'K')
        px(im, round(cx - r * 0.5), round(cy - r * 0.6), 'W')
    # stun swirl
    swirl = ["..LLL..", ".L...L.", "L..WL.L", "L.L...L", ".L.LLL."]
    # (hand-built spiral)
    sw = from_ascii(["..LLL..", ".L...L.", "L.LWL.L", "L...L.L", ".LLL.L."][:5])
    im.alpha_composite(sw, (13, 3))
    # base embers
    for x in (6, 10, 14, 18, 22, 26):
        px(im, x, 28, 'D')
    px(im, 16, 28, 'M')
    return im


def icon_ult():
    im = new(32, 32)
    head, tail = (20, 13), (6, 26)
    sh = streak_field(32, 32, head, tail, 8.6, 0.8)
    blit(im, fire(sh, 0.2, seed=33, drift=(tail[0] - head[0], tail[1] - head[1]), edge_amp=0.4,
                  tongue=0.3, bands=(2.8, 4.2, 6.0)))
    # bounce glints (pale lime)
    star4(im, 5, 27, 3)
    star4(im, 27, 5, 3)
    for x, y in ((10, 9), (28, 17), (14, 26)):
        px(im, x, y, 'L')
    return im


ICONS = [('primary', icon_primary), ('feature', icon_feature), ('passive', icon_passive),
         ('skill1', icon_darts), ('skill2-ignite', icon_ignite), ('skill2-detonate', icon_detonate),
         ('ultimate', icon_ult)]


def make_icons():
    out = []
    for name, fn in ICONS:
        base = plate()
        base.alpha_composite(clip_to_plate(fn()))
        out.append((name, base))
    return out


# =====================================================================
# 36x36 ring helpers
# =====================================================================
def ring_info():
    outer = Image.new('L', (36, 36), 0)
    ImageDraw.Draw(outer).rounded_rectangle([0, 0, 35, 35], radius=5, fill=255)
    hole = Image.new('L', (36, 36), 0)
    ImageDraw.Draw(hole).rounded_rectangle([2, 2, 33, 33], radius=4, fill=255)
    mid = Image.new('L', (36, 36), 0)
    ImageDraw.Draw(mid).rounded_rectangle([1, 1, 34, 34], radius=4, fill=255)
    o, h, m = np.array(outer) > 0, np.array(hole) > 0, np.array(mid) > 0
    ring = o & ~h
    idx = np.where(m, 1, 0)  # 0 = outer px, 1 = inner px
    u = np.zeros((36, 36))
    for y in range(36):
        for x in range(36):
            dx, dy = x - 17.5, y - 17.5
            m_ = max(abs(dx), abs(dy)) or 1
            if dy < 0 and abs(dy) >= abs(dx):
                v = dx / m_ * 0.125
            elif dx > 0 and abs(dx) > abs(dy):
                v = 0.25 + dy / m_ * 0.125
            elif dy > 0 and abs(dy) >= abs(dx):
                v = 0.5 - dx / m_ * 0.125
            else:
                v = 0.75 - dy / m_ * 0.125
            u[y, x] = v % 1.0
    return ring, idx, u


RING, IDX, U = ring_info()


def circ(a, b):
    d = abs(a - b) % 1.0
    return min(d, 1 - d)


# GOB-UI-02 ------------------------------------------------------------
def ult_frame(i, n=8):
    t = i / n
    im = new(36, 36)
    for y in range(36):
        for x in range(36):
            if not RING[y, x]:
                continue
            u = U[y, x]
            h = 0.5 + 0.3 * math.sin(6.283 * (9 * u - 3 * t)) + 0.22 * math.sin(6.283 * (23 * u - 4 * t + 0.3))
            h2 = math.sin(6.283 * (13 * u - 2 * t + 0.5))
            corner = (min(x, 35 - x) < 4 and min(y, 35 - y) < 4)
            if corner:
                h += 0.12
            if IDX[y, x] == 0:
                k = 'L' if h > 0.86 else 'B' if h > 0.66 else 'M' if h > 0.47 else None
            else:
                k = 'M' if h > 0.62 else 'D' if h > 0.3 else 'S'
                if h > 0.5 and h2 > 0.35:
                    k = 'K'
            if k:
                px(im, x, y, k)
    # bright pale-lime flare, once per loop, clockwise
    for y in range(36):
        for x in range(36):
            if not RING[y, x]:
                continue
            du = (t - U[y, x]) % 1.0  # how far behind the flare head this px is
            if du > 0.5:
                du -= 1.0
            ad = -du  # >0 ahead
            if abs(du) < 0.012:
                px(im, x, y, 'W')
            elif 0 <= du < 0.05:
                px(im, x, y, 'L')
            elif 0.05 <= du < 0.1 and (x + y) % 2 == 0:
                px(im, x, y, 'B')
            elif -0.02 < du < 0 :
                px(im, x, y, 'L')
    return im


# GOB-UI-03 ------------------------------------------------------------
def track():
    im = new(36, 36)
    for y in range(36):
        for x in range(36):
            if RING[y, x]:
                px(im, x, y, 'S')
    return im


def fill_ring(f, tex_t=0.0, full_pulse=None):
    im = track()
    n1 = field(36, 36, tex_t, 8, 1.4, (1, 0))
    n2 = field(36, 36, tex_t, 19, 1.0, (1, 0))
    for y in range(36):
        for x in range(36):
            if not RING[y, x] or U[y, x] >= f:
                continue
            a, b = n1[y, x], n2[y, x]
            if IDX[y, x] == 0:
                k = 'L' if a > 0.55 else 'B' if a > -0.3 else 'M'
            else:
                k = 'M' if a > -0.2 else 'D'
                if b > 0.55:
                    k = 'K'
            px(im, x, y, k)
    if 0 < f < 1:
        for y in range(36):
            for x in range(36):
                if RING[y, x]:
                    d = U[y, x] - f
                    if -0.018 <= d < 0:
                        px(im, x, y, 'W' if IDX[y, x] == 0 else 'L')
                    elif 0 <= d < 0.012:
                        px(im, x, y, 'L' if IDX[y, x] == 0 else 'B')
    return im


def full_pulse(i, n=6):
    t = i / n
    im = new(36, 36)
    amp = 0.5 + 0.5 * math.cos(6.283 * t)
    for y in range(36):
        for x in range(36):
            if not RING[y, x]:
                continue
            u = U[y, x]
            h = 0.5 + 0.3 * math.sin(6.283 * (7 * u - 2 * t)) + 0.25 * math.sin(6.283 * (17 * u + 3 * t)) + 0.18 * (amp - 0.5)
            h2 = math.sin(6.283 * (11 * u - 1 * t + 0.25))
            if IDX[y, x] == 0:
                k = 'W' if h > 0.98 else 'L' if h > 0.74 else 'B' if h > 0.42 else 'M'
            else:
                k = 'M' if h > 0.6 else 'D'
                if h2 > 0.2:
                    k = 'K'
                elif h > 0.9:
                    k = 'B'
            px(im, x, y, k)
    return im


# GOB-UI-04 ------------------------------------------------------------
F12 = ["......K.....", ".....KBK....", ".....KBBK...", "....KBLBK.K.", "...KBLMBKBK.", "..KBMLMMBBK.",
       "..KBMKMMMBK.", "..KBMKKMMBK.", "..KBMKKKMBK.", "..KBBMKKBBK.", "...KBBBBBK..", "....KKKKK..."]
T12 = [(".....K......", "....KBK.....", "....KBBBK..."), (".......K....", "......KBK...", ".....KBBK...", "....KBLBK..K"),
       ("......K.K...", ".....KBKBK..", ".....KBBBK.."), None]
F16 = [".......K........", "......KBK....K..", "......KBBK..KBK.", ".....KBLBK.KBLK.", ".....KBLMBKBBK..",
       "....KBLMMBBBK...", "...KBMLMMMMBBK..", "...KBMKMMMMMBK..", "..KBMKKMMMMMBBK.", "..KBMKKKMMMMMBK.",
       "..KBMKKKKMMMMBK.", "..KBBMKKKKMMBBK.", "...KBBMKKKMBBK..", "....KBBBMMBBK...",
       ".....KKBBBBKK...", ".......KKK......"]
T16 = [("......K.........", ".....KBK.....K..", ".....KBBK...KBK.", ".....KBLBK.KBLK."),
       ("........K.......", ".......KBK......", "......KBBK..K...", ".....KBLBK.KBLK."),
       ("......K....K....", ".....KBK...KBK..", ".....KBBK..KBBK.", ".....KBLBK.KBLK."), None]


def status_frames(base, tips):
    out = []
    for v in tips:
        rows = list(base)
        if v:
            for i, r in enumerate(v):
                rows[i] = r
        out.append(from_ascii(rows))
    return out


def status_set():
    return {12: status_frames(F12, [None] + [v for v in T12[:3]]),
            16: status_frames(F16, [None] + [v for v in T16[:3]])}


# =====================================================================
# v2 icons: the comet-orb is now the primary attack, the ghost skull is the Ultimate
# =====================================================================
def spiral_orb(img, cx, cy, R, t=0.0):
    a = np.array(img)
    for y in range(32):
        for x in range(32):
            dx, dy = x - cx, y - cy
            rho = math.hypot(dx, dy)
            if rho > R + 1:
                continue
            th = math.atan2(dy, dx)
            if rho > R:
                k = 'K'
            elif rho > R - 1.2:
                k = 'W' if -2.6 < th < -1.9 else 'L'
            elif rho > R - 2.3:
                k = 'B'
            else:
                sw = math.sin(3 * (th - 6.283 * t / 3) + rho * 0.8)
                if rho < 2.4 or sw > 0.45:
                    k = 'K'
                elif sw > 0.0:
                    k = 'D'
                else:
                    k = 'B' if rho > R - 3.4 else 'M'
            a[y, x] = C[k]
    img.paste(Image.fromarray(a, 'RGBA'))


def icon_primary():
    im = new(32, 32)
    # bounce path: a dotted hop the orb just came off
    inc = [(3 + 9 * s, 27 - 14 * math.sin(math.pi * s)) for s in np.linspace(0, 1, 16)]
    dotted(im, inc, ['M', 'D'], 2)
    ImageDraw.Draw(im).ellipse([9, 26, 16, 29], outline=C['B'])
    px(im, 12, 25, 'L')
    # comet tail down-left, then the orb
    head, tail = (19, 14), (5, 26)
    sh = streak_field(32, 32, head, tail, 8.0, 1.2)
    blit(im, fire(sh, 0.3, seed=12, drift=(tail[0] - head[0], tail[1] - head[1]), edge_amp=0.4,
                  tongue=0.5, bands=(2.8, 4.0, 5.4)))
    spiral_orb(im, 20, 13, 7.6, 0.1)
    return im


def icon_ult():
    im = new(32, 32)
    cx, cy, R = 19.0, 15.0, 8.6
    ys, xs = np.mgrid[0:32, 0:32].astype(float)
    # flame hair streaming back to the upper-left behind the skull
    f = np.zeros((32, 32))
    for oy, ln, r0, ph in ((-6, 15, 3.2, 0.0), (-1, 18, 3.8, 0.4), (4, 14, 3.0, 0.7)):
        for q in range(30):
            u = q / 29
            x = cx - 4 - u * ln
            y = cy + oy - u * 7 + 1.6 * math.sin(ph * 6 + u * 4.5) * u
            f = np.maximum(f, soft(np.hypot(xs - x, ys - y), r0 * (1 - u) ** 0.8 + 0.4))
    d_c = np.hypot((xs - cx) / (R + 2), (ys - cy) / (R + 1.5))
    f = np.maximum(f, np.where((d_c < 1) & (d_c > 0.7) & (xs < cx - 3), 0.6, 0))
    blit(im, fire(f, 0.25, seed=77, drift=(-1, -0.5), edge_amp=0.38, tongue=0.45, bands=(2.2, 3.1, 4.0)))
    # skull
    d_head = np.hypot((xs - cx) / R, (ys - cy) / (R * 0.92))
    d_jaw = np.hypot((xs - (cx + 2)) / 5.8, (ys - (cy + 6)) / 3.6)
    inside = (d_head < 1) | (d_jaw < 1)
    edge = inside & ~(np.roll(inside, 1, 0) & np.roll(inside, -1, 0) & np.roll(inside, 1, 1) & np.roll(inside, -1, 1))
    ring = (~inside) & (np.roll(inside, 1, 0) | np.roll(inside, -1, 0) | np.roll(inside, 1, 1) | np.roll(inside, -1, 1))
    a = np.array(im)
    a[ring & (xs > cx - 5)] = C['K']
    hx, hy = cx - 3, cy - 4.5
    for y in range(32):
        for x in range(32):
            if not inside[y, x]:
                continue
            q = math.hypot(x - hx, (y - hy) * 1.1) / (R * 1.55)
            if edge[y, x]:
                k = 'W' if q < 0.5 else ('L' if q < 0.85 else 'B')
            else:
                k = 'W' if q < 0.14 else 'L' if q < 0.55 else 'B' if q < 0.85 else 'M' if q < 1.05 else 'D'
            a[y, x] = C[k]
    im = Image.fromarray(a, 'RGBA')
    ci = int(round(cy))
    for yy in range(-3, 4):                      # near eye socket
        for xx in range(-3, 4):
            if (xx / 2.8) ** 2 + (yy / 3.2) ** 2 <= 1:
                px(im, int(cx + 3) + xx, ci - 1 + yy, 'K')
    for yy in range(-2, 3):                      # far eye
        px(im, int(cx - 2), ci - 1 + yy, 'K')
        if abs(yy) < 2:
            px(im, int(cx - 3), ci - 1 + yy, 'K')
    px(im, int(cx + 4), ci - 1, 'W'); px(im, int(cx + 4), ci, 'B')
    px(im, int(cx + 1), ci + 3, 'K'); px(im, int(cx + 2), ci + 3, 'K')
    for x in range(int(cx - 2), int(cx + 8)):    # grin
        cut = 1 if x in (int(cx - 2), int(cx + 7)) else 0
        for y in range(ci + 5 + cut, ci + 8 - cut):
            px(im, x, y, 'K')
    for x in range(int(cx - 1), int(cx + 7), 2):
        px(im, x, ci + 5, 'L'); px(im, x + 1, ci + 7, 'B')
    return im


ICONS = [('primary', icon_primary), ('feature', icon_feature), ('passive', icon_passive),
         ('skill1', icon_darts), ('skill2-ignite', icon_ignite), ('skill2-detonate', icon_detonate),
         ('ultimate', icon_ult)]
