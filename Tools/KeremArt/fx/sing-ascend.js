// Kerem, ultimate, K37: he becomes the singularity. Origin: the middle of his body. It ends where sing-aura begins.
import { AQUA, VIOLET, ramp, Ink, TAU, outCubic, rnd, clamp01, chip } from "./_kit.js";
import { ORBITS, orbit, orbitPoint } from "./_halo.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 24, SWALLOW = 12, BURST = 14;

export const meta = {
  name: "Kerem singularity ascend",
  desc: "Streaks spiral into his chest, a black-violet sphere swallows it for two frames, then it bursts into a halo of rings and floating shards.",
  tags: ["kerem", "transform", "arcane", "implosion"],
  size: [196, 184],
  origin: [98, 94],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 6 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed), Y = -4;
  if (f >= N) return;

  if (f < BURST) {
    const pull = clamp01((f + 1) / SWALLOW);
    // streaks on spiral paths, thicker and brighter as they close in
    for (let i = 0; i < 22; i++) {
      const a0 = (i / 22) * TAU + R(-0.12, 0.12), r0 = R(58, 82), late = R(0, 0.35), q = clamp01((pull - late) / (1 - late)) ** 1.5, tail = 0.26 + 0.12 * (1 - q);
      if (q <= 0 || q >= 1) continue;
      const at = (v) => { const r = r0 * (1 - v) + 5, a = a0 + v * 2.5; return [Math.cos(a) * r, Y + Math.sin(a) * r * 0.86]; };
      for (const d of i % 2 ? [0] : [0, 1]) ink.path((v) => { const [x, y] = at(Math.max(0, q - v * tail)); return [x, y + d]; }, 80, (v) => (v < 0.15 ? C[6] : v < 0.4 ? C[5] : v < 0.7 ? C[4] : C[3]));
    }
    for (let k = 0; k < 2; k++) { // rings closing round him
      const r = (k ? 66 : 84) * (1 - pull ** 1.4) + 13;
      if (f < SWALLOW) ink.path((v) => { const a = v * TAU; return [Math.cos(a) * r, Y + Math.sin(a) * r * 0.86]; }, 600, (v) => ((((v * 5 + (k ? f : -f) * 0.07) % 1) + 1) % 1 < 0.3 ? 0 : C[f < 5 ? 3 : 4]), 0.9);
    }
    const r = f < SWALLOW ? 2 + 7 * pull ** 2 : [19, 23][f - SWALLOW];
    for (let y = -r - 1; y <= r + 1; y++) for (let x = -r - 1; x <= r + 1; x++) {
      const d = Math.hypot(x, y);
      if (d <= r + 0.3) ink.px(x, Y + y, d > r - 1.2 ? (x + y < 2 ? C[6] : C[4]) : d > r - 2.6 && f >= SWALLOW ? C[1] : d > r * 0.6 ? V : C[0]);
    }
    return ink.flush(p, C[3], 0.2 + 0.25 * pull);
  }

  const k = f - BURST, u = (k + 1) / (N - BURST);
  // the burst: a white star, one frame of it filled, and a facet ring
  if (k < 3) {
    const L = [66, 78, 40][k], T = [20, 9, 4][k];
    for (let y = -L; y <= L; y++) for (let x = -L; x <= L; x++) {
      const s = Math.sqrt(Math.abs(x) / L) + Math.sqrt(Math.abs(y) / L), c = Math.abs(x) / T + Math.abs(y) / (T * 1.3);
      if (s < 1 || c < 1) ink.px(x, Y + y, k < 2 ? (s < 0.88 || c < 0.8 ? C[6] : C[5]) : C[5]);
    }
  }
  const r = 24 + 58 * outCubic(u * 1.3), w = [6, 4.6, 3.2, 2.4, 1.6, 1, 1, 0.8, 0.8, 0.8][k];
  if (k < 8) for (let d = 0; d < w; d += 1) ink.path((v) => { const a = v * TAU, m = 1 + 0.05 * Math.sin(a * 9); return [Math.cos(a) * (r - d) * m, Y + Math.sin(a) * (r - d) * 0.86 * m]; }, 700, (v) => ((v * 9) % 1 < (k - 1) * 0.12 ? 0 : C[Math.max(2, (k < 2 ? 6 : k < 4 ? 5 : 4) - (d >= 2 ? 1 : 0) - (k > 5 ? 1 : 0))]));
  // his rings snap open to their places
  const s = 0.4 + 0.6 * outCubic(u * 1.6);
  for (const j of [0, 1]) for (const front of [false, true]) {
    const O = ORBITS[j], near = O[5];
    ink.path((v) => { const [x, y] = orbitPoint(O, v * TAU); return [x * s, Y + (y - Y) * s]; }, 480, (v) => (Math.sin(v * TAU) * near > 0 !== front ? 0 : ((v * 3) % 1) < 0.09 ? 0 : front ? C[k < 3 ? 6 : 5] : k > 1 ? C[3] : 0));
  }
  // shards thrown out, then caught by the orbit
  for (let i = 0; i < 15; i++) {
    const a = (i / 15) * TAU + R(-0.15, 0.15), kept = i % 3 === 0, far = kept ? 60 : R(52, 82), d = 12 + (far - 12) * outCubic(u * 1.4), z = kept ? 4.4 : 5 * (1 - u ** 2);
    chip(ink, Math.cos(a) * d, Y + 6 + Math.sin(a) * d * (kept ? 0.62 : 0.85), a + k * 0.35, z, k < 4 ? [C[6], C[5], C[3]] : [C[5], C[4], C[2]]);
  }
  ink.flush(p, C[3], [0.6, 0.55, 0.45, 0.38, 0.34, 0.32, 0.3, 0.3, 0.3, 0.3][k]);
}
