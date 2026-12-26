// Kerem, ultimate, part of K36 and K43: one thin ring that runs out to where the push really reaches. Those blasts are bigger
// than their drawings, so the game draws this at the skill's own radius (KeremGroundFx). `radius` in px.
import { AQUA, ramp, Ink, TAU, outCubic } from "./_kit.js";
import { ground } from "./_ground.js";

const FPS = 30, N = 13;

export const meta = {
  name: "Kerem singularity shock",
  desc: "A hard thin ring racing out over the floor to the blast's real edge, with short ticks behind it, breaking up as it stops.",
  tags: ["kerem", "ground", "ring"],
  size: [440, 320],
  origin: [220, 160],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, radius: 200 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), G = ground(0);
  if (f >= N) return;
  const r = o.radius * (0.25 + 0.75 * outCubic((f + 1) / 8)), torn = f < 6 ? 0 : (f - 5) / 8, n = Math.ceil(r * 8);
  const on = (r, a) => G(Math.cos(a) * r, Math.sin(a) * r), col = f < 3 ? 6 : f < 6 ? 5 : f < 9 ? 4 : 3;
  for (const d of f < 4 ? [0, 1.4, 2.8] : f < 8 ? [0, 1.4] : [0]) ink.path((v) => on(r - d, v * TAU), n, (v) => ((v * 24) % 1 < torn ? 0 : C[Math.max(1, col - (d > 2 ? 2 : d ? 1 : 0))]));
  for (let i = 0; i < 48; i++) {
    const a = ((i + 0.5) / 48) * TAU, L = (i % 2 ? 0.05 : 0.1) * o.radius * (1 - f / N);
    if (f < 10) ink.path((v) => on(r - 7 - L * v, a), 30, (v) => C[Math.max(1, col - (v < 0.4 ? 1 : 2))], 0.8);
  }
  ink.flush(p, C[3], 0.36 * (1 - f / N));
}
