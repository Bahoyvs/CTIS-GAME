// Kerem, skill 2, K27: space folds toward the line. It closes on frame SHUT, when the enemies arrive. Ported to KeremGroundFx.
import { AQUA, ramp, Ink, rnd, clamp01 } from "./_kit.js";
import { ground, LEN, smooth } from "./_ground.js";

const FPS = 30, N = 11, SHUT = 7.5;

export const meta = {
  name: "Kerem converge pull",
  desc: "Curved streaks rush in from both sides while thin floor grid lines bend with them toward one line.",
  tags: ["kerem", "pull", "ground", "arcane"],
  size: [480, 280],
  origin: [240, 140],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 5, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), G = ground(o.dir), R = rnd(o.seed), E = LEN / 2;
  if (f >= N) return;
  const q = clamp01((f + 1) / (SHUT + 1)), fold = q ** 1.7, after = Math.max(0, f - 7);
  const pinch = (a) => 1 - 0.9 * fold * smooth((E + 50 - Math.abs(a)) / 110);

  // floor grid: lines along the aim, and rungs across it, all squeezed the same way
  for (const s0 of [34, 74, 118, 160]) for (const s of [-1, 1]) {
    const col = f < 2 ? C[2] : f < 5 ? C[3] : C[s0 < 100 ? 4 : 3], cut = R(0, 1);
    ink.path((v) => { const a = (v - 0.5) * (LEN + 110); return G(a, s * s0 * pinch(a)); }, 520,
      (v) => (Math.abs(v - 0.5) > 0.5 - 0.02 * (s0 / 40) || (after && (v * 9 + cut) % 1 < after * 0.3) ? 0 : col), [0.35, 0.5, 0.6][Math.min(f, 2)] * (1 - after * 0.2));
  }
  for (let i = -3; i <= 3; i++) { const a = i * 53; ink.path((v) => G(a, (v - 0.5) * 320 * pinch(a)), 330, () => (after > 1 ? 0 : C[f < 4 ? 2 : 3]), 0.45); }

  // streaks: bright heads on curved paths, long tapering tails; swallowed one after another
  for (let i = 0; i < 24; i++) {
    const side = i % 2 ? 1 : -1, a1 = -E + ((i + 0.5) / 24) * LEN, a0 = a1 * 1.12 + R(-10, 10), s0 = side * R(105, 180), late = R(0, 0.2), bow = a1 * 0.34;
    const h = clamp01((q - late) / (1 - late)) ** 1.5, tail = 0.5 * (1 - 0.35 * h);
    const at = (v) => { const w = 1 - v; return G(a0 * w + a1 * v + bow * Math.sin(v * Math.PI), s0 * w * w ** 0.25, 10 * Math.sin(v * Math.PI)); };
    if (after > 0 || h <= 0.02) continue;
    for (const [dy, len, a] of [[1, 0.62, 0.7], [0, 1, 1]])
      ink.path((v) => { const [x, y] = at(Math.max(0, h - v * tail * len)); return [x, y + dy]; }, 90, (v) => (dy ? C[v < 0.5 ? 3 : 2] : v < 0.18 ? C[6] : v < 0.4 ? C[5] : v < 0.7 ? C[4] : C[3]), a);
  }
  // where they arrive the line begins to glow
  if (f > 4) ink.path((v) => G(-E + v * LEN, 0), 420, (v) => (Math.abs(v - 0.5) * 2 < (f - 4) * 0.34 && !(after > 1 && (v * 14) % 1 < 0.5) ? C[after > 1 ? 3 : 5] : 0));
  ink.flush(p, C[3], [0.1, 0.16, 0.2, 0.24, 0.26, 0.28, 0.3, 0.3, 0.2, 0.12, 0.05][f]);
}
