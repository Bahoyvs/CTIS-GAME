// Kerem, skill 2, K26: where Convergence will line enemies up. A guide only. Ported to KeremGroundFx.
import { AQUA, ramp, Ink, TAU } from "./_kit.js";
import { ground, LEN } from "./_ground.js";

const FPS = 30, N = 24, HALF = 30, STEP = 32;

export const meta = {
  name: "Kerem converge preview",
  desc: "A faint thin lane on the floor with small chevrons flowing toward its center line.",
  tags: ["kerem", "telegraph", "ground", "lane", "loop"],
  size: [400, 100],
  origin: [200, 50],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink(), G = ground(o.dir), E = LEN / 2;
  for (const s of [-1, 1]) {
    // edges: long dashes, one per step, so the middle tiles
    ink.path((v) => G(-E + v * LEN, s * HALF), 420, (v) => ((v * LEN) % STEP < 22 ? C[3] : 0), 0.42);
    // chevrons: from the edge to the centre line, fading in and out on the way
    for (let i = 0; i < LEN / STEP; i++) {
      const q = (u + (i % 2) * 0.5) % 1, a = -E + (i + 0.5) * STEP, at = s * (HALF - 5 - q * (HALF - 11)), alpha = Math.sin(q * Math.PI) * 0.62;
      for (const w of [-1, 1]) ink.path((v) => G(a + w * v * 6, at + s * v * 6), 10, () => C[4], alpha);
    }
  }
  ink.path((v) => G(-E + v * LEN, 0), 420, (v) => ((v * LEN + 4) % 16 < 5 ? C[4] : 0), 0.5);
  for (const e of [-1, 1]) for (const s of [-1, 1]) ink.path((v) => G(e * (E + 6 - 6 * v), s * HALF * v), 30, () => C[3], 0.42);
  ink.flush(p, C[3], 0);
}
