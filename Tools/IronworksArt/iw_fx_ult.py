"""IW-G1..G8: Ultimate - Overdrive Overlord (activation, aura, afterimage, taunt pulse, taunt mark, mini-barrier,
Royal Reboot (cheat death), power down).  Overlay effects assume the hero's feet at (fx, fy) and a ~64 px body."""
import math, random
from iw_common import *
import iw_fx_dome2 as DM

SQ = 0.5


def L2(w, h):
    return new(w, h), new(w, h)


def compose(D, E, radii=(1.0, 1.8, 2.6)):
    return safe_over(D, glow(E, radii=radii))


def _put(im, x, y, k):
    x, y = int(round(x)), int(round(y))
    if 0 <= x < im.width and 0 <= y < im.height:
        im.putpixel((x, y), C[k])


def ring_px(im, cx, cy, rx, ry, thick, keyfn, keep=None):
    """iso ellipse band; keyfn(theta, front) -> palette key or None."""
    for y in range(int(cy - ry - thick) - 1, int(cy + ry + thick) + 2):
        for x in range(int(cx - rx - thick) - 1, int(cx + rx + thick) + 2):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            d = math.hypot(dx / rx, dy / ry)
            th = math.atan2(dy / ry, dx / rx)
            w = math.hypot(rx * math.cos(th), ry * math.sin(th))
            if abs(d - 1) * w <= thick / 2:
                if keep is not None and keep(th) is False:
                    continue
                k = keyfn(th, dy >= 0)
                if k:
                    _put(im, x, y, k)


# =============================================================== building blocks
def halo(D, E, cx, cy, rx=20.0, ry=7.5, rot=0.0, present=None, gem=2, cracked=False, n=12, dimlv=0, teeth_h=5):
    """Crown-Gear halo: a gold ring of gear-tooth crown points floating over the head, cyan hex gem at the front."""
    H = new(D.width, D.height)
    back, front = new(D.width, D.height), new(D.width, D.height)

    def band(im, is_front):
        def kf(th, fr):
            if fr != is_front:
                return None
            if is_front:
                lit = -math.cos(th - math.radians(225))
                return 'Q' if lit > 0.45 else ('G' if lit > -0.3 else 'Z')
            return 'Z' if (int(rx * th) % 3) else 'Y'
        gaps = (lambda th: not (cracked and 0.2 < (th % 2.1) < 0.45)) if cracked else None
        ring_px(im, cx, cy, rx, ry, 2.3, kf, gaps)
    band(back, False)
    band(front, True)
    for i in range(n):
        if present is not None and not present[i]:
            continue
        th = rot + 2 * math.pi * i / n
        px_, py_ = cx + rx * math.cos(th), cy + ry * math.sin(th)
        is_front = math.sin(th) >= 0
        tgt = front if is_front else back
        h = teeth_h - (2 if (cracked and i % 3 == 0) else 0)
        for r in range(h):
            hw = 2.5 - r * 0.45
            y = py_ - 1.5 - r
            for xx in range(int(px_ - hw - 1), int(px_ + hw + 2)):
                if abs(xx + 0.5 - px_) <= hw:
                    side = (xx + 0.5 - px_) / max(0.5, hw)
                    k = 'Q' if side < -0.2 or r == h - 1 else ('G' if side < 0.65 else 'Z')
                    _put(tgt, xx, y, k)
        if cracked and i % 3 == 0:
            for q in range(3):
                _put(tgt, px_ - 1 + q, py_ - 2 - q, 'N')
    back = dim(back, 1)
    H.alpha_composite(back)
    H.alpha_composite(front)
    H = dim(H, dimlv) if dimlv else H
    D.alpha_composite(outline(H))
    gx, gy = cx, cy + ry + 0.5
    pat = ["..LL..", ".LWWL.", ".LLLL.", "..CC.."] if gem >= 2 else ([".CC.", "CLLC", ".CC."] if gem == 1 else [".BB.", "BRRB", ".BB."])
    for dy, row in enumerate(pat):
        for dx, ch in enumerate(row):
            if ch != '.':
                _put(E if gem >= 1 else D, gx - len(row) / 2 + dx + 0.5, gy - 1 + dy, ch)


def seams(E, fx, fy, lv, scale=1.0):
    """glowing cyan armour seams over the body (lv 0 dim .. 3 white-hot)."""
    k = {-2: 'N', -1: 'R', 0: 'B', 1: 'C', 2: 'L', 3: 'W'}[lv]
    segs = [((0, -52), (0, -34)), ((0, -44), (-6, -50)), ((0, -44), (6, -50)),
            ((-13, -50), (-9, -47)), ((13, -50), (9, -47)), ((-9, -30), (9, -30)),
            ((-12, -46), (-12, -34)), ((12, -46), (12, -34)), ((-4, -28), (-4, -4)), ((4, -28), (4, -4)),
            ((-4, -58), (4, -58))]
    for (a, b) in segs:
        for (x, y) in bres(fx + a[0], fy + a[1], fx + b[0], fy + b[1]):
            _put(E, x, y, k)
            if lv == 3 and (x + y) % 3 == 0:
                _put(E, x + (1 if a[0] >= 0 else -1), y, 'L')


