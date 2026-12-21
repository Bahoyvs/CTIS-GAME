"""GOB-U-03 v2: ghost-skull comet of green fire (drawn flying right; trail flows left)."""
import math, random
import numpy as np
from gob_common import *
from gob_fx_s2 import flame_arr

SW, SH = 48, 40
HCX, HCY, HR = 30.5, 19.5, 11.5


def skull(i, n=8):
    t = i / n
    im = new(SW, SH)
    bob = round(math.sin(6.283 * t))          # 1 px float
    cy = HCY + bob
    ys, xs = np.mgrid[0:SH, 0:SW].astype(float)
    # --- head: round skull, light from the top-left; the jaw is a smaller rounded lobe under the front
    d_head = np.hypot((xs - HCX) / HR, (ys - cy) / (HR * 0.92))
    d_jaw = np.hypot((xs - (HCX + 2.5)) / 7.5, (ys - (cy + 7.5)) / 4.6)
    inside = (d_head < 1) | (d_jaw < 1)
    edge = inside & ~(np.roll(inside, 1, 0) & np.roll(inside, -1, 0) & np.roll(inside, 1, 1) & np.roll(inside, -1, 1))
    hx, hy = HCX - 3.5, cy - 5.5
    a = np.array(im)
    ring = (~inside) & (np.roll(inside, 1, 0) | np.roll(inside, -1, 0) | np.roll(inside, 1, 1) | np.roll(inside, -1, 1))
    a[ring & (xs > HCX - 6)] = C['K']
    for y in range(SH):
        for x in range(SW):
            if not inside[y, x]:
                continue
            q = math.hypot(x - hx, (y - hy) * 1.1) / (HR * 1.55)
            if edge[y, x]:
                k = 'W' if q < 0.55 else ('L' if q < 0.85 else 'B')
            elif q < 0.16:
                k = 'W'
            elif q < 0.55:
                k = 'L'
            elif q < 0.85:
                k = 'B'
            elif q < 1.05:
                k = 'M'
            else:
                k = 'D'
            a[y, x] = C[k]
    im = Image.fromarray(a, 'RGBA')
    # --- flame hair: tongues born at the back of the skull, streaming back (drawn over it)
    f = np.zeros((SH, SW))
    for k, (oy, ln, r0, ph) in enumerate(((-8, 22, 3.8, 0.0), (-2.5, 29, 4.8, 0.35), (3.5, 25, 4.4, 0.6), (8.5, 17, 3.0, 0.15))):
        for q in range(44):
            u = q / 43
            x = HCX - 6 - u * ln
            y = cy + oy * (1 + 0.3 * u) + 2.2 * math.sin(6.283 * (t + ph) + u * 4.5) * u
            r = r0 * (1 - u) ** 0.8 + 0.4
            f = np.maximum(f, soft(np.hypot(xs - x, ys - y), r))
    # a crescent of fire hugging the back of the head ties the tongues to it
    d_c = np.hypot((xs - HCX) / (HR + 2.2), (ys - cy) / (HR + 1.6))
    f = np.maximum(f, np.where((d_c < 1) & (d_c > 0.72) & (xs < HCX - 4), 0.62, 0))
    blit(im, flame_arr(f, t, 77, bands=(1.3, 2.0, 2.7), tongue=0.05, edge=0.38, drift=(-1, 0), scale=1.2))
    for k in range(3):   # detached wisps behind (seamless loop)
        u = (t + k / 3) % 1
        x = HCX - 32 - u * 12
        y = cy - 6 + k * 6 + math.sin(6.283 * u) * 1.5
        if x > 0:
            px(im, round(x), round(y), 'L' if u < 0.5 else 'B')
            if u < 0.4:
                px(im, round(x) + 1, round(y), 'B')
    # --- face (looking along travel): void-black sockets, nose, grin with teeth
    cyi = int(round(cy))
    ex, ey = int(HCX + 4), cyi - 1           # near eye: big
    for yy in range(-4, 5):
        for xx in range(-4, 5):
            if (xx / 3.6) ** 2 + (yy / 4.0) ** 2 <= 1:
                px(im, ex + xx, ey + yy, 'K')
    fx_, fy_ = int(HCX - 2), cyi - 1         # far eye: smaller, narrower (3/4 view)
    for yy in range(-2, 3):
        for xx in range(-1, 2):
            if (xx / 1.6) ** 2 + (yy / 2.7) ** 2 <= 1:
                px(im, fx_ + xx, fy_ + yy, 'K')
    # eye glints: a green ember deep in each socket, pulsing
    glint = 'W' if i % 4 in (0, 1) else 'L'
    px(im, ex + 1, ey, glint); px(im, ex + 1, ey + 1, 'B')
    px(im, fx_, fy_ + 1, 'B')
    # nose
    px(im, int(HCX + 1), cyi + 3, 'K'); px(im, int(HCX + 2), cyi + 3, 'K'); px(im, int(HCX + 2), cyi + 2, 'K')
    # grin: jaw chatters open on frames 2-3 and 6-7
    open_ = i % 4 in (2, 3)
    my0, my1 = cyi + 6, cyi + (10 if open_ else 8)
    for x in range(int(HCX - 2), int(HCX + 9)):
        cut = 1 if x in (int(HCX - 2), int(HCX + 8)) else 0
        for y in range(my0 + cut, my1 + 1 - cut):
            px(im, x, y, 'K')
    for x in range(int(HCX - 1), int(HCX + 8), 2):     # teeth top & bottom, jagged
        px(im, x, my0, 'L')
        px(im, x + 1, my1, 'L' if open_ else 'B')
        if open_:
            px(im, x, my0 + 1, 'B')
    return im


if __name__ == '__main__':
    from gob_glow import glow, pad
    row = new((SW + 14) * 4, SH + 14)
    for i in range(0, 8, 2):
        row.alpha_composite(glow(pad(skull(i), 7)), (i // 2 * (SW + 14), 0))
    check_palette(row)
    bg = Image.new('RGBA', row.size, (70, 68, 62, 255)); bg.alpha_composite(row); up(bg, 4).save('prev/skull.png')
