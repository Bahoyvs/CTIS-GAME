// Kerem's shared look: his ramp, an ink layer with a stepped 2 px halo, and diamonds.
// These files run inside a pixelfx checkout as src/fx/kerem/ (kerem_fx.py copies them there).
import { fit } from "../../core/index.js";

export const AQUA = ["#071B2E", "#0B3F5C", "#0E6E8C", "#14A7B5", "#36D8D0", "#8FF5E6", "#EFFFFC"];
export const VIOLET = "#241F52";
export const H = 63; // Kerem's height in px: every size is a multiple of it
export const ramp = (o) => fit(o.palette, 7);

/** Collects whole pixels, then draws them with a tight two-step glow just outside the shape. */
export class Ink {
  constructor() { this.m = new Map(); }
  px(x, y, c) { this.m.set(Math.round(x) + "," + Math.round(y), c); }
  under(x, y, c) { const k = Math.round(x) + "," + Math.round(y); if (!this.m.has(k)) this.m.set(k, c); }
  flush(p, glow, k = 0.42) {
    const halo = new Map();
    for (const key of this.m.keys()) {
      const [x, y] = key.split(",").map(Number);
      for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) {
        const d = Math.abs(i) + Math.abs(j), q = x + i + "," + (y + j);
        if (d === 0 || d > 2 || this.m.has(q)) continue;
        halo.set(q, Math.max(halo.get(q) ?? 0, d === 1 ? k : k * 0.4));
      }
    }
    if (k > 0) for (const [q, a] of halo) { const [x, y] = q.split(",").map(Number); p.light(x, y, glow, a); }
    for (const [q, c] of this.m) { const [x, y] = q.split(",").map(Number); p.px(x, y, c); }
  }
}

/** A diamond (|x| + |y|) with bands from the middle out. */
export function diamond(ink, x, y, r, cols, sy = 1) {
  for (let j = -r; j <= r; j++) for (let i = -r; i <= r; i++) {
    const d = Math.abs(i) + Math.abs(j) / sy;
    if (d <= r) ink.px(x + i, y + j, cols[Math.min(cols.length - 1, Math.floor((d / (r + 1)) * cols.length))]);
  }
}
