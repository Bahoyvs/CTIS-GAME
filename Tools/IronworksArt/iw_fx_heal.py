"""IW-D4..D6: Adaptive Shield Systems - energy wave heal (ground), heal received (ally), deployment pickup."""
import math, random
from iw_common import *
from iw_fx_slam import sigil_layer


def _hexbead(img, x, y, k=0):
    rows = [(".LCC.", "LCCCB", ".BBB."), (".QGG.", "QGGGZ", ".ZZZ.")][k]
    sh = from_ascii(list(rows))
    img.alpha_composite(sh, (int(round(x - sh.width / 2)), int(round(y - sh.height / 2))))


def _cross(img, x, y, ks=('Q', 'G')):
    px(img, x, y, ks[0])
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        px(img, x + dx, y + dy, ks[1])


def _diamond(img, x, y, ks=('L', 'C')):
    px(img, x, y, ks[0])
    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
        px(img, x + dx, y + dy, ks[1])
    px(img, x, y - 2, ks[1]); px(img, x, y + 2, ks[1])


# =============================================================== D4 energy wave heal (160x80, ground iso)
D4W, D4H, D4X, D4Y = 160, 80, 80, 42


def wave_frame(i):
    W, H, cx, cy = D4W, D4H, D4X, D4Y
    rnd = random.Random(7)
    P = new(W, H)               # rising particles (behind the ring)
    for s in range(1, 7):
        for n in range(4):
            a = rnd.uniform(0, 6.28)
            rr = rnd.uniform(0.15, 0.85)
            r_s = [10, 24, 38, 50, 60, 68, 73, 74][min(7, s)]
            gx, gy = cx + math.cos(a) * r_s * rr, cy + math.sin(a) * r_s * rr * 0.5
            age = i - s
            if age < 0 or age > 3:
                continue
            x, y = gx + math.sin(age * 1.7 + n) * 2, gy - 6 * age - 3
            if y < 3:
                continue
            lay = new(W, H)
            (_cross if (n % 2 == 0) else _diamond)(lay, int(x), int(y), ('Q', 'G') if n % 2 == 0 else ('L', 'C'))
            if age >= 2:
                lay = dim(lay, age - 1)
            P.alpha_composite(lay)
    E = new(W, H)
    # centre: a rotating Crown-Gear sigil, briefly
    sig_dim = [0, 0, 0, 1, 2, None, None, None][i]
    if sig_dim is not None:
        lay = sigil_layer(W, H, cx, cy, 1.15, rot=i * 0.55)
        E.alpha_composite(dim(lay, sig_dim) if sig_dim else lay)
    if i == 0:
        ellipse_fill(E, cx, cy, 10, 5, 'L'); ellipse_fill(E, cx, cy, 6, 3, 'W')
    # the expanding ring: gold filigree with little cyan hexagon beads
    rx = [12, 26, 40, 52, 62, 68, 72, 74][i]
    ry = rx * 0.5
    if i < 8:
        pts = {}
        for n in range(int(rx * 7)):
            th = 2 * math.pi * n / (rx * 7)
            off = 1.3 * math.sin(th * 30 + i)                  # scrolled filigree
            x = cx + (rx + off) * math.cos(th)
            y = cy + (ry + off * 0.5) * math.sin(th)
            lit = math.cos(th - math.atan2(-0.7, -0.7))
            pts[(int(round(x)), int(round(y)))] = 'Q' if lit > 0.7 else ('G' if lit > -0.2 else 'Z')
        inner = ellipse_pts(W, H, cx, cy, rx - 3.5, (rx - 3.5) * 0.5)
        R_ = new(W, H)
        for (x, y), k in pts.items():
            px(R_, x, y, k)
        for j, (x, y) in enumerate(sorted(inner, key=lambda p: math.atan2(p[1] - cy, p[0] - cx))):
            if j % 3:
                px(R_, x, y, 'Z')
        nb = 14
        for b in range(nb):
            th = 2 * math.pi * b / nb + 0.16 * i
            x, y = cx + rx * math.cos(th), cy + ry * math.sin(th)
            if rx > 14:
                _hexbead(R_, x, y, 0)
        ring_dim = [0, 0, 0, 0, 0, 1, 2, 3][i]
        if ring_dim:
            R_ = dim(R_, ring_dim)
        E.alpha_composite(R_)
    out = safe_over(P, glow(E, radii=(1.0, 2.0, 3.0))) if True else None
    return out