def puff(D, x, y, r, keep=1.0, seed=0):
    """gold-tinted steam puff: cream core, pearl middle, steel edge, a few gold-tinted pixels."""
    for yy in range(int(y - r) - 1, int(y + r) + 2):
        for xx in range(int(x - r) - 1, int(x + r) + 2):
            d = math.hypot(xx + 0.5 - x, yy + 0.5 - y) / max(0.5, r)
            if d > 1:
                continue
            dens = keep * (1.25 - d)
            if dens * 16 > BAYER[yy % 4, xx % 4] or (dens > 0.9):
                k = 'Q' if d < 0.45 else ('P' if d < 0.75 else 'S')
                if (xx * 3 + yy * 5 + seed) % 7 == 0 and d > 0.3:
                    k = 'G'
                _put(D, xx, yy, k)


def cape(D, E, fx, fy, L, phase, n=3, fades=None, mirror=1):
    """short flowing cape of cyan light ribbons trailing to the left."""
    for r in range(n):
        fade = 0 if fades is None else fades[r]
        if fade is None:
            continue
        bx, by = fx - mirror * (8 - r * 2), fy - 52 + r * 6
        lay = new(D.width, D.height)
        steps = int(L)
        for s in range(steps):
            u = s
            x = bx - mirror * u * 0.85
            y = by + u * 0.34 + 3.4 * math.sin(u * 0.27 + phase + r * 1.3) * min(1.0, u / 9)
            w = 3.3 * (1 - u / (L + 6)) + 0.7
            for dy in range(-int(w) - 1, int(w) + 2):
                ad = abs(dy)
                if ad > w:
                    continue
                if u > L * 0.7 and (s + dy) % 2:
                    continue
                if ad <= 0.6:
                    k = 'W'
                elif ad <= w - 1:
                    k = 'L'
                else:
                    k = 'Q' if (r == 0 and dy < 0 and u < L * 0.8) else 'C'
                _put(lay, x, y + dy, k)
        E.alpha_composite(dim(lay, fade) if fade else lay)


def ground_ring(E, D, cx, cy, rx, thick=2.6, lv=0):
    ry = rx * SQ
    disc = new(E.width, E.height)
    for y in range(int(cy - ry) - 1, int(cy + ry) + 2):
        for x in range(int(cx - rx) - 1, int(cx + rx) + 2):
            d = math.hypot((x + 0.5 - cx) / rx, (y + 0.5 - cy) / ry)
            if d < 1 and (1 - d) < 0.28 and (1 - (1 - d) / 0.28) * 0.45 * 16 > BAYER[y % 4, x % 4]:
                _put(disc, x, y, 'G' if (x + y) % 2 else 'Q')
    E.alpha_composite(dim(disc, lv) if lv else disc)
    inner2 = new(E.width, E.height)
    ring_px(inner2, cx, cy, rx * 0.8, ry * 0.8, 1.2, lambda th, fr: 'Q' if int(th * 7) % 2 == 0 else 'G')
    E.alpha_composite(dim(inner2, lv + 1) if True else inner2)

    def kf(th, fr):
        lit = -math.cos(th - math.radians(225))
        return 'Q' if lit > 0.4 else ('G' if lit > -0.35 else 'Z')
    lay = new(E.width, E.height)
    ring_px(lay, cx, cy, rx, ry, thick, kf)
    inner = new(E.width, E.height)
    ring_px(inner, cx, cy, rx - thick, ry - thick * 0.5, 1.0, lambda th, fr: 'L' if (int(th * 9) % 2 == 0) else 'C')
    E.alpha_composite(dim(lay, lv) if lv else lay)
    E.alpha_composite(dim(inner, lv) if lv else inner)


def banners(D, E, cx, cy, rx, h, n=10, lv=0, seed=0):
    """royal banner-like light shapes rising around the ring."""
    ry = rx * SQ
    for i in range(n):
        th = 2 * math.pi * i / n + 0.3
        x, y = cx + rx * math.cos(th), cy + ry * math.sin(th)
        hh = h * (0.75 + 0.25 * math.sin(i * 2.1 + seed))
        for yy in range(int(hh)):
            _put(E, x, y - yy, 'Q' if yy < hh - 1 else 'W')                      # the pole
        top = y - hh
        for yy in range(int(min(hh * 0.7, 16))):                                 # the pennant, a dithered light cloth
            w = 6
            for xx in range(-0, w + 1):
                notch = yy > min(hh * 0.6, 12) - 3 and xx < 2 and False
                if (xx + yy + i) % 2 == 0 or yy < 2:
                    _put(E, x + 1 + xx, top + 1 + yy, 'L' if xx < 2 else 'C')
            _put(E, x + 1, top + 1 + yy, 'Q')
        sparkle(E, x, top, 1, 'Q', 'W') if h > 14 else None


def sparks_rain(out, rnd, n, y0, y1, x0, x1, step=0, keys=('C', 'B', 'Q', 'G', 'L')):
    for k in range(n):
        x = rnd.uniform(x0, x1)
        y = rnd.uniform(y0, y1) + step * 7
        if y > y1 + 12:
            continue
        _put(out, x, y, keys[k % len(keys)])
        if k % 3 == 0:
            _put(out, x, y - 2, 'B')


def starburst(E, cx, cy, n=12, k='L', core='W'):
    sparkle(E, int(cx), int(cy), n, k, core)
    for d in (-1, 1):
        for dd in (-1, 1):
            ray(E, int(cx), int(cy), d, dd, max(3, n - 3), 1, tip='C', body='L', core='W', flank='C')


