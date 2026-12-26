"""IW-C1/C2: Aegis Feedback (Block feature) - parry flash (heraldic hex-panel kite shield) and the shield-gain pulse."""
import math, random
from iw_common import *

CX = 32
TIP = 58.0          # shield tip y
TOPY = 6
WMAX = 19.0
SHOULDER = 24.0     # y of the widest point


def _hw(y):
    """kite-shield half-width at row y (heraldic: straight shoulders, convex taper to the tip)."""
    if y < TOPY or y > TIP:
        return -1
    if y <= SHOULDER:
        return WMAX - max(0.0, (TOPY + 3 - y)) * 1.2          # chamfered top corners
    t = (y - SHOULDER) / (TIP - SHOULDER)
    return WMAX * (1 - t ** 1.35)


def _inside(x, y):
    hw = _hw(y)
    if hw < 0:
        return False
    # shallow dip in the top edge
    top = TOPY + 2.2 * (abs(x - CX + 0.5) / WMAX) ** 2 * (-1) + 2.2
    return abs(x + 0.5 - CX) <= hw and y >= top


def _hexcell(x, y, r):
    """flat-top hex lattice: returns (cell id, centre x, centre y, hex-distance/r)."""
    w = 1.5 * r
    h = math.sqrt(3) * r
    best = None
    for q in range(int(x / w) - 1, int(x / w) + 3):
        for rr in range(int(y / h) - 1, int(y / h) + 3):
            cx = q * w
            cy = rr * h + (h / 2 if q % 2 else 0)
            d = math.hypot(x - cx, y - cy)
            if best is None or d < best[0]:
                best = (d, q, rr, cx, cy)
    d, q, rr, cx, cy = best
    dx, dy = abs(x - cx), abs(y - cy)
    hd = max(dy / (h / 2), (0.866 * dx + 0.5 * dy) / (0.866 * r))      # flat-top hex metric, 1 = edge
    return (q, rr), cx, cy, hd, (x - cx)


def _crown_gear(S, cx, cy):
    """front-view Crown-Gear sigil: a crown of three spikes, each capped by a notched square gear tooth, hex cyan gem in the band."""
    base_y = cy + 3                                   # first band row
    for cxk, h in ((-6, 6), (0, 8), (6, 6)):
        x0 = cx + cxk
        for r in range(h):
            hw = int(round(2.4 * (1 - r / h)))
            y = base_y - 1 - r
            for xx in range(x0 - hw, x0 + hw + 1):
                k = 'Q' if xx == x0 - hw else ('Z' if xx == x0 + hw and hw > 0 else 'G')
                px(S, xx, y, k)
        top = base_y - 1 - h
        for xx in range(x0 - 1, x0 + 2):               # gear-tooth cap, 3x2 with a notch
            px(S, xx, top, 'Q' if xx != x0 + 1 else 'G')
            px(S, xx, top - 1, 'Q' if xx != x0 else 'N') if False else None
        px(S, x0 - 1, top - 1, 'Q'); px(S, x0 + 1, top - 1, 'G')
    for r, k in ((0, 'Q'), (1, 'G'), (2, 'Z')):
        for xx in range(cx - 8, cx + 9):
            px(S, xx, base_y + r, k)
    for dy, row in enumerate((".LL.", "LWWC", ".CC.")):
        for dx, ch in enumerate(row):
            if ch != '.':
                px(S, cx - 2 + dx, base_y + dy, ch)
    return S


