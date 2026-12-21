"""Big (2x) variant of the shield dome for the Royal Reboot: generated from iw_fx_shield with larger constants."""
"""IW-D1..D3: Adaptive Shield Systems - the hex-plate dome around Ironworks (form, idle loop, break)."""
import math, random
from iw_common import *

W = H = 192
CX, CY = 96, 148                # ground centre of the dome
R = 78.0                        # horizontal radius (px)
SV = 1.75                       # vertical stretch (dome is taller than a hemisphere: it has to wrap the hero)
EL = math.radians(30)           # 2:1 iso camera elevation
NR = 16                         # rows of plates
LIGHT = np.array([-0.5, 0.7, 0.5]); LIGHT = LIGHT / np.linalg.norm(LIGHT)


def surface(x, y):
    """front surface point of the dome under pixel (x,y): unit-hemisphere coordinates (px,py,pz) or None."""
    sx = (x + 0.5 - CX) / R
    t = -(y + 0.5 - CY) / R
    if abs(sx) >= 1:
        return None
    rho = math.sqrt(1 - sx * sx)
    A, B = SV * math.cos(EL), -math.sin(EL)
    K = math.hypot(A, B)
    q = t / (rho * K) if rho > 1e-6 else 9
    if abs(q) > 1:
        return None
    d = math.atan2(B, A)
    a = math.acos(q)
    best = None
    for al in (d + a, d - a):
        py, pz = rho * math.cos(al), rho * math.sin(al)
        if py < -1e-6:
            continue
        if best is None or pz > best[2]:
            best = (sx, max(0.0, py), pz)
    return best


def to_screen(p):
    px_, py_, pz_ = p
    return CX + R * px_, CY - R * (SV * math.cos(EL) * py_ - math.sin(EL) * pz_)


DPHI = (math.pi / 2) / NR
PHI_K = [(k + 0.5) * DPHI for k in range(NR)]
VF = SV * math.cos(EL)         # vertical screen stretch of one radian of latitude
N_K = [max(3, int(round(34 * math.cos(p)))) for p in PHI_K]


def cell_center(k, j):
    off = 0.5 * (k % 2)
    lam = (j + off) * 2 * math.pi / N_K[k]
    ph = PHI_K[k]
    return (math.cos(ph) * math.sin(lam), math.sin(ph), math.cos(ph) * math.cos(lam)), lam, ph


def _build():
    """per-pixel table: (k, j, hex distance, normal) for every dome pixel."""
    tab = {}
    for y in range(H):
        for x in range(W):
            p = surface(x, y)
            if p is None:
                continue
            px_, py_, pz_ = p
            ph = math.asin(max(-1, min(1, py_)))
            lam = math.atan2(px_, pz_)
            cands = []
            k0 = min(NR - 1, int(ph / DPHI))
            for k in range(max(0, k0 - 1), min(NR - 1, k0 + 1) + 1):
                off = 0.5 * (k % 2)
                dl = 2 * math.pi / N_K[k]
                j0 = int(round(lam / dl - off))
                for j in (j0 - 1, j0, j0 + 1):
                    lc = (j + off) * dl
                    a = (lam - lc) * math.cos(PHI_K[k]) * R
                    b = (ph - PHI_K[k]) * R * VF
                    cands.append((math.hypot(a, b), k, j))
            cands.sort()
            (d1, k, j), (d2, _, _) = cands[0], cands[1]
            edge = d2 - d1                      # ~0 on the border between two plates (Voronoi of a staggered lattice = hexagons)
            tab[(x, y)] = (k, j, 1.0 if edge < SEAM_PX else 0.0, np.array(p))
    return tab


SEAM_PX = 1.6
TAB = _build()
CELLS = sorted({(v[0], v[1]) for v in TAB.values()})
FRONT_CELLS = [(k, j) for (k, j) in CELLS if cell_center(k, j)[0][2] > -0.05]


def _cell_hash(k, j):
    v = (k * 73856093) ^ (j * 19349663)
    return (v ^ (v >> 9)) & 0xFFFF


def ground_ring(E, k_pal, back_k=None, full=True):
    """the dome's footprint: an iso ellipse on the floor."""
    for (x, y) in ellipse_pts(W, H, CX, CY, R, R * math.sin(EL)):
        front = y >= CY
        if front:
            lit = (x - CX) / R
            px(E, x, y, k_pal[0] if lit < 0.2 else k_pal[1])
        elif back_k:
            px(E, x, y, back_k)


# =============================================================== dome body
NEW_FROM = [0]


