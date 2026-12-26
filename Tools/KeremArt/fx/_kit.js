// Kerem's shared look: his ramp, an ink layer with a stepped 2 px halo, and diamonds.
// These files run inside a pixelfx checkout as src/fx/kerem/ (kerem_fx.py copies them there).
import { fit } from "../../core/index.js";

export const AQUA = ["#071B2E", "#0B3F5C", "#0E6E8C", "#14A7B5", "#36D8D0", "#8FF5E6", "#EFFFFC"];
export const VIOLET = "#241F52";
export const H = 63; // Kerem's height in px: every size is a multiple of it
export const ramp = (o) => fit(o.palette, 7);

export const TAU = Math.PI * 2;
export const clamp01 = (v) => Math.max(0, Math.min(1, v));
export const outCubic = (u) => 1 - (1 - clamp01(u)) ** 3;
export const outQuint = (u) => 1 - (1 - clamp01(u)) ** 5;

/** A repeatable random stream. */
export function rnd(seed) {
  let a = (seed * 2654435761) >>> 0;
  return (lo = 0, hi = 1) => {
    a = (a + 0x6d2b79f5) >>> 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return lo + (hi - lo) * (((t ^ (t >>> 14)) >>> 0) / 4294967296);
  };
}

/**
 * Collects whole pixels, then draws them with a tight two-step glow just outside the shape. `turn` (radians) aims
 * shapes drawn with fill(): they are sampled per screen pixel, so every angle has clean edges and no holes.
 */
export class Ink {
  constructor(turn = 0) { this.m = new Map(); this.cs = Math.cos(turn); this.sn = Math.sin(turn); }
  px(x, y, c, a = 1) { if (c) this.m.set(Math.round(x) + "," + Math.round(y), [c, a]); }
  under(x, y, c, a = 1) { const k = Math.round(x) + "," + Math.round(y); if (c && !this.m.has(k)) this.m.set(k, [c, a]); }
  /** fn(x, y) in unturned coordinates gives a color or 0, for every pixel within R of (cx, cy). */
  fill(cx, cy, R, fn) {
    const X = Math.round(cx * this.cs - cy * this.sn), Y = Math.round(cx * this.sn + cy * this.cs), r = Math.ceil(R);
    for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) {
      const x = X + i, y = Y + j, c = fn(x * this.cs + y * this.sn, -x * this.sn + y * this.cs);
      if (c) this.px(x, y, c);
    }
  }
  /** A 1 px line through f(u), u 0..1, with no doubled corners. color(u) may return 0 for a gap. */
  path(f, n, color, a = 1) {
    const pts = [];
    for (let i = 0; i <= n; i++) {
      const u = i / n, [x, y] = f(u), X = Math.round(x), Y = Math.round(y), l = pts[pts.length - 1];
      if (!l || l[0] !== X || l[1] !== Y) pts.push([X, Y, u]);
    }
    for (let i = 0; i < pts.length; i++) {
      const p = pts[i - 1], q = pts[i + 1];
      if (p && q && Math.abs(p[0] - q[0]) === 1 && Math.abs(p[1] - q[1]) === 1) { pts.splice(i, 1); i--; }
    }
    for (const [x, y, u] of pts) this.px(x, y, color(u), typeof a === "function" ? a(u) : a);
  }
  /** Glow and pixels. wrap: the canvas width of a tile (local x 0..wrap), so the glow crosses the seam. */
  flush(p, glow, k = 0.42, { wrap = 0 } = {}) {
    const at = (x) => (wrap ? ((x % wrap) + wrap) % wrap : x), halo = new Map(), ink = new Map();
    for (const [key, v] of this.m) { const [x, y] = key.split(",").map(Number); ink.set(at(x) + "," + y, v); }
    if (k > 0) for (const [key, [, a]] of ink) {
      const [x, y] = key.split(",").map(Number);
      for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) {
        const d = Math.abs(i) + Math.abs(j), q = at(x + i) + "," + (y + j);
        if (d === 0 || d > 2 || ink.has(q)) continue;
        halo.set(q, Math.max(halo.get(q) ?? 0, (d === 1 ? k : k * 0.4) * a));
      }
    }
    for (const [q, a] of halo) { const [x, y] = q.split(",").map(Number); wrap ? p.blend(x, y, glow, a) : p.light(x, y, glow, a); }
    for (const [q, [c, a]] of ink) { const [x, y] = q.split(",").map(Number); a >= 1 ? p.px(x, y, c) : p.blend(x, y, c, a); }
  }
}

/** A small solid triangle pointing along `a`, lit from the top-left: [lit, body, shade]. */
export function chip(ink, x, y, a, size, [lit, body, shade]) {
  if (size < 0.8) return ink.px(x, y, body);
  const v = [0, 2.35, -2.35].map((o, i) => [x + Math.cos(a + o) * size * (i ? 0.85 : 1.25), y + Math.sin(a + o) * size * (i ? 0.85 : 1.25)]);
  const side = (p, q, X, Y) => (q[0] - p[0]) * (Y - p[1]) - (q[1] - p[1]) * (X - p[0]);
  const R = Math.ceil(size * 1.4), w = Math.sign(side(v[0], v[1], v[2][0], v[2][1]));
  let any = false;
  for (let j = -R; j <= R; j++) for (let i = -R; i <= R; i++) {
    const X = Math.round(x) + i, Y = Math.round(y) + j;
    if ([0, 1, 2].some((k) => side(v[k], v[(k + 1) % 3], X, Y) * w < -0.45 * size)) continue;
    const l = (x - X) * 0.5 + (y - Y) * 0.85;
    ink.px(X, Y, l > size * 0.22 ? lit : l < -size * 0.3 ? shade : body);
    any = true;
  }
  if (!any) ink.px(x, y, body);
}

/** A diamond (|x| + |y|) with bands from the middle out. */
export function diamond(ink, x, y, r, cols, sy = 1) {
  for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) {
    const d = Math.abs(i) + Math.abs(j) / sy;
    if (d <= r) ink.px(x + i, y + j, cols[Math.min(cols.length - 1, Math.floor((d / (r + 1)) * cols.length))]);
  }
}
