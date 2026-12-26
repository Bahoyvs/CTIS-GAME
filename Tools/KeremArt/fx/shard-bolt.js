// Kerem, primary attack, K02: the crystal arrowhead. Loops in flight; option `dir` 0..15 turns it (16 angles, clockwise).
import { AQUA, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem shard bolt",
  desc: "A razor crystal arrowhead with a white-hot tip and a travelling glint, a twisting two-strand teal tail and tiny triangles shedding behind.",
  tags: ["kerem", "projectile", "arcane", "directional", "loop"],
  size: [56, 56],
  origin: [28, 28],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6) % N, u = f / N, ink = new Ink((o.dir / 16) * TAU);

  // tail: two strands twisting round each other, tapering to nothing
  for (const s of [-1, 1]) ink.fill(-8, 0, 13, (x, y) => {
    if (x > -1 || x < -16) return 0;
    const v = (-1 - x) / 15, amp = 3 * (1 - v * 0.7), ph = (x / 17 + u) * TAU;
    const c = amp * Math.sin(ph) * s, slope = (amp * TAU / 17) * Math.cos(ph);
    if (Math.abs(y - c) / Math.sqrt(1 + slope * slope) > 0.6) return 0;
    return s > 0 ? (v < 0.5 ? C[4] : C[3]) : v < 0.4 ? C[3] : C[2];
  });

  // shed triangles: three slots, each drifting back and shrinking over one loop
  for (let i = 0; i < 3; i++) {
    const q = (u + i / 3) % 1, X = -8 - q * 12, Y = [5, -5.4, 4.4][i] * (0.85 + q * 0.35), s = 2.2 * (1 - q);
    if (s > 0.6) ink.fill(X, Y, 4, (x, y) => (x - X >= -s && x - X <= s && Math.abs(y - Y) <= (s - (x - X)) * 0.55 ? (q < 0.4 ? C[4] : C[3]) : 0));
  }

  // head: a notched arrowhead, upper facet bright, lower facet deep, white at the point
  const glint = 9 - 13 * u, up = ink.cs >= -0.01 ? -1 : 1; // the lit facet is the one nearer the top of the screen
  ink.fill(3, 0, 11, (x, y) => {
    if (x > 11 || x < -4) return 0;
    const half = ((11 - x) / 14) * 4.7, notch = x < 0 ? -x * 1.15 : 0, v = Math.abs(y);
    if (v > half + 0.15 || v < notch) return 0;
    if (x > 6.2) return C[6];
    if (Math.abs(x - glint + v * 0.5) < 0.9) return C[6];
    if (v < 0.55) return C[5];
    return y * up > 0 ? (v > half - 0.9 ? C[5] : C[4]) : v > half - 0.9 ? C[2] : C[3];
  });
  ink.flush(p, C[3], 0.36);
}
