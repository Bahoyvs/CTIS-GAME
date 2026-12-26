// Kerem, primary attack, K05: segment number `lit` (1..4) fills up. Ends exactly where the `lit` loop begins.
import { AQUA, ramp, Ink } from "./_kit.js";
import { segment } from "./_sigil.js";

const FPS = 30, N = 5;

export const meta = {
  name: "Kerem sigil tick",
  desc: "One more segment of the rune fills: white runs along it, flashes, and settles into aquamarine.",
  tags: ["kerem", "ground", "mark"],
  size: [80, 48],
  origin: [40, 24],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, lit: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), n = o.lit - 1;
  if (f >= N) return;
  for (let i = 0; i < 4; i++) {
    if (i < n) segment(ink, C, i, [C[4], C[3], C[2]]);
    else if (i > n) segment(ink, C, i, "off");
    else {
      segment(ink, C, i, "off", { out: [0, 1, 2, 1, 0][f] });
      segment(ink, C, i, [[C[6], C[6], C[5]], [C[6], C[6], C[6]], [C[6], C[6], C[5]], [C[6], C[5], C[4]], [C[5], C[4], C[3]]][f], { to: [0.4, 0.85, 1, 1, 1][f], out: [0, 1, 2, 1, 0][f] });
    }
  }
  ink.flush(p, C[3], [0.28, 0.42, 0.45, 0.32, 0.22][f]);
}
