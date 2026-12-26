// Kerem, skill 2, K30: a thrown enemy hits a wall. Drawn flat on a wall that runs down to the right on screen (the room's
// walls lie at 45 degrees to the camera); mirrored for the other kind. Origin: the point that is hit.
import { AQUA, ramp, Ink, TAU, outCubic, outQuint, rnd, chip, clamp01 } from "./_kit.js";

const FPS = 30, N = 14;

export const meta = {
  name: "Kerem converge wall",
  desc: "A flat burst on a wall surface: light cracks radiate, linger and fade while debris falls.",
  tags: ["kerem", "impact", "wall", "crack"],
  size: [112, 128],
  origin: [56, 54],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 4 },
};

const W = (x, y) => [x * 0.707, y * 0.707 + x * 0.5]; // wall surface (x along it, y down) to screen

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed);
  if (f >= N) return;

  // cracks: jagged, forking, shot out in two frames, held, then healing from their tips
  const grow = outQuint((f + 1.4) / 3), heal = 1 - 0.55 * clamp01((f - 7) / 6), torn = clamp01((f - 8) / 5.5);
  for (let i = 0; i < 9; i++) {
    const a = (i / 9) * TAU + R(-0.2, 0.2), L = R(33, 54) * grow * heal, pts = [[0, 0]];
    for (let j = 1; j <= 4; j++) { const b = a + R(-0.34, 0.34); pts.push([pts[j - 1][0] + (Math.cos(b) * L) / 4, pts[j - 1][1] + (Math.sin(b) * L) / 4]); }
    const seg = (A, B, c, d = 0) => ink.path((v) => { const [x, y] = W(A[0] + (B[0] - A[0]) * v, A[1] + (B[1] - A[1]) * v); return [x, y + d]; }, 24, (v) => (torn && (v * 2 + 0.3) % 1 < torn * 0.9 ? 0 : c));
    for (let j = 0; j < 4; j++) {
      if (j < 2 && f < 9) seg(pts[j], pts[j + 1], C[f < 3 ? 4 : 2], 1);
      seg(pts[j], pts[j + 1], C[f < 3 ? 6 : f < 6 ? (j < 2 ? 6 : 5) : f < 9 ? (j < 2 ? 5 : 4) : f < 11 ? 3 : 2]);
    }
    if (i % 2 === 0) { const b = a + (i % 4 ? 0.8 : -0.8), q = pts[2]; seg(q, [q[0] + Math.cos(b) * L * 0.34, q[1] + Math.sin(b) * L * 0.34], C[f < 5 ? 5 : f < 9 ? 3 : 2]); }
  }
  // pressure ring, lying on the wall
  if (f < 7) {
    const r = 12 + 36 * outCubic((f + 1) / 7);
    for (const d of f < 2 ? [0, 1.7, 3.4] : f < 4 ? [0, 1.7] : [0]) ink.path((v) => W(Math.cos(v * TAU) * (r - d), Math.sin(v * TAU) * (r - d)), 360, (v) => (f > 2 && (v * 8 + 0.1) % 1 < (f - 2) * 0.17 ? 0 : d ? C[Math.max(2, 5 - f)] : C[[6, 6, 5, 4, 4, 3, 2][f]]));
  }
  // the hit itself: a hard faceted star
  if (f < 4) {
    const L = [27, 31, 19, 9][f];
    for (let y = -34; y <= 34; y++) for (let x = -24; x <= 24; x++) {
      const wx = x / 0.707, wy = (y - wx * 0.5) / 0.707, q = Math.sqrt(Math.abs(wx) / L) + Math.sqrt(Math.abs(wy) / L), d = (Math.abs(wx) + Math.abs(wy)) / (L * 0.5);
      if (q < 1.02 || d < 1) ink.px(x, y, f < 2 ? (q < 0.9 || d < 0.75 ? C[6] : C[5]) : d < 0.6 ? C[6] : C[4]);
    }
  }
  // debris: comes off the wall and drops, heavy
  if (f > 0) for (let i = 0; i < 11; i++) {
    const [x0, y0] = W(R(-26, 26), R(-22, 20)), u = f / (N - 1), late = R(0, 0.16), q = clamp01((u - late) / (1 - late)), vx = R(-15, 6), size = R(2.2, 4.4);
    const y = y0 - 12 * q + 62 * q * q, s = size * (1 - q ** 3);
    if (q > 0 && s > 0.7) chip(ink, x0 + vx * outCubic(q), Math.min(y, 68), i + q * R(-5, 5), s, i % 3 ? [C[q < 0.5 ? 4 : 3], C[1], C[0]] : [C[5], C[4], C[2]]);
  }
  ink.flush(p, C[3], [0.55, 0.55, 0.46, 0.4, 0.34, 0.3, 0.26, 0.22, 0.18, 0.14, 0.1, 0.07, 0.04, 0.02][f]);
}
