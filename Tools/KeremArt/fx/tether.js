// Kerem, primary attack held, K08: the link from his hand to a seized enemy. One 64 px tile; the enemy is to the right.
import { AQUA, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 18, W = 64;

export const meta = {
  name: "Kerem tether",
  desc: "Two thin strands braid round an unseen axis while bright knots run from the enemy (right) back to Kerem (left). Tiles horizontally.",
  tags: ["kerem", "beam", "tile", "loop"],
  size: [W, 24],
  origin: [0, 12],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink();
  const ph = (x) => (x / 32 + u) * TAU; // the braid slides left, one twist per loop
  // the strand at the back first, so the front one crosses over it
  for (const front of [0, 1]) for (const s of [-1, 1])
    ink.path((v) => [v * W, Math.sin(ph(v * W)) * 4 * s], W * 4, (v) => {
      const near = Math.cos(ph(v * W)) * s > 0;
      return near === !!front && v < 1 ? (near ? C[4] : C[2]) : 0;
    });
  for (let k = 0; k < 2; k++) {
    const x = Math.round((((k / 2 - u) % 1) + 1) % 1 * W);
    for (let i = 3; i <= 8; i++) ink.px(x + i, 0, i < 6 ? C[4] : C[3]); // a short streak behind it, towards the enemy
    for (let j = -2; j <= 2; j++) for (let i = -2; i <= 2; i++) if (Math.abs(i) + Math.abs(j) <= 2) ink.px(x + i, j, Math.abs(i) + Math.abs(j) < 2 ? C[6] : C[5]);
  }
  ink.flush(p, C[3], 0.32, { wrap: W });
}
