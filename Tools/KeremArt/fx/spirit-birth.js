// Kerem, passive, K18: a spirit is let out of the dead enemy. Ends exactly where spirit-idle begins.
import { AQUA, VIOLET, ramp, Ink, outCubic, chip } from "./_kit.js";
import { wisp, tri } from "./_wisp.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 11;

export const meta = {
  name: "Kerem spirit birth",
  desc: "A triangle of light opens from a point, unfolds into a small wisp and the wisp hops up.",
  tags: ["kerem", "spirit", "arcane"],
  size: [40, 52],
  origin: [20, 28],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;
  const y0 = 12; // it starts down here and hops up to 0
  if (f === 0) for (const [i, j] of [[0, 0], [1, 0], [-1, 0], [0, 1], [0, -1], [0, -2]]) ink.px(i, y0 + j, C[6]);
  else if (f < 4) tri(ink, 0, y0, [0, 5, 9, 11][f], f < 3 ? [C[6], C[6]] : [C[6], C[5]], f < 3 ? C[5] : V);
  // the triangle's three sides fold out and fall away
  if (f >= 4 && f < 9) for (const a of [-90, 30, 150]) {
    const r = (a * Math.PI) / 180, d = 9 + 9 * outCubic((f - 3) / 5);
    chip(ink, Math.cos(r) * d * 0.9, y0 + Math.sin(r) * d * 0.6 + (f - 4) * 0.8, r, 3.4 - (f - 4) * 0.6, f < 6 ? [C[6], C[5], C[3]] : [C[4], C[3], C[2]]);
  }
  if (f >= 4) {
    const y = [9, 2, -4, -6, -5, -2, 0][f - 4];
    wisp(ink, 0, y, C, V, { phase: (f - N) / 36, size: [0.6, 0.85, 1, 1, 1, 1, 1][f - 4], hot: f < 7 ? 1 - (f - 4) * 0.25 : 0 });
  }
  ink.flush(p, C[3], f < 4 ? 0.42 : 0.3);
}
