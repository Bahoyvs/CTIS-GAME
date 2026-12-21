"""IW-F4..F7, F9, F10: Skill 2 - tether (tiling line, pulse bead + chest pop), slow zap, slowed dial, pickup stream,
ally charge burst, speed trail."""
import math, random
from iw_common import *

SQ = 0.5


# =============================================================== F4 tether (64x12, tiles on x, 6 frames)
TW, TH, TP = 64, 12, 16              # tile width/height, chain pitch (64 = 4 pitches)
SHIFTS = [0, 3, 5, 8, 11, 13]        # the chain slides ~2.7 px per frame -> loops after 16 px


def _tether_wide(i, bead_x=None, reps=3):
    """render `reps` tiles side by side with absolute-x patterns so glow / chain stay seamless, then crop the middle."""
    Wd = TW * reps
    D, E = new(Wd, TH), new(Wd, TH)
    for x in range(Wd):
        E.putpixel((x, 5), C['W']); E.putpixel((x, 6), C['W'])
        E.putpixel((x, 4), C['L'] if (x // 2) % 2 == 0 else C['C'])
        E.putpixel((x, 7), C['L'] if (x // 2) % 2 == 1 else C['C'])
    # gold chain of tiny linked hexagons riding the line: a wide link, then an edge-on one
    for x in range(Wd):
        m = (x - SHIFTS[i]) % TP
        for (c, R, a_) in ((4, 4.9, 4.2), (12, 1.8, 3.7)):
            dx = m + 0.5 - c
            if abs(dx) > R + 0.5:
                continue
            for y in range(TH):
                dy = y + 0.5 - 6.0
                if R > 3:
                    hd = max(abs(dx) * 0.866 + abs(dy) * 0.5, abs(dy)) * 4.2 / 4.2
                    inside, rim = hd <= a_, hd > a_ - 1.15
                else:                                                  # edge-on link: a thin rounded bar
                    inside = abs(dx) <= R and abs(dy) <= a_
                    rim = inside
                if inside and rim:
                    lit = (dx < 0) + (dy < 0)
                    D.putpixel((x, y), C['Q' if lit == 2 else ('G' if lit == 1 else 'Z')])
    # a spark running along the line now and then
    sp = (i * 11 + 6) % 32
    for x in range(Wd):
        if (x - sp) % 32 == 0:
            for dx, k in ((0, 'W'), (-1, 'Q'), (-2, 'G'), (1, 'L')):
                if 0 <= x + dx < Wd:
                    E.putpixel((x + dx, 5), C[k])
            E.putpixel((x, 3), C['Q']); E.putpixel((x, 8), C['Q'])
    return safe_over(glow(E, radii=(1.0, 1.0, 1.0)), D)


def tether_frame(i):
    img = _tether_wide(i)
    return img.crop((TW, 0, 2 * TW, TH))


# =============================================================== F5 pulse bead (64x12) + pop (32x32)
def bead_frame(i):
    """the bead rides the tether; head on the right (pivot), comet trail to the left."""
    Wd = 64
    D, E = new(Wd, TH), new(Wd, TH)
    hx = 56
    for x in range(Wd):                                           # comet tail
        d = hx - x
        if d < 0 or d > 40:
            continue
        a = max(0.0, 1 - d / 40)
        if (x + (i % 2)) % 2 == 0 and a * 16 > BAYER[5 % 4, x % 4] + 2:
            E.putpixel((x, 5), C['L' if a > 0.5 else 'C']); E.putpixel((x, 6), C['L' if a > 0.5 else 'C'])
        if (x + i) % 3 == 0 and a > 0.35:
            E.putpixel((x, 4 if (x // 3) % 2 else 7), C['Q' if a > 0.6 else 'G'])
    # bright gold-cyan bead: a tiny hexagon
    for dy, row in enumerate(("..QQ..", ".QWWG.", "QWWLLG", ".GLLZ.", "..GZ..")):
        for dx, ch in enumerate(row):
            if ch != '.':
                E.putpixel((hx - 3 + dx, 3 + dy), C[ch])
    sparkle(E, hx + 1, 5, 2 + (i % 2), 'L', 'W')
    return safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))


def pop_frame(i):
    """a small hexagonal shield pops on the chest, tiny Crown-Gear flash."""
    W = H = 32
    cx, cy = 16, 16
    E, D = new(W, H), new(W, H)
    r = [3.5, 8.5, 10.5, 10, 9.5][i]
    lvl = [0, 0, 0, 1, 2][i]
    for y in range(H):
        for x in range(W):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            hd = max(abs(dx) * 0.866 + abs(dy) * 0.5, abs(dy))
            if hd > r:
                continue
            if hd > r - 1.3:
                E.putpixel((x, y), C['Q' if dx + dy < 0 else 'G'])
            elif BAYER[y % 4, x % 4] < (9 if i < 3 else 6):
                E.putpixel((x, y), C['L' if i < 2 else 'C'])
    if i in (1, 2):                                               # Crown-Gear flash: three gear-tooth points + gem
        for xx, hh in ((-3, 3), (0, 5), (3, 3)):
            for yy in range(hh):
                px(E, cx + xx, cy - 1 - yy, 'W' if yy == hh - 1 else 'Q')
        for xx in range(-4, 5):
            px(E, cx + xx, cy, 'G' if abs(xx) < 4 else 'Z')
        px(E, cx, cy + 1, 'L')
    out = safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))
    if i == 1:
        sparkle(out, cx, cy - 2, 6, 'L', 'W')
    if i == 2:
        sparkle(out, cx + 9, cy - 8, 2, 'Q', 'W')
    if lvl:
        out = dim(out, lvl - 1) if lvl > 1 else out
    return out


# =============================================================== F6 slow zap (32x32)
def zap_frame(i):
    W = H = 32
    cx, cy = 16, 22
    rnd = random.Random(700 + i)
    E, D = new(W, H), new(W, H)
    rx, ry = 12.0, 6.0
    # blue magnetic arcs wrapped around the legs in an iso ring
    for seg in range(6):
        a0 = seg * math.pi / 3 + 0.5 * i
        pts = []
        for s in range(9):
            a = a0 + s * 0.11
            j = rnd.uniform(-1.4, 1.4)
            pts.append((cx + (rx + j) * math.cos(a), cy + (ry + j * 0.5) * math.sin(a) - rnd.uniform(0, 3)))
        for p0, p1 in zip(pts, pts[1:]):
            for (x, y) in bres(p0[0], p0[1], p1[0], p1[1]):
                px(E, x, y, 'W' if (x + seg) % 5 == 0 else ('L' if i < 3 else 'C'))
    # heavy-slow chevrons pointing down
    for n in range(3):
        y0 = 3 + n * 5 + [0, 1, 2, 3, 4][i] * (1 if i > 1 else 0)
        if y0 > 18:
            continue
        for dx in range(0, 4):
            k = 'Q' if n == 0 else ('G' if n == 1 else 'Z')
            px(D, cx - 4 + dx, y0 + dx, k); px(D, cx + 4 - dx, y0 + dx, k)
            px(D, cx - 4 + dx, y0 + dx + 1, 'N') if False else None
    # steel-blue static flecks
    for n in range(10):
        x, y = cx + rnd.uniform(-13, 13), cy + rnd.uniform(-9, 4)
        px(D, x, y, 'S' if n % 2 else 'C')
    out = safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))
    if i < 2:
        sparkle(out, cx + (-9 if i == 0 else 8), cy - 2, 2, 'L', 'W')
    if i >= 3:
        out = dim(out, i - 2)
    return out


# =============================================================== F7 slowed dial (32x16, loop 4)
def dial_frame(i):
    W, H = 32, 16
    cx, cy = 16, 8
    rx, ry = 14.0, 7.0
    E, D = new(W, H), new(W, H)
    rot = math.radians(7.5 * i)                                    # 4 frames x 7.5deg = one 30deg tick pitch
    for y in range(H):
        for x in range(W):
            dx, dy = (x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry
            d = math.hypot(dx, dy)
            th = math.atan2(dy, dx) - rot
            if abs(d - 1) < 0.1:
                seg = (th / (2 * math.pi) * 12) % 1.0
                D.putpixel((x, y), C['B' if seg < 0.5 else 'R'])      # sluggish royal-blue magnetic field
            elif abs(d - 0.74) < 0.09:
                D.putpixel((x, y), C['R'] if ((x + y) % 2 == 0) else C['N'])
            elif 1.1 < d < 1.28 and False:
                pass
    for k in range(12):                                            # gold tick marks like a dial
        a = k * math.pi / 6 + rot
        big = k % 3 == 0
        for rr in ((1.02, 1.18) if big else (1.0, 1.1)):
            x, y = cx + rx * rr * math.cos(a), cy + ry * rr * math.sin(a)
            lit = math.cos(a - math.radians(225))
            px(D, x, y, 'Q' if (big and lit > 0) else ('G' if big else 'Z'))
    return D


# =============================================================== F9a pickup stream (64x64, east-facing, pivot left)
def stream_frame(i):
    """the pylon's light streaming to the hero: a comet leaving the left edge going east, ending in a small burst."""
    W = H = 64
    cy = 32
    D, E = new(W, H), new(W, H)
    head = [8, 18, 29, 40, 50, 56, 58, 58][i]
    for x in range(W):
        d = head - x
        if d < 0 or d > 36:
            continue
        a = 1 - d / 36
        wv = 1 + int(round(2.5 * a))
        sway = math.sin((x + i * 4) * 0.35) * 1.5 * (1 - a)
        for dy in range(-wv, wv + 1):
            y = cy + dy + sway
            kk = 'W' if abs(dy) <= wv - 2 and a > 0.6 else ('L' if abs(dy) < wv else 'Q')
            if abs(dy) == wv:
                kk = 'Q' if a > 0.4 else 'G'
            elif a < 0.35:
                kk = 'C'
            if a < 0.2 and (x + dy) % 2:
                continue
            (E if kk in 'WLC' else D).putpixel((x, int(y)), C[kk])
    if i < 6:
        ellipse_fill(E, head, cy, 3, 3, 'L'); ellipse_fill(E, head, cy, 2, 2, 'W')
    if i >= 5:                                                     # absorbed: a burst ring at the end
        rr = [0, 0, 0, 0, 0, 4, 6, 8][i]
        for (x, y) in ellipse_pts(W, H, 58, cy, rr, rr):
            px(E, x, y, 'Q' if i == 5 else 'G')
    out = safe_over(D, glow(E, radii=(1.0, 2.0, 3.0)))
    if i in (2, 4):
        sparkle(out, head - 2, cy - 5, 2, 'Q', 'W')
    if i == 5:
        sparkle(out, 58, cy, 7, 'L', 'W')
    if i >= 6:
        out = dim(out, i - 5)
    return out


# =============================================================== F9c ally charge burst (64x64, east-facing)
def charge_frame(i):
    """a larger hex shield snaps on + a gold-cyan speed burst: streak lines and a trumpet-like flare behind (to the left)."""
    W = H = 64
    cx, cy = 36, 32
    D, E = new(W, H), new(W, H)
    shield_r = [0, 12, 17, 18, 17, 16, 14, 0][i] if False else [4, 14, 19, 19, 18, 17, 15, 12][i]
    # hex shield snaps on (outer shell, glass fill, gold seams, Crown-Gear flash at the front)
    if i >= 0:
        for y in range(H):
            for x in range(W):
                dx, dy = x + 0.5 - cx, y + 0.5 - cy
                hd = max(abs(dy) * 0.866 + abs(dx) * 0.5, abs(dx))          # point-on hexagon facing the burst direction
                if hd > shield_r:
                    continue
                if hd > shield_r - 1.6:
                    (E if i < 4 else D).putpixel((x, y), C['Q' if dx + dy < 0 else 'G'])
                elif i < 6 and BAYER[y % 4, x % 4] < [14, 8, 6, 5, 4, 3, 2, 0][i]:
                    E.putpixel((x, y), C['L' if i < 3 else 'C'])
    # trumpet flare behind: a widening cone of light flaring out to the left
    for x in range(2, cx - 6):
        t = (cx - 6 - x) / (cx - 8)                                          # 0 near the ally, 1 far behind
        reach = [0.25, 0.55, 0.85, 1.0, 1.0, 0.9, 0.6, 0.3][i]
        if t > reach:
            continue
        hw = 2 + 11 * t ** 0.8
        for dy in range(-int(hw), int(hw) + 1):
            edge = abs(dy) >= int(hw) - 0
            if edge:
                E.putpixel((x, cy + dy), C['Q' if (x + dy) % 3 else 'G'])
            elif abs(dy) <= 1 and t < 0.8:
                E.putpixel((x, cy + dy), C['W' if t < 0.4 else 'L'])
            elif BAYER[(cy + dy) % 4, x % 4] < 5 * (1 - t) + 1:
                E.putpixel((x, cy + dy), C['C'])
    # horizontal speed streaks
    for n, dy in enumerate((-10, -5, 5, 10, 0)):
        L = [12, 20, 28, 30, 26, 18, 10, 4][i] + n * 2
        x1 = cx - 10 - (i * 2 if n % 2 else 0)
        x0 = x1 - L
        for x in range(max(0, int(x0)), int(x1)):
            a = (x - x0) / max(1, L)
            if a * 16 > BAYER[(cy + dy) % 4, x % 4] + 3:
                px(E, x, cy + dy, 'W' if a > 0.8 else ('Q' if n % 2 else 'L'))
    # Crown-Gear flash on the leading face of the shield
    if 1 <= i <= 4:
        gx = cx + shield_r - 6
        for xx, hh in ((-3, 3), (0, 5), (3, 3)):
            for yy in range(hh):
                px(E, gx + xx, cy - 1 - yy, 'W' if yy == hh - 1 else 'Q')
        for xx in range(-4, 5):
            px(E, gx + xx, cy, 'G')
        px(E, gx, cy + 1, 'L')
    out = safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))
    if i in (1, 2):
        sparkle(out, cx + 6, cy - 12, 3, 'L', 'W')
        sparkle(out, 12, cy, 4, 'Q', 'W')
    return out