# =============================================================== G1 Overdrive Activation (192x192, 12 frames)
GW = GH = 192
GFX, GFY = 96, 144
GHALO = (96, 144 - 64 - 10)


def activation_frame(i):
    rnd = random.Random(900 + i)
    D, E = L2(GW, GH)
    fx, fy = GFX, GFY
    seam_lv = [1, 3, 3, 3, 2, 2, 2, 2, 2, 3, 2, 2][i]
    if i <= 11:
        seams(E, fx, fy, seam_lv)
    if 0 <= i <= 5:                                         # the reactor behind the armour: a pale halo of light around the body
        k_ = [0.10, 0.30, 0.45, 0.50, 0.40, 0.30][i]
        for y in range(fy - 74, fy + 2):
            for x in range(fx - 30, fx + 31):
                d = math.hypot((x + 0.5 - fx) / 26.0, (y + 0.5 - (fy - 38)) / 40.0)
                if 0.55 < d < 1.0 and (1.0 - d) * 2.2 * k_ * 16 > BAYER[y % 4, x % 4]:
                    _put(E, x, y, 'C' if d < 0.8 else 'B')
    if i in (1, 2, 3):                                      # seams split open: white-cyan light streaming out
        ln = [0.5, 0.85, 1.0][i - 1]
        for ang in range(12):
            a_ = math.radians(ang * 30 + 15)
            for s_ in range(int(34 * ln)):
                x0, y0 = fx + math.cos(a_) * s_, fy - 42 + math.sin(a_) * s_ * 0.9
                _put(E, x0, y0, 'W' if s_ < 10 else ('L' if s_ < 22 else 'C'))
                if s_ < 18:
                    _put(E, x0 + 1, y0, 'L')
        starburst(E, fx, fy - 42, [8, 16, 22][i - 1])
    # steam bursts from the shoulders
    if 1 <= i <= 6:
        t = i - 1
        for sgn in (-1, 1):
            for n in range(3):
                x = fx + sgn * (12 + 6 * t + n * 6)
                y = fy - 52 - 6 * t - n * 4
                puff(D, x, y, 4 + 3.0 * t + n * 1.6, max(0.25, 1 - t * 0.14), seed=n)
    # the Crown-Gear halo assembles from orbiting gear pieces
    if 3 <= i:
        n = 12
        present = []
        bits = []
        for k in range(n):
            tau = 3.2 + k * 0.22
            if i >= tau:
                present.append(True)
            else:
                present.append(False)
                if i >= tau - 1.6:
                    s = (i - (tau - 1.6)) / 1.6
                    th = 2 * math.pi * k / n
                    ox, oy = GHALO[0] + 40 * math.cos(th + 1.0), GHALO[1] - 6 + 16 * math.sin(th + 1.0)
                    tx, ty = GHALO[0] + 20 * math.cos(th), GHALO[1] + 7.5 * math.sin(th)
                    bits.append((ox + (tx - ox) * s, oy + (ty - oy) * s))
        halo(D, E, GHALO[0], GHALO[1], 20, 7.5, rot=0.0, present=present, gem=2 if i >= 6 else 1)
        for (bx, by) in bits:                                # a flying gear piece with a bright tail
            for dx, dy, k in ((0, 0, 'Q'), (-1, 0, 'G'), (1, 0, 'G'), (0, -1, 'G'), (0, 1, 'Z')):
                _put(E, bx + dx, by + dy, k)
            _put(E, bx - 3, by, 'L')
        if i in (3, 4):
            for k in range(8):                               # the pieces still waiting orbit the head
                th = i * 0.6 + k * 0.8
                _put(E, GHALO[0] + 42 * math.cos(th), GHALO[1] - 6 + 17 * math.sin(th), 'Q')
    # the long cape of light ribbons unfurls
    if 3 <= i:
        L = [0, 0, 0, 14, 30, 46, 56, 60, 60, 60, 60, 60][i]
        cape(D, E, fx, fy, L, phase=i * 0.7, n=3)
    # gold shockwave + banners
    if 6 <= i <= 10:
        rx = [0, 0, 0, 0, 0, 0, 26, 56, 86, 92, 94][i]
        lv = {9: 1, 10: 2}.get(i, 0)
        ground_ring(E, D, fx, fy - 2, rx, 4.0, lv)
        if i >= 7:
            banners(D, E, fx, fy - 2, rx - 4, [0, 0, 0, 0, 0, 0, 0, 14, 30, 34][i] if i < 10 else 18, 10, seed=i)
        if i == 6:
            ellipse_fill(E, fx, fy - 2, 14, 7, 'Q'); ellipse_fill(E, fx, fy - 2, 8, 4, 'W')
        for a in range(8):                                   # ground-shaking cracks
            ang = a * math.pi / 4 + 0.3
            for s in range(int(rx * 0.7)):
                if s % 3 == 0:
                    _put(E, fx + math.cos(ang) * s, fy - 2 + math.sin(ang) * s * 0.5, 'G' if i < 9 else 'Z')
    # settle: sparks raining down
    out = compose(D, E)
    if i >= 8:
        sparks_rain(out, rnd, 38 if i < 11 else 24, 20, 150, 24, 168, step=i - 8)
    if i in (2, 3):
        sparkle(out, fx - 15, fy - 55, 3, 'Q', 'W')
        sparkle(out, fx + 16, fy - 50, 3, 'Q', 'W')
    if i == 5:
        sparkle(out, GHALO[0], GHALO[1] + 7, 7, 'L', 'W')     # the halo locks with a flash at its gem
    if i in (7, 8):
        sparkle(out, fx, fy - 2, 10, 'Q', 'W')
    return out