# =============================================================== D5 heal received (ally, 32x48)
def ally_heal_frame(i):
    W, H = 32, 48
    E = new(W, H)
    for k in range(4):
        th = 2 * math.pi * k / 4 + 0.95 * i
        y = 41 - 5.6 * i - 6.5 * k
        if y < 7:
            continue
        x = 16 + 9 * math.sin(th)
        front = math.cos(th) > 0
        gold = k % 2 == 0
        if front:
            (_cross if gold else _diamond)(E, int(round(x)), int(round(y)), ('Q', 'G') if gold else ('L', 'C'))
        else:
            px(E, x, y, 'Z' if gold else 'B')
        for t_ in (1, 2):                                       # trail just below
            px(E, x - math.cos(th) * 1.0 * t_ * 0.5, y + 2 + t_, ('G', 'Z') [t_ - 1] if gold else ('C', 'B')[t_ - 1])
    # tiny Crown-Gear glyph rising above the head
    if 1 <= i <= 5:
        gl = new(W, H)
        gy = 14 - (i - 1) * 2
        rows = ["Q.Q.Q", "QGQGQ", "GGLGG", "ZZZZZ"]
        for r, row in enumerate(rows):
            for c, ch in enumerate(row):
                if ch != '.':
                    px(gl, 13 + c, gy + r, ch)
        lvl = {1: 0, 2: 0, 3: 0, 4: 1, 5: 2}[i]
        E.alpha_composite(dim(gl, lvl) if lvl else gl)
    out = glow(E, radii=(1.0, 1.8, 2.4))
    if i in (1, 3):
        px(out, 22, 24 - i * 2, 'W')
    return out


# =============================================================== D6 deployment pickup / cooldown refund (64x64)
def _gear_ring(E, cx, cy, r, teeth, rot, kt='G', kb='C'):
    for y in range(64):
        for x in range(64):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            d = math.hypot(dx, dy)
            if d > r + 3 or d < r - 3:
                continue
            ph = ((math.atan2(dy, dx) - rot) / (2 * math.pi) * teeth) % 1.0
            tooth = ph < 0.5
            if abs(d - r) < 0.7:
                px(E, x, y, kt if tooth else 'Z')
            elif tooth and r < d <= r + 2.3:
                px(E, x, y, 'Q' if d > r + 1.4 else kt)
            elif abs(d - (r - 2.6)) < 0.6:
                px(E, x, y, kb)


def pickup_frame(i):
    W = H = 64
    cx = cy = 32
    E = new(W, H)
    head = [0.3, 0.55, 0.8, 1.0, 1.0, 1.0, 1.0][i]
    if i <= 3:
        for k in range(4):
            th0 = k * math.pi / 2 + 0.4
            tail = max(0.0, head - 0.42)
            pts = []
            n = 70
            for s in range(n + 1):
                u = tail + (head - tail) * s / n
                r = 28 * (1 - u) ** 0.85 + 1.5
                th = th0 + 2.4 * u
                pts.append((u, cx + r * math.cos(th), cy + r * math.sin(th) * 0.92))
            edges, core = [], []
            for s in range(1, len(pts)):
                u, x, y = pts[s]
                px0, py0 = pts[s - 1][1], pts[s - 1][2]
                tx, ty = x - px0, y - py0
                L = math.hypot(tx, ty) or 1
                nx, ny = -ty / L, tx / L
                frac = s / n                                      # 0 = tail, 1 = head
                w = 1 + int(round(2 * frac))                       # ribbon widens towards the head
                for o in range(-w, w + 1):
                    xx, yy = x + nx * o, y + ny * o
                    if abs(o) == w:
                        edges.append((xx, yy, 'Q' if frac > 0.75 else 'G'))
                    elif abs(o) == w - 1 and w >= 2:
                        core.append((xx, yy, 'C'))
                    else:
                        core.append((xx, yy, 'W' if frac > 0.92 else ('L' if frac > 0.5 else 'C')))
            for (xx, yy, kk) in edges:
                px(E, xx, yy, kk)
            for (xx, yy, kk) in core:
                px(E, xx, yy, kk)
    if i == 3:
        ellipse_fill(E, cx, cy, 3, 3, 'L'); px(E, cx, cy, 'W')
    if i == 4:                                                    # the sharp flash at the gauntlet
        disc(E, cx, cy, 5, 'C'); disc(E, cx, cy, 3, 'L'); disc(E, cx, cy, 1, 'W')
        for dx, dy, L in ((1, 0, 15), (-1, 0, 15), (0, 1, 15), (0, -1, 15)):
            ray(E, cx, cy, dx, dy, L, 3, tip='C', body='L', core='W', flank='L')
        for dx, dy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):
            ray(E, cx, cy, dx, dy, 8, 2, tip='G', body='Q', core='W', flank='Q')
        _gear_ring(E, cx, cy, 7, 8, 0.0)
    if i == 5:
        _gear_ring(E, cx, cy, 13, 10, 2 * math.pi * 0.5)
        ring = ellipse_pts(W, H, cx, cy, 5, 5)
        for (x, y) in ring:
            px(E, x, y, 'L')
    if i == 6:
        G = new(W, H)
        _gear_ring(G, cx, cy, 17, 10, 2 * math.pi)
        E.alpha_composite(dim(G, 2))
        for (x, y) in ((cx - 14, cy - 10), (cx + 15, cy + 8), (cx + 4, cy - 18), (cx - 6, cy + 17)):
            px(E, x, y, 'Q')
    out = glow(E, radii=(1.0, 2.0, 3.0))
    if i == 4:
        sparkle(out, cx, cy, 9, 'L', 'W')
        sparkle(out, cx + 12, cy - 9, 3, 'Q', 'W')
    if i == 5:
        sparkle(out, cx - 14, cy + 8, 3, 'Q', 'W')
        sparkle(out, cx + 13, cy - 11, 2, 'L', 'W')
    if i == 3:
        sparkle(out, cx, cy, 5, 'L', 'W')
    return out
