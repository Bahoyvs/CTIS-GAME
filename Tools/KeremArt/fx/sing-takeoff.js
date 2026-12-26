// Kerem, ultimate, K32: he launches. Origin: his feet.
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, rnd, clamp01, chip } from "./_kit.js";
import { flame } from "./_flame.js";
import { tri } from "./_ground.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 12, GO = 4;

export const meta = {
  name: "Kerem singularity takeoff",
  desc: "The floor is squeezed inward for four frames, then a column of light and rising triangular flames kicks up.",
  tags: ["kerem", "burst", "launch", "fire"],
  size: [172, 192],
  origin: [86, 148],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 3 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed);
  if (f >= N) return;
  const oval = (r, col, al, gap = 0) => ink.path((v) => [Math.cos(v * TAU) * r, (Math.sin(v * TAU) * r) / 2], Math.ceil(r * 9), (v) => ((v * 6 + 0.15) % 1 < gap ? 0 : col), al);

  if (f < GO) {
    const r = [68, 50, 32, 17][f];
    for (let y = -r / 2; y <= r / 2; y++) for (let x = -r; x <= r; x++) if (Math.hypot(x, y * 2) < r - 1) ink.px(x, y, V, 0.3 + f * 0.13);
    oval(r, C[6 - (f < 1 ? 1 : 0)], 1); oval(r * 1.22, C[4], 0.8, 0.3); if (f < 3) oval(r * 1.45 > 72 ? 72 : r * 1.45, C[2], 0.8, 0.5);
    for (let i = 0; i < 14; i++) { // the floor's own lines dragged in
      const a = (i / 14) * TAU + R(-0.1, 0.1), r0 = Math.min(72, r * R(1.35, 1.7)), r1 = r * 1.04;
      ink.path((v) => [Math.cos(a) * (r0 + (r1 - r0) * v), (Math.sin(a) * (r0 + (r1 - r0) * v)) / 2], 40, (v) => (v > 0.6 ? C[5] : C[3]));
    }
    return ink.flush(p, C[3], 0.2 + f * 0.1);
  }

  const k = f - GO, u = (k + 1) / (N - GO);
  // the ring thrown back out, and scorch rays
  const rr = 20 + 52 * outCubic(u * 1.1);
  for (const d of k < 3 ? [0, 1.4, 2.8] : [0]) oval(rr - d, C[[6, 5, 5, 4, 4, 3, 3, 2][k]], 1, k < 3 ? 0 : (k - 2) * 0.17);
  // the column: hard bands of light, thinning to a thread that is pulled up after him
  const w = [19, 17, 12.5, 8.5, 5.5, 3.2, 1.6, 0.7][k], top = -[96, 132, 140, 140, 140, 140, 140, 140][k], foot = -[0, 0, 0, 2, 12, 34, 62, 96][k];
  for (let y = top; y <= foot; y++) {
    const v = (foot - y) / (foot - top), h = w * (1 - v) ** 0.45 * (1 + 0.35 * Math.max(0, 1 - v * 7) * (k < 3 ? 1 : 0)) + Math.sin(y * 0.33 + k * 2.1) * (k > 1 ? 0.8 : 0.3);
    for (let x = -Math.round(h); x <= Math.round(h); x++) {
      const e = Math.abs(x) / Math.max(1, h);
      ink.px(x, y, e < 0.42 ? C[k < 5 ? 6 : 5] : e < 0.66 ? C[5] : e < 0.86 ? C[4] : C[3], k < 2 ? 0.94 : 0.85);
    }
  }
  // triangular flames climbing round it, each a two-sided blade
  for (let i = 0; i < 13; i++) {
    const a = (i / 13) * TAU + R(-0.2, 0.2), late = R(0, 0.22), q = clamp01((u - late) / (1 - late)), far = R(20, 34), h0 = R(24, 46), up = R(30, 84);
    if (q <= 0) continue;
    const x = Math.cos(a) * far * (0.75 + 0.35 * q), y = (Math.sin(a) * far) / 2 - up * outCubic(q), h = h0 * (1 - q ** 1.8) * (k < 1 ? 0.7 : 1), wd = 4.6 * (1 - q * 0.7);
    if (h < 3) continue;
    const c = q < 0.35 ? [6, 4] : q < 0.65 ? [5, 3] : [4, 2];
    tri(ink, [x, y - h], [x - wd, y], [x + 0.5, y + 3], C[c[0]]); tri(ink, [x, y - h], [x + wd, y], [x + 0.5, y + 3], C[c[1]]);
  }
  for (let i = 0; i < 12; i++) flame(ink, Math.cos((i / 12) * TAU) * (22 + 20 * u), Math.sin((i / 12) * TAU) * (11 + 10 * u), R(12, 22) * (1 - u) * 1.2, 3.4, (k / 8 + i * 0.3) % 1, C, V, { heat: k < 1 ? 2 : 1 });
  for (let i = 0; i < 8; i++) { const a = R(0, TAU), q = u; chip(ink, Math.cos(a) * (26 + 40 * outCubic(q)), Math.sin(a) * (13 + 18 * outCubic(q)) - 60 * q * (1.5 - q), a + k, 3.4 * (1 - q), [C[6], C[4], C[2]]); }
  ink.flush(p, C[3], [0.55, 0.5, 0.42, 0.34, 0.26, 0.18, 0.1, 0.05][k]);
}