# =============================================================== G2 Overdrive aura loop (96x96, 8 frames)
AW = AH = 96
AFX, AFY = 48, 86


def aura_frame(i):
    D, E = L2(AW, AH)
    ph = 2 * math.pi * i / 8
    seams(E, AFX, AFY, [1, 3, 2, 1, 3, 2, 1, 1][i])               # heartbeat: thump-thump... rest
    halo(D, E, AFX, 13, 20, 7.5, rot=math.radians(7.5 * i), gem=2 if i % 4 < 2 else 1, teeth_h=4)
    cape(D, E, AFX, AFY, 22, phase=ph, n=3)
    if 2 <= i <= 5:                                                # an occasional small steam puff from a shoulder
        t = i - 2
        puff(D, AFX + 14 + t, AFY - 52 - 4 * t, 2.5 + 1.2 * t, 1 - t * 0.25)
    out = compose(D, E)
    if i in (1, 5):
        sparkle(out, AFX - 20, AFY - 40, 2, 'Q', 'W')
    return out


# =============================================================== G3 afterimage (64x64, 4 frames, faces +X)
def silhouette(w=64, h=64, fx=30, fy=62):
    from PIL import ImageDraw
    m = Image.new('L', (w, h), 0)
    d = ImageDraw.Draw(m)
    lean = 4                                                       # running lean towards +X
    d.ellipse((fx + lean - 6, fy - 62, fx + lean + 6, fy - 50), fill=255)              # head
    d.polygon([(fx + lean - 3, fy - 62), (fx + lean + 1, fy - 66), (fx + lean + 5, fy - 62)], fill=255)   # crest
    d.polygon([(fx + lean - 9, fy - 50), (fx + lean + 9, fy - 50), (fx + 5, fy - 28), (fx - 6, fy - 28)], fill=255)  # torso
    d.ellipse((fx + lean - 15, fy - 52, fx + lean - 5, fy - 42), fill=255)             # pauldrons
    d.ellipse((fx + lean + 4, fy - 52, fx + lean + 14, fy - 42), fill=255)
    d.line([(fx + lean - 10, fy - 45), (fx - 14, fy - 34), (fx - 20, fy - 40)], fill=255, width=4)  # trailing arm
    d.line([(fx + lean + 9, fy - 45), (fx + 17, fy - 36), (fx + 24, fy - 44)], fill=255, width=4)   # leading arm
    d.polygon([(fx - 7, fy - 30), (fx + 7, fy - 30), (fx + 8, fy - 22), (fx - 8, fy - 22)], fill=255)  # hips
    d.line([(fx - 3, fy - 22), (fx - 13, fy - 10), (fx - 20, fy - 2)], fill=255, width=6)  # back leg
    d.line([(fx + 3, fy - 22), (fx + 12, fy - 12), (fx + 14, fy - 1)], fill=255, width=6)  # front leg
    return np.array(m) > 0


def afterimage_frame(i):
    W = H = 64
    m = silhouette()
    keep = [1.0, 0.62, 0.30, 0.10][i]
    D, E = L2(W, H)
    solid = np.zeros_like(m)
    for y in range(H):
        for x in range(W):
            if m[y, x] and (keep >= 1.0 or keep * 16 > BAYER[y % 4, x % 4]):
                solid[y, x] = True
    for y in range(H):
        for x in range(W):
            if not m[y, x]:
                continue
            edge = not (m[max(0, y - 1), x] and m[min(H - 1, y + 1), x] and m[y, max(0, x - 1)] and m[y, min(W - 1, x + 1)])
            if edge:
                if keep >= 0.3 or (x + y) % 2 == 0:
                    if keep * 16 + 6 > BAYER[y % 4, x % 4]:
                        _put(D, x, y, 'Q' if (x + y) < 60 else 'G')
            elif solid[y, x]:
                _put(E, x, y, 'C' if y < 44 else 'B')
    out = safe_over(D, E)
    rnd = random.Random(950 + i)
    if i <= 2:                                                       # two tiny gear sparks
        for n in range(2):
            gx, gy = 10 + rnd.uniform(0, 12) + i * 3, 52 + rnd.uniform(-8, 8)
            _put(out, gx, gy, 'Q'); _put(out, gx + 1, gy, 'G'); _put(out, gx, gy - 1, 'G'); _put(out, gx - 1, gy, 'G'); _put(out, gx, gy + 1, 'Z')
    return out


