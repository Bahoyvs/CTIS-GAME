// Kerem, ultimate, K31: where he is going to come down. On the floor.
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";
import { tri } from "./_ground.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 30;

export const meta = {
  name: "Kerem singularity target",
  desc: "Concentric broken rings turning against each other, four triangles pointing in, and a small dark eye that opens at the centre.",
  tags: ["kerem", "ground", "target", "arcane", "loop"],
  size: [200, 106],
  origin: [100, 53],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink();
  const at = (a, r) => [Math.cos(a) * r, (Math.sin(a) * r) / 2];
  // [radius, pieces, gap, direction, colors, alpha]
  for (const [r, n, gap, way, hot, body, al] of [[94, 3, 0.16, 1, 5, 4, 0.85], [91.5, 3, 0.2, 1, 3, 3, 0.7], [76, 6, 0.34, -1, 4, 3, 0.7], [54, 4, 0.22, 1, 5, 4, 0.8], [35, 12, 0.5, -1, 3, 3, 0.6]])
    ink.path((v) => at(v * TAU, r), Math.ceil(r * 9), (v) => { const g = (((v * n - way * u) % 1) + 1) % 1; return g < gap ? 0 : g > 0.86 ? C[hot] : C[body]; }, al);
  // four triangles, biting inwards twice a loop
  const bite = Math.max(0, Math.sin(u * TAU * 2)) ** 2 * 5;
  for (let k = 0; k < 4; k++) {
    const a = (k / 4) * TAU + TAU / 8, tip = at(a, 45 - bite), l = at(a - 0.15, 70 - bite), r = at(a + 0.15, 70 - bite), back = at(a, 64 - bite);
    tri(ink, tip, l, back, C[5], 0.85); tri(ink, tip, r, back, C[3], 0.8);
  }
  // the eye
  const open = 0.75 + 0.25 * Math.sin(u * TAU);
  for (let y = -11; y <= 11; y++) for (let x = -24; x <= 24; x++) {
    const h = 10 * open * (1 - (Math.abs(x) / 23) ** 1.6), d = h - Math.abs(y);
    if (Math.abs(x) > 23 || d < 0) continue;
    const iris = Math.hypot(x, y * 1.25);
    ink.px(x, y, d < 1 || Math.abs(x) > 21 ? C[y < 0 ? 5 : 3] : iris < 2 ? C[6] : iris < 5 ? V : iris < 6.6 ? C[4] : C[0], d < 1 ? 0.9 : 0.72);
  }
  ink.flush(p, C[3], 0.2);
}
