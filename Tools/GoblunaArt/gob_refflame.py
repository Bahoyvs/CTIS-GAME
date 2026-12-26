"""Reference-style flame (user's concept art): clean silhouette, bright green rim, black body that curls into a
hooked tip, dark-green glow at the base, and a smaller green flame tongue inside the bottom. Loopable via t."""
import math
import numpy as np
from gob_common import *


def _bez(p0, p1, p2, t):
    a, b, c = (1 - t) ** 2, 2 * (1 - t) * t, t * t
    return a * p0[0] + b * p1[0] + c * p2[0], a * p0[1] + b * p1[1] + c * p2[1]


def flame_sdf(W, H, bx, by, fh, fw, t=0.0, sway=0.0, hook=1, bumps=True, phase=0.0):
    """signed distance (px, <0 inside) of the outer flame silhouette."""
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    s = math.sin(6.283 * t + phase)
    # bulb
    cx, cy, rx, ry = bx, by - 0.24 * fh, 0.5 * fw, 0.25 * fh
    d = (np.hypot((xs - cx) / rx, (ys - cy) / ry) - 1) * min(rx, ry)
    # body: a swept tongue that leans one way then hooks the other at the tip
    P0 = (bx, by - 0.30 * fh)
    P1 = (bx - 0.40 * fw * hook + sway * 0.15 * fw * s, by - 0.62 * fh)
    P2 = (bx + 0.34 * fw * hook + sway * 0.25 * fw * s, by - 0.97 * fh)
    for i in range(41):
        u = i / 40
        x, y = _bez(P0, P1, P2, u)
        r = 0.40 * fw * (1 - u) ** 0.85 + 0.55
        d = np.minimum(d, np.hypot(xs - x, ys - y) - r)
    # hooked tip curling back down
    hx, hy = P2[0] + 0.10 * fw * hook, P2[1] + 0.05 * fh
    d = np.minimum(d, np.hypot(xs - hx, ys - hy) - max(0.6, 0.07 * fw))
    # bumps climbing the trailing side (seamless: they grow in, travel up, shrink out)
    if bumps:
        for k in range(2):
            f = (t + k * 0.5) % 1.0
            u = 0.12 + 0.55 * f
            x, y = _bez(P0, P1, P2, u)
            r = 0.40 * fw * (1 - u) ** 0.85
            off = r * 0.95
            bxp, byp = x - off * hook, y + 0.02 * fh
            rr = max(0.5, 0.16 * fw * math.sin(math.pi * f))
            d = np.minimum(d, np.hypot(xs - bxp, ys - byp) - rr)
    return d


def inner_sdf(W, H, bx, by, fh, fw, t=0.0, phase=0.0):
    ys, xs = np.mgrid[0:H, 0:W].astype(float)
    k = 0.9 + 0.12 * math.sin(6.283 * t * 2 + phase)
    cx, cy, rx, ry = bx, by - 0.15 * fh, 0.21 * fw, 0.13 * fh
    d = (np.hypot((xs - cx) / rx, (ys - cy) / ry) - 1) * min(rx, ry)
    P0 = (bx, by - 0.18 * fh)
    P1 = (bx + 0.14 * fw, by - 0.33 * fh * k)
    P2 = (bx - 0.06 * fw + 0.05 * fw * math.sin(6.283 * t + phase), by - 0.52 * fh * k)
    for i in range(25):
        u = i / 24
        x, y = _bez(P0, P1, P2, u)
        r = 0.17 * fw * (1 - u) ** 0.9 + 0.3
        d = np.minimum(d, np.hypot(xs - x, ys - y) - r)
    return d


def ref_flame(im, bx, by, fh, fw, t=0.0, sway=1.0, hook=1, inner=True, outline=True, heal=False,
              phase=0.0, bumps=True, rim=None, droplet=True):
    """draw a reference-style flame with its base centre at (bx, by), fh tall, fw wide."""
    W, H = im.size
    d = flame_sdf(W, H, bx, by, fh, fw, t, sway, hook, bumps, phase)
    di = inner_sdf(W, H, bx, by, fh, fw, t, phase) if inner and fw >= 7 else None
    rim = rim if rim is not None else (2 if fw >= 18 else 1)
    a = np.array(im)
    ys = np.arange(H)[:, None].repeat(W, 1)
    v = (by - ys) / max(fh, 1)
    for y in range(H):
        for x in range(W):
            dd = d[y, x]
            k = None
            if dd > 0:
                if outline and dd <= 1.0:
                    k = 'K' if not heal else 'D'
            elif dd > -1.0:
                k = ('W' if v[y, x] > 0.55 else 'L') if heal else ('L' if (v[y, x] > 0.72 and (x + y) % 3 == 0) else 'B')
            elif rim >= 2 and dd > -2.0:
                k = 'L' if heal else ('M' if v[y, x] < 0.6 else 'B')
            else:
                vv = v[y, x]
                if heal:
                    k = 'L' if vv > 0.35 else 'B'
                else:
                    k = 'D' if vv < 0.13 else ('S' if vv < 0.27 else 'K')
                if di is not None and di[y, x] <= 0:
                    if heal:
                        k = 'W' if di[y, x] > -1 else 'L'
                    else:
                        k = 'B' if di[y, x] > -1 else 'M'
            if k:
                a[y, x] = C[k]
    out = Image.fromarray(a, 'RGBA')
    if di is not None and not heal:   # a touch of highlight on the inner tongue
        ys_, xs_ = np.nonzero(di <= -1)
        if len(xs_):
            i0 = np.argmin(xs_ + ys_ * 0.5)
            px(out, xs_[i0], ys_[i0], 'L')
    # droplet shed from the hook (seamless loop)
    if droplet and fw >= 10:
        f = (t + phase / 6.283) % 1.0
        if f < 0.7:
            s = math.sin(6.283 * t + phase)
            P2x = bx + 0.34 * fw * hook + sway * 0.25 * fw * s
            P2y = by - 0.97 * fh
            dx = P2x + (0.22 * fw + f * 0.25 * fw) * hook
            dy = P2y + 0.10 * fh - f * 0.12 * fh
            r = max(0.6, 0.05 * fw * (1 - f * 0.6))
            for yy in range(int(dy - r - 1), int(dy + r + 2)):
                for xx in range(int(dx - r - 1), int(dx + r + 2)):
                    q = math.hypot(xx - dx, yy - dy)
                    if q <= r + 0.3:
                        px(out, xx, yy, ('L' if heal else 'B') if q > r - 0.8 else ('W' if heal else 'K'))
    im.paste(out)
    return im
