// Kerem, ultimate, K41: the bar is full. Origin: his feet. A heartbeat: two beats, then a rest.
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 27;

export const meta = {
  name: "Kerem singularity ready",
  desc: "A heartbeat on the floor: the ring under him contracts twice with a flash, then rests as a quiet broken ring.",
  tags: ["kerem", "ground", "ready", "loop"],
  size: [140, 76],
  origin: [70, 38],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

/** 0 at rest, 1 on the beat: lub at frame 2, dub at frame 9. */
export const beatAt = (f) => Math.max(...[2, 9].map((b) => { const d = (f - b + N) % N; return d === N - 1 ? 0.55 : d < 7 ? (1 - d / 7) ** 1.6 * (b === 9 ? 1 : 0.8) : 0; }));

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6) % N, u = f / N, b = beatAt(f), ink = new Ink(), R = 57 - 13 * b;
  const oval = (r, col, gap, n, spin, a = 1) => ink.path((v) => [Math.cos(v * TAU) * r, (Math.sin(v * TAU) * r) / 2], Math.ceil(r * 9), (v) => ((((v * n + spin) % 1) + 1) % 1 < gap ? 0 : C[col]), a);
  const hot = b > 0.6 ? 6 : b > 0.25 ? 5 : 4;
  for (let d = 0; d <= Math.round(b * 4) + 1; d++) oval(R - d, Math.max(3, hot - (d > 2 ? 2 : d > 0 ? 1 : 0)), b > 0.3 ? 0 : 0.14, 4, u);
  oval(R + 6, b > 0.3 ? 4 : 2, 0.4, 8, -u, 0.85);
  // the wave each beat sends out
  for (const s of [2, 9]) { const d = f - s; if (d > 0 && d < 9) oval(46 + d * 2.5, d < 3 ? 5 : d < 6 ? 3 : 2, d * 0.09, 12, 0.3, 0.9); }
  // four diamonds on the ring
  for (let k = 0; k < 4; k++) { const a = (k / 4) * TAU, x = Math.cos(a) * R, y = (Math.sin(a) * R) / 2, z = b > 0.4 ? 5 : 3; for (let j = -z; j <= z; j++) for (let i = -z * 2; i <= z * 2; i++) if (Math.abs(i) / 2 + Math.abs(j) <= z) ink.px(x + i, y + j, C[Math.abs(i) / 2 + Math.abs(j) > z - 1 ? hot : b > 0.4 ? 6 : 2]); }
  ink.flush(p, C[3], 0.2 + 0.4 * b);
}
