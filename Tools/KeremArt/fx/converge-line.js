// Kerem, skill 2, K28: the thread through all of them, plucked. The held breath before the push. Ported to KeremGroundFx.
import { AQUA, ramp, Ink } from "./_kit.js";
import { ground, LEN, BODY } from "./_ground.js";

const FPS = 30, N = 6;

export const meta = {
  name: "Kerem converge line",
  desc: "A taut white-cyan thread snaps through all the enemies like a plucked string, a diamond glint at each end.",
  tags: ["kerem", "thread", "arcane", "beam"],
  size: [400, 72],
  origin: [200, 58],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, seed: 1, dir: 0 },
};

export function draw(p, t, o) {
  const C = ramp(o), f = Math.floor(t * FPS + 1e-6), ink = new Ink(), G = ground(o.dir), E = LEN / 2 + 14;
  if (f >= N) return;
  const reach = f ? 1 : 0.72, amp = [0, 6.5, -4.5, 2.6, -1.2, 0][f];
  const at = (v) => { const [x, y] = G(-E + v * 2 * E * reach, 0, BODY); return [x, y + amp * Math.sin(v * Math.PI * 3) * Math.sin(v * Math.PI) ** 0.5]; };
  const gap = (v) => f === 4 ? (v * 11) % 1 < 0.22 : f === 5 ? (v * 11) % 1 < 0.62 : false;
  if (f < 4) for (const d of f < 2 ? [-1, 1] : [1]) ink.path((v) => { const [x, y] = at(v); return [x, y + d]; }, 560, () => (f < 2 ? C[5] : C[3]));
  ink.path(at, 560, (v) => (gap(v) ? 0 : C[[6, 6, 6, 5, 4, 3][f]]));
  // one bead of light runs ahead of the pluck
  if (f < 3) { const [x, y] = at([0.98, 0.7, 0.35][f]); for (let i = -4; i <= 4; i++) ink.px(x + i, y, C[6]); }
  for (const e of [0, 1]) { // glints
    if (!f && e) continue;
    const [x, y] = G(-E + e * 2 * E, 0, BODY), s = [4, 6, 5, 4, 3, 1][f], ray = [5, 9, 6, 3, 0, 0][f];
    for (let j = -s; j <= s; j++) for (let i = -s; i <= s; i++) { const d = Math.abs(i) + Math.abs(j); if (d <= s) ink.px(x + i, y + j, d > s - 1 ? C[f < 4 ? 5 : 3] : d < s - 2 ? C[f < 3 ? 6 : 4] : C[f < 4 ? 3 : 2]); }
    for (let i = s + 1; i <= s + ray; i++) for (const [a, b] of [[i, 0], [-i, 0], [0, i * 0.8], [0, -i * 0.8]]) ink.px(x + a, y + b, C[i < s + ray / 2 ? 6 : 4]);
  }
  ink.flush(p, C[3], [0.5, 0.55, 0.42, 0.3, 0.18, 0.08][f]);
}
