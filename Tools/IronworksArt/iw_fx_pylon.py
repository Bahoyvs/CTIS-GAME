"""IW-F1/F2/F3/F8/F9b: Skill 2 - Magnetic Pylon body (thrown spire, deploy, idle, destroyed, fold-up)."""
import math, random
from iw_common import *

SQ = 0.5
W, H = 64, 96
BX, BY = 32, 82                 # where the shaft meets the floor
TOP_Y = 30                      # top of the shaft / collar
RING_Y = (60, 46)               # the two magnetic rings
RING_RX = (16.0, 13.0)
GEM = (32, 21)


def _lit(dx, dy):
    return -(dx + dy)


# =============================================================== F1 thrown spire (24x40, loop)
def proj_frame(i):
    w, h = 24, 40
    cx, cy = 12, 20
    ang = math.radians(60 * i)                        # end over end: one turn per loop
    ca, sa = math.cos(ang), math.sin(ang)
    D, E = new(w, h), new(w, h)
    for y in range(h):
        for x in range(w):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            u = dx * ca + dy * sa                       # across the axis
            v = -dx * sa + dy * ca                      # along the axis, -v = head
            k = None
            if -7.5 <= v < -4.5:                        # crown-shaped gold head: a collar with three gear-tooth points
                tooth = [-2, 0, 2]
                hw = 2.6
                if abs(u) <= hw and v >= -5.5:
                    k = 'Q' if u < -0.6 else ('G' if u < 1.4 else 'Z')
                elif v < -5.5 and any(abs(u - t) < 0.9 for t in tooth):
                    k = 'Q' if u < 0 else 'G'
            elif -4.5 <= v < 7:                         # pearl shaft, brass bands
                hw = 2.5 - (v + 4.5) / 11.5 * 0.9
                if abs(u) <= hw:
                    if abs(v + 0.8) < 0.9 or abs(v - 3.6) < 0.9:
                        k = 'Q' if u < -0.5 else 'G'
                    else:
                        k = 'P' if u < 0.3 else ('S' if u < hw - 0.5 else 'R')
            elif 7 <= v < 11:                           # spike
                hw = 1.6 * (11 - v) / 4
                if abs(u) <= hw:
                    k = 'S' if u < 0 else 'R'
            if k:
                D.putpixel((x, y), C[k])
    D = outline(D)
    # cyan gem tip
    gx, gy = cx + math.sin(ang) * -9.5 * -1, cy + math.cos(ang) * -9.5
    gx, gy = cx + math.sin(ang) * 9.5, cy - math.cos(ang) * 9.5
    gx, gy = cx - math.sin(-ang) * 0 + (-(-9.5)) * 0, gy                       # (kept simple: recomputed below)
    # head direction in screen space: local -v axis -> screen (sa, -ca)
    gx, gy = cx + sa * -(-9.5) * -1, cy
    hx, hy = -(-sa) * 0, 0
    # unit vector of the local "-v" (head) direction on screen
    vx, vy = sa, -ca
    gx, gy = cx + vx * 9.5, cy + vy * 9.5
    px(E, gx - 1, gy, 'L'); px(E, gx, gy, 'W'); px(E, gx + 1, gy, 'L'); px(E, gx, gy - 1, 'L'); px(E, gx, gy + 1, 'L')
    out = safe_over(D, glow(E, radii=(1.0, 1.8, 2.6)))
    # light trailing the gem on its way round
    for n, k in enumerate(('L', 'C', 'C', 'B', 'R', 'R')):
        a2 = ang - math.radians(14 * (n + 1))
        tx, ty = cx + math.sin(a2) * 9.5, cy - math.cos(a2) * 9.5
        if out.getpixel((int(tx), int(ty)))[3] == 0:
            px(out, tx, ty, k)
    return out


