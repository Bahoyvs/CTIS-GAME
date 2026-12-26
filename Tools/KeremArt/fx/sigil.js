// Kerem, primary attack, K05: the breathing rune under a marked enemy. Option `lit` 1..3: how many segments are filled
// (all 4: see sigil-full.js).
import { AQUA, ramp, Ink, TAU } from "./_kit.js";
import { segment } from "./_sigil.js";

const FPS = 30, N = 36;

export const meta = {
  name: "Kerem sigil",
  desc: "A diamond rune in 4 segments on the floor: lit ones breathe, the rest are faint teal outlines.",
  tags: ["kerem", "ground", "mark", "loop"],
  size: [80, 48],
  origin: [40, 24],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, lit: 2 },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, b = 0.5 - 0.5 * Math.cos(u * TAU), ink = new Ink();
  for (let i = 0; i < 4; i++) segment(ink, C, i, i < o.lit ? [b > 0.62 ? C[5] : C[4], C[3], C[2]] : "off");
  ink.flush(p, C[3], 0.18 + b * 0.14);
}