# =============================================================== G5 taunted mark (24x24 loop, 6 frames)
def mark_frame(i):
    W = H = 24
    bob = [0, -1, -2, -2, -1, 0][i]
    pulse = [0, 1, 2, 2, 1, 0][i]
    D, E = L2(W, H)
    cx, cy = 12, 14 + bob
    for k in range(8):                                               # gear teeth
        a = k * math.pi / 4 + 0.2
        for rr in (7.5, 8.5):
            _put(D, cx + rr * math.cos(a), cy + rr * math.sin(a), 'G')
    for y in range(24):
        for x in range(24):
            dx, dy = x + 0.5 - cx, y + 0.5 - cy
            d = math.hypot(dx, dy)
            if d <= 7.2:
                if d > 5.4:
                    D.putpixel((x, y), C['Q' if dx + dy < -1 else ('G' if dx + dy < 4 else 'Z')])
                else:
                    D.putpixel((x, y), C['N'])
    for xx, hh in ((-4, 3), (0, 4), (4, 3)):                         # crown points on top
        for yy in range(hh):
            _put(D, cx + xx, cy - 8 - yy, 'Q')
            _put(D, cx + xx + 1, cy - 8 - yy, 'G') if yy < hh - 1 else None
    for yy in range(5):                                              # the angry "!" gem
        _put(E, cx, cy - 4 + yy, 'W' if pulse == 2 else ('L' if pulse else 'C'))
        _put(E, cx - 1, cy - 4 + yy, 'C') if yy < 4 else None
        _put(E, cx + 1, cy - 4 + yy, 'C') if yy < 4 else None
    _put(E, cx, cy + 3, 'W' if pulse else 'L'); _put(E, cx - 1, cy + 3, 'C'); _put(E, cx + 1, cy + 3, 'C')
    out = safe_over(outline(D), glow(E, radii=(1.0, 1.8, 2.4)) if pulse else glow(E, radii=(1.0, 1.0, 1.0)))
    return out


# =============================================================== G4 taunt pulse (256x128, 9 frames, ground iso)
TWD, THT, TCX, TCY = 256, 128, 128, 66
S_CROWN = ["Q.Q.Q.Q.Q", "QGQGQGQGQ", "GGGGGGGGG", "ZGGLLLGGZ", "ZZZZZZZZZ"]
S_SHIELD = ["QQQQQQQ", "QGGLGGG", "QGGLGGZ", "QLLLLLZ", "QGGLGGZ", ".GGLGZ.", ".ZGLGZ.", "..ZGZ..", "...Z..."]
S_HEX = ["..QQQQ..", ".QLLLLG.", "QLWWLLGZ", ".GLLLGZ.", "..ZZZZ.."]


def _stamp(img, rows, cx, by):
    sh = from_ascii(rows)
    sh = sh.resize((sh.width * 2, sh.height * 2), Image.NEAREST)
    img.alpha_composite(sh, (int(round(cx - sh.width / 2)), int(round(by - sh.height))))


def taunt_frame(i):
    rnd = random.Random(1100 + i)
    D, E = L2(TWD, THT)
    rx = [14, 44, 74, 96, 108, 116, 120, 122, 122][i]
    lv = [0, 0, 0, 0, 0, 1, 1, 2, 3][i]
    ground_ring(E, D, TCX, TCY, rx, 4.0 if i < 7 else 3.0, lv)
    if i >= 1:                                                # heraldic shapes proclaimed along the ring
        rise = min(7, i * 2)
        n = 12
        for k in range(n):
            th = 2 * math.pi * k / n + 0.26
            x, y = TCX + (rx - 2) * math.cos(th), TCY + (rx - 2) * SQ * math.sin(th)
            if x < 6 or x > TWD - 6 or y < 12 or y > THT - 2:
                continue
            rows = (S_CROWN, S_SHIELD, S_HEX)[k % 3]
            lay = new(TWD, THT)
            _stamp(lay, rows, x, y - rise + (0 if math.sin(th) < 0 else 1))
            lay = outline(lay)
            if lv:
                lay = dim(lay, lv)
            D.alpha_composite(lay)
    # the gold-white centre flare: a herald's trumpet blast
    fl = [14, 12, 10, 8, 6, 4, 0, 0, 0][i]
    if fl:
        ellipse_fill(E, TCX, TCY, fl * 1.6, fl * 0.8, 'Q'); ellipse_fill(E, TCX, TCY, fl, fl * 0.5, 'W')
    for a in range(16):
        ang = a * math.pi / 8 + 0.1 * i
        L = [60, 48, 36, 26, 16, 8, 0, 0, 0][i]
        for s_ in range(int(L)):
            if s_ % 3 != 2:
                _put(E, TCX + math.cos(ang) * s_, TCY + math.sin(ang) * s_ * 0.5, 'W' if s_ < 14 else ('Q' if s_ < 30 else 'G'))
    out = compose(D, E)
    if i <= 3:
        sparkle(out, TCX, TCY, [24, 18, 12, 8][i], 'Q', 'W')
    if i >= 1:                                                # gold motes rising from the ring
        for k in range(22):
            th = rnd.uniform(0, 6.28)
            rr = rnd.uniform(0.3, 1.0) * rx
            _put(out, TCX + math.cos(th) * rr, TCY + math.sin(th) * rr * 0.5 - rnd.uniform(4, 30), 'Q' if k % 2 else 'G')
    return out


# =============================================================== G6 mini-barrier (32x48): spawn 5, idle 4, despawn 4
MW, MH = 32, 48
MCX, MBY = 16, 41


