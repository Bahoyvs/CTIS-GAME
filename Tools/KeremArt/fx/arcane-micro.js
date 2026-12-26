// Kerem, skill 1, K24: the orb goes through an enemy: three tiny pops in rhythm round it. Three seeds.
import { AQUA, ramp, Ink, TAU, outCubic, rnd, chip, diamond } from "./_kit.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem arcane micro",
  desc: "Three tiny pops in quick succession at different offsets, each a diamond flash with a thin broken ring.",
  tags: ["kerem", "impact", "arcane", "sparkle"],
  size: [56, 56],
  origin: [28, 28],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed * 13);
  if (f >= N) return;
  const a0 = R(0, TAU), way = o.seed % 2 ? 1 : -1;
  for (let i = 0; i < 3; i++) {
    const k = f - i * 2, a = a0 + way * i * (TAU / 3) + R(-0.3, 0.3), far = R(8, 12), big = [1, 0.85, 1.15][i], cut = R(0, 1);
    const x = Math.round(Math.cos(a) * far), y = Math.round(Math.sin(a) * far);
    if (k < 0 || k > 4) continue;
    if (k > 0) {
      const r = (4 + 7 * outCubic(k / 4)) * big;
      ink.path((v) => [x + Math.cos(v * TAU) * r, y + Math.sin(v * TAU) * r], 90, (v) => (((v + cut) * 3) % 1 < 0.14 + k * 0.13 ? 0 : [0, C[5], C[4], C[3], C[2]][k]));
      for (let j = 0; j < 3; j++) {
        const b = cut * TAU + (j * TAU) / 3, d = (3 + 9 * outCubic(k / 4)) * big;
        if (k < 4) chip(ink, x + Math.cos(b) * d, y + Math.sin(b) * d, b, [0, 2.3, 1.8, 1][k], k < 3 ? [C[6], C[5], C[3]] : [C[4], C[3], C[2]]);
      }
    }
    const s = [3, 5, 3, 1][k];
    if (s) {
      diamond(ink, x, y, s, k < 2 ? [C[6], C[6], C[5]] : [C[5], C[4], C[3]]);
      if (k < 2) for (let q = s + 1; q <= s + 3; q++) for (const [dx, dy] of [[q, 0], [-q, 0], [0, q], [0, -q]]) ink.px(x + dx, y + dy, C[5]);
    }
  }
  ink.flush(p, C[3], [0.36, 0.42, 0.4, 0.4, 0.36, 0.34, 0.24, 0.14, 0.06][f]);
}
