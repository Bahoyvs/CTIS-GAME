// Kerem, primary attack, K01: the snap of power at his casting hand. Five frames, faces right.
import { AQUA, ramp, Ink, diamond } from "./_kit.js";

const FPS = 30, N = 5;

export const meta = {
  name: "Kerem cast flick",
  desc: "Two frames of a white-cyan point, then three thin triangular spikes fan forward while a half-ring of aquamarine sparks peels back.",
  tags: ["kerem", "muzzle", "arcane", "directional"],
  size: [56, 48],
  origin: [16, 24],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

// the half-ring behind the hand breaks into these sparks: [centre angle off straight back, half-length]
const SPARKS = [[-1.3, 0.3], [-0.46, 0.34], [0.46, 0.34], [1.3, 0.3]];

/** A piece of the half-ring at radius r: a bright inner line with a darker outer edge, thinner at its ends. */
function peel(ink, r, segs, [hot, mid, edge]) {
  const R = Math.ceil(r + 2);
  for (let y = -R; y <= R; y++) for (let x = -R; x <= 1; x++) {
    const d = Math.hypot(x, y) - r, a = Math.atan2(y, -x);
    for (const [c, half] of segs) {
      const e = Math.abs(a - c) / half;
      if (e > 1) continue;
      if (Math.abs(d) <= 0.55) ink.px(x, y, e < 0.6 ? hot : mid);
      else if (d > 0 && d <= 1.5 && e < 0.7) ink.under(x, y, edge);
    }
  }
}

/**
 * A flat-backed triangle spike along the x axis or the 2:1 diagonal, lit from above: bright upper facet, hot spine,
 * teal lower facet. `rows` is its half-thickness at the base.
 */
function spike(ink, x0, len, rows, dir, [hot, lit, low, edge]) {
  for (let i = 0; i < len; i++) {
    const w = Math.round(rows * (1 - i / (len - 1)) - 0.15), cx = x0 + i, cy = dir * Math.floor(cx / 2);
    for (let v = -w; v <= w; v++) {
      const rim = Math.abs(v) === w && w > 0;
      ink.px(cx, cy + v, v === 0 ? (i < len * 0.72 ? hot : lit) : rim && (v > 0 || i === 0) ? edge : v < 0 ? lit : low);
    }
  }
}

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;

  if (f === 0) {
    diamond(ink, 0, 0, 2, [C[6], C[5], C[3]]);
  } else if (f === 1) {
    for (let i = 1; i <= 8; i++) {
      const c = i < 5 ? C[5] : C[4];
      ink.px(i, 0, c);
      if (i <= 5) { ink.px(-i, 0, c); ink.px(0, i, c); ink.px(0, -i, c); }
    }
    diamond(ink, 0, 0, 3, [C[6], C[6], C[5], C[4]]);
  } else if (f === 2) {
    peel(ink, 7, [[0, 1.65]], [C[5], C[4], C[2]]);
    for (const d of [-1, 1]) spike(ink, 7, 15, 2, d, [C[6], C[5], C[4], C[2]]);
    spike(ink, 5, 25, 3, 0, [C[6], C[5], C[4], C[2]]);
    diamond(ink, 0, 0, 3, [C[6], C[6], C[5], C[4]]);
  } else if (f === 3) {
    peel(ink, 9, SPARKS, [C[5], C[4], C[2]]);
    for (const d of [-1, 1]) spike(ink, 12, 13, 1, d, [C[5], C[4], C[3], C[2]]);
    spike(ink, 13, 17, 2, 0, [C[5], C[4], C[3], C[2]]);
    diamond(ink, 0, 0, 1, [C[5], C[4]]);
  } else {
    peel(ink, 10.5, SPARKS.map(([a, h]) => [a, h * 0.55]), [C[4], C[3], C[2]]);
    for (const d of [-1, 1]) spike(ink, 20, 6, 0, d, [C[4], C[3], C[2], C[2]]);
    spike(ink, 22, 8, 0, 0, [C[4], C[3], C[2], C[2]]);
  }
  ink.flush(p, C[3], [0.4, 0.5, 0.38, 0.24, 0.12][f]);
}
