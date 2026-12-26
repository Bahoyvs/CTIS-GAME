// Kerem, ultimate, K41: the glint over his head that beats with sing-ready. Origin: its middle.
import { AQUA, VIOLET, ramp, Ink, TAU, chip } from "./_kit.js";
import { beatAt } from "./sing-ready.js";

const FPS = 30, N = 27;

export const meta = {
  name: "Kerem singularity ready glint",
  desc: "A small dark-hearted diamond with a white rim that flares on both beats.",
  tags: ["kerem", "ready", "ui", "loop"],
  size: [52, 52],
  origin: [26, 26],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6) % N, b = beatAt(f), ink = new Ink(), r = 6 + Math.round(2 * b), L = Math.round(16 * b);
  for (let i = r; i <= r + L; i++) { const c = C[i < r + L * 0.5 ? 6 : 4]; if (b > 0.15) { ink.px(i, 0, c); ink.px(-i, 0, c); if (i < r + L * 0.85) { ink.px(0, i, c); ink.px(0, -i, c); } } }
  for (let y = -r; y <= r; y++) for (let x = -r; x <= r; x++) {
    const d = Math.abs(x) + Math.abs(y);
    if (d <= r) ink.px(x, y, d > r - 1 ? C[b > 0.3 ? 6 : 5] : d > r - 2 ? C[b > 0.3 ? 5 : 3] : b > 0.6 ? C[5] : d < 2 ? C[4] : C[0]);
  }
  for (const s of [-1, 1]) chip(ink, s * (12 + 2 * Math.sin((f / N) * TAU) - 3 * b), 0, s > 0 ? Math.PI : 0, 2.4, [C[5], C[4], C[2]]);
  ink.flush(p, C[3], 0.25 + 0.35 * b);
}
