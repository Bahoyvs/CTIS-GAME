"""IW-I1..I10: Ironworks ability icons - 64x64, readable at 32x32, opaque navy->royal gradient with faint hex grid,
bold silhouette + 1px dark outline, cyan emissive core, gold rim light from the upper-left. No border frame."""
import math
from PIL import ImageDraw
from iw_common import *

S = 64


# ------------------------------------------------------------------ helpers
def mk(fn, size=S):
    m = Image.new('L', (size, size), 0)
    fn(ImageDraw.Draw(m))
    return np.array(m) > 0


def poly(pts):
    return mk(lambda d: d.polygon([(int(round(x)), int(round(y))) for x, y in pts], fill=255))


def ell(cx, cy, rx, ry):
    return mk(lambda d: d.ellipse((cx - rx, cy - ry, cx + rx, cy + ry), fill=255))


def hexm(cx, cy, rx, ry=None, flat=True):
    ry = ry if ry is not None else rx
    if flat:    # pointy left/right (flat top and bottom)
        pts = [(cx - rx, cy), (cx - rx / 2, cy - ry), (cx + rx / 2, cy - ry), (cx + rx, cy), (cx + rx / 2, cy + ry), (cx - rx / 2, cy + ry)]
    else:       # pointy top/bottom
        pts = [(cx, cy - ry), (cx + rx, cy - ry / 2), (cx + rx, cy + ry / 2), (cx, cy + ry), (cx - rx, cy + ry / 2), (cx - rx, cy - ry / 2)]
    return poly(pts)


def rectm(x0, y0, x1, y1):
    return mk(lambda d: d.rectangle((x0, y0, x1, y1), fill=255))


def put(im, x, y, k):
    x, y = int(round(x)), int(round(y))
    if 0 <= x < im.width and 0 <= y < im.height:
        im.putpixel((x, y), C[k])


def ln(im, x0, y0, x1, y1, k, w=1):
    for (x, y) in bres(int(round(x0)), int(round(y0)), int(round(x1)), int(round(y1))):
        put(im, x, y, k)
        if w > 1:
            put(im, x + 1, y, k)
            if w > 2:
                put(im, x, y + 1, k)


def fill(im, mask, k):
    ys, xs = np.nonzero(mask)
    for y, x in zip(ys, xs):
        im.putpixel((int(x), int(y)), C[k])


def body(D, mask, base='P', hi='Q', lo='S', deep='R'):
    """solid shading with a light from the upper-left: bright rim on the upper-left edge, shade lower-right."""
    p = np.pad(mask, 3)
    ys, xs = np.nonzero(mask)
    if len(ys) == 0:
        return
    s0, s1 = (xs + ys).min(), (xs + ys).max()
    for y, x in zip(ys, xs):
        def m(dx, dy):
            return p[y + 3 + dy, x + 3 + dx]
        if not m(-1, 0) or not m(0, -1):
            k = hi
        elif not m(1, 0) or not m(0, 1):
            k = deep
        elif not m(1, 1) or not m(2, 2):
            k = lo
        else:
            t = (x + y - s0) / max(1, s1 - s0)
            k = lo if t > 0.58 and (t - 0.58) / 0.42 * 18 > BAYER[y % 4, x % 4] else base
        D.putpixel((int(x), int(y)), C[k])


def hexcell(x, y, r):
    """pointy-top hex lattice cell id of pixel (x,y), radius r."""
    q = (math.sqrt(3) / 3 * x - 1 / 3 * y) / r
    rr = (2 / 3 * y) / r
    cx_, cz_ = q, rr
    cy_ = -cx_ - cz_
    rx_, ry_, rz_ = round(cx_), round(cy_), round(cz_)
    dx, dy, dz = abs(rx_ - cx_), abs(ry_ - cy_), abs(rz_ - cz_)
    if dx > dy and dx > dz:
        rx_ = -ry_ - rz_
    elif dy > dz:
        ry_ = -rx_ - rz_
    else:
        rz_ = -rx_ - ry_
    return (rx_, rz_)


def background(size=S):
    im = new(size, size)
    k = size / 64.0
    cx, cy = size * 0.5, size * 0.46
    rr = 9 * k
    for y in range(size):
        for x in range(size):
            d = math.hypot((x - cx) / (36 * k), (y - cy) / (36 * k))
            t = max(0.0, 1.15 - d)
            base = 'R' if t * 16 * 1.25 > BAYER[y % 4, x % 4] + (0 if t < 0.55 else -2) else 'N'
            if t > 0.9 and BAYER[y % 4, x % 4] < 3:
                base = 'B'
            edge = hexcell(x, y, rr) != hexcell(x + 1, y, rr) or hexcell(x, y, rr) != hexcell(x, y + 1, rr)
            if edge and (x + y) % 2 == 0 and size >= 48:
                base = 'N' if base in ('R', 'B') else 'R'
            im.putpixel((x, y), C[base])
    return im


