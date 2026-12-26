// Kerem, skill 1, K25: the orb runs out of range and falls into itself. Starts at the size it has in flight.
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, chip } from "./_kit.js";
import { sphere, ring } from "./_orb.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 12, HOLD = 3;

export const meta = {
  name: "Kerem arcane collapse",
  desc: "The orb shrinks sharply into its core, holds one near-dark frame with a bright rim, then lets go of a clean ring and eight shards spiralling out.",
  tags: ["kerem", "arcane", "implosion", "fizzle"],
  size: [88, 88],
  origin: [44, 44],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;

  if (f < HOLD) {
    const r = [12, 8, 5][f], rr = [19, 13, 8][f];
    for (const s of [-1, 1]) ring(ink, 0, 0, rr, 0.32, s * 0.55, s * f, false, [C[4], C[2]]);
    sphere(ink, 0, 0, r, C, V, f * 0.2, 0.9 - f * 0.3);
    for (const s of [-1, 1]) ring(ink, 0, 0, rr, 0.32, s * 0.55, s * f, true, [C[6], C[4]]);
    for (let i = 0; i < 6; i++) { // what was round it is dragged in
      const a = (i / 6) * TAU + f * 0.7, d = [28, 20, 12][f];
      ink.path((v) => [Math.cos(a + v * 0.3) * (d + v * 7), Math.sin(a + v * 0.3) * (d + v * 7)], 14, (v) => (v < 0.5 ? C[4] : C[2]));
    }
    return ink.flush(p, C[3], [0.3, 0.26, 0.2][f]);
  }
  if (f === HOLD) { // the held breath: nearly nothing but a rim
    for (let y = -5; y <= 5; y++) for (let x = -5; x <= 5; x++) {
      const d = Math.hypot(x, y);
      if (d <= 4.6) ink.px(x, y, d > 3.6 ? C[6] : C[0]);
    }
    return ink.flush(p, C[3], 0.1);
  }

  const k = f - HOLD - 1, u = (k + 1) / (N - HOLD - 1), r = 5 + 22 * outCubic(u);
  const col = [C[6], C[6], C[5], C[4], C[4], C[3], C[2], C[2]][k];
  for (const d of k < 2 ? [0, 1, 2] : k < 4 ? [0, 1] : [0])
    ink.path((v) => [Math.cos(v * TAU) * (r - d), Math.sin(v * TAU) * (r - d)], 320, (v) => (k > 4 && (v * 8 + k * 0.05) % 1 < (k - 4) * 0.24 ? 0 : d ? C[Math.max(2, 5 - k - (d - 1))] : col));
  for (let i = 0; i < 8; i++) { // eight shards on one spiral, each dragging a short curved tail
    const at = (q) => { const e = outCubic(q), a = (i / 8) * TAU + e * 1.7; return [Math.cos(a) * (8 + 31 * e), Math.sin(a) * (8 + 31 * e)]; };
    const [x, y] = at(u), [x0, y0] = at(u - 0.05);
    if (k < 6) ink.path((v) => at(Math.max(0, u - v * 0.2 * (1 - u * 0.6))), 16, (v) => (v < 0.4 ? C[k < 3 ? 4 : 3] : C[2]));
    const s = 4 * (1 - u ** 2 * 0.95);
    if (s > 0.8) chip(ink, x, y, Math.atan2(y - y0, x - x0), s, k < 3 ? [C[6], C[5], C[3]] : k < 6 ? [C[5], C[4], C[2]] : [C[4], C[3], C[2]]);
  }
  if (k < 2) { const L = [11, 6][k]; for (let y = -L; y <= L; y++) for (let x = -L; x <= L; x++) if (Math.sqrt(Math.abs(x) / L) + Math.sqrt(Math.abs(y) / L) < 1.02) ink.px(x, y, C[6]); }
  ink.flush(p, C[3], [0.5, 0.42, 0.32, 0.24, 0.18, 0.12, 0.08, 0.04][k]);
}
