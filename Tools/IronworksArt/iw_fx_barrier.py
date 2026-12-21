"""IW-E1..E7: Skill 1 - Hex Barrier (thrown core, deploy, idle loop, wall hit, destroyed, pickup, DR buff)."""
import math, random
from iw_common import *
from iw_fx_slam import sigil_layer

SQ = 0.5


def _hexd(u, v):
    """apothem-metric of a hexagon with vertices at 0/60/..: inside when <= apothem."""
    return max(abs(u) * 0.866 + abs(v) * 0.5, abs(v))


def _lit(dx, dy):
    return -(dx + dy)


# =============================================================== E1 thrown core (32x32 loop)
def proj_frame(i):
    W = H = 32
    cx, cy = 18, 16
    rot = math.radians(10 * i)                     # 6 frames x 10deg = the hexagon's 60deg period -> seamless loop
    sq = 0.84
    a = 9.0
    D, E = new(W, H), new(W, H)
    cs, sn = math.cos(rot), math.sin(rot)
    for y in range(H):
        for x in range(W):
            dx, dy = x + 0.5 - cx, (y + 0.5 - cy) / sq
            u, v = dx * cs + dy * sn, -dx * sn + dy * cs
            hd = _hexd(u, v)
            if hd > a:
                continue
            r = math.hypot(u, v)
            ang = math.atan2(v, u)
            li = _lit(dx, dy * sq)
            if hd > a - 1.8:                                       # gold hexagonal frame with a rim highlight
                D.putpixel((x, y), C['Q' if li > 3.0 else ('G' if li > -3 else 'Z')])
                continue
            if r < 2.4:                                            # the core, seen through the slits
                E.putpixel((x, y), C['W' if r < 1.3 else 'L'])
                continue
            if r < 3.3:
                D.putpixel((x, y), C['N'])
                continue
            best = None
            for k in range(6):
                da = abs((ang - math.radians(60 * k + 30) + math.pi) % (2 * math.pi) - math.pi)
                if r < a - 2.2:
                    if da < 0.11:
                        best = (k, 1)
                    elif da < 0.26 and best is None:
                        best = (k, 0)
            if best is not None:
                k, core = best
                if core:
                    d = (k - i) % 6
                    E.putpixel((x, y), C['W' if d == 0 else ('L' if d == 1 else ('C' if d == 5 else 'B'))])
                else:
                    D.putpixel((x, y), C['N'])                     # dark groove around the slit
                continue
            D.putpixel((x, y), C['P' if li > 2.5 else ('S' if li > -3.5 else 'R')])
    D = outline(D)
    out = safe_over(D, glow(E, radii=(1.2, 2.2, 3.2)))
    T = new(W, H)                                                  # faint cyan trail behind the spin
    for n in range(2):
        for dy in (-3, 0, 3):
            for t in range(4 + 2 * n):
                xx = cx - 11 - t - 3 * n
                if (xx + dy + i) % 2 == 0:
                    px(T, xx, cy + dy * (1 - 0.15 * t), ('C', 'B', 'R')[min(2, t // 2)])
    return safe_over(T, out)


# =============================================================== barrier geometry (192x128, hexagonal zone)
CW, CH = 192, 128
CXB, CYB, RB = 96, 84, 90
HW = 32                                                           # wall height (px)
VERT = [(CXB + RB * math.cos(math.radians(60 * k)), CYB + RB * SQ * math.sin(math.radians(60 * k))) for k in range(6)]
CR = 7.0                                                          # wall hex-cell radius
APO = CR * 0.866
EDGE_LIT = [0.3, -0.2, 0.2, 0.9, 0.6, 0.1]                        # how much light each wall face catches (light = top-left)
RUNES = ["X.X/.X./X.X", "XXX/.X./.X.", "X../XXX/..X", ".X./XXX/.X."]
RUNES = [[[c == 'X' for c in row] for row in r.split('/')] for r in RUNES]


def _safe_put(im, xy, v):
    if 0 <= xy[0] < im.width and 0 <= xy[1] < im.height:
        Image.Image.putpixel(im, xy, v)


def _h(*a):
    v = 0
    for q in a:
        v = (v * 73856093) ^ (int(q) * 19349663 + 7)
    return (v ^ (v >> 11)) & 0xFFFF


def cell_at(u, v):
    """flat-top hex lattice: returns (i, j, on_border)."""
    i0 = int(round(u / (1.5 * CR)))
    best = []
    for i in (i0 - 1, i0, i0 + 1):
        j0 = int(round(v / (2 * APO) - 0.5 * (i & 1)))
        for j in (j0 - 1, j0, j0 + 1):
            cu, cv = 1.5 * CR * i, 2 * APO * (j + 0.5 * (i & 1))
            best.append((math.hypot(u - cu, v - cv), i, j))
    best.sort()
    return best[0][1], best[0][2], (best[1][0] - best[0][0]) < 1.5


def cell_centre(i, j):
    return 1.5 * CR * i, 2 * APO * (j + 0.5 * (i & 1))


def _wrap(d, period=6.0):
    return (d + period / 2) % period - period / 2


def band(s, peaks, width=0.55):
    v = 0.0
    for p in peaks:
        v = max(v, 1 - abs(_wrap(s - p)) / width)
    return max(0.0, v)


def edge_xy(k, t):
    A, B = VERT[k], VERT[(k + 1) % 6]
    return A[0] + (B[0] - A[0]) * t, A[1] + (B[1] - A[1]) * t


def wall_px(D, E, k, rise, fill=0.14, peaks=(), shift=0, state=None, top_bright=True, runes=True):
    """one translucent hex-panel wall. rise 0..1. state(k, i, j) -> 0 gone, 1 intact, 2 cracked."""
    if rise <= 0.01:
        return
    A, B = VERT[k], VERT[(k + 1) % 6]
    h = HW * rise
    x0, x1 = int(min(A[0], B[0])), int(max(A[0], B[0]))
    for x in range(x0, x1 + 1):
        t = (x + 0.5 - A[0]) / (B[0] - A[0])
        if t < 0 or t > 1:
            continue
        yb = A[1] + (B[1] - A[1]) * t
        u = t * RB
        for y in range(int(yb - h) - 1, int(yb) - 1):
            hh = yb - y - 1
            if hh < 2 or hh > h:
                continue
            i, j, border = cell_at(u, hh)
            st = state(k, i, j) if state else 1
            if st == 0:
                continue
            cu, cv = cell_centre(i, j)
            bv = band(k + max(0.0, min(1.0, cu / RB)), peaks)
            if st == 2:
                bv = 1.0
            top = hh > h - 1.1
            if top:
                lit = EDGE_LIT[k]
                if rise < 0.999 and top_bright:
                    key = 'W'                                       # the rising curtain edge
                else:
                    key = 'Q' if lit > 0.55 else ('G' if lit > 0 else 'Z')
                (E if key in 'WQG' else D).putpixel((x, y), C[key])
                continue
            if hh > h - 3.2 and rise < 0.999 and top_bright:       # light curtain just under the rising edge
                if (x + y) % 2 == 0:
                    D.putpixel((x, y), C['L'])
                continue
            if border:
                if st == 2:
                    D.putpixel((x, y), C['W' if (x + y) % 2 == 0 else 'L'])
                elif bv > 0.7:
                    D.putpixel((x, y), C['L'] if (x + y) % 2 == 0 else C['C'])
                elif bv > 0.12:
                    D.putpixel((x, y), C['C'])
                elif (x + y) % 2 == 0:
                    D.putpixel((x, y), C['B'])
                continue
            dens = fill * 0.55 + 0.28 * bv
            if dens * 16 > BAYER[y % 4, x % 4]:
                D.putpixel((x, y), C['L' if bv > 0.85 else 'C'])
                continue
            if runes and 6 < hh < h - 5 and bv < 0.6:             # circuit-runes drifting up the wall
                gu, lu = divmod(int(u), 11)
                gv, lv = divmod(int(hh - shift), 16)
                if lu < 3 and lv < 3 and _h(k, gu, gv) % 3 == 0 and RUNES[_h(k, gu, gv + 5) % 4][lv][lu]:
                    D.putpixel((x, y), C['C'])


def post_px(E, k, rise, state=None):
    if rise <= 0.01:
        return
    x, yb = VERT[k]
    x = int(round(x))
    h = int(HW * rise)
    for y in range(int(yb) - h, int(yb) + 1):
        E.putpixel((x - 1, y), C['Q'])
        E.putpixel((x, y), C['G'])
        if (y + k) % 4 == 0:
            E.putpixel((x + 1, y), C['Z'])


def rail_px(E, k, p, lit=True):
    """gold ground rail along edge k; p = fraction drawn (grows from both vertices towards the middle)."""
    if p <= 0:
        return
    A, B = VERT[k], VERT[(k + 1) % 6]
    L = EDGE_LIT[k]
    ka, kb = ('Q', 'G') if L > 0.4 else (('G', 'Z') if L > -0.1 else ('G', 'Z'))
    for (P0, P1) in ((A, B), (B, A)):
        x1, y1 = P0[0] + (P1[0] - P0[0]) * p * 0.5, P0[1] + (P1[1] - P0[1]) * p * 0.5
        for (xx, yy) in bres(P0[0], P0[1], x1, y1):
            px(E, xx, yy, ka)
            px(E, xx, yy + 1, kb)


def ray_px(E, k, q, head=True):
    """rail shooting out from the centre towards vertex k."""
    if q <= 0:
        return
    vx, vy = VERT[k]
    x1, y1 = CXB + (vx - CXB) * q, CYB + (vy - CYB) * q
    for (xx, yy) in bres(CXB, CYB, x1, y1):
        px(E, xx, yy, 'G')
        px(E, xx, yy + 1, 'Z')
    if head and q < 1:
        sparkle(E, int(round(x1)), int(round(y1)), 2, 'L', 'W')


def ground_fill(D, keep=0.1, peaks=(), glints=True):
    for y in range(CH):
        for x in range(CW):
            u, v = (x + 0.5 - CXB) / RB, (y + 0.5 - CYB) / (RB * SQ)
            if _hexd(u, v) > 0.866 * 0.93:
                continue
            ang = (math.atan2(v, u) / (2 * math.pi)) % 1.0
            bv = band(ang * 6, peaks, 0.7) if peaks else 0
            if (keep + 0.16 * bv) * 16 > BAYER[y % 4, x % 4]:
                D.putpixel((x, y), C['B' if bv > 0.4 else 'R'])


def emblem(rot=0.0, dimlv=0, s=1.75):
    lay = sigil_layer(CW, CH, CXB, CYB, s, rot)
    return dim(lay, dimlv) if dimlv else lay


def compose(D, E, radii=(1.0, 1.8, 2.6)):
    return safe_over(D, glow(E, radii=radii))


def barrier(g, p=1.0, q=1.0, fill=0.14, peaks=(), shift=0, emb=None, emb_rot=0.0, state=None, stag=True,
            gfill=0.05, top_bright=True, rails=True, posts=True, ground=True):
    D, E = new(CW, CH), new(CW, CH)
    if ground and gfill > 0:
        ground_fill(D, gfill, peaks)
    STAG = [0, 0.5, 1, 1, 0.5, 0] if stag else [0] * 6
    rises = [max(0.0, min(1.0, g * 1.4 - 0.4 * STAG[k])) for k in range(6)]
    if emb is not None:
        E.alpha_composite(emb)
    back, front = (3, 4, 5), (0, 1, 2)
    for k in back:
        wall_px(D, E, k, rises[k], fill, peaks, shift, state, top_bright)
    for k in range(6):
        if rails:
            rail_px(E, k, p)
    for k in range(6):
        if q > 0:
            ray_px(E, k, q)
    for k in front:
        wall_px(D, E, k, rises[k] if k != 1 else rises[k], fill * 0.7, peaks, shift, state, top_bright)
    if posts:
        for k in range(6):
            post_px(E, k, rises[k] if rises[k] > 0 else 0)
    return D, E


def device(E, cx, cy, r=6):
    """the landed hex device, squashed flat (small, pearl + gold)."""
    for y in range(CH):
        for x in range(CW):
            dx, dy = x + 0.5 - cx, (y + 0.5 - cy) / 0.6
            hd = _hexd(dx, dy)
            if hd > r:
                continue
            if hd > r - 1.3:
                E.putpixel((x, y), C['Q' if dx + dy < 0 else 'G'])
            else:
                E.putpixel((x, y), C['P'] if dx + dy < 0 else C['S'])
    px(E, cx, cy, 'L')


def motes(out, rnd, n, y0, y1, k='Q', spread=80):
    for _ in range(n):
        x = CXB + rnd.uniform(-spread, spread)
        y = rnd.uniform(y0, y1)
        px(out, x, y, k)
        if rnd.random() < 0.4:
            px(out, x, y - 1, 'G')


# =============================================================== E2 deploy (10 frames)
PK0 = [0.0, 3.0]


def deploy_frame(i):
    rnd = random.Random(40 + i)
    G = [0, 0, 0, 0, 0.3, 0.55, 0.8, 1.0, 1.0, 1.0][i]
    Q = [0, 0.35, 0.75, 1, 1, 1, 1, 1, 1, 1][i]
    P = [0, 0, 0, 0.5, 1, 1, 1, 1, 1, 1][i]
    emb_lv = [None, None, None, None, None, 3, 2, 1, 0, 1][i]
    peaks = [] if i < 8 else [(-0.375 if i == 9 else 0.0) + 3 * m for m in range(2)]
    fill = 0.30 if 4 <= i <= 6 else 0.14
    emb = emblem(0.0, emb_lv) if emb_lv is not None else None
    D, E = barrier(G, P, Q, fill, peaks, 0, emb, gfill=0.0 if i < 4 else 0.09, top_bright=(G < 1.0))
    if i == 0:                                                  # the device slams down: gold flash
        device(E, CXB, CYB - 3, 7)
        for (x, y) in ellipse_pts(CW, CH, CXB, CYB, 16, 8):
            px(E, x, y, 'Q')
        ellipse_fill(E, CXB, CYB, 6, 3, 'W')
    if i == 1:
        device(E, CXB, CYB, 6)
        for (x, y) in ellipse_pts(CW, CH, CXB, CYB, 28, 14):
            px(E, x, y, 'G' if (x + y) % 3 else 'Q')
    if i == 2:
        for (x, y) in ellipse_pts(CW, CH, CXB, CYB, 44, 22):
            if (x + y) % 3 == 0:
                px(E, x, y, 'G')
        ellipse_fill(E, CXB, CYB, 4, 2, 'L')
    out = compose(D, E)
    if i == 0:
        sparkle(out, CXB, CYB - 3, 9, 'Q', 'W')
        sparkle(out, CXB + 22, CYB - 8, 3, 'L', 'W')
    if i == 3:
        for k in range(6):
            sparkle(out, int(VERT[k][0]), int(VERT[k][1]), 3, 'L', 'W')
    if 4 <= i <= 7:
        motes(out, rnd, 14, 20, 110, 'Q')
        for k in (2, 3):
            sparkle(out, int(VERT[k][0]) + (2 if k == 2 else -2), int(VERT[k][1]) - int(HW * min(1, G)), 3, 'Q', 'W')
    if i == 8:
        sparkle(out, CXB, CYB, 12, 'L', 'W')
        motes(out, rnd, 10, 30, 110, 'Q')
        sparkle(out, CXB - 40, CYB - 20, 4, 'Q', 'W')
        sparkle(out, CXB + 46, CYB + 8, 3, 'Q', 'W')
    return out


# =============================================================== E3 idle loop (8 frames)
def idle_frame(i):
    peaks = [0.375 * i + 3 * m for m in range(2)]
    emb_lv = [1, 1, 1, 0, 0, 1, 1, 1][i]
    emb = emblem(0.0, emb_lv)
    D, E = barrier(1.0, 1.0, 0.0, 0.09, peaks, 2 * i, emb, top_bright=False, gfill=0.04)
    out = compose(D, E)
    for m in range(2):
        s = peaks[m] % 6
        k = int(s) % 6
        x, y = edge_xy(k, s - int(s))
        if i in (1, 2, 5, 6):
            sparkle(out, int(x), int(y - HW + 4), 2, 'L', 'W') if m == 0 else None
    return out


# =============================================================== E4 wall hit (48x48)
def hit_frame(i):
    W = H = 48
    cx, cy = 24, 25
    D, E = new(W, H), new(W, H)
    cr = 4.6
    apo = cr * 0.866
    for ca in range(-6, 7):
        for cb in range(-6, 6):
            ccx = cx + 1.5 * cr * ca
            ccy = cy + 2 * apo * (cb + 0.5 * (ca & 1))
            d = math.hypot(ccx - cx, ccy - cy)
            ring = int(round(d / (2 * apo)))
            wave = i - ring                                        # the ripple front travels outward
            if wave < 0 or wave > 2 or ring > 3:
                continue
            for y in range(int(ccy - cr) - 1, int(ccy + cr) + 2):
                for x in range(int(ccx - cr) - 1, int(ccx + cr) + 2):
                    if not (0 <= x < W and 0 <= y < H):
                        continue
                    hd = _hexd(x + 0.5 - ccx, y + 0.5 - ccy)
                    if hd > apo * 0.97:
                        continue
                    edge = hd > apo * 0.97 - 1.1
                    if wave == 0:
                        (E if edge or BAYER[y % 4, x % 4] < 7 else D).putpixel((x, y), C['W' if edge else 'L'])
                    elif wave == 1:
                        if edge:
                            D.putpixel((x, y), C['L'])
                        elif 5 > BAYER[y % 4, x % 4]:
                            D.putpixel((x, y), C['C'])
                    elif edge and (x + y) % 2 == 0:
                        D.putpixel((x, y), C['B'])
    if i <= 1:                                                     # gold outline flash around the struck cluster
        for (x, y) in ellipse_pts(W, H, cx, cy, 10 + i * 5, 10 + i * 5):
            if (x + y) % 2 == 0:
                px(E, x, y, 'Q')
    out = safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))
    rnd = random.Random(i + 3)
    for n in range(8):                                             # sparks bounce off the wall
        a = n * 0.8 + 0.2
        r = 7 + 6 * i + rnd.uniform(0, 3)
        x = cx + math.cos(a) * r
        y = cy + math.sin(a) * r * 0.85 + (i * i * 0.9 if math.sin(a) > -0.2 else 0)
        px(out, x, y, ('W', 'Q', 'L', 'G')[(n + i) % 4] if i < 3 else ('G', 'C', 'B')[n % 3])
        if i < 3:
            px(out, x - math.cos(a), y - math.sin(a), 'G' if n % 2 else 'C')
    if i == 0:
        sparkle(out, cx, cy, 4, 'L', 'W')
    return out


# =============================================================== E5 destroyed (8 frames)
CELLS_ALL = {}
for k in range(6):
    for i_ in range(-1, 12):
        for j_ in range(-1, 5):
            cu, cv = cell_centre(i_, j_)
            if 0 <= cu <= RB and 2 < cv < HW:
                CELLS_ALL[(k, i_, j_)] = (cu, cv)


def _break_time(k, i, j):
    cu, _ = cell_centre(i, j)
    s = k + cu / RB
    order = (s - 3.0) % 6                                          # the cascade starts at the back and runs around
    return 0.4 + order * 0.55 + (_h(k, i, j) % 100) / 100 * 0.7


def destroy_frame(i):
    rnd = random.Random(60 + i)

    def state(k, ci, cj):
        t = i - _break_time(k, ci, cj)
        if t < -0.9:
            return 1
        if t < 0:
            return 2
        return 0

    pr = max(0.0, (i - 3) / 3)                                     # rails sink after the walls go
    D, E = barrier(1.0, 1.0 - min(1.0, pr), 0.0, 0.14, [], 0, None, state=state, top_bright=False,
                   gfill=0.04 if i < 4 else 0.0, posts=i < 4, rails=i < 6, ground=i < 5)
    if i >= 4:                                                      # rails sink: dimmer, then gone
        E = dim(E, 1 if i == 4 else 2)
    # emblem splits in four quarters that drift apart, then fade
    if 1 <= i <= 7:
        emb = emblem(0.0, 0)
        emb = emb if i < 3 else dim(emb, min(3, i - 2))
        a = np.array(emb)
        Z = np.zeros_like(a)
        part = new(CW, CH)
        sep = [0, 1, 2, 4, 6, 8, 10][min(i - 1, 6)]
        for qx in (-1, 1):
            for qy in (-1, 1):
                m = np.zeros((CH, CW), bool)
                ys, xs = np.mgrid[0:CH, 0:CW]
                m = ((xs >= CXB) if qx > 0 else (xs < CXB)) & ((ys >= CYB) if qy > 0 else (ys < CYB))
                q_ = Z.copy()
                q_[m] = a[m]
                im = Image.fromarray(q_, 'RGBA')
                ox, oy = qx * sep, qy * sep * 0.5 + (i > 4) * 0
                part.alpha_composite(im, (int(ox), int(oy)) if False else (0, 0)) if sep == 0 else None
                if sep:
                    sh = new(CW, CH)
                    sh.paste(im, (int(ox), int(oy)))
                    part = Image.alpha_composite(part, sh)
        if i <= 6:
            E.alpha_composite(part)
    # falling glass shards
    S = new(CW, CH)
    for (k, ci, cj), (cu, cv) in CELLS_ALL.items():
        tb = _break_time(k, ci, cj)
        t = i - tb
        if t < 0 or t > 3.2:
            continue
        A, B = VERT[k], VERT[(k + 1) % 6]
        tt = cu / RB
        x = A[0] + (B[0] - A[0]) * tt
        yb = A[1] + (B[1] - A[1]) * tt
        h = _h(k, ci, cj)
        vx = ((h % 7) - 3) * 0.9
        y = yb - cv + 3.2 * t * t
        y = min(y, yb + 2 + (h % 5))
        x += vx * t
        r = max(1.6, 4.2 - 0.8 * t)
        flip = math.cos(t * 2.4 + h) 
        for yy in range(int(y - r) - 1, int(y + r) + 2):
            for xx in range(int(x - r) - 1, int(x + r) + 2):
                dx, dy = xx + 0.5 - x, yy + 0.5 - y
                hd = _hexd(dx / max(0.4, abs(flip)), dy)
                if hd > r or not (0 <= xx < CW and 0 <= yy < CH):
                    continue
                if hd > r - 1.1:
                    S.putpixel((xx, yy), C['G' if t < 2.2 else 'Z'])
                elif (xx + yy) % 2 == 0 or t < 1:
                    S.putpixel((xx, yy), C['L' if flip > 0 else 'C'] if t < 2.2 else C['B'])
    out = compose(D, E)
    out = safe_over(out, S)
    # blue sparks falling to the ground
    if i >= 3:
        for n in range(40 if i < 7 else 18):
            a = rnd.uniform(0, 2 * math.pi)
            rr = rnd.uniform(0.2, 1.0)
            x = CXB + math.cos(a) * RB * rr
            y0 = CYB + math.sin(a) * RB * rr * 0.5 - rnd.uniform(0, 28)
            y = min(CYB + math.sin(a) * RB * rr * 0.5 + 2, y0 + (i - 3) * 6)
            px(out, x, y, ('C', 'B', 'L', 'B')[n % 4] if i < 6 else ('C', 'B', 'B', 'R')[n % 4])
            if i < 6 and n % 3 == 0:
                px(out, x, y - 2, 'R')
    if i in (4, 5):
        sparkle(out, CXB, CYB - 2, 7 if i == 4 else 4, 'L', 'W')
    return out


# =============================================================== E6 pickup -> DR burst (8 frames)
def pickup_frame(i):
    rnd = random.Random(80 + i)
    G = [0.95, 0.7, 0.45, 0.2, 0.05, 0, 0, 0][i]
    P = [1, 1, 1, 1, 1, 0.55, 0.0, 0][i]
    Q = [1, 1, 1, 1, 1, 1, 0.45, 0][i]
    emb_lv = [0, 0, 0, 1, 2, 3, None, None][i]
    peaks = [0.375 * 2 * i + 3 * m for m in range(2)]
    emb = emblem(0.0, emb_lv) if emb_lv is not None else None
    D, E = barrier(G, P, Q, 0.14, peaks, 0, emb, top_bright=False, gfill=0.04 if i < 4 else 0.0, posts=G > 0.1,
                   ground=i < 5)
    # the gold pulse that travels through the zone while it folds
    if 1 <= i <= 5:
        rr = [0, 22, 44, 64, 80, 90][i]
        for (x, y) in ellipse_pts(CW, CH, CXB, CYB, rr, rr * SQ):
            px(E, x, y, 'Q' if (x + y) % 5 else 'G')
        for (x, y) in ellipse_pts(CW, CH, CXB, CYB, rr - 2, (rr - 2) * SQ):
            if (x + y) % 3 == 0:
                px(E, x, y, 'G')
    if i == 6:
        for (x, y) in ellipse_pts(CW, CH, CXB, CYB, 7, 4):
            px(E, x, y, 'Q')
        ellipse_fill(E, CXB, CYB, 3, 2, 'W')
    out = compose(D, E)
    if 0 < i <= 5:                                                  # gold wash over the ground inside the ring
        rr = [0, 22, 44, 64, 80, 90][i]
        wash = new(CW, CH)
        for y in range(CH):
            for x in range(CW):
                dx, dy = (x + 0.5 - CXB) / rr, (y + 0.5 - CYB) / (rr * SQ)
                if dx * dx + dy * dy < 1 and ((0.13 - 0.02 * i) * 16 > BAYER[y % 4, x % 4]) and out.getpixel((x, y))[3] == 0:
                    wash.putpixel((x, y), C['G'] if (x + y) % 2 else C['Q'])
        out = safe_over(out, wash)
        motes(out, rnd, 16, 25, 110, 'Q')
    if i == 6:
        sparkle(out, CXB, CYB, 10, 'Q', 'W')
        motes(out, rnd, 10, 55, 100, 'Q', 40)
    if i == 7:
        motes(out, rnd, 8, 40, 95, 'G', 36)
        px(out, CXB, CYB, 'Q')
    return out


# =============================================================== E7 DR buff loop (48x48, 6 frames)
def buff_frame(i):
    W = H = 48
    cx, cy = 24, 25
    plates = []
    for k in range(3):
        th = math.radians(30 + 60 * i + 120 * k)
        plates.append((math.sin(th), th, k))
    plates.sort()                                                   # back (sin<0) first
    out = new(W, H)
    for (s, th, k) in plates:
        x, y = cx + 15 * math.cos(th), cy + 7 * math.sin(th)
        front = s > 0
        wf = max(0.45, abs(s))
        L = new(W, H)
        r = 5.2
        for yy in range(int(y - 8), int(y + 9)):
            for xx in range(int(x - 8), int(x + 9)):
                dx, dy = (xx + 0.5 - x) / wf, yy + 0.5 - y
                hd = _hexd(dy, dx)
                if hd > r:
                    continue
                if hd > r - 1.2:
                    L.putpixel((xx, yy), C['Q' if dx + dy < 0 else 'G'])
                else:
                    L.putpixel((xx, yy), C['L' if dx + dy < -1 else 'C'])
        L = outline(L)
        if not front:
            L = dim(L, 1)
        out = safe_over(out, L)
        if s > 0.92:                                                # the glint as a plate passes the front
            sparkle(out, int(x) + 1, int(y) - 1, 3, 'L', 'W')
    return out
