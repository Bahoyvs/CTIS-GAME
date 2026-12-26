// A dab of burning floor (K39). The game lays them along a path, so together they are one continuous trace at any angle:
// thin under the shard bolts, medium under the orb and the thread, one round patch under an explosion.
// Frames: 0-5 it catches, 6-29 loops, 30-44 it cools (KeremStamps knows these numbers).
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, clamp01 } from "./_kit.js";
import { flame, lick } from "./_flame.js";
import { fit } from "../../core/index.js";

export const FPS = 30, IN = 6, LOOP = 24, OUT = 15, N = IN + LOOP + OUT;
export const base = { duration: N / FPS, loop: false, fps: FPS, bg: "ground", tags: ["kerem", "ground", "fire", "trail"], options: { palette: AQUA, violet: VIOLET, seed: 1 } };

/** rx: half width in px. flames: how many tongues; tall: their height range. */
export function trace(p, t, o, { rx, flames, tall }) {
  const f = Math.floor(t * FPS + 1e-6);
  if (f >= N) return;
  const C = ramp(o), V = fit([o.violet], 1)[0], R = rnd(o.seed * 41 + rx), floor = new Ink(), fire = new Ink(), ry = rx / 2;
  const on = clamp01((f + 1) / IN), u = ((f - IN + LOOP) % LOOP) / LOOP, out = clamp01((f - IN - LOOP + 1) / OUT), see = 1 - clamp01((out - 0.5) / 0.5);
  // the scorch, with a torn edge
  const wob = [0, 1, 2, 3].map(() => R(0, TAU)), edge = (a) => 1 + 0.1 * Math.sin(a * 3 + wob[0]) + 0.08 * Math.sin(a * 5 + wob[1]);
  for (let y = -Math.ceil(ry * 1.2); y <= ry * 1.2; y++) for (let x = -Math.ceil(rx * 1.2); x <= rx * 1.2; x++) {
    const d = Math.hypot(x, y * 2) / (rx * edge(Math.atan2(y * 2, x)) * (0.4 + 0.6 * on));
    if (d < 1) floor.px(x, y, d > 0.8 ? C[1] : d > 0.45 ? V : C[0], (d > 0.8 ? 0.34 : 0.5) * see);
  }
  // glowing seams in it
  for (let i = 0; i < Math.max(2, Math.round(rx / 6)); i++) {
    const a = R(0, TAU), r = R(0.1, 0.5) * rx, L = R(0.25, 0.5) * rx, b = a + R(-1, 1), hot = Math.sin((u + i * 0.31) * TAU) > 0.2;
    floor.path((v) => [Math.cos(a) * r + Math.cos(b) * L * v, (Math.sin(a) * r + Math.sin(b) * L * v) / 2], 30, (v) => (v < out * 1.3 || v > on ? 0 : C[out > 0 ? 2 : hot ? 4 : 3]), 0.85);
  }
  const list = [];
  for (let i = 0; i < flames; i++) { const a = ((i + R(0.1, 0.9)) / flames) * TAU, d = Math.sqrt(R(0.05, 0.85)); list.push({ x: Math.cos(a) * d * rx, y: (Math.sin(a) * d * rx) / 2, h: R(tall[0], tall[1]) * (i % 3 ? 0.75 : 1.1), ph: R(0, 1), die: R(0.4, 1), late: R(0, 0.5), lean: R(-2, 2) }); }
  list.sort((a, b) => a.y - b.y);
  for (const e of list) {
    const up = clamp01((on - e.late) / (1 - e.late)), left = 1 - clamp01(out / e.die), pop = f < IN ? 1.2 : 1;
    flame(fire, e.x, e.y, e.h * pop * up * lick((u + e.ph) % 1, e.ph * 9) * left ** 0.7, (1.2 + e.h * 0.16) * left ** 0.5, (u * 2 + e.ph) % 1, C, V, { lean: e.lean, heat: out > 0.35 ? 0 : 1, a: 0.92 });
  }
  floor.flush(p, C[3], 0.05 * see);
  fire.flush(p, C[3], 0.2 * (1 - out));
}