def finish(D, E, radii=(1.2, 2.2, 3.2), size=S, glow_on=True, extra=None):
    """flatten: background, opaque (dithered) halo of the emissive layer, solid layer with its outline, emissive on top."""
    bg = background(size)
    out = bg.copy()
    if glow_on:
        g = np.array(glow(E, radii=radii))
        ys, xs = np.nonzero(g[..., 3] > 0)
        for y, x in zip(ys, xs):
            a = g[y, x, 3]
            if a == 150 or (a == 84 and BAYER[y % 4, x % 4] < 7):
                out.putpixel((int(x), int(y)), tuple(int(v) for v in g[y, x, :3]) + (255,))
    ol = outline(D)
    out.alpha_composite(ol)
    out.alpha_composite(D)
    out.alpha_composite(E)
    if extra is not None:
        out.alpha_composite(extra)
    return out


def star(E, cx, cy, n=4, k='L', core='W'):
    sparkle(E, int(cx), int(cy), n, k, core)


def jag(E, x0, y0, x1, y1, k, seed=0, amp=2, w=1):
    n = max(3, int(math.hypot(x1 - x0, y1 - y0) / 5))
    px_, py_ = x0, y0
    for i in range(1, n + 1):
        t = i / n
        nx = x0 + (x1 - x0) * t + (((i * 7 + seed * 3) % 5) - 2) * amp * 0.5 * (1 if i < n else 0)
        ny = y0 + (y1 - y0) * t + (((i * 11 + seed * 5) % 5) - 2) * amp * 0.5 * (1 if i < n else 0)
        ln(E, px_, py_, nx, ny, k, w)
        px_, py_ = nx, ny


def ring_pts(cx, cy, rx, ry, a0=0, a1=360, step=1.5):
    a = a0
    while a <= a1:
        yield cx + rx * math.cos(math.radians(a)), cy + ry * math.sin(math.radians(a)), a
        a += step


