"""IW-B1..B4: Ironworks passive - Beam mode (deployment active): gauntlet aura, muzzle, tileable beam body, push-wave impact."""
import math, random
from iw_common import *


def _h(*a):
    v = 2166136261
    for x in a:
        v = ((v ^ (int(x) & 0xFFFFFFFF)) * 16777619) & 0xFFFFFFFF
    return v


# =============================================================== B1 Beam Mode Aura (32x32 loop, 6 frames)
def aura(i, n=6):
    W = H = 32
    E = new(W, H)
    c = 16.0
    ang = lambda x, y: math.degrees(math.atan2(y + 0.5 - c, x + 0.5 - c)) % 360
    rad = lambda x, y: math.hypot(x + 0.5 - c, y + 0.5 - c)
    step = 60.0 / n
    for y in range(H):
        for x in range(W):
            r, a = rad(x, y), ang(x, y)
            # outer ring: arcs turning clockwise (6-fold, so 60 deg over 6 frames loops exactly)
            if abs(r - 13.3) < 0.55:
                f = ((a - step * i) % 60) / 60.0
                if f < 0.5:
                    px(E, x, y, 'L' if f > 0.38 else 'C')
            # inner ring: shorter arcs turning the other way
            elif abs(r - 9.4) < 0.5:
                f = ((a + step * i) % 60) / 60.0
                if f < 0.34:
                    px(E, x, y, 'C' if f > 0.24 else 'B')
    # hex nodes riding the outer ring (bright 2px)
    for k in range(6):
        a = math.radians(step * i + 60 * k + 60 * 0.31)
        px(E, c + math.cos(a) * 13.3 - 0.5, c + math.sin(a) * 13.3 - 0.5, 'W')
    # circuit-rune traces along the knuckles, a pulse chasing round the fist
    ladder = ['W', 'L', 'C', 'B', 'R', None]
    for k in range(6):
        a = math.radians(30 + 60 * k)
        k_col = ladder[(k - i) % 6]
        if k_col is None:
            continue
        for s in (5.0, 6.0, 7.0):
            px(E, c + math.cos(a) * s - 0.5, c + math.sin(a) * s - 0.5, k_col)
        # little T-junction end node
        px(E, c + math.cos(a + 0.28) * 7.4 - 0.5, c + math.sin(a + 0.28) * 7.4 - 0.5, k_col if k_col in 'WLC' else 'R')
        px(E, c + math.cos(a - 0.28) * 7.4 - 0.5, c + math.sin(a - 0.28) * 7.4 - 0.5, k_col if k_col in 'WLC' else 'R')
    out = glow(E, groups=(CYAN,), radii=(0.9, 1.6, 2.2))
    # slow gold spark orbiting between the rings, with a short brass trail
    A = new(W, H)
    for t, k in ((0.30, 'Y'), (0.20, 'Z'), (0.10, 'G')):
        a = math.radians(-90 + 60 * (i - t * 6 / 1.0 * 0.5))
        px(A, c + math.cos(a) * 11.3 - 0.5, c + math.sin(a) * 11.3 - 0.5, k)
    a = math.radians(-90 + 60 * i)
    sx, sy = c + math.cos(a) * 11.3 - 0.5, c + math.sin(a) * 11.3 - 0.5
    px(A, sx, sy, 'Q')
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        if (i % 2) == 0 or dx == 0:
            px(A, sx + dx, sy + dy, 'G')
    out.alpha_composite(A)
    return out


# =============================================================== B2 Beam Muzzle (48x48, 5 frames, pivot left-middle)
MZ_CX, MZ_CY = 9, 24


