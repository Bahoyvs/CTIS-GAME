// Kerem's fire, shared by every burning effect of the ultimate: cold, crisp tongues. Violet-navy at the base, turquoise body,
// white only on a tip that flickers. Never green.
import { TAU, rnd } from "./_kit.js";

/**
 * One tongue standing at (x, y): h tall, w its half width. phase 0..1 is one full flicker (loops). lean: the tip's drift in px.
 * heat 0 dying, 1 normal, 2 white-hot.
 */
export function flame(ink, x, y, h, w, phase, C, V, { lean = 0, heat = 1, a = 1 } = {}) {
  h = Math.round(h);
  if (h < 2) return;
  const bend = (u) => x + lean * u * u + Math.sin((u * 0.9 - phase) * TAU) * (0.8 + w * 0.42) * u; // the whole tongue snakes
  for (let r = 0; r <= h; r++) {
    const u = r / h, half = w * (1 - u) ** 0.72 * Math.min(1, (r + 2.6) / 5.5), cx = bend(u), x0 = Math.round(cx - half), x1 = Math.round(cx + half);
    for (let X = x0; X <= x1; X++) {
      const d = Math.min(X - x0, x1 - X); // nested tongues: a dark skin, the body, a bright heart that sits low and is drawn to the tip
      let k = d === 0 ? (u < 0.4 ? 2 : u < 0.72 ? 3 : 4) : d === 1 ? (u < 0.12 ? 2 : u < 0.55 ? 3 : 4) : u < 0.1 ? 2 : u < 0.62 ? 4 : 5;
      if (d >= 3 && u > 0.18 && u < 0.5) k = 5;
      if (r === 0) k = d === 0 ? 1 : -1; else if (r === 1 && d > 0) k = 1;
      if (heat >= 2) k = d === 0 ? 5 : 6;
      ink.px(X, y - r, k < 0 ? V : C[heat < 1 ? Math.max(1, k - 1) : k], a);
    }
  }
  if (heat >= 1 && h > 7 && (phase * 3) % 1 < 0.4) ink.px(bend(1), y - h, C[6], a);
}

/** A flickering height factor, 0.7..1, seamless over phase 0..1. */
export const lick = (phase, k) => 0.85 + 0.1 * Math.sin((phase * 2 + k * 0.37) * TAU) + 0.05 * Math.sin((phase * 5 + k * 0.71) * TAU);

/** Embers rising from around (0, 0), seamless over u 0..1. */
export function embers(ink, u, n, seed, C, { rx, ry, rise = 26, size = 1 }) {
  const R = rnd(seed);
  for (let i = 0; i < n; i++) {
    const a = R(0, TAU), d = R(0.2, 1), q = (u + R(0, 1)) % 1, x = Math.cos(a) * d * rx + Math.sin((q * 1.5 + i) * TAU) * 2, y = Math.sin(a) * d * ry - q * rise;
    if (q > 0.85) continue;
    ink.px(x, y, C[q < 0.3 ? 5 : q < 0.6 ? 4 : 3]);
    if (size > 1 && q < 0.5) ink.px(x, y + 1, C[3]);
  }
}