def _panel(D, E, cx, cy, R, sy, fill=0.3, band=None, glint=None, key_rim=('Q', 'G', 'Z'), fill_k='C', dimlv=0):
    for y in range(int(cy - R - 2), int(cy + R * sy + 3)):
        for x in range(int(cx - R - 2), int(cx + R + 3)):
            if not (0 <= x < MW and 0 <= y < MH):
                continue
            dx, dy = x + 0.5 - cx, (y + 0.5 - cy) / max(0.05, sy)
            hd = max(abs(dx) * 0.866 + abs(dy) * 0.5, abs(dy))
            a = R * 0.866
            if hd > a:
                continue
            if hd > a - 1.5:
                D.putpixel((x, y), C[key_rim[0] if dx + dy < -2 else (key_rim[1] if dx + dy < 6 else key_rim[2])])
                continue
            q = (dx - dy) * 0.7
            inb = band is not None and abs(q - band) < 3
            dens = fill + (0.45 if inb else 0)
            if dens * 16 > BAYER[y % 4, x % 4]:
                E.putpixel((x, y), C['L' if inb else fill_k])
    if glint:
        sparkle(E, int(cx + glint[0]), int(cy + glint[1]), 1, 'L', 'W')


def _clamps(D, state):
    """two gold clamps gripping the floor: state 0 open, 1 closing, 2 locked."""
    for sgn in (-1, 1):
        off = [11, 9, 8][state]
        x0 = MCX + sgn * off
        for dy in range(5):
            for dx in range(-2, 3):
                k = 'Q' if dy == 0 and dx * sgn < 1 else ('G' if dy < 3 else 'Z')
                D.putpixel((int(x0 + dx), MBY - 4 + dy), C[k])
    for x in range(MCX - 9, MCX + 10):
        D.putpixel((x, MBY + 1), C['Z'])


def mini_spawn_frame(i):
    D, E = L2(MW, MH)
    drop = [-24, -12, 0, 0, 0][i]
    if i >= 1:
        _panel(D, E, MCX, 28 + drop, 12, 1.0, 0.3 if i < 4 else 0.22, band=2 * (i - 2))
    if i <= 3:                                                 # the cyan beam of light it slams down from
        hw = [6, 6, 7, 3, 0][i]
        for y in range(0, MBY):
            for x in range(MCX - hw, MCX + hw + 1):
                d = abs(x - MCX)
                k = 'W' if d <= hw // 3 else ('L' if d <= hw * 2 // 3 else 'C')
                if d == hw or (x + y) % 2 == 0 or d < hw // 2:
                    E.putpixel((x, y), C[k])
    _clamps(D, [0, 0, 1, 2, 2][i])
    if i == 2:
        for (x, y) in ellipse_pts(MW, MH, MCX, MBY, 14, 7):
            px(E, x, y, 'Q')
    out = safe_over(outline(D), glow(E, radii=(1.0, 1.8, 2.4)))
    if i == 2:
        sparkle(out, MCX, MBY - 2, 5, 'Q', 'W')
    if i == 3:
        for dx in (-11, 11):
            sparkle(out, MCX + dx, MBY - 2, 2, 'Q', 'W')
    return out


def mini_idle_frame(i):
    D, E = L2(MW, MH)
    ph = [-8, -2, 4, 10][i]
    _panel(D, E, MCX, 28, 12, 1.0, 0.16, band=ph, glint=(5, -4) if i == 2 else None)
    _clamps(D, 2)
    out = safe_over(outline(D), glow(E, radii=(1.0, 1.4, 1.8)))
    return out


def mini_despawn_frame(i):
    D, E = L2(MW, MH)
    sy = [1.0, 0.55, 0.0, 0.0][i]
    if i <= 1:
        _panel(D, E, MCX, 28 + (1 - sy) * 11, 12, sy if sy > 0 else 0.1, 0.30)
        _clamps(D, 2 if i == 0 else 1)
    else:                                                       # folded flat: a glowing hexagon on the ground
        for y in range(MH):
            for x in range(MW):
                dx, dy = x + 0.5 - MCX, (y + 0.5 - MBY) / 0.5
                hd = max(abs(dx) * 0.866 + abs(dy) * 0.5, abs(dy))
                if hd > 11:
                    continue
                if hd > 9.6:
                    D.putpixel((x, y), C['Q' if dx + dy < 0 else 'G'])
                elif i == 2 or BAYER[y % 4, x % 4] < 4:
                    E.putpixel((x, y), C['L' if i == 2 else 'C'])
    out = safe_over(outline(D), glow(E, radii=(1.0, 1.8, 2.4)))
    if i == 2:
        sparkle(out, MCX, MBY, 4, 'L', 'W')
    if i == 3:
        out = dim(out, 2)
        for n in range(5):
            _put(out, MCX - 8 + n * 4, MBY - 4 - (n % 3) * 3, 'Q' if n % 2 else 'C')
    return out


# =============================================================== G7 Royal Reboot / cheat death (192x192, 12 frames)
FRAG = []
_r = random.Random(77)
for _n in range(34):
    _a = _r.uniform(0, 2 * math.pi)
    _rr = _r.uniform(26, 62)
    FRAG.append((GFX + math.cos(_a) * _rr * 1.1, GFY - 44 + math.sin(_a) * _rr * 0.9, _n % 3, _r.uniform(0, 6.28)))


def _frag(img, x, y, kind, big=False):
    if kind == 0:                                                 # gold gear piece
        for dx, dy, k in ((0, 0, 'Q'), (-1, 0, 'G'), (1, 0, 'G'), (0, -1, 'G'), (0, 1, 'Z'), (-1, -1, 'Z'), (1, 1, 'Z')):
            _put(img, x + dx, y + dy, k)
    elif kind == 1:                                               # pearl armour shard
        for dx, dy, k in ((0, 0, 'P'), (1, 0, 'P'), (0, 1, 'S'), (1, 1, 'S'), (-1, 1, 'R')):
            _put(img, x + dx, y + dy, k)
    else:                                                         # cyan glass shard
        for dx, dy, k in ((0, 0, 'W'), (1, 0, 'L'), (0, 1, 'C'), (-1, 1, 'C')):
            _put(img, x + dx, y + dy, k)