# =============================================================== F10 speed trail (48x32, loop 4, trail to the left)
def trail_frame(i):
    W, H = 48, 32
    fx, fy = 40, 26                                              # the feet
    D, E = new(W, H), new(W, H)
    rnd = random.Random(800 + i)
    for n, (dy, L, k) in enumerate(((-3, 28, 'Q'), (0, 34, 'L'), (3, 26, 'G'))):
        wob = [0, 1, 2, 1][(i + n) % 4]
        x1 = fx - 2
        x0 = x1 - L + wob * 2
        for x in range(max(0, int(x0)), int(x1)):
            a = (x - x0) / L
            if a * 16 + 2 > BAYER[(fy + dy) % 4, (x + i * 2) % 4] + 3:
                E.putpixel((x, fy + dy), C['W' if a > 0.85 else k])
    # tiny hexagon particles shedding off
    for n in range(4):
        px0 = fx - 8 - ((n * 9 + i * 7) % 30)
        py0 = fy - 6 + (n * 5) % 11 + [0, 1, 2, 3][(i + n) % 4] * 0.5
        a = (px0 / fx)
        if px0 < 2:
            continue
        for dx, dy, ch in ((0, -1, 'G'), (-1, 0, 'Q'), (1, 0, 'G'), (0, 1, 'Z'), (0, 0, 'L')) if n % 2 == 0 else ((0, -1, 'C'), (-1, 0, 'L'), (1, 0, 'C'), (0, 1, 'B'), (0, 0, 'W')):
            px(E, px0 + dx, py0 + dy, ch)
    return safe_over(D, glow(E, radii=(1.0, 1.6, 2.2)))
