// Kerem, primary attack, K05: the completed rune, ready to be seized. Joined up, brighter, a triangle turning inside.
import { AQUA, ramp, Ink, TAU } from "./_kit.js";
import { segment, triangle } from "./_sigil.js";

const FPS = 30, N = 72;

export const meta = {
  name: "Kerem sigil full",
  desc: "All 4 segments lit and joined into one bright diamond, breathing, with a triangle turning slowly inside.",
  tags: ["kerem", "ground", "mark", "loop"],
  size: [80, 48],
  origin: [40, 24],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, b = 0.5 - 0.5 * Math.cos(u * 2 * TAU), ink = new Ink(), hot = b > 0.62;
  for (let i = 0; i < 4; i++) segment(ink, C, i, [hot ? C[6] : C[5], C[4], C[3]], { gap: 0 });
  triangle(ink, (u * TAU) / 3, 1, C[4], C[6]); // a third of a turn brings it back to itself
  ink.flush(p, C[3], 0.24 + b * 0.14);
}