def draw_dome(rows, new_row=None, fill=0.35, band=None, glint=None, seam_mode='full', flash=0.0, skip=None):
    """rows: set of ring indices shown. new_row: ring that just clicked in (flashes).
    band: (centre, width) of a diagonal shimmer sweep, fill/seams brighten inside it. glint: (k, j) plate to glint."""
    D = new(W, H)
    E = new(W, H)
    for (x, y), (k, j, hd, n) in TAB.items():
        if k not in rows or (skip and (k, j) in skip):
            continue
        s = float(n @ LIGHT)
        seam = hd > 0.5
        isnew = (new_row is not None and k >= new_row - (1 if new_row >= 3 else 0) and k <= new_row and k >= NEW_FROM[0])
        inband = False
        if band is not None:
            q = (x * 0.707 - y * 0.707)
            inband = abs(q - band[0]) < band[1] / 2
        if seam:
            if seam_mode == 'dim' and not (inband or isnew):
                kk = 'G' if s > 0.5 else 'Z'
                if (x + y) % 2 and s <= 0.5:
                    continue                                  # seams break up a little on the shadow side: lower noise
            else:
                kk = 'Q' if s > 0.82 else ('G' if s > -0.1 else 'Z')
            if isnew:
                kk = 'W' if s > 0.3 else 'Q'
            elif inband:
                kk = 'Q' if kk != 'Z' else 'G'
            (E if isnew or inband else D).putpixel((x, y), C[kk])
            continue
        # cyan glass fill, ordered-dither density (denser towards the silhouette = fresnel)
        dens = fill * (0.55 + 0.9 * (1 - n[2]) ** 1.2)
        if inband:
            dens = max(dens, 0.4)
        if isnew:
            dens = min(0.9, dens + 0.22)
        if glint == (k, j):
            dens = 0.85
        if dens * 16 > BAYER[y % 4, x % 4]:
            c = 'L' if (s > 0.7 or isnew or glint == (k, j) or inband and s > 0.2) else 'C'
            (E if isnew or inband or glint == (k, j) else D).putpixel((x, y), C[c])
    if glint is not None:
        (p3, _, _) = cell_center(*glint)
        gx, gy = to_screen(p3)
        px(E, gx, gy, 'W')
    return D, E