def crown_big(E, D, cx, cy):
    for xx, hh in ((-10, 9), (0, 13), (10, 9)):
        for yy in range(hh):
            hw = 3.2 * (1 - yy / hh) + 0.8
            for q in range(int(cx + xx - hw), int(cx + xx + hw) + 1):
                side = (q + 0.5 - (cx + xx)) / max(0.6, hw)
                _put(D, q, cy - yy, 'Q' if side < -0.2 or yy == hh - 1 else ('G' if side < 0.7 else 'Z'))
        for q in range(-2, 3):
            _put(D, cx + xx + q, cy - hh, 'Q' if q < 2 else 'G')
    for r, k in ((0, 'Q'), (1, 'Q'), (2, 'G'), (3, 'G'), (4, 'Z'), (5, 'Z')):
        for q in range(-15, 16):
            _put(D, cx + q, cy + r, k)
    for dy, row in enumerate(("..LLLL..", ".LWWWWL.", "LWWLLWWL", ".LLLLLL.", "..CCCC..")):
        for dx, ch in enumerate(row):
            if ch != '.':
                _put(E, cx - 4 + dx, cy + 1 + dy, ch)


def reboot_frame(i):
    rnd = random.Random(1300 + i)
    D, E = L2(GW, GH)
    fx, fy = GFX, GFY
    cx_, cy_ = fx, fy - 42
    out = None
    # --- 0..2 the lethal hit: violent white flash, glitching armour, the halo cracks
    if i <= 2:
        r = [44, 30, 18][i]
        for y in range(GH):
            for x in range(GW):
                d = math.hypot((x - cx_) / 1.0, (y - cy_) / 1.15)
                if d < r and (d < r * 0.55 or (r - d) * 3 > BAYER[y % 4, x % 4] * 2):
                    E.putpixel((x, y), C['W'])
        for b in range(14):                                       # glitch slices tearing sideways across the body
            y = int(fy - 66 + rnd.uniform(0, 66))
            x0 = int(fx - 14 + rnd.uniform(-24, 24))
            ln = int(rnd.uniform(14, 44))
            kk = ('W', 'C', 'L', 'N', 'B')[b % 5]
            for x in range(x0, x0 + ln):
                for dy in range(rnd.choice((1, 1, 2))):
                    _put(E if kk != 'N' else D, x, y + dy, kk)
        halo(D, E, GHALO[0], GHALO[1], 20, 7.5, rot=0.0, gem=0, cracked=True,
             present=[(k % 4 != i % 4) for k in range(12)])
        if i >= 1:                                                # halo pieces fly apart
            for k in range(10):
                th = k * 0.63
                _frag(D, GHALO[0] + math.cos(th) * (22 + 7 * i + k), GHALO[1] + math.sin(th) * (10 + 4 * i), 0)
        starburst(E, cx_, cy_, [30, 20, 12][i])
        out = compose(D, E, (1.2, 2.2, 3.4))
    # --- 3..5 time stops: frozen fragments, a golden clockwork ring ticking backwards
    elif i <= 5:
        for (x, y, kind, ph) in FRAG:
            _frag(D, x + (1 if (i == 5 and int(ph * 3) % 2) else 0), y, kind)
        for k, (x, y, kind, ph) in enumerate(FRAG):
            if k % 4 == 0:
                _put(E, x + 2, y - 2, 'W')
        rx = 44
        ry = rx * SQ

        def kf(th, fr):
            lit = -math.cos(th - math.radians(225))
            return 'Q' if lit > 0.4 else ('G' if lit > -0.35 else 'Z')
        lay = new(GW, GH)
        ring_px(lay, fx, fy - 26, rx, ry, 3.0, kf)
        for k in range(12):                                       # clock ticks
            a = k * math.pi / 6
            for rr in ((1.0, 1.22) if k % 3 == 0 else (1.0, 1.1)):
                _put(lay, fx + rx * rr * math.cos(a), fy - 26 + ry * rr * math.sin(a), 'W' if k % 3 == 0 else 'Q')
        D.alpha_composite(outline(lay))
        hand = -math.pi / 2 - (i - 3) * math.radians(75) - 0.0       # backwards
        for s_ in range(int(rx * 0.95)):
            _put(E, fx + math.cos(hand) * s_, fy - 26 + math.sin(hand) * s_ * SQ, 'W' if s_ > 10 else 'Q')
        for s_ in range(int(rx * 0.6)):
            _put(E, fx + math.cos(hand + 0.9 * (i - 2)) * s_, fy - 26 + math.sin(hand + 0.9 * (i - 2)) * s_ * SQ, 'G')
        ellipse_fill(E, fx, fy - 26, 3, 2, 'Q')
        out = compose(D, E)
        sparkle(out, int(fx + rx * math.cos(hand)), int(fy - 26 + rx * SQ * math.sin(hand)), 3, 'L', 'W')
    # --- 6..9 everything snaps back: implosion into the chest, then the huge dome with the Crown-Gear
    elif i <= 9:
        s = [0.25, 0.65, 1.0, 1.0][i - 6]
        if i <= 8:
            for (x, y, kind, ph) in FRAG:
                px_, py_ = x + (cx_ - x) * s * s, y + (cy_ - y) * s * s
                if s < 1.0:
                    _frag(D, px_, py_, kind)
                    for t in range(1, 6):                          # cyan-gold streak behind each fragment
                        _put(E, px_ - (cx_ - x) / 60.0 * t * (1 + s), py_ - (cy_ - y) / 60.0 * t * (1 + s), 'L' if t < 3 else ('C' if kind == 2 else 'G'))
            if i == 6:
                rxr = 36
                for (x, y) in ellipse_pts(GW, GH, fx, fy - 26, rxr, rxr * SQ):
                    _put(E, x, y, 'Q' if (x + y) % 2 else 'G')
        if i >= 8:
            rows = set(range(9)) if i == 8 else set(range(DM.NR))
            DM.NEW_FROM[0] = 5 if i == 8 else 10
            Dd, Ed = DM.draw_dome(rows, new_row=(8 if i == 8 else 15), fill=0.28, seam_mode='full')
            gr = new(GW, GH)
            DM.ground_ring(gr, ('Z', 'G'), back_k='Y')
            D.alpha_composite(Dd)
            D.alpha_composite(gr)
            E.alpha_composite(Ed)
        if i == 8:
            starburst(E, cx_, cy_, 34)
            ellipse_fill(E, cx_, cy_, 14, 14, 'W')
        if i == 9:
            crown_big(E, D, fx, 46)
            for (x, y) in ellipse_pts(GW, GH, fx, 46, 26, 9):
                _put(E, x, y, 'L')
        out = compose(D, E, (1.2, 2.2, 3.4))
        if i == 9:
            sparkle(out, fx, 36, 14, 'L', 'W')
            sparkle(out, fx - 22, 30, 4, 'Q', 'W'); sparkle(out, fx + 24, 44, 4, 'Q', 'W')
        if i == 7:
            sparkle(out, cx_, cy_, 8, 'L', 'W')
    # --- 10..11 aftershock ring and falling sparks; the big dome lets go
    else:
        rows = set(range(DM.NR))
        Dd, Ed = DM.draw_dome(rows, fill=0.22 if i == 10 else 0.10, seam_mode='dim')
        lay = dim(Dd, 1 if i == 10 else 3)
        if i == 11:
            a = np.array(lay)
            ys, xs = np.mgrid[0:GH, 0:GW]
            a[(xs + ys) % 2 == 0] = 0
            lay = Image.fromarray(a, 'RGBA')
        D.alpha_composite(lay)
        rx = [78, 94][i - 10]
        ground_ring(E, D, fx, fy - 2, rx, 3.0, 1 if i == 10 else 2)
        out = compose(D, E)
        sparks_rain(out, rnd, 46 if i == 10 else 30, 14, 150, 24, 168, step=(i - 10) * 2 + 1)
    return out


