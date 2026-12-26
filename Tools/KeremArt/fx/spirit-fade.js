// Kerem, passive, K18: the spirit runs out. Starts where spirit-idle is.
import { AQUA, VIOLET, ramp, Ink, chip } from "./_kit.js";
import { wisp, tri } from "./_wisp.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem spirit fade",
  desc: "The wisp folds back into a triangle, which breaks into three fading motes.",
  tags: ["kerem", "spirit", "arcane"],
  size: [40, 48],
  origin: [20, 26],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;
  if (f < 2) wisp(ink, 0, f, C, V, { size: [0.95, 0.72][f], hot: f * 0.6, blink: true });
  else if (f < 4) tri(ink, 0, 2, [7, 5][f - 2], [C[5], C[4]], f === 2 ? V : C[2]);
  else [-90, 30, 150].forEach((a, i) => {
    const r = (a * Math.PI) / 180, k = f - 3, d = 3 + k * 1.7;
    chip(ink, Math.cos(r) * d, 2 + Math.sin(r) * d - k * (0.5 + i * 0.25), r, 2.7 - k * 0.42, k < 3 ? [C[4], C[3], C[2]] : [C[3], C[2], C[1]]);
  });
  ink.flush(p, C[3], [0.24, 0.3, 0.32, 0.26, 0.2, 0.16, 0.12, 0.08, 0.04][f]);
}
