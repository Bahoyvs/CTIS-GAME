// Kerem, primary attack, K04: the bolt breaks like glass. Smaller and dimmer than the pierce; has no direction.
import { AQUA, ramp, Ink, TAU, outCubic, rnd, chip } from "./_kit.js";

const FPS = 30, N = 8;

export const meta = {
  name: "Kerem shard shatter",
  desc: "A short cross-shaped glint, six triangular fragments bouncing outward and shrinking, and a tiny teal ripple.",
  tags: ["kerem", "impact", "glass", "fizzle"],
  size: [48, 48],
  origin: [24, 24],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 5 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed), u = (f + 1) / N;
  if (f >= N) return;

  // ripple: one thin 2:1 ring just below, opening up and breaking apart
  if (f >= 1 && f <= 5) {
    const r = 3 + 5.5 * outCubic(f / 5);
    ink.path((v) => [Math.cos(v * TAU) * r, 7 + Math.sin(v * TAU) * r / 2], 90, (v) => (f < 3 || (v * 4) % 1 < 0.75 - (f - 3) * 0.2 ? [0, C[3], C[3], C[2], C[2], C[1]][f] : 0));
  }

  // fragments: thrown out, pulled down, one bounce at the ripple's height
  for (let i = 0; i < 6; i++) {
    const a = (i / 6) * TAU + R(-0.25, 0.25), sp = R(9, 14), size = R(2.4, 3.3), spin = R(-4, 4);
    const x = Math.cos(a) * sp * outCubic(u), floor = 7 + Math.sin(a) * 3;
    let y = Math.sin(a) * sp * 0.7 * outCubic(u) - 5 * u + 13 * u * u;
    if (y > floor) y = floor - (y - floor) * 0.7;
    const cols = f < 2 ? [C[5], C[4], C[3]] : f < 5 ? [C[4], C[3], C[2]] : [C[3], C[2], C[2]];
    chip(ink, x, y, a + spin * u, size * (1 - u * 0.68), cols);
  }

  // the glint: a short cross, two frames, then a last speck
  const L = [4, 6, 3][f] ?? 0;
  for (let i = 1; i <= L; i++) for (const [x, y] of [[i, 0], [-i, 0], [0, i], [0, -i]]) ink.px(x, y, i <= L / 2 ? C[5] : C[3]);
  if (f < 3) ink.px(0, 0, f < 2 ? C[6] : C[5]);
  if (f === 0) for (const [x, y] of [[1, 1], [-1, 1], [1, -1], [-1, -1]]) ink.px(x, y, C[4]);
  ink.flush(p, C[3], [0.34, 0.32, 0.24, 0.2, 0.16, 0.12, 0.08, 0.05][f]);
}