def crown(D, E, cx, cy, w=8, h=7, gem=True):
    """Crown-Gear: a crown whose points are gear teeth, small hex cyan gem in the middle."""
    base = rectm(int(cx - w), int(cy), int(cx + w), int(cy + 3))
    pts = []
    for i, ox in enumerate((-w, -w // 2, 0, w // 2, w)):
        hh = h if i % 2 == 0 else h - 2
        pts.append(poly([(cx + ox - 2, cy), (cx + ox - 1, cy - hh), (cx + ox + 1, cy - hh), (cx + ox + 2, cy)]))
    m = base.copy()
    for q in pts:
        m |= q
    body(D, m, 'G', 'Q', 'Z', 'Y')
    if gem:
        for (dx, dy, k) in ((0, 1, 'W'), (-1, 1, 'L'), (1, 1, 'L'), (0, 0, 'L'), (0, 2, 'C')):
            put(E, cx + dx, cy + dy, k)


def chev(E, cx, cy, w, k, k2=None, up=False, th=2):
    s = -1 if up else 1
    for i in range(th):
        for x in range(-w, w + 1):
            put(E, cx + x, cy + i + (abs(x) * 0.5 * -s), k if i == 0 or not k2 else k2)


# ------------------------------------------------------------------ I1 Primary - Impact Slam
def icon_slam():
    D, E = new(S, S), new(S, S)
    floor = [(5, 49), (18, 39), (46, 39), (59, 49), (46, 59), (18, 59)]
    slab = poly([(x, y + 3) for x, y in floor])
    body(D, slab, 'R', 'B', 'N', 'N')
    top = poly(floor)
    body(D, top, 'S', 'P', 'S', 'R')
    # Crown-Gear seal stamped under the fist: gold gear ring
    for (x, y, a) in ring_pts(32, 49, 13, 5.5, 0, 360, 3):
        put(D, x, y, 'G' if math.sin(math.radians(a)) > 0 else 'Z')
        put(D, x, y - 1, 'Q' if math.cos(math.radians(a)) < 0 else 'G') if int(a) % 30 == 0 else None
    for i in range(12):
        a = math.radians(i * 30 + 15)
        for r_ in (1.0, 1.18):
            put(D, 32 + 13 * r_ * math.cos(a), 49 + 5.5 * r_ * math.sin(a), 'Q' if i % 2 else 'G')
    # cracked floor, cracks glowing cyan
    ends = [(9, 46), (7, 52), (17, 57), (28, 58), (41, 58), (53, 52), (56, 46), (48, 41), (36, 39), (22, 40)]
    for i, (ex, ey) in enumerate(ends):
        jag(E, 32, 47, ex, ey, 'C', seed=i, amp=3)
        jag(E, 32, 47, 32 + (ex - 32) * 0.45, 47 + (ey - 47) * 0.45, 'W', seed=i, amp=1)
    # gold shockwave arc above the floor
    for (x, y, a) in ring_pts(32, 46, 28, 14, 185, 355, 1.2):
        lit = -math.cos(math.radians(a - 225))
        put(E, x, y, 'Q' if lit > 0.3 else 'G')
        put(E, x, y + 1, 'G' if lit > 0.3 else 'Z')
    # the gauntlet
    fore = poly([(25, 0), (40, 0), (42, 15), (23, 15)])
    body(D, fore, 'P', 'W', 'S', 'S')
    cuff = poly([(21, 14), (44, 14), (45, 20), (20, 20)])
    body(D, cuff, 'G', 'Q', 'Z', 'Y')
    fist = poly([(19, 20), (45, 20), (47, 29), (45, 38), (41, 42), (23, 42), (19, 38), (17, 29)])
    body(D, fist, 'P', 'W', 'S', 'S')
    for x in (26, 32, 38):                          # knuckle seams
        ln(D, x, 31, x, 42, 'S')
        put(D, x + 1, 42, 'R')
    for x in (23, 29, 35, 41):                      # four finger bumps on the bottom edge
        body(D, ell(x, 41, 3, 2), 'P', 'W', 'S', 'S')
    for x in range(20, 45):                         # knuckle ridge
        put(D, x, 31, 'W' if x < 34 else 'P')
    thumb = poly([(17, 27), (22, 25), (24, 33), (19, 36)])
    body(D, thumb, 'P', 'W', 'S', 'S')
    ln(D, 22, 20, 22, 15, 'Z')
    # impact flash
    for r_, k in ((3, 'W'), (5, 'L')):
        ellipse_fill(E, 32, 44, r_ + 3, r_ * 0.55, k) if False else None
    star(E, 32, 44, 7, 'L', 'W')
    for dx in (-9, 9):
        star(E, 32 + dx, 45, 2, 'Q', 'W')
    return finish(D, E, (1.2, 2.2, 3.2))


# ------------------------------------------------------------------ I2 Beam mode
def icon_beam():
    D, E = new(S, S), new(S, S)
    # open gauntlet palm (left), fingers up and a thumb
    for (x0, y0, x1, y1) in ((6, 9, 10, 20), (12, 6, 16, 18), (18, 7, 22, 18), (24, 11, 28, 20)):
        body(D, rectm(x0, y0, x1, y1), 'P', 'W', 'S', 'S')
        ln(D, x0 + 1, y0 + 3, x1 - 1, y0 + 3, 'S')
    thumb = poly([(5, 40), (2, 46), (6, 52), (12, 48)])
    body(D, thumb, 'P', 'W', 'S', 'S')
    palm = hexm(18, 32, 17, 16, True)
    palm |= rectm(2, 20, 30, 44) & hexm(16, 32, 15, 15, True)
    body(D, palm, 'P', 'W', 'S', 'S')
    wrist = poly([(2, 42), (10, 50), (6, 60), (0, 56)])
    body(D, wrist, 'G', 'Q', 'Z', 'Y')
    # gold rim of the aperture + hexagonal iris
    ap = hexm(20, 32, 10, 9, True)
    body(D, ap, 'G', 'Q', 'Z', 'Y')
    iris = hexm(20, 32, 7, 6, True)
    fill(D, iris, 'N')
    iris2 = hexm(20, 32, 5, 4, True)
    fill(E, iris2, 'C')
    fill(E, hexm(20, 32, 3, 3, True), 'L')
    fill(E, hexm(20, 32, 1.5, 1.5, True), 'W')
    for a in range(6):                              # iris blades
        t = math.radians(a * 60)
        ln(D, 20 + 4 * math.cos(t), 32 + 3.5 * math.sin(t), 20 + 7 * math.cos(t), 32 + 6 * math.sin(t), 'Z')
    # the beam
    for x in range(26, 63):
        hw = 3.0 + (x - 26) * 0.045
        for dy in range(-int(hw) - 1, int(hw) + 2):
            ad = abs(dy)
            if ad > hw:
                continue
            put(E, x, 32 + dy, 'W' if ad <= hw * 0.35 else ('L' if ad <= hw * 0.7 else 'C'))
    # forward chevrons
    for cx_ in (34, 44, 54):
        for i in range(-6, 7):
            put(E, cx_ - abs(i) * 0.6 + 2, 32 + i, 'W' if abs(i) < 3 else 'B') if False else None
        for i in range(0, 7):
            put(E, cx_ - i * 0.7, 32 - i, 'B')
            put(E, cx_ - i * 0.7, 32 + i, 'B')
            put(E, cx_ - i * 0.7 + 1, 32 - i, 'W' if i < 3 else 'L')
            put(E, cx_ - i * 0.7 + 1, 32 + i, 'W' if i < 3 else 'L')
    # gold filigree spiralling around the beam
    for i in range(0, 37):
        x = 27 + i
        y = 32 + 8 * math.sin(i * 0.36)
        front = math.cos(i * 0.36) > 0
        put(E if front else D, x, y, 'Q' if front else 'Z')
        put(E if front else D, x, y + 1, 'G' if front else 'Y') if abs(y - 32) < 6 else None
    star(E, 61, 32, 3, 'L', 'W')
    return finish(D, E, (1.2, 2.2, 3.4))


# ------------------------------------------------------------------ I3 Aegis Feedback
def icon_aegis():
    D, E = new(S, S), new(S, S)
    kite = poly([(13, 8), (51, 8), (55, 22), (49, 42), (32, 58), (15, 42), (9, 22)])
    body(D, kite, 'G', 'Q', 'Z', 'Y')
    inner = poly([(16, 11), (48, 11), (51, 22), (46, 40), (32, 54), (18, 40), (13, 22)])
    body(D, inner, 'P', 'W', 'S', 'S')
    # interlocking hex panels (seams)
    r_ = 8
    for y in range(64):
        for x in range(64):
            if inner[y, x]:
                a_ = hexcell(x, y, r_)
                if a_ != hexcell(x + 1, y, r_) or a_ != hexcell(x, y + 1, r_):
                    D.putpixel((x, y), C['S' if (x + y) % 3 else 'R'])
    for (px_, py_) in ((22, 20), (40, 28), (28, 40)):
        pass
    # shield boss: cyan core behind the spark
    fill(E, hexm(32, 29, 8, 7, True), 'B')
    fill(E, hexm(32, 29, 6, 5, True), 'C')
    fill(E, hexm(32, 29, 4, 3, True), 'L')
    star(E, 32, 29, 12, 'L', 'W')
    for a in range(8):
        t = math.radians(a * 45 + 22)
        ln(E, 32 + 5 * math.cos(t), 29 + 5 * math.sin(t), 32 + 13 * math.cos(t), 29 + 13 * math.sin(t), 'Q' if a % 2 else 'W')
    # gold hex fragments flowing back into the shield
    path = [(60, 10), (58, 20), (54, 30), (49, 38), (43, 41)]
    for i, (x, y) in enumerate(path):
        r2 = 3 if i < 3 else 2
        hm = hexm(x, y, r2 + 1, r2, True)
        body(D, hm, 'G', 'Q', 'Z', 'Y')
        ln(E, x - 1, y + 1, x + 3, y - 2, 'Q') if False else None
    for (x, y) in ((61, 3), (52, 49), (57, 45), (7, 50)):
        put(E, x, y, 'Q')
        put(E, x + 1, y, 'G')
    return finish(D, E, (1.2, 2.2, 3.4))


# ------------------------------------------------------------------ I4 Passive - Adaptive Shield Systems
def icon_dome():
    D, E = new(S, S), new(S, S)
    base_cy = 50
    # tick ring on the floor, 6 gear teeth (6 s)
    ringm = new(S, S)
    for (x, y, a) in ring_pts(32, base_cy, 27, 9, 0, 360, 1.0):
        front = y >= base_cy
        lit = -math.cos(math.radians(a - 225))
        put(D, x, y, 'Q' if lit > 0.4 else ('G' if front else 'Z'))
        put(D, x, y + 1, 'Z' if front else 'Y')
    for i in range(6):
        a = math.radians(i * 60 + 30)
        tx, ty = 32 + 27 * math.cos(a), base_cy + 9 * math.sin(a)
        tm = rectm(int(tx - 2), int(ty - 3), int(tx + 2), int(ty + 1))
        body(D, tm, 'G', 'Q', 'Z', 'Y')
    # the dome: translucent hex-panelled half sphere
    cx, rx, ry = 32, 23, 34
    domem = mk(lambda d: d.pieslice((cx - rx, base_cy - ry, cx + rx, base_cy + ry), 180, 360, fill=255))
    for y in range(S):
        for x in range(S):
            if domem[y, x]:
                a_ = hexcell(x, y, 7)
                edge = a_ != hexcell(x + 1, y, 7) or a_ != hexcell(x, y + 1, 7)
                if edge:
                    E.putpixel((x, y), C['C'] if x + y < 62 else 'B' and C['B'])
                elif BAYER[y % 4, x % 4] < 3:
                    E.putpixel((x, y), C['B'])
    for (x, y, a) in ring_pts(cx, base_cy, rx, ry, 180, 360, 1.0):   # bright dome rim, upper-left lit
        lit = -math.cos(math.radians(a - 225))
        put(E, x, y, 'W' if lit > 0.6 else ('L' if lit > 0 else 'C'))
        put(E, x, y + 1, 'C' if lit > 0.2 else 'B')
    star(E, 20, 22, 3, 'L', 'W')
    # the Crown-Gear emblem inside
    gem = ell(32, 44, 8, 8)
    body(D, ell(32, 43, 9, 9), 'G', 'Q', 'Z', 'Y')
    for i in range(10):
        a = math.radians(i * 36)
        put(D, 32 + 11 * math.cos(a), 43 + 11 * math.sin(a), 'Q' if math.cos(a) < 0 else 'G')
    fill(D, ell(32, 43, 5, 5), 'N')
    crown(D, E, 32, 44, 5, 5, gem=True)
    # healing crosses rising from the dome
    for (x, y, big) in ((20, 14, 0), (44, 12, 1), (32, 5, 1), (52, 24, 0)):
        for i in range(-2 - big, 3 + big):
            put(E, x + i, y, 'Q' if abs(i) < 2 else 'G')
            put(E, x, y + i, 'Q' if abs(i) < 2 else 'G')
        put(E, x, y, 'W')
    return finish(D, E, (1.2, 2.2, 3.2))


# ------------------------------------------------------------------ I5 Skill 1 - Hex Barrier
def icon_barrier():
    D, E = new(S, S), new(S, S)
    cx, cy, rx, ry, h = 32, 44, 28, 15, 15
    verts = [(cx + rx * math.cos(math.radians(a)), cy + ry * math.sin(math.radians(a))) for a in range(0, 360, 60)]
    # floor
    floor = poly(verts)
    body(D, floor, 'R', 'B', 'N', 'N')
    for y in range(S):
        for x in range(S):
            if floor[y, x] and BAYER[y % 4, x % 4] < 5:
                D.putpixel((x, y), C['N'])
    # back walls (drawn first, lighter), front walls last
    order = [3, 4, 5, 0, 1, 2]      # vertex index of edge start; verts[0] is the right tip
    def wall(i, front):
        a, b = verts[i], verts[(i + 1) % 6]
        m = poly([a, b, (b[0], b[1] - h), (a[0], a[1] - h)])
        for y in range(S):
            for x in range(S):
                if m[y, x]:
                    inb = (x + y) % 2 == 0
                    dens = 4 if front else 9
                    if BAYER[y % 4, x % 4] < dens:
                        E.putpixel((x, y), C['C' if front else 'B'])
        for (p0, p1) in ((a, b), ((a[0], a[1] - h), (b[0], b[1] - h))):     # gold rails
            ln(D, p0[0], p0[1], p1[0], p1[1], 'G' if front else 'Z')
            ln(D, p0[0], p0[1] + 1, p1[0], p1[1] + 1, 'Q' if front else 'G') if p0[1] < cy else None
    for i in (3, 4, 5):        # the three back edges (y < cy)
        wall(i, False)
    # emblem on the floor: crown inside a small hex
    for i in (0, 1, 2):
        wall(i, True)
    fill(E, hexm(32, 45, 14, 6.5, True), 'B')
    fill(E, hexm(32, 45, 11, 5, True), 'C')
    fill(E, hexm(32, 45, 6, 3, True), 'L')
    for i, (x, y) in enumerate(verts):               # gold corner posts
        ln(D, x, y, x, y - h, 'G' if i in (0, 1, 2, 3) else 'Z')
        put(D, x - 1, y - h, 'Q'); put(D, x + 1, y - h, 'Q'); put(D, x, y - h - 1, 'Q')
        put(E, x, y - h - 2, 'W')
    crown(D, E, 32, 46, 9, 9, gem=True)
    for (x, y) in ((8, 14), (55, 18), (32, 6)):
        star(E, x, y, 2, 'Q', 'W')
    return finish(D, E, (1.2, 2.2, 3.2))


# ------------------------------------------------------------------ I6 Skill 2 - Magnetic Pylon
def icon_pylon():
    D, E, Dback = new(S, S), new(S, S), new(S, S)
    # base plate
    plate = poly([(12, 56), (22, 51), (42, 51), (52, 56), (42, 61), (22, 61)])
    body(D, plate, 'S', 'P', 'S', 'R')
    # back halves of the magnetic rings (behind the spire)
    rings = ((30, 15, 5), (42, 11, 4))
    for (cy, rx, ry) in rings:
        for (x, y, a) in ring_pts(32, cy, rx + 6, ry + 2, 180, 360, 1.0):
            put(D, x, y, 'B')
            put(D, x, y + 1, 'R')
    # spire: tapered hexagonal column
    spire = poly([(27, 18), (37, 18), (41, 50), (23, 50)])
    body(D, spire, 'G', 'Q', 'Z', 'Y')
    inner = poly([(30, 22), (34, 22), (35, 49), (29, 49)])
    fill(D, inner, 'N')
    for y in range(24, 49, 4):                       # circuit-rune ticks on the light slot
        put(E, 32, y, 'C'); put(E, 32, y + 1, 'L')
    for y in (21, 49):
        pass
    # crown head with the cyan gem
    crown(D, E, 32, 16, 8, 8, gem=False)
    fill(D, hexm(32, 12, 6, 6, False), 'N')
    fill(E, hexm(32, 12, 5, 5, False), 'C')
    fill(E, hexm(32, 12, 3, 3, False), 'L')
    put(E, 32, 12, 'W')
    star(E, 32, 12, 6, 'L', 'W')
    # front halves of the rings
    for (cy, rx, ry) in rings:
        for (x, y, a) in ring_pts(32, cy, rx + 6, ry + 2, 0, 180, 1.0):
            lit = -math.cos(math.radians(a - 225))
            put(E, x, y, 'Q' if lit > 0 else 'G')
            put(E, x, y + 1, 'G' if lit > 0 else 'Z')
            put(E, x, y - 1, 'C') if int(a) % 40 < 12 else None
    # three thin cyan tethers fanning out
    for (tx, ty) in ((3, 36), (60, 36), (58, 6)):
        ln(E, 32, 12, tx, ty, 'C')
        ln(E, 32, 13, tx, ty + 1, 'B')
        star(E, tx, ty, 2, 'L', 'W')
    ln(E, 32, 12, 8, 2, 'C')
    star(E, 8, 2, 2, 'L', 'W')
    out = finish(D, E, (1.2, 2.2, 3.4))
    return out


# ------------------------------------------------------------------ I7 Ultimate - Overdrive Overlord
def icon_ultimate():
    D, E = new(S, S), new(S, S)
    cx, cy = 34, 27
    # light-cape ribbons streaming behind
    for r, (y0, k) in enumerate(((36, 'C'), (42, 'L'), (48, 'C'))):
        for i in range(0, 34):
            x = 22 - i * 0.65
            y = y0 + i * 0.45 + 3.2 * math.sin(i * 0.3 + r)
            w = 3.0 * (1 - i / 38.0) + 0.6
            for dy in range(-int(w), int(w) + 1):
                put(E, x, y + dy, 'W' if abs(dy) < 1 else k) if (i < 20 or (i + dy) % 2 == 0) else None
    for r, (y0, k) in enumerate(((36, 'C'), (42, 'L'))):
        for i in range(0, 26):
            x = 46 + i * 0.65
            y = y0 + i * 0.42 + 3.0 * math.sin(i * 0.3 + r * 1.7)
            w = 2.4 * (1 - i / 30.0) + 0.5
            for dy in range(-int(w), int(w) + 1):
                put(E, x, y + dy, 'W' if abs(dy) < 1 else k) if (i < 16 or (i + dy) % 2 == 0) else None
    # giant Crown-Gear halo behind the head: gold ring with gear-tooth points
    for a in range(0, 360, 30):
        t = math.radians(a)
        pts_ = poly([(cx + 19 * math.cos(t - 0.14), cy - 3 + 19 * math.sin(t - 0.14)),
                     (cx + 25 * math.cos(t - 0.07), cy - 3 + 25 * math.sin(t - 0.07)),
                     (cx + 25 * math.cos(t + 0.07), cy - 3 + 25 * math.sin(t + 0.07)),
                     (cx + 19 * math.cos(t + 0.14), cy - 3 + 19 * math.sin(t + 0.14))])
        body(D, pts_, 'G', 'Q', 'Z', 'Y')
    for (x, y, a) in ring_pts(cx, cy - 3, 20, 20, 0, 360, 1.0):
        lit = -math.cos(math.radians(a - 225))
        put(D, x, y, 'Q' if lit > 0.4 else ('G' if lit > -0.4 else 'Z'))
        put(D, x + 1 if lit < 0 else x - 1, y, 'G' if lit > 0 else 'Z')
    # shoulders / pauldrons
    for sx in (-1, 1):
        pm = poly([(cx + sx * 9, 48), (cx + sx * 25, 46), (cx + sx * 27, 54), (cx + sx * 22, 62), (cx + sx * 9, 62)])
        body(D, pm, 'P', 'W', 'S', 'S')
        ln(D, cx + sx * 12, 49, cx + sx * 24, 49, 'G')
    chest = poly([(cx - 10, 46), (cx + 10, 46), (cx + 11, 62), (cx - 11, 62)])
    body(D, chest, 'S', 'P', 'S', 'R')
    for (x0, y0, x1, y1) in ((cx, 47, cx, 62), (cx - 7, 52, cx + 7, 52), (cx - 10, 49, cx - 4, 55), (cx + 10, 49, cx + 4, 55)):
        ln(E, x0, y0, x1, y1, 'C')
        ln(E, x0 + 1, y0, x1 + 1, y1, 'W') if x0 == x1 else None
    # helmet in three-quarter view (turned to the right)
    neck = poly([(cx - 6, 40), (cx + 6, 40), (cx + 8, 47), (cx - 8, 47)])
    body(D, neck, 'S', 'P', 'S', 'R')
    helm = poly([(cx - 10, 24), (cx - 8, 14), (cx - 1, 9), (cx + 7, 10), (cx + 12, 16), (cx + 14, 24), (cx + 13, 33),
                 (cx + 8, 41), (cx, 44), (cx - 6, 40), (cx - 10, 32)])
    body(D, helm, 'P', 'W', 'S', 'S')
    # left (far) side in shade: dithered
    for y in range(S):
        for x in range(S):
            if helm[y, x] and x < cx - 3 and y > 14 and BAYER[y % 4, x % 4] < 7 and D.getpixel((x, y)) == C['P']:
                D.putpixel((x, y), C['S'])
    crest = poly([(cx - 4, 10), (cx - 1, 1), (cx + 4, 0), (cx + 8, 4), (cx + 6, 11), (cx + 1, 9)])
    body(D, crest, 'G', 'Q', 'Z', 'Y')
    ln(D, cx + 3, 3, cx + 2, 9, 'Z')
    ln(D, cx - 9, 19, cx + 13, 17, 'G'); ln(D, cx - 9, 20, cx + 13, 18, 'Z')       # brow band
    visor = poly([(cx - 3, 24), (cx + 13, 22), (cx + 13, 29), (cx - 1, 31)])
    fill(D, visor, 'N')
    for x in range(cx - 1, cx + 13):
        yy = 26.5 - (x - cx) * 0.16
        put(E, x, yy, 'W'); put(E, x, yy + 1, 'L'); put(E, x, yy - 1, 'C')
    ln(D, cx + 5, 31, cx + 5, 40, 'S')                    # faceplate seam
    for yy in (34, 36, 38):                               # breather vents
        ln(D, cx + 7, yy, cx + 11, yy - 1, 'R')
    ln(D, cx - 8, 33, cx + 1, 41, 'S')                    # cheek plate edge
    body(D, ell(cx - 4, 27, 3, 3), 'G', 'Q', 'Z', 'Y')    # ear gear disc
    fill(D, ell(cx - 4, 27, 1, 1), 'N')
    for dx in (-1, 1):
        star(E, cx + dx * 20, 12, 3, 'Q', 'W')
    # cyan gem on the halo top + steam puffs
    fill(E, hexm(cx, cy - 25, 3, 3, False), 'L')
    put(E, cx, cy - 25, 'W')
    for (px0, py0, rr) in ((6, 46, 4), (4, 40, 3), (58, 44, 4), (60, 38, 3)):
        for y in range(int(py0 - rr), int(py0 + rr) + 1):
            for x in range(int(px0 - rr), int(px0 + rr) + 1):
                d = math.hypot(x - px0, y - py0) / rr
                if d <= 1 and (1.2 - d) * 16 * 0.8 > BAYER[y % 4, x % 4]:
                    put(D, x, y, 'Q' if d < 0.5 else 'P')
    star(E, cx + 8, 26, 5, 'L', 'W')
    return finish(D, E, (1.6, 2.8, 4.0))


# ------------------------------------------------------------------ I8 Buff - Hex DR
def icon_hexdr(size=64):
    k = size / 64.0
    D, E = new(size, size), new(size, size)
    cx, cy = size // 2, int(32 * k) + (1 if size == 32 else 0)
    # heater shield
    if size == 64:
        shield = poly([(18, 14), (46, 14), (48, 28), (43, 44), (32, 55), (21, 44), (16, 28)])
        rim = poly([(18, 14), (46, 14), (48, 28), (43, 44), (32, 55), (21, 44), (16, 28)])
        body(D, rim, 'G', 'Q', 'Z', 'Y')
        face = poly([(21, 17), (43, 17), (45, 28), (40, 42), (32, 51), (24, 42), (19, 28)])
        body(D, face, 'P', 'W', 'S', 'S')
        fill(E, hexm(32, 30, 8, 7, True), 'B')
        fill(E, hexm(32, 30, 6, 5, True), 'C')
        fill(E, hexm(32, 30, 3, 3, True), 'L')
        put(E, 32, 30, 'W')
    else:
        shield = poly([(9, 7), (23, 7), (24, 14), (21, 22), (16, 27), (11, 22), (8, 14)])
        body(D, shield, 'G', 'Q', 'Z', 'Y')
        face = poly([(11, 9), (21, 9), (22, 14), (19, 21), (16, 24), (13, 21), (10, 14)])
        body(D, face, 'P', 'W', 'S', 'S')
        fill(E, hexm(16, 15, 3, 3, True), 'C')
        put(E, 16, 15, 'W')
    # three cyan hex plates orbiting the shield
    orb = ((12, 40), (52, 44), (32, 4)) if size == 64 else ((4, 21), (27, 24), (16, 1))
    r_ = 6 if size == 64 else 3
    for (x, y) in orb:
        fill(D, hexm(x, y, r_ + 1, r_, True), 'N')
        fill(E, hexm(x, y, r_, r_ - 1, True), 'C')
        fill(E, hexm(x, y, r_ - 2, r_ - 2, True), 'L')
        put(E, x, y, 'W')
    # the "-30%" implied: a downward gold chevron
    if size == 64:
        for j, kk in enumerate(('Q', 'G')):
            oy = 43 + j * 7
            for xx in range(-9, 10):
                y_ = oy + (9 - abs(xx)) * 0.7
                put(E, 32 + xx, y_, kk)
                put(E, 32 + xx, y_ + 1, kk)
                put(E, 32 + xx, y_ + 2, 'Z' if kk == 'Q' else 'Y')
    else:
        for j, kk in enumerate(('Q', 'G')):
            oy = 22 + j * 3
            for xx in range(-4, 5):
                put(E, 16 + xx, oy + (4 - abs(xx)) * 0.7 + 1, kk)
    return finish(D, E, (1.2, 2.2, 3.2) if size == 64 else (1.0, 1.6, 2.2), size=size)


# ------------------------------------------------------------------ I9 Buff - Overdrive / Cheat Death ready
def icon_reboot():
    D, E = new(S, S), new(S, S)
    # circular clockwork arrow wrapping around (rewind: counter-clockwise), gap at the upper right
    cx, cy, R = 32, 33, 26
    a_start, a_end = -40, -330    # counter-clockwise on screen: angles decrease
    a = a_start
    while a > a_end:
        t = math.radians(a)
        x, y = cx + R * math.cos(t), cy + R * math.sin(t)
        lit = -math.cos(t - math.radians(225))
        put(D, x, y, 'Q' if lit > 0.35 else ('G' if lit > -0.4 else 'Z'))
        put(D, x + 1 if math.cos(t) < 0 else x - 1, y, 'G' if lit > 0 else 'Y') if False else None
        r2 = R - 1
        put(D, cx + r2 * math.cos(t), cy + r2 * math.sin(t), 'G' if lit > -0.2 else 'Y')
        r3 = R + 1
        put(D, cx + r3 * math.cos(t), cy + r3 * math.sin(t), 'Q' if lit > 0.5 else 'Z')
        a -= 0.8
    for i in range(12):                              # gear teeth / clock ticks on the ring
        t = math.radians(-40 - 330 * 0 - i * 27 - 10)
        for r_ in (R + 2, R + 3):
            put(D, cx + r_ * math.cos(t), cy + r_ * math.sin(t), 'G' if i % 3 else 'Q')
    # arrow head at the end of the arc (pointing counter-clockwise)
    t = math.radians(a_end)
    tx, ty = cx + R * math.cos(t), cy + R * math.sin(t)
    dxn, dyn = math.sin(t) * 1.0, -math.cos(t) * 1.0       # tangent in the decreasing-angle direction
    dxn, dyn = -math.sin(t) * -1, math.cos(t) * -1
    head = poly([(tx + dxn * 9, ty + dyn * 9), (tx - dyn * 7, ty + dxn * 7), (tx + dyn * 7, ty - dxn * 7)])
    body(D, head, 'G', 'Q', 'Z', 'Y')
    # cracked gold crown, still alive
    base = poly([(14, 44), (50, 44), (47, 53), (17, 53)])
    pts = poly([(14, 44), (14, 24), (23, 34), (32, 17), (41, 34), (50, 24), (50, 44)])
    m = base | pts
    body(D, m, 'G', 'Q', 'Z', 'Y')
    for ox in (14, 32, 50):                              # gear-tooth points: little round caps
        fill(D, ell(ox, 22 if ox != 32 else 15, 3, 3), 'Q')
        put(D, ox + 1, (22 if ox != 32 else 15) + 1, 'G')
    ln(D, 17, 47, 47, 47, 'Z')                            # band seam
    # the crack, jagged through the crown
    for (x0, y0, x1, y1) in ((26, 26, 29, 34), (29, 34, 25, 41), (25, 41, 30, 48), (30, 48, 27, 53)):
        ln(D, x0, y0, x1, y1, 'N')
        ln(D, x0 + 1, y0, x1 + 1, y1, 'Y')
    # the cyan heart-gem still glowing inside
    heart = ["..CCC...CCC..", ".CLLLC.CLLLC.", "CLWWLLCLLLLLC", "CLWWLLLLLLLLC", "CLLLLLLLLLLLC", ".CLLLLLLLLLC.",
             "..CLLLLLLLC..", "...CLLLLLC...", "....CLLLC....", ".....CLC.....", "......C......"]
    for dy, row in enumerate(heart):
        for dx, ch in enumerate(row):
            if ch != '.':
                for ox in (-1, 0, 1):
                    for oy in (-1, 0, 1):
                        put(D, 32 - 6 + dx + ox, 29 + dy + oy, 'N')
    for dy, row in enumerate(heart):
        for dx, ch in enumerate(row):
            if ch != '.':
                put(E, 32 - 6 + dx, 29 + dy, ch)
    star(E, 29, 33, 5, 'L', 'W')
    for (x, y) in ((8, 8), (56, 56), (6, 56)):
        star(E, x, y, 2, 'Q', 'W')
    return finish(D, E, (1.2, 2.2, 3.4))


# ------------------------------------------------------------------ I10 Final Passive - Field Drone Armada
def _drone(D, E, cx, cy, s):
    r = 11 * s
    # gold fins
    for sx in (-1, 1):
        fin = poly([(cx + sx * r * 0.8, cy - 1 * s), (cx + sx * (r + 5 * s), cy - 5 * s), (cx + sx * (r + 4 * s), cy + 3 * s), (cx + sx * r * 0.8, cy + 3 * s)])
        body(D, fin, 'G', 'Q', 'Z', 'Y')
    hx = hexm(cx, cy, r, r * 0.95, False)
    body(D, hx, 'P', 'W', 'S', 'S')
    rim = hx & ~hexm(cx, cy, r - 2, r * 0.95 - 2, False)
    # royal gold rim on the upper-left edges only
    ys, xs = np.nonzero(rim)
    for y, x in zip(ys, xs):
        if (x - cx) + (y - cy) < 0:
            D.putpixel((int(x), int(y)), C['G'])
    # face plate + cyan eyes
    fill(D, rectm(int(cx - 6 * s), int(cy - 3 * s), int(cx + 6 * s), int(cy + 2 * s)), 'N')
    for dx in (-3 * s, 3 * s):
        put(E, cx + dx, cy - 1, 'W'); put(E, cx + dx, cy, 'C'); put(E, cx + dx + 1, cy - 1, 'L'); put(E, cx + dx - 1, cy - 1, 'L')
    put(D, cx, cy - 5 * s, 'Q')
    ln(E, cx, cy + 5 * s, cx, cy + 7 * s, 'C')            # thruster glow


def icon_drones():
    D, E = new(S, S), new(S, S)
    # soft healing aura beneath (iso ellipse, dithered rings of light)
    for y in range(S):
        for x in range(S):
            d = math.hypot((x - 32) / 28.0, (y - 53) / 9.0)
            if d < 1:
                if d > 0.82 and (x + y) % 2 == 0:
                    E.putpixel((x, y), C['C'])
                elif d > 0.82:
                    E.putpixel((x, y), C['B'])
                elif (1 - d) * 16 * 0.5 > BAYER[y % 4, x % 4] and d < 0.7:
                    E.putpixel((x, y), C['B'] if d > 0.4 else C['C'])
    for (x, y) in ((22, 52), (42, 54), (32, 50)):
        for i in range(-1, 2):
            put(E, x + i, y, 'Q'); put(E, x, y + i, 'Q')
        put(E, x, y, 'W')
    # V formation
    _drone(D, E, 14, 22, 0.8)
    _drone(D, E, 50, 22, 0.8)
    _drone(D, E, 32, 38, 1.1)
    for (x, y) in ((32, 12), (6, 40), (58, 42)):
        star(E, x, y, 2, 'Q', 'W')
    return finish(D, E, (1.2, 2.2, 3.2))


ICONS = [('i1-slam', icon_slam), ('i2-beam', icon_beam), ('i3-aegis', icon_aegis), ('i4-shield-systems', icon_dome),
         ('i5-hex-barrier', icon_barrier), ('i6-pylon', icon_pylon), ('i7-overdrive', icon_ultimate),
         ('i8-hex-dr', icon_hexdr), ('i9-royal-reboot', icon_reboot), ('i10-drone-armada', icon_drones)]
