// Kerem, primary attack held, K07: the area Seize will grab, around the cursor. A targeting aid, so it stays faint.
// Option `radius` is the half width in px. The game draws it at runtime at the real grab radius with the same math:
// see Assets/_Project/Scripts/VFX/KeremSeizeArea.cs.
import { AQUA, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 36;

export const meta = {
  name: "Kerem seize area",
  desc: "A thin, very transparent double ring on the floor with 4 diamond notches turning slowly and faint ticks pulsing inward. The middle is empty.",
  tags: ["kerem", "ground", "targeting", "loop"],
  size: [208, 112],
  origin: [104, 56],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, radius: 94 },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, R = o.radius, ink = new Ink(), turn = (u * TAU) / 4;
  const on = (r, a) => [Math.cos(a) * r, (Math.sin(a) * r) / 2];
  ink.path((v) => on(R, v * TAU), R * 8, () => C[4], 0.5);
  // inner ring: broken either side of each notch, turning with them
  ink.path((v) => on(R - 6, v * TAU), R * 8, (v) => { const g = ((v * 4 - (turn / TAU) * 4 + 8) % 1); return g < 0.1 || g > 0.9 ? 0 : C[3]; }, 0.38);
  // ticks: short strokes sliding inward and thinning out
  const n = Math.max(8, Math.round(R / 8));
  for (let i = 0; i < n; i++) {
    const a = ((i + 0.5) / n) * TAU, q = (u * 2 + (i % 2) * 0.5) % 1, r = R - 10 - q * 9;
    ink.path((v) => on(r - v * 5 * (1 - q * 0.6), a), 12, () => C[3], 0.4 * Math.sin(q * Math.PI));
  }
  for (let k = 0; k < 4; k++) {
    const [x, y] = on(R - 3, turn + (k * TAU) / 4).map(Math.round);
    for (let j = -3; j <= 3; j++) for (let i = -6; i <= 6; i++) {
      const d = Math.abs(i) / 2 + Math.abs(j);
      if (d <= 3) ink.px(x + i, y + j, d > 2 ? C[5] : C[3], d > 2 ? 0.75 : 0.45);
    }
  }
  ink.flush(p, C[3], 0);
}
