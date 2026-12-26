"""IW-A1..A4: Ironworks primary attack - Impact Slam (ground splash), single-target hit spark and the
Stage 2 (stun) / Stage 3 (crush + slow) splash variants.  Palette-locked, 2:1 isometric ground shapes."""
import math, random
from iw_common import *

SQ = 0.5   # iso squash: world y -> screen y
LIGHT = (-0.7, -0.7)


def heat_key(h):
    if h > 0.92: return 'W'
    if h > 0.78: return 'L'
    if h > 0.55: return 'C'
    if h > 0.36: return 'B'
    if h > 0.18: return 'R'
    return 'N'


def smooth(t):
    t = max(0.0, min(1.0, t))
    return t * t * (3 - 2 * t)


# =============================================================== Crown-Gear sigil (ground stamp)
def sigil_px(u, v, dx, dy):
    """Crown seen from above = a ring band with pointed crown tips = a gear. u,v: design plane; dx,dy: screen-space dir for light."""
    r = math.hypot(u, v)
    if r > 16.6:
        return None
    hexd = max(abs(v), abs(u) * 0.866 + abs(v) * 0.5)
    if hexd <= 2.9:                                   # hexagonal cyan gem
        return 'W' if hexd < 1.0 else ('L' if hexd < 2.0 else 'C')
    phi = math.atan2(v, u)
    f = (phi / (2 * math.pi) * 6) % 1.0
    tri = 1 - abs(f - 0.5) * 2                        # 0 in the valley, 1 on the crown tip
    tooth = max(0.0, (tri - 0.12) / 0.88)
    rout = 9.6 + 5.4 * tooth ** 0.9
    rr = math.hypot(dx, dy) or 1
    s = (dx / rr) * LIGHT[0] + (dy / rr) * LIGHT[1]   # >0 faces the light
    if r <= 6.5:                                      # engraved navy floor inside the crown
        if 4.4 <= r <= 5.4:                           # circuit-rune ring, broken into six traces
            ff = (phi / (2 * math.pi) * 6) % 1.0
            return 'C' if ff < 0.7 else 'N'
        return 'N'
    if r <= rout:
        if rout - r < 1.35:                           # outer rim catches the light
            return 'Q' if s > 0.3 else ('G' if s > -0.45 else 'Z')
        if r < 7.7:                                   # inner groove, lit from the opposite side
            return 'Q' if s < -0.25 else 'Z'
        if abs(f - 0.5) < 0.07 and r > 9.2:           # centre ridge of each crown tip
            return 'Q'
        if tri < 0.1 and r > 8.6:
            return 'Z'
        return 'G'
    if 15.1 <= r <= 16.4:                             # ring of rune dots
        if abs(((phi / (2 * math.pi) * 16) % 1.0) - 0.5) < 0.2:
            return 'G'
    return None


def sigil_layer(W, H, cx, cy, s, rot=0.0):
    im = new(W, H)
    ca, sa = math.cos(rot), math.sin(rot)
    for y in range(H):
        for x in range(W):
            dx = (x - cx) / s
            dy = (y - cy) / (s * SQ)
            u = ca * dx + sa * dy
            v = -sa * dx + ca * dy
            k = sigil_px(u, v, dx, dy)
            if k:
                px(im, x, y, k)
    return outline(im)


