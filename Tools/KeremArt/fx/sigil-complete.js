// Kerem, primary attack, K05: the rune completes. The pieces draw back, snap together, flash, and the triangle wakes up.
import { AQUA, ramp, Ink, TAU, outCubic } from "./_kit.js";
import { segment, triangle } from "./_sigil.js";

const FPS = 30, N = 12;

export const meta = {
  name: "Kerem sigil complete",
  desc: "The 4 pieces pull apart, snap together in a white flash with a diamond echo racing off, and an inner triangle starts turning.",
  tags: ["kerem", "ground", "mark"],
  size: [112, 64],
  origin: [56, 32],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;
  const out = [2, 4, 5, 2][f] ?? 0, gap = f < 4 ? 0.13 : 0;
  const style = f < 3 ? [C[5], C[4], C[3]] : f < 6 ? [C[6], C[6], C[6]] : f < 8 ? [C[6], C[5], C[4]] : f < 10 ? [C[6], C[4], C[4]] : [C[5], C[4], C[3]];
  for (let i = 0; i < 4; i++) segment(ink, C, i, style, { gap, out });

  // the echo: one thin diamond line outside the rune
  if (f >= 4 && f <= 9) {
    const r = 33 + 17 * outCubic((f - 3) / 6), c = [C[5], C[5], C[4], C[3], C[3], C[2]][f - 4], open = [1, 1, 1, 0.8, 0.55, 0.3][f - 4];
    const V = [[r, 0], [0, r / 2], [-r, 0], [0, -r / 2]];
    for (let k = 0; k < 4; k++) {
      const [a, b] = [V[k], V[(k + 1) % 4]];
      ink.path((u) => [a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u], 80, (u) => (Math.abs(u - 0.5) * 2 <= open ? c : 0));
    }
  }
  if (f >= 5) {
    const u = (f - 4) / (N - 4);
    triangle(ink, -(1 - outCubic(u)) * 2.4 , Math.min(1, 0.25 + outCubic(u) * 0.85), f < 7 ? C[6] : f < 10 ? C[5] : C[4], C[6]);
  }
  ink.flush(p, C[3], [0.2, 0.22, 0.26, 0.5, 0.6, 0.55, 0.45, 0.4, 0.34, 0.3, 0.28, 0.26][f]);
}