def _plate(open_, twist):
    """6 gold petals of a hexagonal iris, seen from the side (squashed in x). returns (plate, hole mask info)."""
    W = H = 48
    S = new(W, H)
    R = 11.0
    sq = 0.62
    rin = 0.4 + open_ * 7.6
    for y in range(H):
        for x in range(W):
            if abs(x - MZ_CX) > 9:
                continue
            xp = (x + 0.5 - MZ_CX) / sq
            yp = (y + 0.5 - MZ_CY)
            hd = max(abs(yp), abs(xp) * 0.866 + abs(yp) * 0.5)
            if hd > R or hd < rin:
                continue
            al = math.atan2(yp, xp)
            best = 9.0
            for k in range(6):
                s = twist + math.pi / 6 + k * math.pi / 3
                d = abs((al - s + math.pi) % (2 * math.pi) - math.pi)
                best = min(best, d)
            seam = math.hypot(xp, yp) * math.sin(min(best, 1.5)) < 0.8
            if seam:
                px(S, x, y, 'C' if open_ < 0.3 else 'N')
                continue
            l = -(xp * 0.35 + yp) / R
            if hd > R - 1.3:
                k = 'Q' if l > 0.1 else 'Z'
            elif hd < rin + 1.3 and open_ > 0.2:
                k = 'Q'
            elif l > 0.55:
                k = 'Q'
            elif l < -0.35:
                k = 'Z'
            else:
                k = 'G'
            px(S, x, y, k)
    return outline(S)


def muzzle(i):
    W = H = 48
    cx, cy = MZ_CX, MZ_CY
    open_ = [0.0, 0.55, 1.0, 0.5, 0.0][i]
    twist = open_ * 0.5 - (0.12 if i == 4 else 0.0)
    E = new(W, H)
    # light in the bore
    if i == 0:
        px(E, cx, cy, 'L'); px(E, cx, cy - 1, 'C'); px(E, cx, cy + 1, 'C')
    if i >= 1 and open_ > 0:
        rin = 0.4 + open_ * 7.6
        for y in range(H):
            for x in range(W):
                xp = (x + 0.5 - cx) / 0.62
                yp = y + 0.5 - cy
                hd = max(abs(yp), abs(xp) * 0.866 + abs(yp) * 0.5)
                if hd < rin:
                    f = hd / rin
                    px(E, x, y, 'W' if f < 0.45 else ('L' if f < 0.75 else 'C'))
    if i == 1:
        lens_streak(E, cx + 2, cy, 22, 5)
        ellipse_fill(E, cx + 4, cy, 3, 6, 'L'); ellipse_fill(E, cx + 4, cy, 2, 3.5, 'W')
    if i == 2:
        lens_streak(E, cx + 2, cy, 37, 9)
        ellipse_fill(E, cx + 5, cy, 5, 10, 'C'); ellipse_fill(E, cx + 5, cy, 4, 8, 'L'); ellipse_fill(E, cx + 5, cy, 2.5, 5, 'W')
        ray(E, cx + 8, cy, 1, 0, 10, 2, tip='L', body='W', core='W', flank='L')
    if i == 3:
        lens_streak(E, cx + 2, cy, 26, 5)
        ellipse_fill(E, cx + 4, cy, 3, 6, 'C'); ellipse_fill(E, cx + 4, cy, 2, 3, 'L')
    if i == 4:
        lens_streak(E, cx + 3, cy, 12, 2)
    # gold sparks thrown to the right
    rnd = random.Random(5)
    sparks = {1: 3, 2: 8, 3: 8, 4: 5}.get(i, 0)
    for j in range(sparks):
        ang = rnd.uniform(-0.55, 0.55)
        d = 9 + (i - 1) * 4 + rnd.uniform(0, 14)
        x, y = cx + 4 + math.cos(ang) * d, cy + math.sin(ang) * d * 0.9
        px(E, x, y, 'Q' if j % 3 == 0 else 'G')
        if j % 3 == 1:
            px(E, x - 1, y, 'C')
    out = glow(E)
    out.alpha_composite(_plate(open_, twist))
    if i == 2:
        sparkle(out, cx + 7, cy, 6, 'L', 'W')
        sparkle(out, cx + 22, cy - 6, 3, 'Q', 'W')
    if i == 3:
        sparkle(out, cx + 18, cy + 5, 3, 'Q', 'W')
    return out