# =============================================================== parts of the planted pylon (64x96)
def shaft_layer(sink=0.0):
    """pearl obelisk with brass bands, the gold base flange and faint circuit runes. sink: px of shaft already below the floor."""
    D, E = new(W, H), new(W, H)
    y_bot = BY
    for y in range(TOP_Y, int(y_bot) + 1):
        t = (y - TOP_Y) / max(1, (BY - TOP_Y))
        hw = 3.3 + t * 1.5
        for x in range(int(BX - hw - 1), int(BX + hw + 2)):
            u = (x + 0.5 - BX) / hw
            if abs(u) > 1:
                continue
            band = any(abs(y - by) <= 1 for by in (36, 53, 69))
            if band:
                D.putpixel((x, y), C['Q' if u < -0.35 else ('G' if u < 0.55 else 'Z')])
            else:
                D.putpixel((x, y), C['P' if u < 0.1 else ('S' if u < 0.62 else 'R')])
    for by in (36, 53, 69):                                  # bands stand a little proud of the shaft
        for xx in (int(BX - 5.2 - (by - TOP_Y) / 52 * 1.4), int(BX + 4.6 + (by - TOP_Y) / 52 * 1.4)):
            for yy in (by - 1, by, by + 1):
                if 0 <= yy < H and TOP_Y <= yy <= y_bot:
                    D.putpixel((xx, yy), C['Q' if xx < BX else 'Z'])
    # circuit runes etched into the shaft, lit cyan
    for (ry, ph) in ((44, 0), (61, 1), (75, 2)):
        if ry < y_bot - 2:
            for dy, row in enumerate(((1, 0, 1), (0, 1, 0), (0, 1, 1))):
                for dx, v in enumerate(row):
                    if v:
                        E.putpixel((BX - 1 + dx, ry + dy), C['C'])
    # gold base flange
    if sink < 3:
        for y in range(BY - 2, BY + 3):
            for x in range(BX - 8, BX + 9):
                dx = (x + 0.5 - BX) / 8.0
                dy = (y + 0.5 - (BY + 0.5)) / 2.6
                if dx * dx + dy * dy <= 1:
                    D.putpixel((x, y), C['Q' if dy < -0.3 and dx < 0.3 else ('G' if dy < 0.4 else 'Z')])
    return D, E


def head_layer(open_t=1.0, gem_lv=2, gem_pulse=0.0):
    """collar + five crown petals that rise and spread (open_t 0..1) + the hex gem."""
    D, E = new(W, H), new(W, H)
    for y in range(TOP_Y - 3, TOP_Y + 2):                    # collar
        for x in range(BX - 7, BX + 8):
            u = (x + 0.5 - BX) / 7.0
            if abs(u) <= 1:
                D.putpixel((x, y), C['Q' if y == TOP_Y - 3 and u < 0.2 else ('G' if y < TOP_Y else 'Z')])
    angs = [-80, -40, 0, 40, 80]
    order = sorted(angs, key=lambda a: -abs(a))              # outer petals first, the front one on top
    for a in order:
        xb = BX + 5.0 * math.sin(math.radians(a))
        spread = open_t * 34.0 * math.sin(math.radians(a)) / 0.985
        tilt = math.radians(spread - (1 - open_t) * 9 * math.sin(math.radians(a)) / 0.985)
        if a == 0:
            tilt = 0.0
        L = 7 + 8 * open_t
        yb = TOP_Y - 3
        tx, ty = xb + math.sin(tilt) * L, yb - math.cos(tilt) * L
        # petal = tapered quad, rasterised by distance to its axis
        n = int(L * 2.2) + 1
        for s in range(n + 1):
            t = s / n
            x, y = xb + (tx - xb) * t, yb + (ty - yb) * t
            hw = 2.2 * (1 - t) + 0.6
            for xx in range(int(x - hw - 1), int(x + hw + 2)):
                if abs(xx + 0.5 - x) <= hw:
                    side = (xx + 0.5 - x) / hw
                    k = 'Q' if side < -0.25 else ('G' if side < 0.6 else 'Z')
                    if t > 0.9:
                        k = 'Q'
                    if 0 <= xx < W and 0 <= int(y) < H:
                        D.putpixel((xx, int(y)), C[k])
    # the gem floats in the middle of the crown
    gx, gy = GEM
    pat = [".LL.", "LWWL", "LWWL", ".LL."] if gem_lv >= 2 else ([".CC.", "CLLC", "CLLC", ".CC."] if gem_lv == 1 else [".BB.", "BRRB", "BRRB", ".BB."])
    for dy, row in enumerate(pat):
        for dx, ch in enumerate(row):
            if ch != '.':
                (E if gem_lv >= 1 else D).putpixel((gx - 2 + dx, gy - 2 + dy), C[ch])
    if gem_lv >= 2:
        px(E, gx - 1, gy - 1, 'W')
    return D, E


