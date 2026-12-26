// Kerem, skill 2, K27: the afterimage behind an enemy being dragged or thrown. Option `dir` 0..15 turns it (16 angles, clockwise).
import { AQUA, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 6;

export const meta = {
  name: "Kerem pull streak",
  desc: "A short afterimage trail: thin streaks of uneven length that flicker behind a moving body.",
  tags: ["kerem", "trail", "directional", "loop"],
  size: [80, 80],
  origin: [40, 40],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink((o.dir / 16) * TAU);
  for (const [y0, x0, L, ph, w] of [[-15, -5, 20, 0, 0.6], [-9, -9, 26, 0.5, 1.1], [-2, -11, 25, 0.2, 0.6], [5, -10, 27, 0.75, 1.1], [13, -6, 19, 0.35, 0.6]]) {
    const len = L * (0.72 + 0.28 * Math.sin((u + ph) * TAU));
    ink.fill(-24, y0, 20, (x, y) => {
      const v = (x0 - x) / len;
      if (v < 0 || v > 1 || Math.abs(y - y0) > (w > 1 && v > 0.12 && v < 0.45 ? 1.1 : 0.6)) return 0;
      return v < 0.12 ? C[6] : v < 0.3 ? C[5] : v < 0.6 ? C[4] : v < 0.85 ? C[3] : C[2];
    });
  }
  ink.flush(p, C[3], 0.2);
}
