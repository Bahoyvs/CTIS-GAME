// The burning ground of the take-off (K33), shared by its loop and its end.
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, clamp01 } from "./_kit.js";
import { flame, lick, embers } from "./_flame.js";
import { fit } from "../../core/index.js";

export const PYRE = { size: [180, 118], origin: [90, 66], options: { palette: AQUA, violet: VIOLET, seed: 5 } };

/** u 0..1 loops the fire. out 0..1 puts it out. */
export function pyre(p, o, u, out = 0) {
  const C = ramp(o), V = fit([o.violet], 1)[0], R = rnd(o.seed), floor = new Ink(), fire = new Ink();
  const see = 1 - clamp01((out - 0.45) / 0.55), A = 70, glow = 0.5 + 0.5 * Math.sin(u * TAU);
  // scorched floor: a diamond burnt dark, its rune still hot
  const cool = (c) => C[Math.max(1, c - Math.floor(out * 4))];
  for (let y = -A / 2 - 5; y <= A / 2 + 5; y++) for (let x = -A - 9; x <= A + 9; x++) {
    const d = (Math.abs(x) + Math.abs(y) * 2) / A, e = Math.hypot(x, y * 2) / (A + 8);
    if (d < 0.985) floor.px(x, y, d < 0.6 ? C[0] : V, 0.62 * see);
    else if (e < 1 && (x + y * 3 + 400) % 5 < 2) floor.px(x, y, C[0], 0.34 * see);
  }
  const side = (r, col, al, gap) => { for (const [sx, sy] of [[1, 1], [-1, 1], [-1, -1], [1, -1]]) floor.path((v) => [sx * r * (1 - v), sy * r * v * 0.5], 120, (v) => (v < gap || v > 1 - gap || out > 0.3 + 0.7 * Math.abs(v - 0.5) * 1.6 ? 0 : col), al); };
  side(A, cool(4), 1, 0.05); side(A - 2, cool(3), 0.9, 0.06); side(A * 0.6, cool(glow > 0.5 ? 4 : 3), 0.95, 0.12); side(A * 0.6 - 2, cool(2), 0.8, 0.12);
  for (const [dx, dy] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) floor.path((v) => { const r = A * (0.2 + 0.72 * v); return [dx * r, (dy * r) / 2]; }, 80, (v) => (((v * 3 + u) % 1) < 0.22 && out < 0.2 ? C[5] : v < out * 1.1 ? 0 : cool(3)), 0.9);
  // the fire: round the edge of the rune, a few inside; far ones first
  const list = [];
  for (let i = 0; i < 46; i++) {
    const inner = i >= 36, k = (i / 36) * 4, s = Math.floor(k) % 4, q = k % 1, [a, b] = [[[1, 0], [0, 1]], [[0, 1], [-1, 0]], [[-1, 0], [0, -1]], [[0, -1], [1, 0]]][s];
    const r = A * (inner ? 0 : R(0.84, 1.05)), an = R(0, TAU), ir = A * R(0.15, 0.55);
    list.push({ x: inner ? Math.cos(an) * ir : (a[0] + (b[0] - a[0]) * q) * r, y: (inner ? Math.sin(an) * ir : (a[1] + (b[1] - a[1]) * q) * r) / 2, h: inner ? R(6, 12) : i % 3 ? R(7, 13) : R(16, 23), w: inner ? 2.6 : i % 3 ? R(2.8, 4) : R(4.4, 6), ph: R(0, 1), die: R(0.35, 0.95), lean: R(-5, 5) });
  }
  list.sort((a, b) => a.y - b.y);
  for (const e of list) {
    const left = 1 - clamp01(out / e.die), ph = (u * 2 + e.ph) % 1;
    flame(fire, e.x, e.y, e.h * lick((u + e.ph) % 1, e.ph * 7) * left ** 0.7, e.w * left ** 0.5, ph, C, V, { lean: e.lean, heat: out > 0.4 ? 0 : 1 });
  }
  if (out < 0.7) embers(fire, u, out > 0 ? 7 : 13, o.seed + 2, C, { rx: 64, ry: 28, rise: 30 });
  floor.flush(p, C[3], 0.16 * see);
  fire.flush(p, C[3], 0.3 * (1 - out));
}