# =============================================================== G8 Overdrive end / power down (96x96, 7 frames)
def powerdown_frame(i):
    rnd = random.Random(1500 + i)
    D, E = L2(AW, AH)
    fx, fy = AFX, AFY
    seam = [2, 1, 0, -1, -1, -2, -2][i]
    if i <= 5:
        seams(E, fx, fy, seam)
    # halo disassembles: the teeth let go one by one, fall and dissolve
    if i <= 3:
        gone = [0, 5, 10, 12][i]
        present = [k >= gone for k in range(12)]
        if i <= 2:
            halo(D, E, fx, 13 + i * 4, 20, 7.5, rot=math.radians(7.5 * i), present=present, gem=2 if i == 0 else 1, dimlv=min(2, i), teeth_h=4)
    for k in range(12):
        t = i - (k * 0.35 + 0.2)
        if t <= 0 or t > 4:
            continue
        th = 2 * math.pi * k / 12
        x = fx + math.cos(th) * 20 * (1 + 0.45 * t)
        y = 13 + math.sin(th) * 7.5 + 7 * t * t
        y = min(y, AFY - 2 + (k % 3))
        lay = new(AW, AH)
        _frag(lay, x, y, 0)
        D.alpha_composite(dim(lay, min(3, int(t))))
    # ribbons of the cape fade away one by one
    fades = [[0, 0, 0], [0, 0, 1], [None, 1, 2], [None, None, 2], [None, None, None], [None] * 3, [None] * 3][i]
    cape(D, E, fx, fy, 22, phase=i * 0.8, n=3, fades=fades)
    # big steam vent from the back and shoulders
    t = i
    if i <= 6:
        for (sx, sy, drift) in ((14, -52, 1), (-14, -52, -1), (-6, -46, -1.5)):
            for n in range(2):
                x = fx + sx + drift * (4 + 3.5 * t) + n * drift * 5
                y = fy + sy - 3 * t - n * 5
                r = 3.5 + 1.6 * t + n * 1.5
                keep = max(0.0, [0.9, 1.0, 1.0, 0.9, 0.7, 0.45, 0.2][i] - n * 0.1)
                if keep > 0 and i >= 1:
                    puff(D, x, y, r, keep, seed=n + int(sx))
    out = compose(D, E)
    if i in (1, 2):
        sparkle(out, fx, fy - 44, 3, 'C', 'W')
    if i >= 3:
        sparks_rain(out, rnd, 10 if i < 6 else 4, 20, 82, 18, 78, step=i - 3, keys=('B', 'R', 'C'))
    return out
