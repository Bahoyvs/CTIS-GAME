// Kerem, skill 1, K23: one puff of the orb's smoke trail. The orb scatters them behind it (KeremStamps), so together they
// are one rolling, ragged trail that hangs in the air. `seed` 1..5: from a big billow to a small wisp, so it isn't a rope.
import { AQUA, VIOLET, ramp, Ink, TAU, rnd, clamp01, outCubic } from "./_kit.js";
import { fit } from "../../core/index.js";

const FPS = 30, N = 20;

export const meta = {
  name: "Kerem arcane smoke",
  desc: "A ragged puff of see-through violet-navy smoke: lit teal for a moment, swelling and curling, then torn into thin rags as it rises.",
  tags: ["kerem", "smoke", "trail", "arcane"],
  size: [48, 48],
  origin: [24, 26],
  duration: N / FPS,
  loop: false,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1 },
};

const SIZES = [1.25, 0.95, 0.7, 0.5, 1.05];

export function draw(p, t, o) {
  const C = ramp(o), V = fit([o.violet], 1)[0], f = Math.floor(t * FPS + 1e-6), ink = new Ink(), R = rnd(o.seed * 13 + 2);
  if (f >= N) return;
  const big = SIZES[(o.seed - 1) % 5], u = Math.min(1, ((f + 1) / N) * (1.2 - 0.2 * big)), grow = outCubic(u * 1.3), rise = -9 * u * u, spin = R() < 0.5 ? -1 : 1;
  if (u >= 1) return;
  // a loose clump: lobes of very different sizes, drifting apart along a curl
  const lobes = [], a0 = R(0, TAU);
  for (let i = 0; i < 6; i++) {
    const a = a0 + i * 2.4 + spin * u * (1 + i * 0.3), d = i * (0.9 + 1.5 * grow) * big, r = (i ? R(2.4, 5) : 5.6) * (0.75 + 0.45 * grow) * big * (1 - clamp01((u - 0.4) / 0.6) ** 2.4);
    if (r > 0.7) lobes.push([Math.cos(a) * d, Math.sin(a) * d * 0.7 + rise * (1 + i * 0.12), r]);
  }
  const tear = clamp01((u - 0.25) / 0.75), k = o.seed * 7.3;
  const depth = (x, y) => {
    let d = -99;
    for (const [lx, ly, r] of lobes) d = Math.max(d, r - Math.hypot(x - lx, y - ly));
    // streaks bite into it, more and more
    return d - tear * (1.6 + 1.9 * Math.sin(x * 0.42 + y * 0.75 * spin + k + u * 5) * Math.sin(y * 0.5 - x * 0.2 + k * 2));
  };
  const see = u < 0.25 ? 0.82 : u < 0.5 ? 0.7 : u < 0.75 ? 0.54 : 0.38;
  for (let y = -25; y <= 20; y++) for (let x = -23; x <= 23; x++) {
    const d = depth(x, y);
    if (d < 0) continue;
    const top = depth(x - 1, y - 3) < 0.4, low = depth(x + 1, y + 3) < 0;
    const c = f < 1 ? (d > 2 ? C[5] : C[4]) : f < 3 ? (d > 3 ? C[4] : C[3]) : f < 5 ? (top ? C[3] : d > 3 ? C[2] : V) : top && u < 0.6 ? C[2] : low ? C[0] : d > 2.4 ? V : C[1];
    ink.px(x, y, c, see);
  }
  ink.flush(p, C[3], f < 3 ? 0.22 : 0.05 * (1 - u));
}
