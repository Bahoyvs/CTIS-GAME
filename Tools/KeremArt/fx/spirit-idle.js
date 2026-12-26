// Kerem, passive, K19: the spirit waiting on an enemy. Up to 8 at once, so it stays small and its glow is 2 px.
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";
import { wisp } from "./_wisp.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 36;

export const meta = {
  name: "Kerem spirit idle",
  desc: "A dark-cored teardrop wisp with a bright rim, a diamond eye-glint that blinks and a short curling tail, bobbing gently.",
  tags: ["kerem", "spirit", "arcane", "loop"],
  size: [28, 32],
  origin: [14, 21],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6) % N, u = f / N, ink = new Ink();
  wisp(ink, 0, Math.sin(u * TAU) * 1.6, C, V, { phase: u, blink: f === 25 || f === 26 || f === 27 });
  ink.flush(p, C[3], 0.24);
}