# =============================================================== splash scene
class Slam:
    def __init__(self, W, H, cy, Rw, stage=1, seed=7):
        self.W, self.H, self.cx, self.cy, self.Rw, self.stage = W, H, W // 2, cy, Rw, stage
        self.rnd = random.Random(seed)
        self.cracks = self._build_cracks()
        self.tiles = self._build_tiles()
        self.puffs = self._build_puffs()
        self.motes = self._build_motes()
        if stage == 3:
            self.frost = self._build_frost()
        # timelines (index = frame, 8 frames)
        self.front = [0.16, 0.30, 0.55, 0.78, 1.0, 1.0, 1.0, 1.0]
        self.cool = [0.0, 0.0, 0.0, 0.05, 0.15, 0.35, 0.62, 0.9]
        self.crack_keep = [1, 1, 1, 1, 1, 1, 0.8, 0.4]
        self.ring_f = [0, 0.22, 0.55, 0.80, 1.0, 0, 0, 0]
        self.ring_keep = [1, 1, 1, 1, 0.55, 0, 0, 0]
        if stage == 2:   # stun: the seal lingers 2 frames longer and spins a quarter turn
            self.sig_dim = [0, 0, 0, 0, 1, 2, None, None]
        else:
            self.sig_dim = [0, 0, 1, 2, None, None, None, None]

    # ---- procedural content ------------------------------------------------
    def _walk(self, start, ang, length, step, wob):
        rnd = self.rnd
        pts = [start]
        x, y = start
        d = 0.0
        while d < length:
            ang += rnd.uniform(-wob, wob)
            st = step * rnd.uniform(0.8, 1.25)
            x += math.cos(ang) * st
            y += math.sin(ang) * st
            d += st
            pts.append((x, y))
        return pts

    def _build_cracks(self):
        rnd, Rw = self.rnd, self.Rw
        n = 11 if self.stage == 3 else 9
        out = []
        for i in range(n):
            a = 2 * math.pi * (i + rnd.uniform(-0.25, 0.25)) / n
            r0 = 7
            start = (math.cos(a) * r0, math.sin(a) * r0)
            pts = self._walk(start, a, Rw * rnd.uniform(0.8, 1.0), 4.5, 0.3)
            out.append((pts, True))
            for k in range(2, len(pts) - 3):
                px_, py_ = pts[k]
                if math.hypot(px_, py_) > 16 and rnd.random() < 0.26:
                    ax, ay = pts[k + 1][0] - px_, pts[k + 1][1] - py_
                    a2 = math.atan2(ay, ax) + rnd.choice((-1, 1)) * rnd.uniform(0.5, 0.95)
                    out.append((self._walk(pts[k], a2, Rw * rnd.uniform(0.13, 0.28), 3.6, 0.35), False))
        return out

    def _build_tiles(self):
        rnd, Rw = self.rnd, self.Rw
        n = 9 if self.stage == 3 else 7
        tiles = []
        for i in range(n):
            a = 2 * math.pi * (i + rnd.uniform(-0.2, 0.2)) / n
            r0 = Rw * rnd.uniform(0.3, 0.72)
            tiles.append(dict(a=a, r0=r0, s=1.6 + 1.9 * (r0 / Rw), dur=4.2,
                              hmax=rnd.uniform(10, 14) * (1.15 if self.stage == 3 else 1.0),
                              rt=rnd.choice((4, 4.5, 5, 5.5)), ph=rnd.uniform(0, 6.28),
                              om=rnd.choice((-1, 1)) * rnd.uniform(1.3, 2.0)))
        return tiles

    def _build_puffs(self):
        rnd, Rw = self.rnd, self.Rw
        out = []
        for a in (0.55, 2.35, 4.0, 5.4)[: (4 if self.stage == 3 else 3)]:
            out.append(dict(a=a + rnd.uniform(-.15, .15), r0=Rw * rnd.uniform(0.5, 0.78), rad=rnd.uniform(2.4, 3.2),
                            subs=[(rnd.uniform(-2, 2), rnd.uniform(-1.2, 1.2), rnd.uniform(0.6, 0.85)) for _ in range(2)]))
        return out

    def _build_motes(self):
        rnd, Rw = self.rnd, self.Rw
        out = []
        for i in range(16 if self.stage == 3 else 13):
            a = rnd.uniform(0, 6.28)
            r = Rw * rnd.uniform(0.1, 0.85)
            out.append(dict(x=math.cos(a) * r, y=math.sin(a) * r * SQ, t0=rnd.uniform(2.2, 5.0),
                            vy=rnd.uniform(2.2, 3.8), vx=rnd.uniform(-0.7, 0.7), life=rnd.uniform(3.2, 4.4), big=rnd.random() < 0.35))
        return out

    def _build_frost(self):
        """faint circuit-rune lattice the slow zone leaves on the floor: arc traces + radial links + nodes (world coords)."""
        rnd = self.rnd
        pts = {}   # (wx, wy) world pixel -> key
        radii = [24, 33, 43, 53, 63, 73, 83]
        ang_state = {}
        for ri, r in enumerate(radii):
            a = rnd.uniform(0, 6.28)
            spans = []
            while a < 6.28 * (1 + ri * 0 ) + 6.28 and len(spans) < 14:
                span = rnd.uniform(0.35, 0.9)
                spans.append((a, a + span))
                a += span + rnd.uniform(0.25, 0.6)
                if a > 6.28 * 2: break
            ang_state[ri] = spans
            for (a0, a1) in spans:
                steps = max(3, int((a1 - a0) * r))
                for s in range(steps + 1):
                    aa = a0 + (a1 - a0) * s / steps
                    pts[(round(math.cos(aa) * r), round(math.sin(aa) * r))] = 'R'
                # end nodes
                for aa in (a0, a1):
                    pts[(round(math.cos(aa) * r), round(math.sin(aa) * r))] = 'B'
        for ri in range(len(radii) - 1):
            for _ in range(5):
                aa = rnd.uniform(0, 6.28)
                r0, r1 = radii[ri], radii[ri + 1]
                n = r1 - r0
                for s in range(n + 1):
                    r = r0 + s
                    pts[(round(math.cos(aa) * r), round(math.sin(aa) * r))] = 'R'
                pts[(round(math.cos(aa) * r1), round(math.sin(aa) * r1))] = 'B'
                pts[(round(math.cos(aa) * r0), round(math.sin(aa) * r0))] = 'B'
        return pts

    # ---- helpers -----------------------------------------------------------
    def scr(self, wx, wy):
        return self.cx + wx, self.cy + wy * SQ

    def wr(self, x, y):
        """world radius of a screen pixel."""
        return math.hypot(x - self.cx, (y - self.cy) / SQ)

    def ground_y(self, ang, r):
        return self.cy + math.sin(ang) * r * SQ

    # ---- emissive layers ---------------------------------------------------
    def draw_flash(self, E, i):
        cx, cy = self.cx, self.cy
        s = 1.25 if self.stage == 3 else 1.0
        if i == 0:
            ellipse_fill(E, cx, cy, 11 * s, 5.5 * s, 'C')
            ellipse_fill(E, cx, cy, 8 * s, 4 * s, 'L')
            ellipse_fill(E, cx, cy, 5 * s, 2.5 * s, 'W')
            ray(E, cx, cy, 1, 0, int(50 * s), 3, tip='G', body='Q', core='W', flank='C')
            ray(E, cx, cy, -1, 0, int(50 * s), 3, tip='G', body='Q', core='W', flank='C')
            ray(E, cx, cy, 0, -1, int(28 * s), 3, tip='G', body='Q', core='W', flank='G')
            for dx, dy in ((1, -1), (-1, -1)):
                ray(E, cx, cy, dx, dy, int(13 * s), 2, tip='C', body='L', core='W', flank='C')
        elif i == 1:
            ellipse_fill(E, cx, cy, 6 * s, 3 * s, 'C')
            ellipse_fill(E, cx, cy, 3.5 * s, 1.8 * s, 'L')
            px(E, cx, cy, 'W')
            ray(E, cx + int(24 * s), cy, 1, 0, int(24 * s), 2, tip='G', body='Q', core='W', flank='C')
            ray(E, cx - int(24 * s), cy, -1, 0, int(24 * s), 2, tip='G', body='Q', core='W', flank='C')
            ray(E, cx, cy - int(12 * s), 0, -1, int(12 * s), 2, tip='G', body='Q', core='W', flank='G')
            sparkle(E, cx, cy - int(4 * s), 4, 'L', 'W')
        elif i == 2:
            ray(E, cx, cy, 1, 0, 16, 1, tip='C', body='L', core='W')
            ray(E, cx, cy, -1, 0, 16, 1, tip='C', body='L', core='W')

    def draw_column(self, E, i):
        """Stage 3: the crushing column of gold light slamming down onto the target."""
        if i > 3:
            return
        cx, cy = self.cx, self.cy
        w = [9, 7, 5, 3][i]
        top = [0, 2, 12, 24][i]
        for y in range(top, int(cy)):
            t = (y - top) / max(1, cy - top)
            for dx in range(-w, w + 1):
                a = abs(dx)
                if a >= w:
                    k = 'Z'
                elif a >= w - 1:
                    k = 'G'
                elif a >= w * 0.45:
                    k = 'Q'
                else:
                    k = 'W' if (y + i) % 5 else 'Q'
                px(E, cx + dx, y, k)
            # crushing chevrons sliding down the beam
            if (y - i * 7) % 9 == 0 and w > 3:
                for dx in range(-w + 2, w - 1):
                    px(E, cx + dx, y + abs(dx) // 2 + 1, 'G')
        # impact disc under the beam
        ellipse_fill(E, cx, cy, w + 7, (w + 7) * SQ, 'G')
        ellipse_fill(E, cx, cy, w + 3, (w + 3) * SQ, 'Q')
        ellipse_fill(E, cx, cy, max(2, w - 1), max(1, (w - 1) * SQ), 'W')

    def draw_cracks(self, E, i, seal=None):
        Rw = self.Rw
        front, cool, keep = self.front[i] * Rw, self.cool[i], self.crack_keep[i]
        cx, cy = self.cx, self.cy
        core, edge = {}, set()
        for pts, main in self.cracks:
            for p, q in zip(pts, pts[1:]):
                rp, rq = math.hypot(*p), math.hypot(*q)
                if rp > front:
                    break
                if rq > front:
                    t = (front - rp) / max(1e-6, rq - rp)
                    q = (p[0] + (q[0] - p[0]) * t, p[1] + (q[1] - p[1]) * t)
                a, b = self.scr(*p), self.scr(*q)
                for (x, y) in bres(a[0], a[1], b[0], b[1]):
                    r = self.wr(x, y)
                    age = max(0.0, (front - r) / Rw)
                    h = 0.74 - cool * 0.9 - 0.18 * age
                    if front - r < 0.05 * Rw and cool < 0.3:
                        h += 0.3
                    elif front - r < 0.12 * Rw and cool < 0.3:
                        h += 0.12
                    if r < 0.3 * Rw:
                        h += 0.1 * (1 - r / (0.3 * Rw))
                    h += (((x * 7 + y * 13 + i * 5) % 7) / 7 - 0.5) * 0.12
                    k = heat_key(h)
                    core[(x, y)] = k
                    if main and r < 0.34 * Rw:
                        core.setdefault((x, y + 1), k)
        for (x, y) in list(core):
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                if (x + dx, y + dy) not in core:
                    edge.add((x + dx, y + dy))
        layer = new(self.W, self.H)
        for (x, y) in edge:
            px(layer, x, y, 'N')
        for (x, y), k in core.items():
            px(layer, x, y, k)
        if seal is not None:                              # cracks radiate from under the stamped seal, not across it
            a = np.array(layer)
            a[seal] = (0, 0, 0, 0)
            layer = Image.fromarray(a, 'RGBA')
        E.alpha_composite(dither_keep(layer, keep))
        return core

    def draw_ring(self, E, i):
        f, keep = self.ring_f[i], self.ring_keep[i]
        if f <= 0:
            return
        r = self.Rw * f
        cx, cy = self.cx, self.cy
        layer = new(self.W, self.H)
        for rr, dots in ((r, keep), (r - 3.2, 0.55 * keep), (r - 5.4, 0.3 * keep)):
            if rr < 4:
                continue
            pts = ellipse_pts(self.W, self.H, cx, cy, rr, rr * SQ)
            pts.sort(key=lambda p: math.atan2((p[1] - cy) / SQ, p[0] - cx))
            n = len(pts)
            kept = int(round(n * dots))
            for j, (x, y) in enumerate(pts):
                if dots < 1 and (j * kept) % n >= kept:
                    continue
                a = math.atan2((y - cy) / SQ, x - cx)
                lit = math.cos(a - math.atan2(LIGHT[1], LIGHT[0]))
                if rr == r:
                    k = 'Q' if lit > 0.72 else ('G' if lit > -0.25 else 'Z')
                elif dots > 0.3:
                    k = 'G' if lit > 0 else 'Z'
                else:
                    k = 'Z' if lit > 0 else 'Y'
                px(layer, x, y, k)
        E.alpha_composite(layer)

    def draw_ripples(self, E, i):
        """Stage 3: royal-blue gravity ripples crawling slowly outward + the frost circuit they leave behind."""
        cx, cy = self.cx, self.cy
        r1 = 52 + 5.5 * i
        # frost lattice (revealed behind the lead ripple)
        if i >= 2:
            layer = new(self.W, self.H)
            for (wx, wy), k in self.frost.items():
                if math.hypot(wx, wy) <= r1 - 3:
                    x, y = self.scr(wx, wy)
                    px(layer, x, y, k)
            keep = 1.0 if i < 7 else 0.85
            E.alpha_composite(dither_keep(layer, keep))
        for n, rr in enumerate((r1, r1 - 12)):
            if i < 2 + n:
                continue
            dots = 1.0 if rr < 78 else 0.7
            pts = ellipse_pts(self.W, self.H, cx, cy, rr, rr * SQ)
            pts += ellipse_pts(self.W, self.H, cx, cy, rr - 1.2, (rr - 1.2) * SQ)
            pts = sorted(set(pts), key=lambda p: math.atan2((p[1] - cy) / SQ, p[0] - cx))
            m = len(pts)
            kept = int(round(m * dots))
            for j, (x, y) in enumerate(pts):
                if dots < 1 and (j * kept) % m >= kept:
                    continue
                a = math.atan2((y - cy) / SQ, x - cx)
                lit = math.cos(a - math.atan2(LIGHT[1], LIGHT[0]))
                inner = self.wr(x, y) < rr - 0.6
                if inner:
                    k = 'B' if lit > 0.1 else 'R'
                else:
                    k = 'R' if lit > -0.2 else 'N'
                if n == 1 and k == 'B':
                    k = 'R'
                px(E, x, y, k)

    def draw_sigil(self, E, i):
        lvl = self.sig_dim[i]
        if lvl is None:
            return None
        s = (1.45 if self.stage != 3 else 1.75)
        if i == 0:
            s *= 0.78                                    # pressed in: it lands slightly small then settles
        rot = 0.0
        if self.stage == 2:
            rot = (math.pi / 2) * smooth(i / 4.0)       # quarter turn while it lingers
        lay = sigil_layer(self.W, self.H, self.cx, self.cy, s, rot)
        sil = np.array(lay)[..., 3] > 0
        E.alpha_composite(dim(lay, lvl) if lvl else lay)
        return sil if lvl <= 1 else None

    def draw_holes(self, E, i, core):
        for t in self.tiles:
            if i + 0.3 < t['s'] or i > 6:
                continue
            hx, hy = self.scr(math.cos(t['a']) * t['r0'], math.sin(t['a']) * t['r0'])
            h = 1.0 - self.cool[i] - 0.1
            k = heat_key(h)
            hexpoly(E, hx, hy, t['rt'] * 0.95, t['rt'] * 0.5, 'N', k)

    # ---- solids ------------------------------------------------------------
    def draw_puffs(self, S, i):
        if i < 4:
            return
        T = i - 3.5
        dark = {'P': 'S', 'S': 'R', 'R': 'N'} if i == 7 else {}
        for p in self.puffs:
            wx = math.cos(p['a']) * (p['r0'] + 3 * T)
            wy = math.sin(p['a']) * (p['r0'] + 3 * T)
            x, y = self.scr(wx, wy)
            y -= 1.0 * T + 2
            rad = p['rad'] + 1.1 * T
            discs = [(0.0, 0.0, rad)] + [(sx * T * 0.7 + sx, sy - T * 0.4, rad * sc) for sx, sy, sc in p['subs']]
            for yy in range(int(y - rad * 1.6), int(y + rad * 1.6) + 2):
                for xx in range(int(x - rad * 2.2), int(x + rad * 2.2) + 2):
                    best = 9.0
                    for dx_, dy_, rr in discs:
                        d = math.hypot(xx - (x + dx_), (yy - (y + dy_)) * 1.25) / rr
                        best = min(best, d)
                    if best > 1.0:
                        continue
                    if best > 0.78 and (xx + yy) % 2:      # dithered cloud edge
                        continue
                    nx, ny = (xx - x) / rad, (yy - y) / rad
                    l = -(nx + ny) / 1.4
                    if l > 0.1:
                        k = 'S'
                    elif l > -0.4:
                        k = 'S' if (xx + yy) % 2 else 'R'
                    else:
                        k = 'R'
                    px(S, xx, yy, dark.get(k, k))

    def draw_tiles(self, S, i):
        order = []
        for t in self.tiles:
            u = (i - t['s']) / t['dur']
            if u < 0 or u > 1.0:
                continue
            order.append((math.sin(t['a']) * t['r0'], t, u))
        order.sort(key=lambda o: o[0])
        for _, t, u in order:
            r = t['r0'] + 0.16 * self.Rw * u
            gx, gy = self.scr(math.cos(t['a']) * r, math.sin(t['a']) * r)
            h = t['hmax'] * 4 * u * (1 - u)
            # ground shadow
            ellipse_fill(S, gx, gy + 1, t['rt'] * 0.8, t['rt'] * 0.35, 'N')
            phi = t['ph'] + t['om'] * (i - t['s'])
            land = smooth((u - 0.6) / 0.3)
            cs = math.cos(phi) * (1 - land) + land
            flat = max(abs(cs), 0.18) if land < 1 else 1.0                               # tumble: the slab flips edge-on and shows its underside
            rx = t['rt']
            ry = t['rt'] * 0.5 * flat
            cy_ = gy - h - 3
            lay = new(self.W, self.H)
            if flat > 0.3:
                hexpoly(lay, gx, cy_ + 2, rx, ry, 'S' if cs > 0 else 'R')      # slab side
            if cs > 0:
                hexpoly(lay, gx, cy_, rx, ry, 'P')                  # pearl top face
                if flat > 0.5:                                      # gilded inlay + cyan rune centre
                    hexpoly(lay, gx, cy_, rx * 0.6, ry * 0.6, 'G')
                    px(lay, gx, cy_, 'C')
                px(lay, gx - rx / 2, cy_ - ry, 'Q'); px(lay, gx - rx, cy_, 'Q')   # gold rim light
            else:
                hexpoly(lay, gx, cy_, rx, ry, 'R')                  # underside, still glowing from the floor circuitry
                hexpoly(lay, gx, cy_, rx * 0.6, ry * 0.6, 'C')
                px(lay, gx, cy_, 'L')
            lay = outline(lay)
            S.alpha_composite(dim(lay, 1) if u > 0.88 else lay)

    def draw_motes(self, A, i):
        for j, m in enumerate(self.motes):
            a = i - m['t0']
            if a < 0 or a > m['life']:
                continue
            x, y = self.scr(m['x'] + m['vx'] * a, 0)
            y = self.cy + m['y'] - m['vy'] * a * 1.3
            fade = a / m['life']
            if fade > 0.8 and (i + j) % 2:
                continue
            tw = (i + j) % 3 == 0
            if m['big'] or tw:
                px(A, x, y, 'Q')
                if m['big']:
                    px(A, x + 1, y, 'G'); px(A, x, y + 1, 'G'); px(A, x - 1, y, 'G'); px(A, x, y - 1, 'G')
            else:
                px(A, x, y, 'G')

    def draw_sparkles(self, A, i):
        cx, cy = self.cx, self.cy
        Rw = self.Rw
        if i == 1:
            sparkle(A, cx - int(Rw * 0.3), cy - 10, 3, 'Q', 'W')
        if i == 2:
            sparkle(A, cx + int(Rw * 0.5), cy - 2, 4, 'Q', 'W')
            sparkle(A, cx - int(Rw * 0.62), cy + 5, 3, 'L', 'W')
        if i == 3:
            sparkle(A, cx + int(Rw * 0.7), cy - 8, 3, 'Q', 'W')
        if i == 4:
            sparkle(A, cx - int(Rw * 0.9), cy + 1, 4, 'Q', 'W')
            sparkle(A, cx + int(Rw * 0.9), cy + 1, 4, 'Q', 'W')
            sparkle(A, cx + int(Rw * 0.2), cy + int(Rw * 0.45), 3, 'L', 'W')
        if i == 5:
            sparkle(A, cx - int(Rw * 0.35), cy - 12, 2, 'Q', 'W')

    # ---- compose -----------------------------------------------------------
    def frame(self, i):
        E = new(self.W, self.H)                          # emissive (lit) layer: gets the stepped halo
        if self.stage == 3:
            self.draw_ripples(E, i)
        seal = self.draw_sigil(E, i)
        self.draw_ring(E, i)
        core = self.draw_cracks(E, i, seal)
        self.draw_holes(E, i, core)
        if self.stage == 3:
            self.draw_column(E, i)
        self.draw_flash(E, i)
        out = glow(E)
        S = new(self.W, self.H)
        self.draw_puffs(S, i)
        self.draw_tiles(S, i)
        out.alpha_composite(S)
        A = new(self.W, self.H)
        self.draw_motes(A, i)
        self.draw_sparkles(A, i)
        out.alpha_composite(A)
        return out


def slam_a1(i):
    return SLAM_A1.frame(i)


def slam_a3(i):
    return SLAM_A3.frame(i)


def slam_a4(i):
    return SLAM_A4.frame(i)


SLAM_A1 = Slam(128, 64, 34, 58, stage=1, seed=7)
SLAM_A3 = Slam(128, 64, 34, 58, stage=2, seed=7)       # same base, same cracks: only the seal lingers
SLAM_A4 = Slam(192, 96, 50, 70, stage=3, seed=11)


# =============================================================== A2 single-target hit spark (48x48)
SHARD_SHAPES = [
    [".QQQ.", "QGGGG", "ZGGGZ", ".ZZZ."],       # flat hexagon
    ["QG", "GZ", "GZ", "ZZ"],                   # edge-on
    ["..Q..", ".QGG.", "QGGGZ", ".GZZ.", "..Z.."],   # tumbling diamond
    ["QG", "Z."],                               # tiny sliver
]


def spark(i):
    W = H = 48
    cx = cy = 24
    E = new(W, H)
    long_ = [12, 21, 17, 9, 0][i]
    short = [5, 11, 8, 0, 0][i]
    w0 = [2, 3, 2, 1, 1][i]
    core_r = [2, 3, 2, 1, 0][i]
    if long_:
        for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ray(E, cx, cy, dx, dy, long_, w0 + (1 if i == 1 else 0), tip='B', body='L', core='W', flank='C')
    if short:
        for dx, dy in ((1, 1), (-1, 1), (1, -1), (-1, -1)):
            ray(E, cx, cy, dx, dy, short, 2 if i == 1 else 1, tip='C', body='L', core='W', flank='C')
    if core_r:
        disc(E, cx, cy, core_r, 'W')
        if i <= 1:
            ImageDraw.Draw(E).ellipse([cx - core_r - 1, cy - core_r - 1, cx + core_r + 1, cy + core_r + 1], outline=C['L'])
    # cyan halo rings
    rings = {1: [(8, 'C', 1.0), (11, 'B', 0.5)], 2: [(13, 'B', 0.8), (16, 'R', 0.4)], 3: [(18, 'R', 0.45)]}.get(i, [])
    for rr, k, dots in rings:
        pts = ellipse_pts(W, H, cx, cy, rr, rr)
        pts.sort(key=lambda p: math.atan2(p[1] - cy, p[0] - cx))
        n = len(pts); kept = int(round(n * dots))
        for j, (x, y) in enumerate(pts):
            if dots >= 1 or (j * kept) % n < kept:
                px(E, x, y, k)
    # gold hexagon shards flying outward
    shard_r = [4, 10, 15, 19, 22][i]
    if i >= 0:
        for j in range(8):
            a = math.pi * 2 * (j + 0.5) / 8 + (0.12 if j % 2 else -0.12)
            rr = shard_r + (2 if j % 2 else 0)
            if i == 4 and j % 2:
                continue                                  # blink out
            if i == 0 and j % 2:
                continue
            shape = SHARD_SHAPES[(j + i) % 3 if i < 4 else 3]
            if i == 0:
                shape = SHARD_SHAPES[3]
            sh = from_ascii(shape)
            x = cx + math.cos(a) * rr - sh.width / 2
            y = cy + math.sin(a) * rr - sh.height / 2
            E.alpha_composite(sh, (int(round(x)), int(round(y))))
    out = glow(E)
    if i == 4:
        for (x, y, n) in ((cx - 9, cy - 7, 2), (cx + 8, cy + 8, 2), (cx + 11, cy - 4, 1)):
            sparkle(out, x, y, n, 'Q', 'W')
    if i == 1:
        sparkle(out, cx, cy, 3, 'W', 'W')
    return out
