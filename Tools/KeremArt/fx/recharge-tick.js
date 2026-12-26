// Kerem, passive, K17: a kill winds his cooldowns on a little. A tiny clockwise arc over his head, barely there.
import { AQUA, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 8, R = 10;

export const meta = {
  name: "Kerem recharge tick",
  desc: "A tiny arc sweeps clockwise with one glint at its head and is gone.",
  tags: ["kerem", "cooldown", "status", "ui"],
  size: [32, 32],
  origin: [16, 16],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink();
  if (f >= N) return;
  const head = [0.1, 0.3, 0.52, 0.7, 0.82, 0.88, 0.9, 0.9][f], tail = [0, 0, 0.06, 0.22, 0.42, 0.62, 0.76, 0.84][f];
  const at = (v) => { const a = v * TAU - TAU / 4; return [Math.cos(a) * R, Math.sin(a) * R]; };
  ink.path((v) => at(tail + (head - tail) * v), 60, (v) => (f > 5 ? C[2] : v > 0.6 ? C[4] : v > 0.25 ? C[3] : C[2]));
  const [x, y] = at(head).map(Math.round);
  if (f < 6) {
    ink.px(x, y, C[6]);
    if (f > 0 && f < 5) for (const [i, j] of [[1, 0], [-1, 0], [0, 1], [0, -1]]) ink.px(x + i, y + j, C[4]);
  }
  ink.flush(p, C[3], [0.12, 0.2, 0.22, 0.2, 0.16, 0.1, 0.06, 0.03][f]);
}