def ring_layers(ring_y, rx, phase, n=10, spin=1):
    """gold outer / cyan inner magnetic ring, as (back half, front half) so the shaft passes between."""
    Db, Df, E = new(W, H), new(W, H), new(W, H)
    ry = rx * SQ
    for y in range(int(ring_y - ry) - 3, int(ring_y + ry) + 4):
        for x in range(int(BX - rx) - 3, int(BX + rx) + 4):
            dx, dy = x + 0.5 - BX, y + 0.5 - ring_y
            d = math.sqrt((dx / rx) ** 2 + (dy / ry) ** 2)
            th = math.atan2(dy / ry, dx / rx)
            front = dy >= 0
            tgt = Df if front else Db
            gold = abs(d * rx - rx) < 1.05
            inner = abs((d * rx) - (rx - 2.3)) < 0.55
            if gold:
                seg = ((th / (2 * math.pi)) * n + spin * phase) % 1.0
                notch = seg < 0.28
                lit = -math.cos(th - math.radians(225))
                k = 'Z' if notch else ('Q' if lit > 0.35 else ('G' if lit > -0.4 else 'Z'))
                tgt.putpixel((x, y), C[k])
            elif inner:
                E.putpixel((x, y), C['C' if front else 'B'])
    return Db, Df, E


def arcs(E, rnd, ring_y, n=2):
    """small blue arcs crackling between the rings."""
    for _ in range(n):
        x = BX + rnd.uniform(-9, 9)
        y = RING_Y[0] - 3
        x0 = x
        while y > RING_Y[1] + 3:
            y -= rnd.uniform(1.5, 3)
            x += rnd.uniform(-2.4, 2.4)
            x = max(x0 - 6, min(x0 + 6, x))
            px(E, x, y, 'W' if rnd.random() < 0.3 else 'L')
            if rnd.random() < 0.5:
                px(E, x + 1, y, 'C')