def form_frame(i):
    D = new(W, H); E = new(W, H)
    rows = set()
    new_row = None
    if i == 0:
        ground_ring(E, ('C', 'L'))
        ImageDraw.Draw(E)
        for (x, y) in ellipse_pts(W, H, CX, CY, R - 3, (R - 3) * math.sin(EL)):
            if y >= CY:
                px(E, x, y, 'G' if (x + y) % 3 else 'Q')
        out = glow(E)
        for ang in (0.35, 1.2, 1.95, 2.8):
            sparkle(out, int(CX + math.cos(ang) * R), int(CY + math.sin(ang) * R * 0.5), 3, 'L', 'W')
        return out
    REVEAL = [None, 1, 3, 5, 6, 8, 9, 9]            # rows standing after each frame (clicking in, bottom to top)
    top = REVEAL[i]
    rows = set(range(top))
    new_row = None if i == 7 else top - 1
    NEW_FROM[0] = [0, 0, 1, 3, 5, 6, 8, 0][i]
    D1, E1 = draw_dome(rows, new_row=new_row, fill=0.28, seam_mode='full')
    D.alpha_composite(D1)
    E.alpha_composite(E1)
    ground_ring(E, ('Z', 'G') if i < 7 else ('Z', 'Z'), back_k='Y')
    out = safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))
    if i >= 1 and new_row is not None and i != 7:                  # clockwork sparkles on the plate row that just clicked
        rnd = random.Random(i)
        cells = [c for c in FRONT_CELLS if new_row is not None and c[0] == new_row]
        for (k, j) in cells[:: max(1, len(cells) // 3)]:
            gx, gy = to_screen(cell_center(k, j)[0])
            plus(out, int(gx), int(gy), 'L', 'W')
    if i == 7:                                          # the Crown-Gear sigil flashes once at the dome top
        S = new(W, H)
        crown_glyph(S, CX, 20, big=True)
        outS = glow(S, radii=(1.5, 3.0, 4.6))
        ringE = new(W, H)
        for (x, y) in ellipse_pts(W, H, CX, 20, 14, 8):
            px(ringE, x, y, 'L')
        out = safe_over(out, glow(ringE, radii=(1.0, 2.0, 3.0)))
        out = safe_over(out, outS)
        sparkle(out, CX, 20, 8, 'L', 'W')
        sparkle(out, CX - 13, 14, 3, 'Q', 'W')
        sparkle(out, CX + 14, 26, 3, 'Q', 'W')
    return out


def crown_glyph(S, cx, cy, big=False):
    """small front-view Crown-Gear: 3 spikes capped by gear teeth over a band with a cyan hex gem."""
    base_y = cy + 2
    spikes = ((-5, 4), (0, 6), (5, 4))
    for cxk, h in spikes:
        x0 = cx + cxk
        for r in range(h):
            hw = int(round(2.0 * (1 - r / h)))
            for xx in range(x0 - hw, x0 + hw + 1):
                px(S, xx, base_y - 1 - r, 'Q' if xx == x0 - hw else ('G' if xx != x0 + hw or hw == 0 else 'Z'))
        top = base_y - 1 - h
        for xx in (x0 - 1, x0, x0 + 1):
            px(S, xx, top, 'Q' if xx != x0 + 1 else 'G')
    for r, k in ((0, 'Q'), (1, 'G'), (2, 'Z')):
        for xx in range(cx - 7, cx + 8):
            px(S, xx, base_y + r, k)
    for dy, row in enumerate((".LL.", "LWWC", ".CC.")):
        for dx, ch in enumerate(row):
            if ch != '.':
                px(S, cx - 2 + dx, base_y + dy, ch)


# =============================================================== D2 idle loop
def idle_frame(i, n=8):
    span = 150.0
    centre = -75 + span * (i / n)
    glint = {2: FRONT_CELLS[30], 3: FRONT_CELLS[30], 6: FRONT_CELLS[52], 7: FRONT_CELLS[52]}.get(i)
    D, E = draw_dome(set(range(NR)), fill=0.06, band=(centre - 20, 16), glint=glint, seam_mode='dim')
    G = new(W, H)
    ground_ring(G, ('Z', 'G'), back_k='Y')
    out = D
    out.alpha_composite(G)
    out = safe_over(out, glow(E, radii=(1.0, 1.6, 2.2)))
    if glint:
        gx, gy = to_screen(cell_center(*glint)[0])
        sparkle(out, int(gx), int(gy), 2, 'L', 'W')
    return out


# =============================================================== D3 break
_rnd = random.Random(31)
IMPACT = np.array([0.55, 0.62, 0.56]); IMPACT = IMPACT / np.linalg.norm(IMPACT)
PARTS = []
for (k, j) in FRONT_CELLS:
    p3, lam, ph = cell_center(k, j)
    ang = math.acos(max(-1, min(1, float(np.array(p3) @ IMPACT))))
    PARTS.append(dict(k=k, j=j, p=np.array(p3), delay=ang * 0.9, ph=_rnd.uniform(0, 6.28), om=_rnd.choice((-1, 1)) * _rnd.uniform(1.2, 2.2),
                      vx=_rnd.uniform(-0.6, 0.6), shard=_rnd.random() < 0.6, bar=_rnd.random() < 0.55,
                      W=2 * math.pi * math.cos(PHI_K[k]) * R / N_K[k]))


def break_frame(i):
    E = new(W, H)
    D = new(W, H)
    S = new(W, H)
    rnd = random.Random(100 + i)
    if i == 0:
        # cracks run across the plates, the seams flash white-hot
        rows = set(range(NR))
        D1, E1 = draw_dome(rows, fill=0.28, seam_mode='full', flash=1.0)
        D.alpha_composite(D1)
        ix, iy = to_screen(tuple(IMPACT))
        for a in (0.2, 1.1, 2.0, 2.9, 3.9, 4.8, 5.6):
            x, y = ix, iy
            ang = a
            for step in range(rnd.randint(9, 16)):
                nx, ny = x + math.cos(ang) * 3.0, y + math.sin(ang) * 2.0
                ang += rnd.uniform(-0.5, 0.5)
                if surface(int(nx), int(ny)) is None:
                    break
                for (xx, yy) in bres(x, y, nx, ny):
                    px(E, xx, yy, 'W')
                    if (xx + yy) % 2:
                        px(E, xx + 1, yy, 'L')
                x, y = nx, ny
        ellipse_fill(E, ix, iy, 2, 2, 'W')
        ground_ring(E, ('Z', 'G'), back_k='Y')
        out = safe_over(D, glow(E, radii=(1.0, 2.0, 3.0)))
        sparkle(out, int(ix), int(iy), 6, 'L', 'W')
        return out
    sparks = []
    popped = {(pt['k'], pt['j']) for pt in PARTS if i - 1 - pt['delay'] >= -0.6}
    if i <= 4:
        D1, _ = draw_dome(set(range(NR)), fill=0.28, seam_mode='full', skip=popped)    # the plates still standing
        D.alpha_composite(D1)
    for pt in PARTS:
        t = i - 1 - pt['delay']
        if t < -0.6:
            continue
        tt = max(0.0, t)
        p = pt['p'] * (1 + 0.5 * tt)
        sx, sy = to_screen(tuple(p))
        sx += pt['vx'] * 5 * tt
        sy += 2.6 * tt * tt
        if i == 1:
            pass
        life = i - 1 - pt['delay']
        scale = max(0.15, 1 - 0.1 * tt)
        r = pt['W'] / math.sqrt(3) * 0.82 * scale
        cs = math.cos(pt['ph'] + pt['om'] * tt)
        flat = max(abs(cs), 0.28)
        keep = 1.0 if i <= 4 else (0.6 if i == 5 else 0.0)
        if (pt['k'] * 7 + pt['j']) % 10 >= keep * 10:
            if i >= 4:
                sparks.append((sx, sy, pt))
            continue
        pts = [(sx + r * math.cos(a) * flat, sy + r * math.sin(a) * 0.82) for a in [math.radians(60 * v + 30) for v in range(6)]]
        tmp = Image.new('L', (W, H), 0)
        ImageDraw.Draw(tmp).polygon(pts, fill=255)
        m = np.array(tmp) > 0
        lay = new(W, H)
        for yy, xx in zip(*np.nonzero(m)):
            if 0.4 * 16 > BAYER[yy % 4, xx % 4]:
                px(lay, xx, yy, 'L' if cs > 0 else 'C')
        edge = new(W, H)
        ImageDraw.Draw(edge).polygon(pts, outline=C['G'])
        lay.alpha_composite(edge)
        px(lay, pts[3][0], pts[3][1], 'Q')
        if i >= 5:
            lay = dim(lay, 1)
        S.alpha_composite(lay)
        # a flying glass shard and a spinning gold frame piece
        if pt['shard'] and i <= 5:
            dx, dy = pt['vx'] * 14 * (tt + 0.3), -3 * tt + 3.5 * tt * tt
            for q_ in ((0, 0), (1, 0), (0, 1), (-1, 1)):
                px(E, sx + dx + q_[0], sy + dy + q_[1], 'C' if (q_[0] + q_[1]) % 2 else 'L')
        if pt['bar'] and i <= 5:
            dx, dy = -pt['vx'] * 12 * (tt + 0.3), -2 * tt + 3 * tt * tt
            horiz = int(tt * 2 + pt['ph']) % 2 == 0
            for q_ in range(3):
                px(E, sx + dx + (q_ if horiz else 0), sy + dy + (0 if horiz else q_), 'G' if q_ != 1 else 'Q')
        if i == 4 or i == 3:
            sparks.append((sx, sy, pt))
    # ground rim hangs on for a moment, then goes
    if i <= 2:
        ground_ring(E, ('Z', 'G'), back_k='Y')
    elif i == 3:
        ground_ring(E, ('Y', 'Z'))
    out = safe_over(safe_over(D, glow(E, radii=(1.0, 1.8, 2.4))), S)
    # blue sparks dissolving and falling to the ground
    A = new(W, H)
    if i >= 3:
        for (sx, sy, pt) in sparks:
            fall = (i - 3) * 6 + (pt['k'] % 3)
            x, y = sx + pt['vx'] * 6, min(CY + 14 * math.sin(EL) + (pt['j'] % 5), sy + fall)
            c = ('C', 'B', 'R', 'L')[(pt['k'] + pt['j'] + i) % 4]
            px(A, x, y, c)
            if i <= 5:
                px(A, x, y - 1, 'B'); px(A, x, y - 2, 'R')
            if (pt['j'] % 3 == 0):
                px(A, x + 1, y + 1, 'Q' if i < 6 else 'G')
    if i >= 5:                                           # a last scatter of sparks settling on the floor
        for n in range(18 if i == 5 else (14 if i == 6 else 8)):
            a = rnd.uniform(0, 6.28); rr = rnd.uniform(0.2, 1.0)
            px(A, CX + math.cos(a) * R * rr, CY + math.sin(a) * R * rr * 0.5 - (6 - i) * 2 + rnd.uniform(0, 3), 'B' if n % 2 else 'C')
    out.alpha_composite(A)
    return out