def shield_frame(i):
    """i = 0..5."""
    W = H = 64
    E = new(W, H)           # lit (emissive) layer
    S = new(W, H)           # solid layer (gold border, medallion, sigil)
    T = [None, None, None, 0.33, 0.70, 1.15][i]            # fan-closing progress (frames 4-6)
    impact = (CX + 9, 20)
    ripple = {1: 5, 2: 15, 3: 26}.get(i)
    ang_max = 0.46

    def t_of(x, y):
        a = math.atan2((x + 0.5) - CX, TIP - y)
        return (ang_max - a) / (2 * ang_max)               # 0 on the right, 1 on the left: the fan sweeps right -> left

    # ---- depth into the silhouette
    mask = np.zeros((H, W), bool)
    for y in range(H):
        for x in range(W):
            mask[y, x] = _inside(x, y)
    dp = np.zeros((H, W), int)
    cur = mask.copy()
    for d in range(1, 5):
        dp[cur] = d
        p = np.pad(cur, 1)
        cur = cur & p[:-2, 1:-1] & p[2:, 1:-1] & p[1:-1, :-2] & p[1:-1, 2:]

    if i == 0:
        for y in range(H):
            for x in range(W):
                if mask[y, x]:
                    px(E, x, y, 'W' if dp[y, x] > 1 else 'L')
        out = glow(E)
        for (x, y, n) in ((CX - 21, 14, 5), (CX + 21, 30, 4), (CX + 2, 5, 6), (CX - 6, 52, 3)):
            sparkle(out, x, y, n, 'L', 'W')
        return out

    rnd = random.Random(11)
    r_hex = 5.2
    motes = []
    for y in range(H):
        for x in range(W):
            if not mask[y, x]:
                continue
            d = dp[y, x]
            t = t_of(x, y)
            if T is not None and T > t + 0.08 and d <= 2:
                continue                                       # the border folds away first as the fan passes
            if d <= 2:                                         # gold border, rim-lit from the upper left
                nx, ny = (x + 0.5 - CX) / WMAX, (y - 28) / 30.0
                s = -(nx * 0.7 + ny * 0.7)
                k = ('Q' if s > 0.25 else 'G') if d == 1 else ('G' if s > -0.3 else 'Z')
                if T is not None and T > t - 0.12:
                    k = {'Q': 'G', 'G': 'Z', 'Z': 'Y'}[k]
                px(S, x, y, k)
                continue
            # ---- hex light panels
            cell, hx, hy, hd, ox = _hexcell(x + 0.5, y + 0.5, r_hex)
            cx_cell = hx
            tcell = t_of(hx, hy)
            q = 0.0
            if T is not None:
                q = max(0.0, min(1.0, (T - tcell) / 0.26))
                if q >= 1.0:
                    continue
                # leaf folds toward the panel's left edge
                dyy = abs(y + 0.5 - hy)
                dxx = abs(ox) / max(0.12, 1 - q)
                hd = max(dyy / (0.866 * r_hex), (0.866 * dxx + 0.5 * dyy) / (0.866 * r_hex))
            if hd > 0.99:
                continue
            seam = hd > 0.86
            hsh = _hash(cell[0], cell[1])
            dist_imp = math.hypot(x - impact[0], y - impact[1])
            boost = ripple is not None and abs(dist_imp - ripple) < 3.2
            lit = (hsh % 5 == 0)
            if seam:
                k = 'R' if not boost else 'C'
            else:
                k = 'L' if lit else 'C'
                if hd < 0.35 and not lit:
                    k = 'L'
                if (ox < -r_hex * 0.3 and y + 0.5 < hy - 1):
                    k = 'L' if k == 'C' else 'W'               # upper-left facet catches the light
                if boost:
                    k = 'W' if k in ('L', 'W') else 'L'
                if hd > 0.72 and not boost:
                    k = 'B' if k == 'C' else 'C'
            if q > 0.4 and not seam:
                k = 'W' if hd > 0.7 else 'L'
            if i in (1, 2) and dist_imp < (7 if i == 1 else 5) and not seam:
                k = 'B'
            px(E, x, y, k)
            if T is not None and 0.55 < q < 1 and (x + y) % 3 == 0 and rnd.random() < 0.5:
                motes.append((x, y))
    # ---- medallion + Crown-Gear sigil (solid, embossed)
    if T is None or T < 0.95:
        med = new(W, H)
        for y in range(H):
            for x in range(W):
                dx, dy = abs(x + 0.5 - CX), abs(y + 0.5 - 31)
                rm = 10.0
                hdm = max(dy / (0.866 * rm), (0.866 * dx + 0.5 * dy) / (0.866 * rm))
                if hdm <= 1.0 and (T is None or t_of(x, y) > T + 0.05):
                    k = 'G' if hdm > 0.88 else ('Q' if hdm > 0.84 and x < CX else 'N')
                    px(med, x, y, k)
        _crown_gear(med, CX, 30)
        if T is not None:
            arr = np.array(med)
            for y in range(H):
                for x in range(W):
                    if t_of(x, y) <= T + 0.05:
                        arr[y, x] = 0
            med = Image.fromarray(arr, 'RGBA')
        S.alpha_composite(med)
    S = outline(S)
    # outer navy outline around the whole shield border
    # ---- clang spark star at the impact point (frames 2-3)
    if i == 1:
        ix, iy = impact
        disc(E, ix, iy, 2, 'W')
        for dx, dy, L in ((1, 0, 15), (-1, 0, 15), (0, 1, 15), (0, -1, 15)):
            ray(E, ix, iy, dx, dy, L, 3, tip='C', body='L', core='W', flank='L')
        for dx, dy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):
            ray(E, ix, iy, dx, dy, 8, 2, tip='G', body='Q', core='W', flank='Q')
    if i == 2:
        ix, iy = impact
        disc(E, ix, iy, 1, 'W')
        for dx, dy, L in ((1, 0, 10), (-1, 0, 10), (0, 1, 10), (0, -1, 10)):
            ray(E, ix, iy, dx, dy, L, 2, tip='C', body='L', core='W', flank='L')
        for dx, dy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):
            ray(E, ix, iy, dx, dy, 5, 1, tip='G', body='Q', core='W')
    out = glow(E)
    out.alpha_composite(S)
    # ---- gold sparks
    A = new(W, H)
    if i in (1, 2):
        for j in range(7):
            a = rnd.uniform(0, 6.28)
            d = 6 + i * 4 + rnd.uniform(0, 8)
            px(A, impact[0] + math.cos(a) * d, impact[1] + math.sin(a) * d, 'Q' if j % 2 else 'G')
    if T is not None:
        for (x, y) in motes[:: max(1, len(motes) // 10)]:
            n = (i - 3) + 1
            px(A, x + rnd.uniform(-2, 2), y - n * 2 - rnd.uniform(0, 3), 'Q' if (x + y) % 2 else 'G')
        extra = {3: 6, 4: 10, 5: 12}[i]
        for j in range(extra):
            px(A, CX + rnd.uniform(-19, 19), 14 + rnd.uniform(0, 40) - (i - 3) * 3, 'Q' if j % 3 == 0 else 'G')
            if j % 4 == 0:
                plus(A, int(CX + rnd.uniform(-16, 16)), int(16 + rnd.uniform(0, 34)), 'Q', 'W')
    out.alpha_composite(A)
    if i == 2:
        sparkle(out, impact[0], impact[1], 3, 'Q', 'W')
    return out


def _hash(a, b):
    v = (a * 73856093) ^ (b * 19349663)
    return (v ^ (v >> 7)) & 0xFFFF


# =============================================================== C2 shield gain pulse
FR_START = (57.0, 26.0)       # the parry point (art faces east; mirrored in game when he faces west)
CHEST = (32.0, 34.0)


def _frag(img, x, y, kind, size=1):
    """tiny hex fragment: gold (kind 0) or cyan (kind 1)."""
    if size == 2:
        rows = [".QQQ.", "QGGGZ", "ZGGZZ", ".ZZZ."] if kind == 0 else [".LLL.", "LCCCB", "BCCBB", ".BBB."]
    else:
        rows = [".QQ.", "QGGZ", ".ZZ."] if kind == 0 else [".LL.", "LCCB", ".BB."]
    sh = from_ascii(rows)
    img.alpha_composite(sh, (int(round(x - sh.width / 2)), int(round(y - sh.height / 2))))


def pulse_frame(i):
    W = H = 64
    E = new(W, H)
    rnd = random.Random(23)
    frags = []
    for j in range(12):
        a = rnd.uniform(-1.2, 1.2)
        frags.append(dict(sx=FR_START[0] + math.cos(a) * rnd.uniform(1, 5), sy=FR_START[1] + math.sin(a) * rnd.uniform(5, 15),
                          kind=j % 2, ctrl=rnd.uniform(-14, 14), lag=rnd.uniform(0, 0.12), big=(j % 4 != 0)))
    prog = [0.1, 0.45, 0.76, 1.0, 1.0, 1.0][i]
    for f in frags:
        s = max(0.0, min(1.0, (prog - f['lag']) / (1 - f['lag'])))
        if i >= 4:
            continue
        ex, ey = CHEST[0] + (1 if f['kind'] else -1) * 1.5, CHEST[1] + f['ctrl'] * 0.15
        mx, my = (f['sx'] + ex) / 2, (f['sy'] + ey) / 2 - f['ctrl']

        def at(u):
            e = u ** 1.5
            return ((1 - e) ** 2 * f['sx'] + 2 * (1 - e) * e * mx + e * e * ex,
                    (1 - e) ** 2 * f['sy'] + 2 * (1 - e) * e * my + e * e * ey)
        # motion trail: a streak behind the fragment, fading cyan/blue (cyan) or gold/brass (gold)
        if s > 0.05:
            cols = ('L', 'C', 'B') if f['kind'] else ('Q', 'G', 'Z')
            n_ = 9
            for q_ in range(n_):
                u = max(0.0, s - 0.012 * (q_ + 1) * (1 + s * 2))
                x, y = at(u)
                px(E, x, y, cols[min(2, q_ * 3 // n_)])
        x, y = at(s)
        _frag(E, x, y, f['kind'], 2 if (f['big'] and s < 0.8) else 1)
    # '+' sparks
    plus_pts = {0: [(53, 20), (60, 33)], 1: [(46, 22), (41, 36)], 2: [(36, 28), (27, 40), (44, 31)],
                3: [(35, 30), (30, 37)], 4: [(20, 26), (46, 40), (32, 20)], 5: [(14, 34), (50, 30), (32, 22)]}[i]
    for (x, y) in plus_pts:
        plus(E, x, y, 'L' if i % 2 else 'Q', 'W')
    # absorption glint at the chest + the ring that snaps around the body
    cx, cy = CHEST
    if i == 3:
        ellipse_fill(E, cx, cy, 4, 2.5, 'L'); px(E, cx, cy, 'W')
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ray(E, int(cx), int(cy), dx, dy, 5, 1, tip='C', body='L', core='W')
    if i >= 4:
        rx = [0, 0, 0, 0, 22, 17][i]
        ry = rx * 0.5
        by = cy + 2
        pts = ellipse_pts(W, H, cx, by, rx, ry)
        for (x, y) in pts:
            a = math.atan2((y - by) / 0.5, x - cx)
            front = y > by                               # near half is bright, far half dim
            lit = math.cos(a + 2.4)
            if i == 4:
                k = ('W' if lit > 0.6 else 'L') if front else 'C'
            else:
                k = ('Q' if lit > 0.5 else 'G') if front else ('B' if lit > 0.3 else 'R')
            px(E, x, y, k)
        # hexagonal studs on the ring
        for n in range(6):
            a = math.pi / 6 + n * math.pi / 3
            x, y = cx + math.cos(a) * rx, by + math.sin(a) * ry
            px(E, x, y, 'W' if i == 4 else 'Q'); px(E, x + 1, y, 'L' if i == 4 else 'G'); px(E, x, y + 1, 'C' if i == 4 else 'Z')
        if i == 4:
            ellipse_fill(E, cx, cy, 2, 1, 'W')
    out = glow(E)
    if i == 4:
        sparkle(out, int(cx), int(cy), 5, 'L', 'W')
    if i == 5:
        for (x, y) in ((cx - 16, cy - 4), (cx + 15, cy + 5), (cx + 3, cy - 10)):
            sparkle(out, int(x), int(y), 2, 'Q', 'W')
    return out