# =============================================================== B3 Beam Body (64x24, tileable, 6 frames)
def body(i):
    TW, H, OFF = 192, 24, 64
    E = new(TW, H)
    sc = [0, 3, 5, 8, 11, 13][i]            # chevron/hex flow, 16px period
    st = [0, 5, 11, 16, 21, 27][i]          # gold thread phase, 32px period
    for x in range(TW):
        xm = (x - sc) % 16
        fl = 1 if _h(x % 16, i, 3) % 5 == 0 else 0           # 1px edge flicker (periodic in x)
        for y in range(H):
            a = abs(y - 11.5)
            k = None
            if a <= 0.5:
                k = 'W'
            elif a <= 1.5:
                k = 'W' if _h(x % 16, y, i) % 4 == 0 else 'L'
            elif a <= 2.5:
                k = 'L'
            elif a <= 6.5:
                k = 'C'
            elif a <= 7.5:
                k = 'B'
            elif a <= 8.5:
                k = 'R'
            elif a <= 9.5 and fl:
                k = 'R'
            if k:
                px(E, x, y, k)
        # chevrons >> pushing right (engraved royal-blue arms, white-hot tips)
        for tip in (5, 9):
            for aa, dx in ((2.5, 1), (3.5, 2), (4.5, 3)):
                if xm == (tip - dx) % 16:
                    px(E, x, int(11.5 - aa), 'B'); px(E, x, int(11.5 + aa), 'B')
            if xm == tip % 16:
                px(E, x, 10, 'W'); px(E, x, 13, 'W')
                px(E, x, 9, 'B'); px(E, x, 14, 'B')
        # tiny hexagons (staggered above / below)
        hexrows = [".LLL.", "L...L", ".LLL."]
        for (x0, rows_y) in ((10, (7, 6, 5)), (12, (16, 17, 18))):
            c = (xm - x0)
            if 0 <= c < 5:
                for r, yy in enumerate(rows_y):
                    if hexrows[r][c] == 'L':
                        px(E, x, yy, 'L')
    out = glow(E, groups=(CYAN,))
    # gold filigree threads spiralling round the beam like a decorated lance
    B = new(TW, H)
    for strand in (0, 1):
        prev = None
        for x in range(TW):
            phi = 2 * math.pi * (x - st) / 32 + strand * math.pi
            y = 11.5 + 10.0 * math.sin(phi)
            front = math.cos(phi) > 0
            yi = int(round(y - 0.5))
            col = []
            ys = [yi] if prev is None else list(range(min(prev, yi), max(prev, yi) + 1))
            prev = yi
            for yy in ys:
                if front:
                    k = 'Q' if math.sin(phi) < -0.3 else ('G' if math.sin(phi) < 0.5 else 'Z')
                    px(B, x, yy, k)
                else:
                    if out.getpixel((x, yy))[3] < 255 and abs(yy + 0.5 - 11.5) > 8.8:
                        px(B, x, yy, 'Z' if abs(yy + 0.5 - 11.5) < 10.2 else 'Y')
    out.alpha_composite(B)
    return out.crop((OFF, 0, OFF + 64, H))


# =============================================================== B4 Beam Impact / Push Wave (64x64, 6 frames)
IM_CX, IM_CY = 18, 32


def _crescent(E, xf, ry, th, scale_edge=True):
    rx = 0.42 * ry + 2
    cxo = xf - rx
    cxi = cxo - th
    for y in range(64):
        for x in range(64):
            xo = (x + 0.5 - cxo) / rx
            yo = (y + 0.5 - IM_CY) / ry
            ro = math.hypot(xo, yo)
            if ro > 1.0:
                continue
            xi = (x + 0.5 - cxi) / rx
            ri = math.hypot(xi, yo)
            if ri <= 1.0:
                continue
            if ro > 0.93:
                k = 'W'
            elif ro > 0.84:
                k = 'L'
            elif ri < 1.1:
                k = 'R'
            elif ri < 1.22:
                k = 'B'
            else:
                k = 'C'
            if k == 'C' and ((x + y) % 4 == 0) and ro < 0.7:
                k = 'L'          # circuit speckle inside the wave
            px(E, x, y, k)


