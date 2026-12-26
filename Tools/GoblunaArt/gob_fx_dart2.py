"""Gobluna Skill 1 darts, v2: larger, more readable, plus a fading green-black trace segment."""
import math
from gob_common import *


def needle(im, x0, x1, a0, tipw, boost_flick=None):
    """black needle body rows a0,a0+1 from x0..x1, lit top edge, pale lime tip after x1."""
    for x in range(x0, x1 + 1):
        px(im, x, a0, 'K'); px(im, x, a0 + 1, 'K')
        if x0 + 1 <= x <= x1 - 1:
            px(im, x, a0 - 1, 'D')          # thin lit edge (top-left light) so black reads on dark floors
    # tip: 2 rows -> 1 row, pale lime, near-white point
    for i in range(tipw):
        x = x1 + 1 + i
        if i < tipw - 1:
            px(im, x, a0, 'L'); px(im, x, a0 + 1, 'L' if i < tipw - 2 else 'B')
        else:
            px(im, x, a0, boost_flick or 'L')
    px(im, x1 + 1, a0 - 1, 'B')


def dart2(i, n, W, H, tail, tipw, r_head, boost):
    im = new(W, H)
    a0 = H // 2 - 1
    body0 = tail
    body1 = W - tipw - 1
    # flame tail (inverted fire: green rim, black tongues inside), flowing left
    sh = streak_field(W, H, (body0 + 1.5, a0 + 0.5), (0.5, a0 + 0.5), r_head, 0.5)
    sh[:, body0 + 2:] = 0
    bands = (1.7, 2.5, 3.3) if boost else (1.5, 2.3, 3.0)
    arr = fire(sh, i / n, seed=41 if boost else 17, drift=(-1, 0), edge_amp=0.32,
               tongue=0.05 if boost else 0.25, bands=bands, scale=1.3)
    blit(im, arr)
    flick = ('W' if i % 2 == 0 else 'L') if boost else 'L'
    needle(im, body0, body1, a0, tipw, flick)
    return im


def dart_v2(i):
    return dart2(i, 4, 24, 8, 9, 4, 2.6, False)


def dart_ult_v2(i):
    return dart2(i, 5, 34, 12, 18, 4, 4.4, True)


def trace(i, n=6):
    """24x4 trail segment (pointing right = the way the dart went), green outside, black inside, fading."""
    im = new(24, 4)
    for x in range(24):
        s = x / 23.0  # 0 = older end, 1 = toward the dart
        if i == 0:
            top, mid = ('B' if s > 0.25 else 'M'), 'K'
        elif i == 1:
            top, mid = ('M' if (x % 5) else 'B'), 'K'
        elif i == 2:
            top, mid = ('D' if x % 3 else 'M'), ('K' if x % 2 == 0 else 'S')
        elif i == 3:
            top, mid = ('D' if x % 4 == 0 else None), ('K' if x % 3 == 0 else None)
        elif i == 4:
            top, mid = None, ('K' if x % 5 == 0 else None)
        else:
            top, mid = None, ('G' if x % 8 == 0 else None)
        if top:
            px(im, x, 1, top)
            if i <= 1 and x % 3 == 1:
                px(im, x, 3, 'D')
        if mid:
            px(im, x, 2, mid)
    return im
