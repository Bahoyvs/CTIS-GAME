// The board Kerem's ability icons are drawn on: a cut-corner plate, and a layer of solid shapes that gets a dark
// outline and a stepped glow. Coordinates are 72 px icon units from the middle; `k` scales them (the passive is smaller).
import { hex } from "../../core/index.js";
import { TAU, clamp01 } from "./_kit.js";

export const GOLD = ["#5A3210", "#A8661C", "#E8A93A", "#FFDD84", "#FFF8DC"].map((c) => hex(c));
const NIGHT = ["#030B16", "#051524", "#072137", "#0A2E49"].map((c) => hex(c));

export class Icon {
  constructor(size, C, V) { this.S = size; this.k = size / 72; this.C = C; this.V = V; this.art = new Map(); this.back = new Map(); }

  /** Every pixel of the icon with its place in icon units. */
  each(fn) {
    const h = this.S / 2;
    for (let j = 0; j < this.S; j++) for (let i = 0; i < this.S; i++) fn((i + 0.5 - h) / this.k, (j + 0.5 - h) / this.k, i, j);
  }
  put(i, j, c, m = this.art) { if (c && i >= 0 && j >= 0 && i < this.S && j < this.S) m.set(j * this.S + i, c); }
  /** fn(x, y) -> color or 0. soft: on the plate behind the art, without outline or glow. */
  fill(fn, soft = false) { this.each((x, y, i, j) => this.put(i, j, fn(x, y), soft ? this.back : this.art)); }

  /** A polygon; shade(x, y) -> color. */
  poly(pts, shade, soft) {
    this.fill((x, y) => {
      let inside = false;
      for (let a = 0, b = pts.length - 1; a < pts.length; b = a++) {
        const [ax, ay] = pts[a], [bx, by] = pts[b];
        if (ay > y !== by > y && x < ((bx - ax) * (y - ay)) / (by - ay) + ax) inside = !inside;
      }
      return inside ? (typeof shade === "function" ? shade(x, y) : shade) : 0;
    }, soft);
  }

  /** A stroke along f(u), width(u) in icon units; color(u, side) with side -1..1 across it (negative = left of the way it runs). */
  stroke(f, width, color, { n = 160, soft = false } = {}) {
    const pts = Array.from({ length: n + 1 }, (_, i) => f(i / n)), w = typeof width === "function" ? width : () => width;
    this.fill((x, y) => {
      let best = 9e9, at = 0;
      for (let i = 0; i <= n; i++) {
        const d = Math.hypot(pts[i][0] - x, pts[i][1] - y) - w(i / n) / 2;
        if (d < best && color(i / n, 0)) { best = d; at = i; }
      }
      if (best > 0) return 0;
      const a = pts[Math.max(0, at - 1)], b = pts[Math.min(n, at + 1)], L = Math.hypot(b[0] - a[0], b[1] - a[1]) || 1;
      const side = ((b[0] - a[0]) * (y - pts[at][1]) - (b[1] - a[1]) * (x - pts[at][0])) / L / Math.max(0.5, w(at / n) / 2);
      return color(at / n, side);
    }, soft);
  }

  /** One half (near = the lower one) of a tilted orbit, or all of it. gaps: [from, to] in turns, left open. */
  orbit(cx, cy, rx, ry, tilt, width, color, { half = 0, gaps = [], soft = false } = {}) {
    const ct = Math.cos(tilt), st = Math.sin(tilt);
    this.stroke((u) => { const X = Math.cos(u * TAU) * rx, Y = Math.sin(u * TAU) * ry; return [cx + X * ct - Y * st, cy + X * st + Y * ct]; },
      typeof width === "function" ? width : () => width,
      (u, s) => (half && Math.sin(u * TAU) * half < -0.001) || gaps.some(([a, b]) => u > a && u < b) ? 0 : color(u, s), { n: 260, soft });
  }

  /** A crystal: a kite pointing along `a`, split by its ridge, lit from the top-left. notch: how far its back is cut in. */
  crystal(x, y, a, len, wide, notch = 0.25, ramp = [this.C[6], this.C[5], this.C[4], this.C[3], this.C[2]]) {
    const c = Math.cos(a), s = Math.sin(a), at = (u, v) => [x + u * c - v * s, y + u * s + v * c];
    const pts = [at(len * 0.6, 0), at(-len * 0.4, wide / 2), at(-len * (0.4 - notch), 0), at(-len * 0.4, -wide / 2)];
    const up = -s * 0.5 - -c * 0.85 > 0 ? 1 : -1; // which flank faces the light (its normal is (-s, c) * v)
    this.poly(pts, (X, Y) => {
      const u = (X - x) * c + (Y - y) * s, v = (-(X - x) * s + (Y - y) * c) * -up;
      const h = (wide / 2) * clamp01((len * 0.6 - u) / len);
      if (Math.abs(v) < 0.55 / this.k ** 0.5 && len > 8) return ramp[0];
      if (v > 0) return v > h - 1.5 && len > 12 ? ramp[0] : ramp[1];
      return -v > h * 0.55 ? ramp[3] : ramp[2];
    });
  }

  /** A sphere with a dark core. bands(nx, ny, d) may return a color over it. */
  ball(cx, cy, r, shade) { this.fill((x, y) => { const X = (x - cx) / r, Y = (y - cy) / r, d = Math.hypot(X, Y); return d <= 1 ? shade(X, Y, d) : 0; }); }

  /** Plate, glow, outline, art. rim: [lit, body, shade] of the frame. */
  flush(p, rim, glow = this.C[2], reach = 3) {
    const S = this.S, h = S / 2, cut = 6 * this.k, dark = NIGHT[0];
    const plate = (i, j) => { // how deep inside the plate, in px
      const x = Math.abs(i + 0.5 - h), y = Math.abs(j + 0.5 - h);
      return Math.min(h - x, h - y, (S - cut - x - y) * 0.75);
    };
    const near = (i, j, R) => {
      let best = 9;
      for (let b = -R; b <= R; b++) for (let a = -R; a <= R; a++) {
        const I = i + a, J = j + b;
        if (I >= 0 && J >= 0 && I < S && J < S && this.art.has(J * S + I)) best = Math.min(best, Math.hypot(a, b));
      }
      return best;
    };
    for (let j = 0; j < S; j++) for (let i = 0; i < S; i++) {
      const e = plate(i, j), put = (c, a = 1) => (a >= 1 ? p.px(i - h, j - h, c) : p.blend(i - h, j - h, c, a));
      if (e <= 0) continue;
      const lit = (h - i) + (h - j);
      if (e < 1) { put(dark); continue; }
      if (e < 3) { put(lit > S * 0.18 ? (e < 2 ? rim[0] : rim[1]) : lit > -S * 0.3 ? rim[1] : (e < 2 ? rim[1] : rim[2])); continue; }
      if (e < 4) { put(dark); continue; }
      const d = (Math.abs(i + 0.5 - h) + Math.abs(j + 0.5 - h)) / S; // stepped diamonds, brightest in the middle
      put(NIGHT[d > 0.62 ? 1 : d > 0.36 ? 2 : 3]);
      const at = j * S + i, soft = this.back.get(at), a = this.art.get(at);
      if (a) { put(a); continue; }
      if (soft) put(soft);
      const n = near(i, j, reach);
      if (n <= 1.01) put(dark, 0.9);
      else if (n <= reach) put(glow, n < 2.3 ? 0.55 : 0.28);
    }
  }
}
