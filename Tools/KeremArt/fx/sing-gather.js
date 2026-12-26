// Kerem, ultimate, K42: the breath before the nova. Origin: the middle of his body, FEET px above the floor.
// Option `part`: "ground", "front" or "all".
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, clamp01 } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 11, FEET = 31;

export const meta = {
  name: "Kerem singularity gather",
  desc: "Rings shrink into him, the floor goes dark in an ellipse, thin lines race inward, and then one silent black frame with a white rim.",
  tags: ["kerem", "implosion", "charge"],
  size: [220, 220],
  origin: [110, 110],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 8, part: "all" },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), G = new Ink(), F = new Ink(), R = rnd(o.seed);
  if (f >= N) return;
  const last = f === N - 1, q = clamp01((f + 1) / (N - 1));
  // the floor loses its light
  const r0 = last ? 40 : 96 - 30 * q ** 2;
  for (let y = -48; y <= 48; y++) for (let x = -96; x <= 96; x++) { const d = Math.hypot(x, y * 2); if (d < r0) G.px(x, FEET + y, d < r0 * 0.6 ? C[0] : V, last ? 0.85 : (0.2 + 0.5 * q) * (d < r0 * 0.6 ? 1 : 0.7)); }
  if (last) {
    const r = 34;
    for (let y = -r - 2; y <= r + 2; y++) for (let x = -r - 2; x <= r + 2; x++) { const d = Math.hypot(x, y); if (d <= r + 0.3) F.px(x, y, d > r - 1.3 ? C[6] : d > r - 2.6 ? C[1] : "#020409"); }
    G.path((v) => [Math.cos(v * TAU) * 41, FEET + (Math.sin(v * TAU) * 41) / 2], 380, () => C[5]);
  } else {
    // rings: on the floor and round his body, faster and faster
    for (const [s, k] of [[0, 1], [0.22, 0.8], [0.45, 0.62]]) {
      const v = clamp01((q - s) / (1 - s)) ** 1.7, r = 98 * k * (1 - v) + 9;
      if (q <= s) continue;
      const col = q < 0.4 ? 4 : q < 0.75 ? 5 : 6;
      for (const d of [0, 1.2]) G.path((w) => [Math.cos(w * TAU) * (r + d), FEET + (Math.sin(w * TAU) * (r + d)) / 2], 800, () => C[d ? col - 1 : col]);
      F.path((w) => { const a = w * TAU; return [Math.cos(a) * r, Math.sin(a) * r]; }, 800, (w) => (((w * 6 + s * 3 + f * 0.05) % 1) < 0.35 ? 0 : C[col - 1]), 0.9);
    }
    for (let i = 0; i < 40; i++) { // lines racing in
      const a = (i / 40) * TAU + R(-0.07, 0.07), late = R(0, 0.45), v = clamp01((q - late) / (1 - late)) ** 1.4, r1 = R(72, 98), h = r1 * (1 - v) + 11, L = R(12, 34) * (0.5 + v) * (h / r1 + 0.25);
      if (v <= 0 || v >= 1) continue;
      F.path((w) => [Math.cos(a) * Math.min(99, h + L * w), Math.sin(a) * Math.min(99, h + L * w)], 50, (w) => C[w < 0.25 ? 6 : w < 0.6 ? 5 : 3]);
    }
    const c = 4 + 8 * q ** 2;
    for (let y = -c - 1; y <= c + 1; y++) for (let x = -c - 1; x <= c + 1; x++) { const d = Math.hypot(x, y); if (d <= c + 0.3) F.px(x, y, d > c - 1.2 ? C[6] : C[0]); }
  }
  if (o.part !== "front") G.flush(p, C[3], last ? 0.2 : 0.3 * q);
  if (o.part !== "ground") F.flush(p, C[3], last ? 0.7 : 0.2 + 0.3 * q);
}
