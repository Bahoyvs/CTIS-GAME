// Kerem, primary attack, K03: the bolt punches through and keeps going. Option `dir` 0..15 turns it.
import { AQUA, ramp, Ink, TAU, outCubic, rnd } from "./_kit.js";

const FPS = 30, N = 6;

export const meta = {
  name: "Kerem shard pierce",
  desc: "A thin bright slit along the flight line, a diamond flash where it went in and a narrow cone of shards out of the far side.",
  tags: ["kerem", "impact", "pierce", "directional"],
  size: [64, 64],
  origin: [32, 32],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 3, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink((o.dir / 16) * TAU), R = rnd(o.seed);
  if (f >= N) return;

  // the slit slides forward and closes from the back
  const from = [-12, -14, -6, 3, 10, 15][f], to = [8, 21, 22, 22, 21, 20][f], h = [1.1, 1.2, 0.8, 0.5, 0.4, 0.4][f];
  ink.fill((from + to) / 2, 0, (to - from) / 2 + 2, (x, y) => {
    if (x < from || x > to) return 0;
    const u = (x - from) / (to - from), w = h * Math.min(1, Math.min(u * 3.5, (1 - u) * 3)) + 0.12, v = Math.abs(y);
    if (v > w + 0.3) return 0;
    return v < 0.55 ? [C[6], C[6], C[5], C[4], C[3], C[2]][f] : [C[5], C[4], C[3], C[2], C[2], C[2]][f];
  });

  // diamond flash at the entry, taller than long: a hole, not a ring
  const d = [5, 7.5, 5, 2.5, 0, 0][f];
  if (d) ink.fill(-7, 0, d + 2, (x, y) => {
    const q = Math.abs(x + 7) / (d * 0.62) + Math.abs(y) / d;
    if (q > 1.02) return 0;
    if (f >= 2) return q > 0.62 ? (f === 2 ? C[4] : C[3]) : 0; // hollow once it cools
    return q < 0.5 ? C[6] : q < 0.8 ? C[5] : C[3];
  });

  // the cone: narrow, fast, shrinking
  if (f >= 1) for (let i = 0; i < 6; i++) {
    const a = ((i - 2.5) / 2.5) * 0.5 + R(-0.05, 0.05), reach = R(15, 21) * (i % 2 ? 0.78 : 1), s0 = R(1.9, 2.6);
    const u = f / N, X = 3 + Math.cos(a) * reach * outCubic(u * 1.15), Y = Math.sin(a) * (reach + 5) * outCubic(u * 1.15), s = s0 * (1 - u * u);
    ink.fill(X, Y, 5, (x, y) => {
      const lx = (x - X) * Math.cos(a) + (y - Y) * Math.sin(a), ly = -(x - X) * Math.sin(a) + (y - Y) * Math.cos(a);
      if (lx < -s || lx > s * 1.5 || Math.abs(ly) > (s * 1.5 - lx) * 0.34 + 0.1) return 0;
      return f <= 2 ? (lx > s * 0.3 ? C[6] : C[4]) : f <= 3 ? (lx > 0 ? C[5] : C[3]) : lx > 0 ? C[4] : C[2];
    });
  }
  ink.flush(p, C[3], [0.5, 0.45, 0.34, 0.26, 0.18, 0.1][f]);
}
