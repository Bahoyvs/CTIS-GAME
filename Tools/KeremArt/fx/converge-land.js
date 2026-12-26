// Kerem, skill 2, K30: a thrown enemy comes down. Origin: its feet. Moving right; mirrored for left.
import { AQUA, ramp, Ink, TAU, outCubic, rnd, chip } from "./_kit.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem converge land",
  desc: "A small floor ripple and two skid sparks where an enemy lands.",
  tags: ["kerem", "impact", "ground", "landing"],
  size: [72, 48],
  origin: [36, 28],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 3 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed), u = (f + 1) / N;
  if (f >= N) return;
  for (const [late, far] of [[0, 25], [2, 17]]) {
    const k = f - late;
    if (k < 0 || k > 6) continue;
    const r = 7 + (far - 7) * outCubic((k + 1) / 7);
    ink.path((v) => [Math.cos(v * TAU) * r, (Math.sin(v * TAU) * r) / 2], 200, (v) => (k > 3 && (v * 6 + 0.2) % 1 < (k - 3) * 0.25 ? 0 : late ? C[[4, 3, 3, 2, 2, 2, 1][k]] : C[[6, 5, 4, 4, 3, 2, 2][k]]));
  }
  // two skids: low sparks thrown on along the floor, each dragging a line
  for (const [y0, far, up] of [[-3, 27, 7], [5, 30, 5]]) {
    const e = outCubic(u), x = 4 + far * e, y = y0 - up * 4 * u * (1 - u), L = 13 * (1 - u);
    ink.path((v) => [x - v * L, y + v * 1.5], 16, (v) => (v < 0.35 ? C[f < 4 ? 6 : 4] : C[f < 4 ? 4 : 2]));
    if (f < 7) chip(ink, x, y, u * 5, 2.7 * (1 - u * 0.8), [C[6], C[5], C[3]]);
  }
  for (let i = 0; i < 3; i++) chip(ink, R(-14, 10) * (1 + u), -R(3, 12) * 4 * u * (1 - u), i + u * 3, 1.9 * (1 - u), [C[4], C[3], C[2]]);
  ink.flush(p, C[3], [0.4, 0.34, 0.28, 0.24, 0.2, 0.15, 0.1, 0.06, 0.03][f]);
}
