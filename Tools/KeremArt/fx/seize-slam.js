// Kerem, primary attack released, K10: the enemy is driven into the floor. Origin: the point of impact.
// Option `part`: "ground" (crack and shock ring, under everybody), "front" (streak, flash, chips), or "all".
import { AQUA, ramp, Ink, TAU, outCubic, outQuint, rnd, chip } from "./_kit.js";

const FPS = 30, N = 14, HIT = 2;

export const meta = {
  name: "Kerem seize slam",
  desc: "A two-frame vertical streak, an impact flash, a diamond-shaped crack of light on the floor, a 2:1 shock ring racing out and stone chips rimmed in aquamarine hopping and falling.",
  tags: ["kerem", "impact", "ground", "slam"],
  size: [128, 128],
  origin: [64, 88],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 4, part: "all" },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), h = f - HIT, R = rnd(o.seed);
  if (f >= N) return;
  const ground = new Ink(), front = new Ink();

  if (h >= 0) {
    // the crack: a jagged 2:1 diamond with a split running out of each corner
    const c = [C[6], C[6], C[5], C[5], C[4], C[4], C[3], C[3], C[2], C[2], C[2], C[1]][h], r = 27 * outQuint((h + 1.5) / 4);
    const V = [];
    for (let k = 0; k < 16; k++) {
      const s = k / 4, i = Math.floor(s), q = s - i, A = [[1, 0], [0, 1], [-1, 0], [0, -1]], a = A[i], b = A[(i + 1) % 4], j = k % 4 ? R(0.84, 1.14) : 1.1;
      V.push([(a[0] + (b[0] - a[0]) * q) * r * j, ((a[1] + (b[1] - a[1]) * q) * r * j) / 2]);
    }
    const shut = h < 7 ? 1 : 1 - (h - 6) / 6; // it heals from the ends of each stretch
    for (let k = 0; k < 16; k++) {
      const [a, b] = [V[k], V[(k + 1) % 16]];
      ground.path((u) => [a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u], 24, (u) => (Math.abs(u - 0.5) * 2 <= shut ? c : 0));
      if (h < 4) ground.path((u) => [a[0] + (b[0] - a[0]) * u, 1 + a[1] + (b[1] - a[1]) * u], 24, () => (h < 2 ? C[5] : C[3]));
    }
    for (let k = 0; k < 16; k += 2) {
      const [x, y] = V[k], L = (k % 4 ? 0.38 : 0.62) * outCubic((h + 1) / 3) * shut, w = R(-3, 3);
      ground.path((u) => [x * (1 + L * u) + Math.sin(u * 5 + k) * 1.2, y * (1 + L * u) + w * u * 0.5], 30, () => c);
    }
    // the shock ring
    if (h <= 8) {
      const rr = 12 + 38 * outCubic((h + 1) / 9), col = [C[6], C[6], C[5], C[5], C[4], C[4], C[3], C[3], C[2]][h];
      for (const d of h < 3 ? [0, 1.6, 3] : h < 6 ? [0, 1.6] : [0])
        ground.path((v) => [Math.cos(v * TAU) * (rr - d), (Math.sin(v * TAU) * (rr - d)) / 2], 480, (v) => (h < 6 || (v * 8 + 0.1) % 1 < 1 - (h - 5) * 0.2 ? (d > 2 ? C[3] : d ? C[Math.max(2, 5 - Math.floor(h / 2))] : col) : 0));
    }
  }

  // the streak: the whole height of the fall in two frames, then its tail is swallowed by the hit
  if (f < 3) {
    const y0 = [-62, -56, -26][f], y1 = [-14, 0, 0][f], w = [1.6, 2.7, 1.2][f];
    for (let y = y0; y <= y1; y++) for (let x = -4; x <= 4; x++) {
      const u = (y - y0) / (y1 - y0), half = w * u ** 0.7;
      if (Math.abs(x) <= half + 0.2) front.px(x, y, Math.abs(x) < 0.6 || Math.abs(x) < half - 1.2 ? (u > 0.35 ? C[6] : C[5]) : u > 0.4 ? C[5] : C[3]);
    }
    for (const x of [-9, 8]) for (let y = y0 + 16; y < y1 - 8; y++) if (f < 2) front.px(x, y, y > y1 - 20 ? C[4] : C[2]);
  }
  // the flash: a wide 2:1 star, white for two frames
  if (h >= 0 && h < 4) {
    const L = [30, 34, 22, 12][h], T = [9, 7, 4, 2][h];
    for (let y = -20; y <= 20; y++) for (let x = -L; x <= L; x++) {
      const ax = Math.abs(x), ay = Math.abs(y), star = Math.sqrt(ax / L) + Math.sqrt(ay / (L * 0.55)), core = ax / (T * 1.9) + ay / T;
      if (star <= 1 || core <= 1) front.px(x, y, h < 2 ? (star < 0.82 || core < 0.8 ? C[6] : C[5]) : h === 2 ? (core < 0.7 ? C[6] : C[4]) : C[3]);
    }
  }
  // stone chips: thrown up and out, heavy, one small hop, then they shrink away
  if (h >= 1) for (let i = 0; i < 9; i++) {
    const a = (i / 9) * TAU + R(-0.2, 0.2), out = R(18, 38), up = R(16, 30) * (i % 3 ? 1 : 1.25), size = R(2.2, 3.7), spin = R(-5, 5), q = h / (N - HIT);
    const land = R(0.55, 0.72), x = Math.cos(a) * out * outCubic(q * 1.1), gy = (Math.sin(a) * out * outCubic(q * 1.1)) / 2;
    const hop = q < land ? 4 * up * (q / land) * (1 - q / land) : 14 * Math.max(0, (q - land) * (land + 0.24 - q)) * 9;
    const s = size * (q < land ? 1 : 1 - ((q - land) / (1 - land)) * 0.75);
    chip(front, x, gy - hop, a + spin * Math.min(q, land), s, [q < 0.55 ? C[5] : C[3], C[1], C[0]]);
  }
  if (o.part !== "front") ground.flush(p, C[3], h < 0 ? 0 : 0.42 * (1 - h / 13));
  if (o.part !== "ground") front.flush(p, C[3], [0.4, 0.45, 0.6, 0.5, 0.35, 0.2][f] ?? 0.1);
}
