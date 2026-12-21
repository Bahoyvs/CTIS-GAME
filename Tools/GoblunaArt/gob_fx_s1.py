"""Gobluna Skill 1: dart (S1-01), throw puff (S1-02), pierce hit (S1-03), ult dart (S1-04). Drawn pointing right."""
import math
from gob_common import *


def dart(w, h, tail, f, n, boost):
    im = new(w, h)
    a0, a1 = h // 2 - 1, h // 2
    # slim black needle body, sharp pale lime tip
    for x in range(tail, w - 3):
        px(im, x, a0, 'K'); px(im, x, a1, 'K')
    for x in (w - 3, w - 2):
        px(im, x, a0, 'L'); px(im, x, a1, 'L')
    px(im, w - 1, a0, 'W' if (boost and f % 2 == 0) else 'L')
    if boost and f % 2 == 1:
        px(im, w - 2, a0, 'W')
    # flame tail: green outside, black tongues curling along the core (inverted fire)
    emax = 2 if boost else 1
    period, tong = (5, 3) if boost else (5, 1)
    for x in range(tail):
        s = x / max(1, tail - 1)                      # 0 = far end, 1 = at the dart
        jit = 0.3 * math.sin(6.283 * (x * 0.31 + f / n)) + 0.2 * math.sin(6.283 * (x * 0.77 - 2 * f / n))
        e = int(math.floor(emax * (s ** 0.9) + 0.35 + jit))
        e = max(0, min(emax, e))
        if s < 0.12 and (x + f) % 2 == 0:
            continue                                   # ragged far end
        for dy in range(-e, e + 1):
            for row in ((a0 + dy) if dy <= 0 else (a1 + dy),):
                if dy == 0:
                    rows = (a0, a1)
                else:
                    rows = (row,)
                for r in rows:
                    if not (0 <= r < h):
                        continue
                    dist = abs(dy) if dy else 0
                    if dist == 0:
                        if ((x + (n - f) * 2) % period) < tong and s > 0.08:
                            k = 'K'                                   # black tongue curling inside the flame
                        else:
                            k = 'M' if s < 0.5 else 'B'
                    elif dist == e:
                        k = 'M' if s < 0.35 else ('L' if (boost and s > 0.85 and f % 2) else 'B')
                    else:
                        k = 'M'
                    px(im, x, r, k)
    return im


def dart_normal(i):
    return dart(14, 6, 5, i, 4, False)


def dart_ult(i):
    return dart(20, 8, 10, i, 5, True)


# ------------------------------------------------------------------ S1-02 throw puff (24x24, pivot at the hand, left-centre)
def streak(im, ox, oy, ang, length, kinds):
    a = math.radians(ang)
    for i in range(int(length) + 1):
        x, y = ox + math.cos(a) * i, oy + math.sin(a) * i
        t = i / max(1, length)
        k = kinds[min(len(kinds) - 1, int(t * len(kinds)))]
        px(im, round(x), round(y), k)


def throw(i):
    im = new(24, 24)
    ox, oy = 2, 12
    lens = [5, 11, 8, 0][i]
    for ang in (-17, 0, 17):
        ln = lens * (0.92 if ang else 1.0)
        if ln < 2:
            continue
        kinds = ['M', 'B', 'B', 'L'] if i < 2 else ['M', 'M', 'B']
        a = math.radians(ang)
        for j in range(int(ln) + 1):
            x, y = ox + math.cos(a) * j, oy + math.sin(a) * j
            t = j / max(1, ln)
            k = kinds[min(len(kinds) - 1, int(t * len(kinds)))]
            if i == 2 and j < 3:
                continue                      # the streak detaches from the hand as it fades
            px(im, round(x), round(y), k)
            if i == 1 and j in (2, 3) and ang == 0:
                px(im, round(x), round(y), 'K')   # black core inside the middle streak
    if i == 0:
        px(im, 2, 12, 'W'); px(im, 3, 12, 'L'); px(im, 2, 11, 'L'); px(im, 2, 13, 'L')
    # tiny black smoke wisp drifting up after the flames
    if i >= 2:
        wx, wy = 5 + (i - 2) * 3, 10 - (i - 2) * 3
        for dx, dy, k in ((0, 0, 'G'), (1, 0, 'G'), (1, -1, 'G'), (0, 1, 'K')) if i == 2 else \
                         ((0, 0, 'G'), (1, 0, 'G'), (1, -1, 'G'), (2, -1, 'G'), (0, 1, 'G'), (1, 1, 'K')):
            px(im, wx + dx, wy + dy, k)
    return im


# ------------------------------------------------------------------ S1-03 pierce hit (16x16, centre)
def hit(i):
    im = new(16, 16)
    cx, cy = 7.5, 7.5
    shards = [(-45, 1.0), (-22, 1.3), (0, 1.6), (22, 1.3), (45, 1.0), (-155, 0.6), (155, 0.6)]
    for si, (ang, mul) in enumerate(shards):
        a = math.radians(ang)
        r = (1.0 + i * 2.2) * mul
        ln = (3.6 - i * 0.9) * mul
        if ln < 1.0:
            continue
        n = int(round(ln))
        for j in range(n + 1):
            rr = r + j
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
            xi, yi = round(x), round(y)
            if j == n:
                px(im, xi, yi, 'L' if i < 2 else 'B')           # bright leading tip
            else:
                px(im, xi, yi, 'K')                              # black splinter body
                px(im, xi, yi - 1, 'B')                          # bright green lit edge
    if i == 0:
        for p in ((7, 7), (8, 7), (7, 8), (8, 8)):
            px(im, *p, 'L')
        px(im, 7, 7, 'W')
    return im
