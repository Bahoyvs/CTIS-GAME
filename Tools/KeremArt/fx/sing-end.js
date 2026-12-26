// Kerem, ultimate, K44: Ultimate Mode is over. Origin: the middle of his body. Starts from sing-aura's rings.
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, clamp01, chip, outCubic } from "./_kit.js";
import { ORBITS, orbit, orbitPoint, disc } from "./_halo.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 15, CRACK = 4;

export const meta = {
  name: "Kerem singularity end",
  desc: "The rings slow, crack, and fall as shards that dissolve before they touch the floor; the disc behind him shuts.",
  tags: ["kerem", "arcane", "end"],
  size: [144, 144],
  origin: [72, 74],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 2 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed);
  if (f >= N) return;
  // only its ring is left of the disc, closing to a point: the drawing is over him now
  const shut = 25 * (1 - outCubic((f + 1) / 9));
  if (shut > 1.5) ink.path((v) => [Math.cos(v * TAU) * shut, -17 + Math.sin(v * TAU) * shut], 260, (v) => ((v * 6) % 1 < 0.2 + f * 0.05 ? 0 : C[f < 4 ? 4 : 3]), 0.9);
  if (f < CRACK) {
    for (const k of [0, 1]) for (const front of [false, true]) orbit(ink, C, k, 0.02 * outCubic((f + 1) / CRACK), front, f * 0.05);
    for (const O of ORBITS) for (let i = 0; i < 9; i++) if (f > 0) { // cracks: short ticks across the rings
      const [x, y] = orbitPoint(O, ((i + 0.5) / 9) * TAU);
      ink.path((v) => [x + (v - 0.5) * 2, y + (v - 0.5) * (3 + f * 2.4)], 10, () => C[6]);
    }
    return ink.flush(p, C[3], 0.3);
  }
  const q = (f - CRACK + 1) / (N - CRACK);
  for (const O of ORBITS) for (let i = 0; i < 18; i++) {
    const a = ((i + 0.5) / 18) * TAU, [x, y] = orbitPoint(O, a), late = R(0, 0.25), v = clamp01((q - late) / (1 - late)), room = 40 - y, fall = Math.min(room, R(26, 46)) * v * v, s = R(2.2, 3.9) * (1 - v) ** 0.6, behind = Math.sin(a) * O[5] < 0;
    if (v >= 1 || s < 0.6) continue;
    chip(ink, x * (1 + 0.08 * v), y + fall, a + Math.PI / 2 + v * R(-3, 3), s, v < 0.3 ? [C[behind ? 4 : 6], C[behind ? 3 : 5], C[2]] : v < 0.65 ? [C[4], C[3], C[2]] : [C[3], C[2], C[1]]);
  }
  ink.flush(p, C[3], 0.28 * (1 - q));
}
