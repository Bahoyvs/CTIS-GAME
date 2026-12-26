// Kerem, ultimate, K35: an enemy on fire. Origin: the enemy's feet, for a body 56 px tall; the game sizes it to the enemy.
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";
import { flame, lick } from "./_flame.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 18;

export const meta = {
  name: "Kerem ignite",
  desc: "Small cyan-blue flames clinging to an enemy's feet and shoulders with two rising embers; the middle stays clear.",
  tags: ["kerem", "fire", "status", "loop"],
  size: [60, 72],
  origin: [30, 62],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink();
  // [x, y, height, width, phase, lean]
  for (const [x, y, h, w, ph, lean] of [[-13, -33, 11, 2.7, 0.1, -2], [14, -34, 12, 2.8, 0.55, 2], [-9, -36, 6, 1.8, 0.7, 0], [-6, -1, 7, 2.2, 0.4, 0], [6, 0, 8, 2.3, 0.85, 1], [-15, 1, 15, 3.4, 0, -2], [15, 1, 13, 3.2, 0.5, 2], [-10, 3, 9, 2.6, 0.25, -1], [10, 3, 11, 2.8, 0.75, 1]])
    flame(ink, x, y, h * lick((u + ph) % 1, ph * 9), w, (u * 2 + ph) % 1, C, V, { lean });
  for (const [x, y0, ph] of [[-19, -14, 0], [19, -20, 0.5]]) {
    const q = (u + ph) % 1, X = x + Math.sin(q * TAU) * 2, Y = y0 - q * 24;
    if (q > 0.86) continue;
    const c = C[q < 0.4 ? 5 : q < 0.65 ? 4 : 3];
    ink.px(X, Y, c); if (q < 0.6) { ink.px(X + 1, Y, C[4]); ink.px(X, Y + 1, C[3]); }
  }
  ink.flush(p, C[3], 0.3);
}
