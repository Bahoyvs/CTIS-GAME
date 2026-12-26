// Kerem, passive, K20: the spirit hits. Four frost-like diamonds sink down: slowed.
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, diamond, chip } from "./_kit.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem spirit hit",
  desc: "A small splash, then a cool ring of four frost-like diamonds drifting down.",
  tags: ["kerem", "spirit", "arcane"],
  size: [48, 48],
  origin: [24, 24],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;

  // ring: thin, flat, opens and breaks
  if (f > 0 && f < 6) {
    const r = 5 + 12 * outCubic(f / 5);
    ink.path((v) => [Math.cos(v * TAU) * r, -3 + Math.sin(v * TAU) * r * 0.62], 120, (v) => (f > 2 && (v * 4 + 0.5) % 1 < (f - 2) * 0.2 ? 0 : [0, C[5], C[4], C[3], C[2], C[2]][f]));
  }
  // splash
  if (f < 4) for (let i = 0; i < 6; i++) {
    const a = (i / 6) * TAU + 0.3, d = 3 + 10 * outCubic((f + 1) / 4);
    chip(ink, Math.cos(a) * d, Math.sin(a) * d * 0.8, a, [3.2, 2.8, 2, 1][f], [C[6], C[5], C[3]]);
  }
  if (f < 2) diamond(ink, 0, 0, [4, 2][f], [C[6], C[5]]);

  // four diamonds, one per quarter of the ring, sinking and shrinking
  if (f > 0) for (let i = 0; i < 4; i++) {
    const a = (i / 4) * TAU, x = Math.cos(a) * 15 * outCubic((f + 1) / 4), y = -3 + Math.sin(a) * 11 * outCubic((f + 1) / 4) + f * f * (i % 2 ? 0.1 : 0.17);
    const s = f < 6 ? 3 : f < 8 ? 2 : 1;
    for (let j = -s - 1; j <= s + 1; j++) for (let k = -s; k <= s; k++) {
      const d = Math.abs(k) + Math.abs(j) * (s / (s + 1));
      if (d <= s) ink.px(Math.round(x) + k, Math.round(y) + j, f > 6 ? (d < 1 ? C[4] : C[2]) : d > s - 1 ? (k + j < 0 ? C[5] : C[3]) : d < 1 ? C[6] : C[2]);
    }
  }
  ink.flush(p, C[3], [0.42, 0.36, 0.28, 0.24, 0.2, 0.18, 0.14, 0.1, 0.05][f]);
}