def pool(E, glow_lv=1.0):
    """faint iso glow pool around the base."""
    for rr, keep, k in ((26, 0.2, 'R'), (19, 0.3, 'B'), (12, 0.5, 'C')):
        for y in range(BY - rr // 2 - 1, BY + rr // 2 + 3):
            for x in range(BX - rr - 1, BX + rr + 2):
                dx, dy = (x + 0.5 - BX) / rr, (y + 0.5 - (BY + 1)) / (rr * SQ)
                dd = dx * dx + dy * dy
                if dd <= 1 and dd > (1 - 0.28) ** 2 and BAYER[y % 4, x % 4] < keep * 16 * glow_lv:
                    if 0 <= x < W and 0 <= y < H:
                        E.putpixel((x, y), C[k])


def planted(open_t=1.0, gem_lv=2, rings=True, ph1=0.0, ph2=0.0, ring_scale=(1.0, 1.0), rnd=None, arcs_n=0,
            sink=0.0, pool_lv=1.0, ring_on=(True, True)):
    D, E = new(W, H), new(W, H)
    shaft, sE = shaft_layer(0)
    head, hE = head_layer(open_t, gem_lv)
    backs, fronts = [], []
    if rings:
        for ri in range(2):
            if not ring_on[ri]:
                continue
            Db, Df, rE = ring_layers(RING_Y[ri], RING_RX[ri] * ring_scale[ri], (ph1, ph2)[ri], 10, 1 if ri == 0 else -1)
            backs.append(Db); fronts.append(Df); E.alpha_composite(rE)
    if pool_lv > 0:
        pool(E, pool_lv)
    for b in backs:
        D.alpha_composite(b)
    S = new(W, H)
    S.alpha_composite(shaft)
    S.alpha_composite(head)
    D.alpha_composite(outline(S))
    for f in fronts:
        D.alpha_composite(f)
    E.alpha_composite(sE)
    E.alpha_composite(hE)
    if sink:                                                # still being driven in: everything below the floor is hidden
        def drop(im):
            a = np.array(im)
            sh = np.zeros_like(a)
            sh[int(sink):] = a[:H - int(sink)]
            sh[BY + 2:] = 0
            return Image.fromarray(sh, 'RGBA')
        keep = D.copy()
        a = np.array(keep); a[:BY - 4] = 0                  # keep the pool / flange rows only
        pool_only = Image.fromarray(a, 'RGBA')
        D = drop(D)
        E = drop(E)
    if rnd is not None and arcs_n:
        arcs(E, rnd, 0, arcs_n)
    return D, E


def compose(D, E, radii=(1.0, 1.8, 2.6)):
    return safe_over(D, glow(E, radii=radii))


# =============================================================== F3 idle loop (8)
def idle_frame(i):
    rnd = random.Random(500 + i)
    pulse = [1, 1, 2, 2, 2, 2, 1, 1][i]
    D, E = planted(1.0, pulse, True, ph1=i * 0.25, ph2=i * 0.25, rnd=rnd, arcs_n=1 + (i % 2))
    out = compose(D, E)
    if i in (3, 4):
        sparkle(out, GEM[0], GEM[1], 3, 'L', 'W')
    return out


# =============================================================== F2 deploy (9)
def deploy_frame(i):
    rnd = random.Random(520 + i)
    open_t = [0.0, 0.0, 0.25, 0.6, 1.0, 1.0, 1.0, 1.0, 1.0][i]
    gem = [0, 0, 0, 0, 0, 1, 1, 2, 2][i]
    ring_on = (i >= 5, i >= 5)
    scl = {5: 1.55, 6: 1.12, 7: 1.0, 8: 1.0}.get(i, 1.0)
    ph = {5: 0.0, 6: 0.0, 7: 0.1, 8: 0.2}.get(i, 0.0)
    sink = {0: 26, 1: 0}.get(i, 0)
    D, E = planted(open_t, gem, True, ph, ph, ring_scale=(scl, scl), rnd=rnd, arcs_n=1 if i >= 7 else 0, sink=sink,
                   pool_lv=0.0 if i < 2 else (0.6 if i < 7 else 1.0), ring_on=ring_on)
    if i == 0:                                              # the spike driven into the floor: cracks + gold ring
        for a in (0.1, 0.9, 1.7, 2.5, 3.2, 4.1, 5.0, 5.8):
            x, y, an = BX, BY + 1, a
            for s in range(rnd.randint(5, 9)):
                nx, ny = x + math.cos(an) * 3.0, y + math.sin(an) * 1.5
                for (xx, yy) in bres(x, y, nx, ny):
                    px(E, xx, yy, 'W' if s < 2 else 'Q')
                x, y, an = nx, ny, an + rnd.uniform(-0.4, 0.4)
    if i <= 2:
        rr = [9, 17, 24][i]
        for (x, y) in ellipse_pts(W, H, BX, BY + 1, rr, rr * 0.5):
            px(E, x, y, 'Q' if (x + y) % 3 else 'G')
    out = compose(D, E)
    if i == 0:
        sparkle(out, BX, BY - 4, 5, 'Q', 'W')
        for n in range(8):
            px(out, BX + rnd.uniform(-12, 12), BY - rnd.uniform(0, 12), 'Q')
    if i == 1:
        for n in range(6):
            px(out, BX + rnd.uniform(-14, 14), BY - rnd.uniform(2, 14), 'Q' if n % 2 else 'G')
    if i in (5, 6):                                         # the rings clamp on: sparks at the seams
        for ry_, rx_ in zip(RING_Y, RING_RX):
            for s in (-1, 1):
                sparkle(out, int(BX + s * rx_ * scl), int(ry_), 2, 'Q', 'W')
    if i == 7:
        sparkle(out, GEM[0], GEM[1], 9, 'L', 'W')           # the gem ignites with a lens-flare cross
        sparkle(out, GEM[0] + 12, GEM[1] - 6, 3, 'Q', 'W')
    if i == 8:
        sparkle(out, GEM[0], GEM[1], 4, 'L', 'W')
        for n in range(6):
            px(out, GEM[0] + rnd.uniform(-13, 13), GEM[1] + rnd.uniform(-10, 14), 'Q')
    return out


def fold_frames():
    """F9 (in place): the pylon folding away = the deploy played backwards, with a brighter gold flash."""
    fr = [deploy_frame(i) for i in range(8, -1, -1)]
    return fr


# =============================================================== F8 destroyed (7)
def _rot(img, deg, cx, cy, dx=0, dy=0):
    r = img.rotate(deg, resample=Image.NEAREST, center=(cx, cy), translate=(dx, dy))
    return r


def destroy_frame(i):
    rnd = random.Random(540 + i)
    out = new(W, H)
    shaft, sE = shaft_layer()
    head, hE = head_layer(1.0, 2)
    ringp = [ring_layers(RING_Y[r], RING_RX[r], 0.2 * i, 10, 1 if r == 0 else -1) for r in range(2)]
    E = new(W, H)
    S = new(W, H)
    # ground glow pool dims as it dies
    if i <= 3:
        pool(E, [1.0, 0.8, 0.5, 0.3][i])
    if i == 0:                                              # the hit: seams flash, everything shakes a pixel
        S.alpha_composite(shaft, (1, 0)); S.alpha_composite(head, (-1, 0))
        for (db, df, re) in ringp:
            S.alpha_composite(db); S.alpha_composite(df)
        # white-hot cracks along the shaft
        for y in range(36, 80, 5):
            for x in range(BX - 3, BX + 4, 2):
                px(E, x + (y // 5) % 2, y, 'W')
        for (db, df, re) in ringp:
            E.alpha_composite(re)
        E.alpha_composite(hE)
    else:
        t = i - 1
        # --- shaft topples (pivot at the base) and snaps into pieces
        ang = [0.0, 14, 34, 62, 82, 90][min(t, 5)]
        if t <= 4:
            cuts = [(TOP_Y - 4, 48), (48, 64), (64, BY + 4)]
            for ci, (y0, y1) in enumerate(cuts):
                piece = new(W, H)
                a = np.array(shaft)
                m = np.zeros((H, W), bool)
                m[y0:y1, :] = True
                pa = np.zeros_like(a)
                pa[m] = a[m]
                piece = Image.fromarray(pa, 'RGBA')
                extra = ang * (1 + 0.22 * (2 - ci)) if t > 0 else 0
                dxp = (2 - ci) * (1.2 * t) * (1 if ci != 1 else -1)
                dyp = (t * t) * 1.4 * (ci == 0)
                piece = piece.rotate(-extra, resample=Image.NEAREST, center=(BX, BY), translate=(int(dxp), int(dyp)))
                if t >= 3:
                    piece = dim(piece, 1)
                S.alpha_composite(piece)
        # --- head: petals break off and tumble
        if t <= 3:
            hd = head.rotate(-ang * 1.4, resample=Image.NEAREST, center=(BX, BY),
                             translate=(int(4 * t), int(-8 * t + 5 * t * t)))
            S.alpha_composite(dim(hd, 1) if t >= 2 else hd)
        # --- rings fly off and clatter
        for ri, (db, df, re) in enumerate(ringp):
            s = 1 if ri == 0 else -1
            fx = s * (6 + 6 * t)
            fy = -(12 - 5 * t) * (t < 3) * 1.0 + (t * t * 3.2)
            fy = min(fy, 0 if t < 1 else 20 + ri * 3)
            layer = new(W, H)
            layer.alpha_composite(db); layer.alpha_composite(df)
            lay = layer.rotate(0, resample=Image.NEAREST, translate=(int(fx), int(fy + (RING_Y[0] - RING_Y[ri]) * 0)))
            S.alpha_composite(dim(lay, 1) if t >= 3 else lay)
            if t <= 2:
                rr = new(W, H)
                rr.alpha_composite(re)
                E.alpha_composite(rr.rotate(0, resample=Image.NEAREST, translate=(int(fx), int(fy))))
        # --- gem pops: a cyan burst with a lens-flare cross
        if t == 0:
            ellipse_fill(E, GEM[0], GEM[1], 7, 7, 'C'); ellipse_fill(E, GEM[0], GEM[1], 4, 4, 'L'); ellipse_fill(E, GEM[0], GEM[1], 2, 2, 'W')
        elif t == 1:
            for (x, y) in ellipse_pts(W, H, GEM[0], GEM[1], 11, 11):
                if (x + y) % 2 == 0:
                    px(E, x, y, 'L')
            ellipse_fill(E, GEM[0], GEM[1], 3, 3, 'W')
    out = compose(S, E)
    if i == 1:
        sparkle(out, GEM[0], GEM[1], 12, 'L', 'W')
        sparkle(out, GEM[0] + 15, GEM[1] - 5, 3, 'Q', 'W')
    if i == 2:
        sparkle(out, GEM[0], GEM[1], 6, 'L', 'W')
    # the pieces turn to sparks that fall to the floor
    if i >= 3:
        for n in range(22 if i < 6 else 8):
            x0 = BX + rnd.uniform(-22, 22)
            y0 = BY - rnd.uniform(0, 50) + (i - 3) * 9
            y = min(BY + 3 + rnd.uniform(0, 4), y0)
            px(out, x0, y, ('C', 'B', 'L', 'Q', 'G')[n % 5] if i < 6 else ('B', 'R', 'C')[n % 3])
            if i < 5 and n % 3 == 0:
                px(out, x0, y - 2, 'R')
    return out