def impact(i):
    W = H = 64
    cx, cy = IM_CX, IM_CY
    E = new(W, H)
    xf = cx + [4, 13, 23, 32, 39, 43][i]
    ry = [7, 13, 19, 24, 27, 28][i]
    th = [6, 7, 6, 5, 3, 2][i]
    _crescent(E, xf, ry, th)
    if i >= 1:                                       # trailing echo wave
        xe = xf - 10
        ye = ry * 0.62
        rxe = 0.42 * ye + 1
        for y in range(64):
            for x in range(64):
                ro = math.hypot((x + 0.5 - (xe - rxe)) / rxe, (y + 0.5 - cy) / ye)
                ri = math.hypot((x + 0.5 - (xe - rxe - 2)) / rxe, (y + 0.5 - cy) / ye)
                if ro <= 1.0 < ri and x > cx + 3:
                    px(E, x, y, 'B' if ro > 0.85 else 'R')
    # push chevrons riding behind the wave
    for j in range(2 if i in (1, 2, 3) else 0):
        tx = xf - 14 - j * 6 - 3
        if tx > cx + 6:
            for d in range(1, 5):
                px(E, tx - d, cy - d, 'L' if j == 0 else 'C')
                px(E, tx - d, cy + d, 'L' if j == 0 else 'C')
            px(E, tx, cy, 'W' if j == 0 else 'L')
    # sparks spraying back along the beam axis (to the left)
    rnd = random.Random(3)
    for j in range(10):
        a = math.pi + rnd.uniform(-0.5, 0.5)
        v = rnd.uniform(2.5, 4.5)
        t = i - 0.0 + rnd.uniform(-0.3, 0.2)
        if t < 0 or i >= 5 and j % 2:
            continue
        d = 3 + v * (t + 0.3) * 1.6
        x, y = cx + math.cos(a) * d, cy + math.sin(a) * d
        if x < 1:
            continue
        px(E, x, y, 'W' if (j % 4 == 0 and i <= 1) else ('Q' if j % 2 else 'C'))
        if i <= 3:
            px(E, x + 1, y - math.sin(a) * 0, 'G' if j % 2 else 'B')
    # contact flash
    if i == 0:
        ellipse_fill(E, cx + 2, cy, 6, 9, 'C'); ellipse_fill(E, cx + 2, cy, 4, 6, 'L'); ellipse_fill(E, cx + 2, cy, 2, 3, 'W')
    out = glow(E)
    # gold hexagon shield-plate at the contact point
    S = new(W, H)
    if i <= 3:
        rx, ry_ = [8, 8, 7, 6][i], [9, 9, 8, 7][i]
        pts = [(cx + rx, cy), (cx + rx / 2, cy + ry_), (cx - rx / 2, cy + ry_), (cx - rx, cy), (cx - rx / 2, cy - ry_), (cx + rx / 2, cy - ry_)]
        if i == 0:
            fillk = ('W', 'W')
        else:
            fillk = ('P', 'G')
        ImageDraw.Draw(S).polygon(pts, fill=C[fillk[0]])
        if i >= 1:
            pts2 = [(cx + rx * .72, cy), (cx + rx * .36, cy + ry_ * .72), (cx - rx * .36, cy + ry_ * .72), (cx - rx * .72, cy), (cx - rx * .36, cy - ry_ * .72), (cx + rx * .36, cy - ry_ * .72)]
            ImageDraw.Draw(S).polygon(pts2, fill=C['G'])
            px(S, cx, cy, 'C'); px(S, cx - 1, cy, 'L'); px(S, cx, cy - 1, 'L')
            for dxy in ((-rx * .5, -ry_), (-rx, 0), (rx * .5, -ry_)):
                px(S, cx + dxy[0], cy + dxy[1], 'Q')
        S = outline(S) if i >= 1 else S
        if i == 3:
            S = dim(S, 1)
        out.alpha_composite(S)
    if i == 0:
        sparkle(out, cx + 3, cy, 8, 'L', 'W')
    if i == 1:
        sparkle(out, cx + 2, cy - 3, 5, 'Q', 'W')
    if i == 2:
        sparkle(out, xf - 3, cy - 10, 3, 'L', 'W')
        sparkle(out, xf - 2, cy + 12, 3, 'Q', 'W')
    if i >= 4:
        for (x, y) in ((cx - 6, cy - 3), (cx - 10, cy + 4), (cx + 3, cy - 12)):
            px(out, x, y, 'Q')
    if i == 5:
        out = dim(out, 1)
    return out
