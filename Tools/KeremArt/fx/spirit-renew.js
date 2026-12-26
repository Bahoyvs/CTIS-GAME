// Kerem, passive, K21: the spirit’s time is renewed. Drawn over the wisp and moves with it.
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";
import { wisp } from "./_wisp.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem spirit renew",
  desc: "One ring closes round the wisp, it flashes brighter and a tiny sparkle rises.",
  tags: ["kerem", "spirit", "arcane"],
  size: [40, 48],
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
  if (f < 4) { // closing; its one gap shuts as it arrives
    const r = [15, 13, 10, 7.5][f], gap = [0.3, 0.2, 0.1, 0][f];
    ink.path((v) => [Math.cos(v * TAU - f * 0.7) * r, 1 + Math.sin(v * TAU - f * 0.7) * r], 160, (v) => (v < gap ? 0 : v > 0.8 ? C[6] : [C[3], C[4], C[5], C[6]][f]));
  }
  if (f === 3 || f === 4) wisp(ink, 0, 0, C, V, { hot: 1 });
  if (f >= 4) { // sparkle
    const k = f - 4, y = -13 - k * 1.8, s = [1, 3, 2, 1, 0][k];
    for (let i = 1; i <= s; i++) for (const [a, b] of [[i, 0], [-i, 0], [0, i], [0, -i]]) ink.px(a, y + b, i > 1 ? C[4] : C[5]);
    ink.px(0, y, k < 3 ? C[6] : C[4]);
  }
  ink.flush(p, C[3], [0.2, 0.26, 0.34, 0.46, 0.46, 0.34, 0.22, 0.14, 0.06][f]);
}
