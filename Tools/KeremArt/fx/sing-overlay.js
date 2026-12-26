// Kerem, ultimate, K40: a thin wrap of flame over his bolt or his orb in Ultimate Mode. Option `on`: "bolt" or "orb"; `dir` 0..15.
// It only runs along the outside edge, so the shape underneath stays what it was.
import { AQUA, VIOLET, ramp, Ink, TAU } from "./_kit.js";

const FPS = 30, N = 12;

export const meta = {
  name: "Kerem singularity overlay",
  desc: "Thin turquoise flame tongues licking back along both edges of a projectile.",
  tags: ["kerem", "projectile", "fire", "directional", "loop"],
  size: [92, 92],
  origin: [46, 46],
  duration: N / FPS,
  loop: true,
  fps: FPS,
  bg: "ground",
  options: { palette: AQUA, violet: VIOLET, seed: 1, dir: 0, on: "bolt" },
};

export function draw(p, t, o) {
  const C = ramp(o), u = (Math.floor(t * FPS + 1e-6) % N) / N, ink = new Ink((o.dir / 16) * TAU), orb = o.on === "orb";
  // the edge it follows: half height of the shape at x, from its nose to its tail
  const nose = orb ? 15 : 10, tail = orb ? -30 : -7, edge = orb ? (x) => (x > 0 ? 12.5 * Math.sqrt(Math.max(0, 1 - (x / 17) ** 2)) : 12.5 * Math.max(0, 1 - (-x / 31) ** 1.35) ** 1.05) : (x) => ((11 - x) / 14) * 4.7;
  const n = orb ? 3 : 2, len = orb ? 17 : 12, w = orb ? 2.1 : 1.7;
  for (const s of [-1, 1]) for (let i = 0; i < n; i++) {
    const q = (u + i / n + (s > 0 ? 0.5 / n : 0)) % 1, x0 = nose + (tail - nose) * q, L = len * Math.sin(Math.min(1, q * 1.5 + 0.2) * Math.PI * 0.75) , y0 = s * (edge(x0) + 1.2);
    if (L < 3) continue;
    ink.fill(x0 - L / 2, y0, L / 2 + 9, (x, y) => {
      const v = (x0 - x) / L;
      if (v < 0 || v > 1) return 0;
      const c = s * (Math.max(0, edge(x)) + 1.4 + (orb ? 7.5 : 4.5) * v * v + Math.sin((v - u * 2 + i * 0.3) * TAU) * 0.8 * v), h = w * Math.min(1, v * 4 + 0.3) * (1 - v) ** 0.8, d = Math.abs(y - c);
      return d > h + 0.15 ? 0 : v > 0.82 ? C[5] : v < 0.25 ? C[2] : v < 0.55 ? C[4] : C[d < h - 0.8 ? 4 : 3];
    });
  }
  ink.flush(p, C[3], 0.26);
}
