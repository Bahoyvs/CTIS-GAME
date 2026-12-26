// Kerem, passive, K20: the spirit jumping to its next enemy. Option `dir` 0..15 turns it (16 angles, clockwise).
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 9;

export const meta = {
  name: "Kerem spirit dash",
  desc: "The wisp stretched into a comet with a thin fading ribbon.",
  tags: ["kerem", "spirit", "arcane", "projectile", "directional", "loop"],
  size: [48, 48],
  origin: [24, 24],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink((o.dir / 16) * TAU);
  const up = ink.cs >= -0.01 ? -1 : 1; // the lit side is the one nearer the top of the screen

  // ribbon: one thin wave running back, darker and thinner towards its end
  ink.fill(-9, 0, 14, (x, y) => {
    if (x > -2 || x < -20) return 0;
    const v = (-2 - x) / 18, c = Math.sin((x / 18 + u) * TAU) * 2.6 * v, slope = Math.cos((x / 18 + u) * TAU) * 0.9 * v;
    if (Math.abs(y - c) / Math.sqrt(1 + slope * slope) > (v < 0.45 ? 1.05 : 0.6)) return 0;
    return v < 0.3 ? C[4] : v < 0.65 ? C[3] : C[2];
  });

  // body: a long teardrop, round at the front
  ink.fill(3, 0, 11, (x, y) => {
    const r = x > 7 ? Math.sqrt(Math.max(0, 4.6 ** 2 - (x - 7) ** 2)) : 4.6 * Math.max(0, (x + 8) / 15) ** 0.8;
    if (x > 11.6 || x < -8 || Math.abs(y) > r + 0.1) return 0;
    const rim = r - Math.abs(y) < 1.1 || x > 10.4;
    if (rim) return x > 8 ? C[6] : y * up > 0 ? C[5] : C[4];
    if (Math.abs(x - 7) + Math.abs(y) < 1.3) return Math.abs(x - 7) + Math.abs(y) < 0.6 ? C[6] : C[5];
    return x < -1 ? C[2] : V;
  });
  ink.flush(p, C[3], 0.32);
}
